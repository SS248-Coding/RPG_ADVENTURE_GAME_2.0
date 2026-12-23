using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager Instance;
    private static AudioSource audioSource;
    private static AudioSource voiceAudioSource;
    private static SoundEffectLibrary sfxLibrary;

    [Header("Volume Sliders")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;

    [Header("Default Fade Durations (Seconds)")]
    [SerializeField] private float defaultFadeInDuration = 1.0f;
    [SerializeField] private float defaultFadeOutDuration = 0.75f;

    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 1f;

    // Tracks currently active named/looping sources and their running fade coroutines
    private readonly Dictionary<string, AudioSource> activeNamedSources = new Dictionary<string, AudioSource>();
    private readonly Dictionary<string, Coroutine> activeFadeCoroutines = new Dictionary<string, Coroutine>();

    private float SfxVolume => audioSource != null ? audioSource.volume : 1f;
    private float MusicVolume => musicVolume;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            AudioSource[] audioSources = GetComponents<AudioSource>();
            audioSource = audioSources[0];
            voiceAudioSource = audioSources[2];
            audioSource = GetComponent<AudioSource>();
            sfxLibrary = GetComponent<SoundEffectLibrary>();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        SoundEffectManager.SetMusicVolume(0.5f);
    }

    // One-shot SFX method (uses SFX volume)
    public static void Play(string name)
    {
        if (sfxLibrary == null || audioSource == null) return;

        AudioClip audioClip = sfxLibrary.GetRandomClip(name);
        if (audioClip != null)
        {
            audioSource.PlayOneShot(audioClip);
        }
    }

    // Play a named track using MusicVolume
    public static void PlayTrack(string name, float fadeDuration = -1f, bool loop = true)
    {
        if (Instance == null || sfxLibrary == null) return;

        float fadeInTime = fadeDuration >= 0f ? fadeDuration : Instance.defaultFadeInDuration;

        Instance.CleanupTrackImmediate(name);

        AudioClip audioClip = sfxLibrary.GetRandomClip(name);
        if (audioClip == null) return;

        AudioSource trackSource = Instance.gameObject.AddComponent<AudioSource>();
        trackSource.clip = audioClip;
        trackSource.loop = loop;
        trackSource.volume = fadeInTime > 0f ? 0f : Instance.MusicVolume;
        trackSource.Play();

        Instance.activeNamedSources[name] = trackSource;

        if (fadeInTime > 0f)
        {
            Coroutine fadeCoroutine = Instance.StartCoroutine(
                Instance.FadeInRoutine(name, trackSource, fadeInTime)
            );
            Instance.activeFadeCoroutines[name] = fadeCoroutine;
        }
    }

    public static void PlayVoice(AudioClip audioClip, float pitch = 1f)
    {
        voiceAudioSource.pitch = pitch;
        voiceAudioSource.PlayOneShot(audioClip);
    }

    // Stop a named track with a smooth fade-out (pass 0f for an instant stop)
    public static void Stop(string name, float fadeDuration = -1f)
    {
        if (Instance == null) return;

        float fadeOutTime = fadeDuration >= 0f ? fadeDuration : Instance.defaultFadeOutDuration;

        if (!Instance.activeNamedSources.TryGetValue(name, out AudioSource trackSource) || trackSource == null)
        {
            Instance.CleanupTrackImmediate(name);
            return;
        }

        Instance.StopFadeCoroutineOnly(name);

        if (fadeOutTime <= 0f)
        {
            Instance.CleanupTrackImmediate(name);
            return;
        }

        Coroutine fadeOutCoroutine = Instance.StartCoroutine(
            Instance.FadeOutAndDestroyRoutine(name, trackSource, fadeOutTime)
        );
        Instance.activeFadeCoroutines[name] = fadeOutCoroutine;
    }

    public static void StopAllTracks(float fadeDuration = -1f)
    {
        if (Instance == null) return;

        List<string> keys = new List<string>(Instance.activeNamedSources.Keys);
        foreach (string trackName in keys)
        {
            Stop(trackName, fadeDuration);
        }
    }

    // Adjust only music volume from code (e.g., SoundEffectManager.SetMusicVolume(0.4f))
    public static void SetMusicVolume(float volume)
    {
        if (Instance == null) return;

        Instance.musicVolume = Mathf.Clamp01(volume);

        if (Instance.musicSlider != null && !Mathf.Approximately(Instance.musicSlider.value, Instance.musicVolume))
        {
            Instance.musicSlider.SetValueWithoutNotify(Instance.musicVolume);
        }

        // Apply immediately to active music tracks that aren't currently mid-fade
        foreach (var kvp in Instance.activeNamedSources)
        {
            if (kvp.Value != null && !Instance.activeFadeCoroutines.ContainsKey(kvp.Key))
            {
                kvp.Value.volume = Instance.musicVolume;
            }
        }
    }

    private IEnumerator FadeInRoutine(string name, AudioSource source, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration && source != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            source.volume = Mathf.Lerp(0f, MusicVolume, t);
            yield return null;
        }

        if (source != null)
        {
            source.volume = MusicVolume;
        }

        activeFadeCoroutines.Remove(name);
    }

    private IEnumerator FadeOutAndDestroyRoutine(string name, AudioSource source, float duration)
    {
        float startVolume = source != null ? source.volume : 0f;
        float elapsed = 0f;

        while (elapsed < duration && source != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            source.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        CleanupTrackImmediate(name);
    }

    private void StopFadeCoroutineOnly(string name)
    {
        if (activeFadeCoroutines.TryGetValue(name, out Coroutine coroutine))
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            activeFadeCoroutines.Remove(name);
        }
    }

    private void CleanupTrackImmediate(string name)
    {
        StopFadeCoroutineOnly(name);

        if (activeNamedSources.TryGetValue(name, out AudioSource source))
        {
            if (source != null)
            {
                source.Stop();
                Destroy(source);
            }
            activeNamedSources.Remove(name);
        }
    }

    public static float GetAudioLength(string name)
    {
        if (sfxLibrary == null) return 0;

        AudioClip audioClip = sfxLibrary.GetRandomClip(name);
        if (audioClip != null)
        {
            return audioClip.length;
        }
        return 0;
    }

    void Start()
    {
        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.AddListener(delegate { OnSfxSliderChanged(); });
        }

        if (musicSlider != null)
        {
            musicSlider.value = musicVolume;
            musicSlider.onValueChanged.AddListener(delegate { OnMusicSliderChanged(); });
        }
    }

    public void SetVolume(float volume)
    {
        if (audioSource != null)
        {
            audioSource.volume = Mathf.Clamp01(volume);
            voiceAudioSource.volume = Mathf.Clamp01(volume);
        }
    }

    public void OnSfxSliderChanged()
    {
        if (sfxSlider != null)
        {
            SetVolume(sfxSlider.value);
        }
    }

    public void OnMusicSliderChanged()
    {
        if (musicSlider != null)
        {
            SetMusicVolume(musicSlider.value);
        }
    }
}
