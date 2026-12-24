using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls in the settings panel: a Music slider, a Sounds slider (clicks and peels),
/// two Quality buttons (the one in use is pink) and a button that empties the Sticker Book.
/// Every change is saved with PlayerPrefs, so it is still there next time.
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    private const string QualityKey = "QualityButton";

    [Serializable]
    public class ButtonLook
    {
        public Sprite frame;
        public Sprite key;
        public Sprite front;
    }

    [Serializable]
    public class QualityButton
    {
        public Button button;
        public Image frame;
        public Image key;
        public Image front;
        public TMP_Text label;
    }

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;
    [SerializeField] private QualityButton[] qualityButtons;   // MOBILE and PC: the label is the name of the quality level
    [SerializeField] private ButtonLook selectedLook;          // pink: the quality in use
    [SerializeField] private ButtonLook normalLook;
    [SerializeField] private Button resetButton;
    [SerializeField] private TMP_Text resetLabel;
    [SerializeField] private StickerBook stickerBook;

    private bool askingToReset;

    private void Awake()
    {
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(AudioManager.MusicVolumeKey, 0.8f));
        soundSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(AudioManager.SoundVolumeKey, 1f));

        // Quality: each button is named after a quality level ("MOBILE", "PC").
        // The names are written on the buttons, so they never show up empty.
        int chosen = PlayerPrefs.GetInt(QualityKey, -1);
        if (chosen < 0 || chosen >= qualityButtons.Length)
        {
            chosen = qualityButtons.Length - 1;
            for (int i = 0; i < qualityButtons.Length; i++)
            {
                if (FindLevel(i) == QualitySettings.GetQualityLevel())
                {
                    chosen = i;
                }
            }
        }
        ApplyQuality(chosen);
    }

    private void OnEnable()
    {
        musicSlider.onValueChanged.AddListener(SetMusic);
        soundSlider.onValueChanged.AddListener(SetSounds);
        for (int i = 0; i < qualityButtons.Length; i++)
        {
            int index = i;
            qualityButtons[i].button.onClick.AddListener(() => SetQuality(index));
        }
        askingToReset = false;
        if (resetButton != null)   // the settings in the game have no Reset button
        {
            resetButton.onClick.AddListener(ResetStickers);
            resetLabel.text = "RESET";
        }
    }

    private void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(SetMusic);
        soundSlider.onValueChanged.RemoveListener(SetSounds);
        foreach (QualityButton q in qualityButtons)
        {
            q.button.onClick.RemoveAllListeners();
        }
        if (resetButton != null)
        {
            resetButton.onClick.RemoveListener(ResetStickers);
        }
        DOTween.Kill(this);
    }

    public void SetMusic(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(volume);
        }
        PlayerPrefs.SetFloat(AudioManager.MusicVolumeKey, volume);
    }

    public void SetSounds(float volume)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSoundVolume(volume);
        }
        PlayerPrefs.SetFloat(AudioManager.SoundVolumeKey, volume);
    }

    public void SetQuality(int index)
    {
        ApplyQuality(index);
        PlayerPrefs.SetInt(QualityKey, index);
    }

    private void ApplyQuality(int index)
    {
        int level = FindLevel(index);
        if (level >= 0 && level != QualitySettings.GetQualityLevel())
        {
            QualitySettings.SetQualityLevel(level, true);
        }
        ShowQuality(index);
    }

    // the quality level with the same name as the button, or -1 if the project has none
    private int FindLevel(int button)
    {
        string[] names = QualitySettings.names;
        for (int i = 0; i < names.Length; i++)
        {
            if (string.Equals(names[i], qualityButtons[button].label.text, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }

    // the button of the quality in use is pink, the other one is lavender
    private void ShowQuality(int index)
    {
        for (int i = 0; i < qualityButtons.Length; i++)
        {
            ButtonLook look = i == index ? selectedLook : normalLook;
            qualityButtons[i].frame.sprite = look.frame;
            qualityButtons[i].key.sprite = look.key;
            qualityButtons[i].front.sprite = look.front;
        }
    }

    // the first click asks "SURE?", a second click in 3 seconds empties the Sticker Book
    private void ResetStickers()
    {
        DOTween.Kill(this);
        if (!askingToReset)
        {
            askingToReset = true;
            resetLabel.text = "SURE?";
            DOVirtual.DelayedCall(3f, () => { askingToReset = false; resetLabel.text = "RESET"; }, true).SetTarget(this);
            return;
        }
        askingToReset = false;
        if (stickerBook != null)
        {
            stickerBook.ResetAll();
        }
        resetLabel.text = "DONE!";
        DOVirtual.DelayedCall(1.5f, () => resetLabel.text = "RESET", true).SetTarget(this);
    }
}
