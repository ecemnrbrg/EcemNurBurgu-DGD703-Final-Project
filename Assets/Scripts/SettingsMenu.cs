using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls in the settings panel:
/// Volume slider (all sounds), Music toggle (music on/off) and Quality dropdown.
/// Every change is saved with PlayerPrefs, so it is still there next time.
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    private const string QualityKey = "Quality";

    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private RectTransform musicCheckmark;

    private void Awake()
    {
        // Volume
        float volume = PlayerPrefs.GetFloat(AudioManager.VolumeKey, 0.8f);
        AudioListener.volume = volume;
        volumeSlider.SetValueWithoutNotify(volume);

        // Music
        bool musicOn = PlayerPrefs.GetInt(AudioManager.MusicKey, 1) == 1;
        musicToggle.SetIsOnWithoutNotify(musicOn);

        // Quality: the list shows the quality levels of the project
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        quality = Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(quality, true);
        qualityDropdown.SetValueWithoutNotify(quality);
    }

    private void OnEnable()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        musicToggle.onValueChanged.AddListener(SetMusic);
        qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    private void OnDisable()
    {
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        musicToggle.onValueChanged.RemoveListener(SetMusic);
        qualityDropdown.onValueChanged.RemoveListener(SetQuality);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(AudioManager.VolumeKey, volume);
    }

    public void SetMusic(bool on)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicOn(on);
        }
        PlayerPrefs.SetInt(AudioManager.MusicKey, on ? 1 : 0);

        // The checkmark pops in when the music is turned on
        if (on && musicCheckmark != null)
        {
            musicCheckmark.DOKill();
            musicCheckmark.localScale = Vector3.zero;
            musicCheckmark.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt(QualityKey, index);
    }
}
