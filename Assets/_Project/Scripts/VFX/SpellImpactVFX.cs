using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Coloque este componente na raiz do prefab de efeito de um feitiço
/// (ex: "FX_ExplosaoDeFogo") para tocar vários sistemas de partículas juntos —
/// por exemplo faíscas + fumaça + brasas para um feitiço de fogo, ou
/// estilhaços de gelo + neblina para um feitiço de gelo.
///
/// Funciona com Instantiate/Destroy comum e também com o VFXPoolManager
/// (implementa IPoolable, então se autogerencia e volta pra pool sozinho).
/// </summary>
public class SpellImpactVFX : MonoBehaviour, IPoolable
{
    [System.Serializable]
    public class SubEffect
    {
        public string nome = "Faíscas";
        public ParticleSystem sistema;
        [Tooltip("Atraso em segundos antes deste sub-efeito começar a tocar (ex: fumaça começa depois das faíscas)")]
        public float atraso = 0f;
    }

    [Header("Sub-efeitos (faíscas, fumaça, brasas, etc.)")]
    public List<SubEffect> subEfeitos = new List<SubEffect>();

    [Header("Som de impacto (opcional, tocado via AudioManager)")]
    public AudioClip somImpacto;

    [Header("Ciclo de vida")]
    [Tooltip("Se true, calcula automaticamente a duração com base no sub-efeito mais longo")]
    public bool duracaoAutomatica = true;
    [Tooltip("Usado apenas se 'duracaoAutomatica' estiver desligado")]
    public float duracaoManual = 2f;

    private float duracaoCalculada;
    private Coroutine rotina;

    private void Awake()
    {
        CalcularDuracao();
    }

    private void CalcularDuracao()
    {
        if (!duracaoAutomatica)
        {
            duracaoCalculada = duracaoManual;
            return;
        }

        float maior = 0.5f;
        foreach (SubEffect efeito in subEfeitos)
        {
            if (efeito.sistema == null) continue;
            ParticleSystem.MainModule main = efeito.sistema.main;
            float total = efeito.atraso + main.duration + main.startLifetime.constantMax;
            if (total > maior) maior = total;
        }
        duracaoCalculada = maior;
    }

    /// <summary>Toca todos os sub-efeitos do zero. Chamado automaticamente ao ativar o objeto.</summary>
    public void Play()
    {
        if (rotina != null) StopCoroutine(rotina);

        foreach (SubEffect efeito in subEfeitos)
        {
            if (efeito.sistema == null) continue;
            efeito.sistema.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        rotina = StartCoroutine(TocarComAtraso());

        if (somImpacto != null)
        {
            float pitch = 1f + Random.Range(-0.05f, 0.05f);
            AudioManager.Instance?.PlaySFX(somImpacto, transform.position, 1f, pitch);
        }
    }

    private IEnumerator TocarComAtraso()
    {
        foreach (SubEffect efeito in subEfeitos)
        {
            if (efeito.sistema == null) continue;

            if (efeito.atraso > 0f)
            {
                yield return new WaitForSeconds(efeito.atraso);
            }
            efeito.sistema.Play(true);
        }

        yield return new WaitForSeconds(Mathf.Max(0.1f, duracaoCalculada));
        Despawn();
    }

    private void Despawn()
    {
        if (VFXPoolManager.Instance != null)
        {
            VFXPoolManager.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnSpawn()
    {
        CalcularDuracao();
        Play();
    }

    public void OnDespawn()
    {
        if (rotina != null)
        {
            StopCoroutine(rotina);
            rotina = null;
        }

        foreach (SubEffect efeito in subEfeitos)
        {
            if (efeito.sistema == null) continue;
            efeito.sistema.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}