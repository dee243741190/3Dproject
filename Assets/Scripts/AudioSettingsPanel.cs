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

    private void OnEnable()
    {
        RefreshFromSavedVolumes();
        masterSlider?.onValueChanged.AddListener(UpdatePercentLabels);
        musicSlider?.onValueChanged.AddListener(UpdatePercentLabels);
        sfxSlider?.onValueChanged.AddListener(UpdatePercentLabels);
    }

    private void Start()
    {
        RefreshFromSavedVolumes();
    }

    private void OnDisable()
    {
        masterSlider?.onValueChanged.RemoveListener(UpdatePercentLabels);
        musicSlider?.onValueChanged.RemoveListener(UpdatePercentLabels);
        sfxSlider?.onValueChanged.RemoveListener(UpdatePercentLabels);
    }

    public void Apply()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null)
            return;

        audio.SaveVolumes(
            masterSlider != null ? masterSlider.normalizedValue : audio.MasterVolume,
            musicSlider != null ? musicSlider.normalizedValue : audio.MusicVolume,
            sfxSlider != null ? sfxSlider.normalizedValue : audio.SfxVolume);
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

        UpdatePercentLabels(0f);
    }

    private static void SetSliderVolume(Slider slider, float volume)
    {
        if (slider != null)
            slider.SetValueWithoutNotify(Mathf.Lerp(slider.minValue, slider.maxValue, volume));
    }

    private void UpdatePercentLabels(float _)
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
