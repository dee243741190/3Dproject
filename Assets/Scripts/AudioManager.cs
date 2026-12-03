using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    private const string MasterVolumeKey = "Audio.MasterVolume";
    private const string BGMVolumeKey = "Audio.BGMVolume";
    private const string SFXVolumeKey = "Audio.SFXVolume";
    private const float DefaultVolume = 1f;
    private const string MasterParameter = "Master";
    private const string BGMParameter = "BGM";
    private const string SFXParameter = "SFX";

    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;

    [Header("BGM")]
    [FormerlySerializedAs("musicSource")]
    [SerializeField] private AudioSource bgmSource;
    [FormerlySerializedAs("menuMusic")]
    [SerializeField] private AudioClip menuBGM;
    [FormerlySerializedAs("gameplayMusic")]
    [SerializeField] private AudioClip gameplayBGM;

    [Header("SFX")]
    [SerializeField] private AudioSource oneShotSFXSource;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip pushLoop;

    private AudioSource pushSource;

    public float MasterVolume => PlayerPrefs.GetFloat(MasterVolumeKey, DefaultVolume);
    public float BGMVolume => PlayerPrefs.GetFloat(BGMVolumeKey, PlayerPrefs.GetFloat("Audio.MusicVolume", DefaultVolume));
    public float SFXVolume => PlayerPrefs.GetFloat(SFXVolumeKey, PlayerPrefs.GetFloat("Audio.SfxVolume", DefaultVolume));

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
        PlayBGM(menuBGM != null ? menuBGM : gameplayBGM);
    }

    public void PlayGameplayBGM()
    {
        PlayBGM(gameplayBGM);
    }

    internal void FadeInGameplayBGM(float duration)
    {
        if (bgmSource == null || gameplayBGM == null)
            return;

        float targetVolume = bgmSource.volume;
        bgmSource.volume = 0f;
        PlayGameplayBGM();
        StartCoroutine(FadeBGMVolume(targetVolume, duration));
    }

    internal IEnumerator FadeOutMenuBGM(float duration)
    {
        if (bgmSource == null || !bgmSource.isPlaying)
            yield break;

        float startingVolume = bgmSource.volume;
        yield return FadeBGMVolume(0f, duration);
        bgmSource.Stop();
        bgmSource.volume = startingVolume;
    }

    private IEnumerator FadeBGMVolume(float targetVolume, float duration)
    {
        float startingVolume = bgmSource.volume;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            bgmSource.volume = Mathf.Lerp(startingVolume, targetVolume, elapsed / duration);
            yield return null;
        }

        bgmSource.volume = targetVolume;
    }

    private void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null)
            return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void SetPushLoopPlaying(bool shouldPlay)
    {
        if (!shouldPlay)
        {
            if (pushSource != null && pushSource.isPlaying)
                pushSource.Stop();
            return;
        }

        if (pushLoop == null || oneShotSFXSource == null)
            return;

        if (pushSource == null)
        {
            pushSource = gameObject.AddComponent<AudioSource>();
            pushSource.playOnAwake = false;
            pushSource.outputAudioMixerGroup = oneShotSFXSource.outputAudioMixerGroup;
            pushSource.loop = true;
            pushSource.clip = pushLoop;
        }

        if (!pushSource.isPlaying)
            pushSource.Play();
    }

    public void PlayFootstep()
    {
        if (footstepClips == null || footstepClips.Length == 0)
            return;

        PlayOneShotSFX(footstepClips[Random.Range(0, footstepClips.Length)]);
    }

    public void PlayJumpSFX()
    {
        PlayOneShotSFX(jumpClip);
    }

    public void PlayPickupSFX()
    {
        PlayOneShotSFX(pickupClip);
    }

    private void PlayOneShotSFX(AudioClip clip)
    {
        if (oneShotSFXSource != null && clip != null)
            oneShotSFXSource.PlayOneShot(clip);
    }

    public void SaveVolumes(float master, float bgm, float sfx)
    {
        master = Mathf.Clamp01(master);
        bgm = Mathf.Clamp01(bgm);
        sfx = Mathf.Clamp01(sfx);
        ApplyMixerVolumes(master, bgm, sfx);
        PlayerPrefs.SetFloat(MasterVolumeKey, master);
        PlayerPrefs.SetFloat(BGMVolumeKey, bgm);
        PlayerPrefs.SetFloat(SFXVolumeKey, sfx);
        PlayerPrefs.Save();
    }

    internal void RestoreSavedVolumes()
    {
        ApplyMixerVolumes(MasterVolume, BGMVolume, SFXVolume);
    }

    internal void ApplyMixerVolumes(float master, float bgm, float sfx)
    {
        if (mixer == null)
            return;

        SetMixerVolume(MasterParameter, master);
        SetMixerVolume(BGMParameter, bgm);
        SetMixerVolume(SFXParameter, sfx);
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

        if (bgmSource != null)
            bgmSource.Stop();
        if (oneShotSFXSource != null)
            oneShotSFXSource.Stop();
        SetPushLoopPlaying(false);
        Instance = null;
    }
}
