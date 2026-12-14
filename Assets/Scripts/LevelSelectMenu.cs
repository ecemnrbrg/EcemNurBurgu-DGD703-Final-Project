using DG.Tweening;
using UnityEngine;

/// <summary>
/// The level cards pop in one by one when the level select panel opens.
/// Each card sits in a "slot", so the pop and the button punch don't fight over the same scale.
/// </summary>
public class LevelSelectMenu : MonoBehaviour
{
    [SerializeField] private RectTransform[] levelSlots;
    [SerializeField] private float popDuration = 0.35f;
    [SerializeField] private float delayBetweenCards = 0.06f;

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
    }

    private void OnDisable()
    {
        foreach (RectTransform slot in levelSlots)
        {
            slot.DOKill();
            slot.localScale = Vector3.one;
        }
    }
}
