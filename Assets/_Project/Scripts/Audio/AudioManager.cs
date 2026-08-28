using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/*Gerenciador central de áudio do jogo (Singleton persistente).
     Responsável por: Música (com crossfade), Ambiente (loop com crossfade),
     SFX posicionais (feitiços, inimigos, impactos, mundo) via pooling de AudioSources,
     e sons de UI/HUD (cliques, troca de feitiço, erro de mana etc).
    
    - Uso típico:
       AudioManager.Instance.PlaySFX(hitClip, hitPosition);
       AudioManager.Instance.PlayUISound(clickClip);
       AudioManager.Instance.PlayMusic(bossThemeClip);
      AudioManager.Instance.PlayAmbient(caveAmbienceClip);*/
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [Tooltip("Se atribuído, os volumes passam a ser aplicados via parâmetros expostos do Mixer " +
             "(MasterVolume, MusicVolume, SFXVolume, UIVolume, AmbientVolume) em vez de apenas na AudioSource.")]
    public AudioMixer audioMixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;
    public AudioMixerGroup uiGroup;
    public AudioMixerGroup ambientGroup;

    [Header("Música")]
    [Range(0f, 5f)] public float musicCrossfadeDuration = 1.5f;
    private AudioSource musicSourceA;
    private AudioSource musicSourceB;
    private AudioSource activeMusicSource;
    private AudioSource inactiveMusicSource;
    private Coroutine musicFadeRoutine;

    [Header("Ambiente (loop)")]
    [Range(0f, 5f)] public float ambientCrossfadeDuration = 1.5f;
    private AudioSource ambientSource;
    private Coroutine ambientFadeRoutine;

    [Header("Pool de SFX (feitiços, inimigos, impactos, mundo)")]
    [Tooltip("Quantidade inicial de AudioSources no pool. O pool cresce automaticamente se necessário.")]
    public int sfxPoolInitialSize = 16;
    private readonly Queue<AudioSource> sfxPool = new Queue<AudioSource>();
    private Transform sfxPoolParent;
    private int sfxPoolCounter;

    [Header("UI / HUD")]
    private AudioSource uiSource;

    [Header("Volumes (0 - 1), persistidos em PlayerPrefs")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 0.7f;
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 1f)] public float uiVolume = 1f;
    [Range(0f, 1f)] public float ambientVolume = 0.6f;

    private const string PREF_MASTER = "audio_master_volume";
    private const string PREF_MUSIC = "audio_music_volume";
    private const string PREF_SFX = "audio_sfx_volume";
    private const string PREF_UI = "audio_ui_volume";
    private const string PREF_AMBIENT = "audio_ambient_volume";

    private const float MIN_DB = -80f;

    private void Awake()
    {
        // Padrão Singleton: garante uma única instância persistente entre cenas
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        LoadVolumePrefs();
        SetupMusicSources();
        SetupAmbientSource();
        SetupUISource();
        SetupSfxPool();
        ApplyAllVolumes();
    }

    // ---------------------------------------------------------------
    // SETUP
    // ---------------------------------------------------------------

    #region Setup

    private void SetupMusicSources()
    {
        musicSourceA = CreateAudioSource("Music_A", musicGroup, loop: true, spatialBlend: 0f);
        musicSourceB = CreateAudioSource("Music_B", musicGroup, loop: true, spatialBlend: 0f);
        musicSourceB.volume = 0f;

        activeMusicSource = musicSourceA;
        inactiveMusicSource = musicSourceB;
    }

    private void SetupAmbientSource()
    {
        ambientSource = CreateAudioSource("Ambient", ambientGroup, loop: true, spatialBlend: 0f);
    }

    private void SetupUISource()
    {
        uiSource = CreateAudioSource("UI", uiGroup, loop: false, spatialBlend: 0f);
    }

    private void SetupSfxPool()
    {
        GameObject poolRoot = new GameObject("SFX_Pool");
        poolRoot.transform.SetParent(transform);
        sfxPoolParent = poolRoot.transform;

        for (int i = 0; i < sfxPoolInitialSize; i++)
        {
            sfxPool.Enqueue(CreatePooledSfxSource());
        }
    }

    private AudioSource CreatePooledSfxSource()
    {
        GameObject go = new GameObject($"SFX_{sfxPoolCounter++}");
        go.transform.SetParent(sfxPoolParent);

        AudioSource src = go.AddComponent<AudioSource>();
        src.outputAudioMixerGroup = sfxGroup;
        src.playOnAwake = false;
        src.loop = false;
        src.spatialBlend = 1f; // 3D por padrão — som posicional no mundo

        go.SetActive(false);
        return src;
    }

    private AudioSource CreateAudioSource(string name, AudioMixerGroup group, bool loop, float spatialBlend)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);

        AudioSource src = go.AddComponent<AudioSource>();
        src.outputAudioMixerGroup = group;
        src.playOnAwake = false;
        src.loop = loop;
        src.spatialBlend = spatialBlend;

        return src;
    }

    #endregion

    // ---------------------------------------------------------------
    // MÚSICA
    // ---------------------------------------------------------------

    #region Música
    
    /// Toca uma faixa de música com crossfade suave em relação à faixa atual.
    /// Ideal para trocas de área, entrada em combate, tema de boss etc.
    public void PlayMusic(AudioClip clip, bool loop = true, float fadeDuration = -1f)
    {
        if (clip == null) return;
        if (activeMusicSource.clip == clip && activeMusicSource.isPlaying) return;

        if (fadeDuration < 0f) fadeDuration = musicCrossfadeDuration;

        if (musicFadeRoutine != null) StopCoroutine(musicFadeRoutine);
        musicFadeRoutine = StartCoroutine(CrossfadeMusicRoutine(clip, loop, fadeDuration));
    }

    private IEnumerator CrossfadeMusicRoutine(AudioClip clip, bool loop, float duration)
    {
        inactiveMusicSource.clip = clip;
        inactiveMusicSource.loop = loop;
        inactiveMusicSource.volume = 0f;
        inactiveMusicSource.Play();

        float targetVolume = musicVolume * masterVolume;
        float startVolume = activeMusicSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float ratio = Mathf.Clamp01(t / duration);
            activeMusicSource.volume = Mathf.Lerp(startVolume, 0f, ratio);
            inactiveMusicSource.volume = Mathf.Lerp(0f, targetVolume, ratio);
            yield return null;
        }

        activeMusicSource.Stop();
        activeMusicSource.volume = 0f;

        // Alterna qual source é a "ativa" para a próxima troca
        (activeMusicSource, inactiveMusicSource) = (inactiveMusicSource, activeMusicSource);
        musicFadeRoutine = null;
    }
    
    /// Para a música atual com um fade suave.
    public void StopMusic(float fadeDuration = 1f)
    {
        if (musicFadeRoutine != null) StopCoroutine(musicFadeRoutine);
        musicFadeRoutine = StartCoroutine(FadeOutAndStopRoutine(activeMusicSource, fadeDuration));
    }

    #endregion

    // ---------------------------------------------------------------
    // AMBIENTE (loop contínuo — vento, gotejar, criaturas ao fundo etc.)
    // ---------------------------------------------------------------

    #region Ambiente
    
    /// Toca um som de ambiente em loop, com crossfade em relação ao ambiente atual.
    /// Ideal para transições de bioma/sala no Spellcaster Hollow.
    public void PlayAmbient(AudioClip clip, float fadeDuration = -1f)
    {
        if (clip == null) return;
        if (ambientSource.clip == clip && ambientSource.isPlaying) return;

        if (fadeDuration < 0f) fadeDuration = ambientCrossfadeDuration;

        if (ambientFadeRoutine != null) StopCoroutine(ambientFadeRoutine);
        ambientFadeRoutine = StartCoroutine(CrossfadeAmbientRoutine(clip, fadeDuration));
    }

    private IEnumerator CrossfadeAmbientRoutine(AudioClip clip, float duration)
    {
        float half = duration * 0.5f;
        float startVolume = ambientSource.volume;

        // Fade-out do ambiente atual (se houver)
        float t = 0f;
        while (t < half && ambientSource.isPlaying)
        {
            t += Time.unscaledDeltaTime;
            ambientSource.volume = Mathf.Lerp(startVolume, 0f, t / half);
            yield return null;
        }

        ambientSource.clip = clip;
        ambientSource.loop = true;
        ambientSource.Play();

        // Fade-in do novo ambiente
        float targetVolume = ambientVolume * masterVolume;
        t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            ambientSource.volume = Mathf.Lerp(0f, targetVolume, t / half);
            yield return null;
        }

        ambientFadeRoutine = null;
    }

    public void StopAmbient(float fadeDuration = 1f)
    {
        if (ambientFadeRoutine != null) StopCoroutine(ambientFadeRoutine);
        ambientFadeRoutine = StartCoroutine(FadeOutAndStopRoutine(ambientSource, fadeDuration));
    }

    private IEnumerator FadeOutAndStopRoutine(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }

        source.Stop();
    }

    #endregion

    // ---------------------------------------------------------------
    // SFX (feitiços, inimigos, impactos, mundo) — via pooling
    // ---------------------------------------------------------------

    #region SFX
    
    /// Toca um efeito sonoro posicional em 3D no mundo.
    /// Use para: cast/impacto de feitiços (AOESpell, ProjectileSpell, RaycastSpell, SummonSpell),
    /// sons de inimigos, ambiente interativo etc.
    public AudioSource PlaySFX(AudioClip clip, Vector3 position, float volumeScale = 1f, float pitch = 1f)
    {
        if (clip == null) return null;

        AudioSource src = GetPooledSfxSource();
        src.transform.position = position;
        src.clip = clip;
        src.spatialBlend = 1f;
        src.volume = sfxVolume * masterVolume * volumeScale;
        src.pitch = pitch;
        src.gameObject.SetActive(true);
        src.Play();

        StartCoroutine(ReturnToPoolAfter(src, SafeClipDuration(clip, pitch)));
        return src;
    }
    
    /// Toca um efeito sonoro 2D, sem posição no mundo (ex: aviso global, trovão distante).
    public AudioSource PlaySFX2D(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {
        if (clip == null) return null;

        AudioSource src = GetPooledSfxSource();
        src.transform.position = Vector3.zero;
        src.clip = clip;
        src.spatialBlend = 0f;
        src.volume = sfxVolume * masterVolume * volumeScale;
        src.pitch = pitch;
        src.gameObject.SetActive(true);
        src.Play();

        StartCoroutine(ReturnToPoolAfter(src, SafeClipDuration(clip, pitch)));
        return src;
    }

    private static float SafeClipDuration(AudioClip clip, float pitch)
    {
        return clip.length / Mathf.Max(Mathf.Abs(pitch), 0.01f);
    }

    private AudioSource GetPooledSfxSource()
    {
        AudioSource src = sfxPool.Count > 0 ? sfxPool.Dequeue() : CreatePooledSfxSource();
        return src;
    }

    private IEnumerator ReturnToPoolAfter(AudioSource src, float delay)
    {
        yield return new WaitForSeconds(delay + 0.05f);

        src.Stop();
        src.clip = null;
        src.pitch = 1f;
        src.spatialBlend = 1f;
        src.gameObject.SetActive(false);

        sfxPool.Enqueue(src);
    }

    #endregion

    // ---------------------------------------------------------------
    // UI / HUD
    // ---------------------------------------------------------------

    #region UI
    
    /// Toca um som de interface: clique, troca de feitiço (SwitchToSpell),
    /// mana insuficiente (ShowNotEnoughMana), abrir/fechar menu etc.
    public void PlayUISound(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;
        uiSource.PlayOneShot(clip, uiVolume * masterVolume * volumeScale);
    }

    #endregion

    // ---------------------------------------------------------------
    // VOLUMES
    // ---------------------------------------------------------------

    #region Volumes

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        ApplyMixerVolume("MasterVolume", masterVolume);
        RefreshLoopingSourcesVolume();
        PlayerPrefs.SetFloat(PREF_MASTER, masterVolume);
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyMixerVolume("MusicVolume", musicVolume);
        RefreshLoopingSourcesVolume();
        PlayerPrefs.SetFloat(PREF_MUSIC, musicVolume);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplyMixerVolume("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat(PREF_SFX, sfxVolume);
    }

    public void SetUIVolume(float value)
    {
        uiVolume = Mathf.Clamp01(value);
        ApplyMixerVolume("UIVolume", uiVolume);
        PlayerPrefs.SetFloat(PREF_UI, uiVolume);
    }

    public void SetAmbientVolume(float value)
    {
        ambientVolume = Mathf.Clamp01(value);
        ApplyMixerVolume("AmbientVolume", ambientVolume);
        RefreshLoopingSourcesVolume();
        PlayerPrefs.SetFloat(PREF_AMBIENT, ambientVolume);
    }
    
    /// Ajusta o volume de uma AudioMixerGroup exposta (converte linear 0-1 para dB).
    /// Sem efeito se nenhum AudioMixer foi atribuído no Inspector.
    private void ApplyMixerVolume(string exposedParam, float linearValue)
    {
        if (audioMixer == null) return;
        float dB = linearValue > 0.0001f ? Mathf.Log10(linearValue) * 20f : MIN_DB;
        audioMixer.SetFloat(exposedParam, dB);
    }

    private void ApplyAllVolumes()
    {
        ApplyMixerVolume("MasterVolume", masterVolume);
        ApplyMixerVolume("MusicVolume", musicVolume);
        ApplyMixerVolume("SFXVolume", sfxVolume);
        ApplyMixerVolume("UIVolume", uiVolume);
        ApplyMixerVolume("AmbientVolume", ambientVolume);
        RefreshLoopingSourcesVolume();
    }

    // Sem Mixer, o volume de música/ambiente é aplicado direto na AudioSource
    // (apenas quando não há um fade em andamento, para não sobrescrever a transição)
    private void RefreshLoopingSourcesVolume()
    {
        if (musicFadeRoutine == null && activeMusicSource != null)
            activeMusicSource.volume = musicVolume * masterVolume;

        if (ambientFadeRoutine == null && ambientSource != null && ambientSource.isPlaying)
            ambientSource.volume = ambientVolume * masterVolume;
    }

    private void LoadVolumePrefs()
    {
        masterVolume = PlayerPrefs.GetFloat(PREF_MASTER, masterVolume);
        musicVolume = PlayerPrefs.GetFloat(PREF_MUSIC, musicVolume);
        sfxVolume = PlayerPrefs.GetFloat(PREF_SFX, sfxVolume);
        uiVolume = PlayerPrefs.GetFloat(PREF_UI, uiVolume);
        ambientVolume = PlayerPrefs.GetFloat(PREF_AMBIENT, ambientVolume);
    }

    #endregion
}