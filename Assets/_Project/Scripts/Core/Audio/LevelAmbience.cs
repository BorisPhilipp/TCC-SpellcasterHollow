using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class LevelAmbience : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioMixerGroup mixerGroup;
    [SerializeField, Range(0f, 1f)] private float targetVolume = 0.6f;
    [SerializeField] private float fadeInTime = 2f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = clip;
        source.outputAudioMixerGroup = mixerGroup;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D, global
        source.volume = 0f;
    }

    private void Start()
    {
        source.Play();
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(0f, targetVolume, t / fadeInTime);
            yield return null;
        }
        source.volume = targetVolume;
    }
}