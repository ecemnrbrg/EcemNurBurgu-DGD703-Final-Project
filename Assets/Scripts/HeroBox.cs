using DG.Tweening;
using UnityEngine;

/// <summary>
/// The gift box on the main menu floats slowly up and down. Its shadow on the ground gets a little
/// smaller while the box goes up, and the sparkles around it twinkle one after another.
/// </summary>
public class HeroBox : MonoBehaviour
{
    [SerializeField] private RectTransform box;
    [SerializeField] private RectTransform shadow;
    [SerializeField] private RectTransform[] sparkles;
    [SerializeField] private float floatHeight = 16f;
    [SerializeField] private float floatDuration = 1.8f;
    [SerializeField] private float shadowScale = 0.85f;
    [SerializeField] private float sparkleDuration = 0.7f;
    [SerializeField] private float sparklePause = 1.4f;

    private Vector2 boxStart;
    private Vector3 shadowStart = Vector3.one;

    private void Awake()
    {
        boxStart = box.anchoredPosition;
        if (shadow != null)
        {
            shadowStart = shadow.localScale;
        }
    }

    private void OnEnable()
    {
        box.anchoredPosition = boxStart;
        box.DOAnchorPosY(boxStart.y + floatHeight, floatDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable);

        if (shadow != null)
        {
            shadow.localScale = shadowStart;
            shadow.DOScale(shadowStart * shadowScale, floatDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable);
        }

        if (sparkles == null)
        {
            return;
        }
        for (int i = 0; i < sparkles.Length; i++)
        {
            RectTransform sparkle = sparkles[i];
            if (sparkle == null)
            {
                continue;
            }
            sparkle.localScale = Vector3.zero;
            DOTween.Sequence()
                .Append(sparkle.DOScale(1f, sparkleDuration * 0.5f).SetEase(Ease.OutBack))
                .Append(sparkle.DOScale(0f, sparkleDuration * 0.5f).SetEase(Ease.InBack))
                .AppendInterval(sparklePause)
                .SetDelay(i * 0.5f)
                .SetLoops(-1)
                .SetUpdate(true)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable);
        }
    }
}
