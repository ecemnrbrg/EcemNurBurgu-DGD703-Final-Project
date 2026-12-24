using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The level cards pop in one by one when the level select panel opens.
/// Each card sits in a "slot", so the pop and the button punch don't fight over the same scale.
/// Level 1 is open from the start, but its box stays a plain shape until you have played it once;
/// the first time you come back, the real box pops out.
/// </summary>
public class LevelSelectMenu : MonoBehaviour
{
    [SerializeField] private RectTransform[] levelSlots;
    [SerializeField] private float popDuration = 0.35f;
    [SerializeField] private float delayBetweenCards = 0.06f;
    [SerializeField] private Image level1Picture;
    [SerializeField] private Sprite level1Box;           // the real box
    [SerializeField] private Sprite level1Hidden;        // its plain shape
    [SerializeField] private Color hiddenColour = new Color(0.64f, 0.11f, 0.31f, 0.45f);

    /// <summary>Saved when Level 1 starts for the first time.</summary>
    public const string Level1PlayedKey = "Level1Played";
    private const string Level1ShownKey = "Level1BoxShown";

    private void OnEnable()
    {
        for (int i = 0; i < levelSlots.Length; i++)
        {
            RectTransform slot = levelSlots[i];
            slot.DOKill();
            slot.localScale = Vector3.zero;
            slot.DOScale(1f, popDuration)
                .SetDelay(0.1f + i * delayBetweenCards)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }
        ShowLevel1Box();
    }

    private void ShowLevel1Box()
    {
        if (level1Picture == null)
        {
            return;
        }
        bool played = PlayerPrefs.GetInt(Level1PlayedKey, 0) == 1;
        level1Picture.sprite = played ? level1Box : level1Hidden;
        level1Picture.color = played ? Color.white : hiddenColour;
        if (played && PlayerPrefs.GetInt(Level1ShownKey, 0) == 0)
        {
            // the first time: the box pops out of its shape, after the card has come in
            PlayerPrefs.SetInt(Level1ShownKey, 1);
            PlayerPrefs.Save();
            RectTransform rt = level1Picture.rectTransform;
            rt.DOKill();
            rt.localScale = Vector3.one;
            rt.DOPunchScale(Vector3.one * 0.35f, 0.6f, 7, 0.6f).SetDelay(0.45f).SetUpdate(true);
            rt.DOPunchRotation(new Vector3(0f, 0f, 12f), 0.6f, 7, 0.6f).SetDelay(0.45f).SetUpdate(true);
        }
    }

    private void OnDisable()
    {
        foreach (RectTransform slot in levelSlots)
        {
            slot.DOKill();
            slot.localScale = Vector3.one;
        }
        if (level1Picture != null)
        {
            level1Picture.rectTransform.DOKill(true);
        }
    }
}
