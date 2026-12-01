using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    private const string MasterVolumeKey = "Audio.MasterVolume";
    private const string MusicVolumeKey = "Audio.MusicVolume";
    private const string SfxVolumeKey = "Audio.SfxVolume";
    private const float DefaultVolume = 1f;
    private const string MasterParameter = "Master";
    private const string MusicParameter = "BGM";
    private const string SfxParameter = "SFX";

    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;

    [Header("Push")]
    [SerializeField] private AudioSource pushSource;
    [SerializeField] private AudioClip pushLoop;

    public float MasterVolume => PlayerPrefs.GetFloat(MasterVolumeKey, DefaultVolume);
    public float MusicVolume => PlayerPrefs.GetFloat(MusicVolumeKey, DefaultVolume);
    public float SfxVolume => PlayerPrefs.GetFloat(SfxVolumeKey, DefaultVolume);

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        RestoreSavedVolumes();
        PlayMusic(menuMusic != null ? menuMusic : gameplayMusic);
    }

    public void PlayGameplayMusic()
    {
        PlayMusic(gameplayMusic);
    }

    internal void FadeInGameplayMusic(float duration)
    {
        if (musicSource == null || gameplayMusic == null)
            return;

        float targetVolume = musicSource.volume;
        musicSource.volume = 0f;
        PlayGameplayMusic();
        StartCoroutine(FadeMusicVolume(targetVolume, duration));
    }

    internal IEnumerator FadeOutMenuMusic(float duration)
    {
        if (musicSource == null || !musicSource.isPlaying)
            yield break;

        float startingVolume = musicSource.volume;
        yield return FadeMusicVolume(0f, duration);
        musicSource.Stop();
        musicSource.volume = startingVolume;
    }

    private IEnumerator FadeMusicVolume(float targetVolume, float duration)
    {
        float startingVolume = musicSource.volume;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            musicSource.volume = Mathf.Lerp(startingVolume, targetVolume, elapsed / duration);
            yield return null;
        }

        musicSource.volume = targetVolume;
    }

    private void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null)
            return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void SetPushLoopPlaying(bool shouldPlay)
    {
        if (pushSource == null)
            return;

        if (!shouldPlay)
        {
            if (pushSource.isPlaying)
                pushSource.Stop();
            return;
        }

        if (pushLoop != null && !pushSource.isPlaying)
        {
            pushSource.clip = pushLoop;
            pushSource.loop = true;
            pushSource.Play();
        }
    }

    public void PlayFootstep(AudioSource source, AudioClip[] clips)
    {
        if (source == null || clips == null || clips.Length == 0)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null)
            source.PlayOneShot(clip);
    }

    public void SaveVolumes(float master, float music, float sfx)
    {
        master = Mathf.Clamp01(master);
        music = Mathf.Clamp01(music);
        sfx = Mathf.Clamp01(sfx);
        ApplyMixerVolumes(master, music, sfx);
        PlayerPrefs.SetFloat(MasterVolumeKey, master);
        PlayerPrefs.SetFloat(MusicVolumeKey, music);
        PlayerPrefs.SetFloat(SfxVolumeKey, sfx);
        PlayerPrefs.Save();
    }

    internal void RestoreSavedVolumes()
    {
        ApplyMixerVolumes(MasterVolume, MusicVolume, SfxVolume);
    }

    internal void ApplyMixerVolumes(float master, float music, float sfx)
    {
        if (mixer == null)
            return;

        SetMixerVolume(MasterParameter, master);
        SetMixerVolume(MusicParameter, music);
        SetMixerVolume(SfxParameter, sfx);
    }

    private void SetMixerVolume(string parameter, float volume)
    {
        float decibels = 20f * Mathf.Log10(Mathf.Max(0.0001f, volume));
        if (!mixer.SetFloat(parameter, decibels))
            Debug.LogWarning($"Audio Mixer 找不到暴露参数“{parameter}”。", this);
    }

    private void OnDisable()
    {
        if (Instance != this)
            return;

        if (musicSource != null)
            musicSource.Stop();
        SetPushLoopPlaying(false);
        Instance = null;
    }
}
