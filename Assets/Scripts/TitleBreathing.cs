using DG.Tweening;
using UnityEngine;

/// <summary>
/// Makes the game title slowly "breathe": it scales up a little and back down, forever.
/// </summary>
public class TitleBreathing : MonoBehaviour
{
    [SerializeField] private float scaleAmount = 1.05f;
    [SerializeField] private float duration = 1.6f;

    private Vector3 startScale;
    private Tween breathTween;

    private void Awake()
    {
        startScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = startScale;
        breathTween = transform.DOScale(startScale * scaleAmount, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        breathTween?.Kill();
        transform.localScale = startScale;
    }
}
