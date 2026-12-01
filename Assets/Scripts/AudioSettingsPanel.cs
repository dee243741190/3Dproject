using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class AudioSettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text masterPercent;
    [SerializeField] private TMP_Text musicPercent;
    [SerializeField] private TMP_Text sfxPercent;

    [Header("Buttons")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button applyButton;

    private bool hasUnsavedPreview;

    private void OnEnable()
    {
        RefreshFromSavedVolumes();
        masterSlider?.onValueChanged.AddListener(OnSliderChanged);
        musicSlider?.onValueChanged.AddListener(OnSliderChanged);
        sfxSlider?.onValueChanged.AddListener(OnSliderChanged);
        applyButton?.onClick.AddListener(Apply);
        backButton?.onClick.AddListener(Close);
    }

    private void Start()
    {
        RefreshFromSavedVolumes();
    }

    private void OnDisable()
    {
        masterSlider?.onValueChanged.RemoveListener(OnSliderChanged);
        musicSlider?.onValueChanged.RemoveListener(OnSliderChanged);
        sfxSlider?.onValueChanged.RemoveListener(OnSliderChanged);
        applyButton?.onClick.RemoveListener(Apply);
        backButton?.onClick.RemoveListener(Close);

        if (hasUnsavedPreview && AudioManager.Instance != null)
            AudioManager.Instance.RestoreSavedVolumes();
        hasUnsavedPreview = false;
    }

    public void Apply()
    {
        if (isActiveAndEnabled && ApplySliderVolumes(save: true))
            Close();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void OnSliderChanged(float _)
    {
        UpdatePercentLabels();
        ApplySliderVolumes(save: false);
    }

    private bool ApplySliderVolumes(bool save)
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null)
            return false;

        float master = masterSlider != null ? masterSlider.normalizedValue : audio.MasterVolume;
        float music = musicSlider != null ? musicSlider.normalizedValue : audio.MusicVolume;
        float sfx = sfxSlider != null ? sfxSlider.normalizedValue : audio.SfxVolume;

        if (save)
            audio.SaveVolumes(master, music, sfx);
        else
            audio.ApplyMixerVolumes(master, music, sfx);
        hasUnsavedPreview = !save;
        return true;
    }

    private void RefreshFromSavedVolumes()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio != null)
        {
            SetSliderVolume(masterSlider, audio.MasterVolume);
            SetSliderVolume(musicSlider, audio.MusicVolume);
            SetSliderVolume(sfxSlider, audio.SfxVolume);
        }

        UpdatePercentLabels();
    }

    private static void SetSliderVolume(Slider slider, float volume)
    {
        if (slider != null)
            slider.SetValueWithoutNotify(Mathf.Lerp(slider.minValue, slider.maxValue, volume));
    }

    private void UpdatePercentLabels()
    {
        SetPercentLabel(masterSlider, masterPercent);
        SetPercentLabel(musicSlider, musicPercent);
        SetPercentLabel(sfxSlider, sfxPercent);
    }

    private static void SetPercentLabel(Slider slider, TMP_Text label)
    {
        if (slider != null && label != null)
            label.text = $"{Mathf.RoundToInt(slider.normalizedValue * 100f)}%";
    }
}
