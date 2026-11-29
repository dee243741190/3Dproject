using UnityEngine;
using UnityEngine.Audio;

[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    private const string MasterVolumeKey = "Audio.MasterVolume";
    private const string MusicVolumeKey = "Audio.MusicVolume";
    private const string SfxVolumeKey = "Audio.SfxVolume";

    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string masterParameter = "BGM";
    [SerializeField] private string musicParameter = "Music";
    [SerializeField] private string sfxParameter = "MyExposedParam 2";

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;

    [Header("Push")]
    [SerializeField] private AudioSource pushSource;
    [SerializeField] private AudioClip pushLoop;

    public float MasterVolume => PlayerPrefs.GetFloat(MasterVolumeKey, 0.7f);
    public float MusicVolume => PlayerPrefs.GetFloat(MusicVolumeKey, 0.7f);
    public float SfxVolume => PlayerPrefs.GetFloat(SfxVolumeKey, 0.8f);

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
        ApplyMixerVolumes(MasterVolume, MusicVolume, SfxVolume);
        PlayMusic(menuMusic != null ? menuMusic : gameplayMusic);
    }

    public void PlayGameplayMusic()
    {
        PlayMusic(gameplayMusic);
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

    private void ApplyMixerVolumes(float master, float music, float sfx)
    {
        if (mixer == null)
            return;

        SetMixerVolume(masterParameter, master);
        SetMixerVolume(musicParameter, music);
        SetMixerVolume(sfxParameter, sfx);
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
