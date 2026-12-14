using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A level that is not ready yet ("Coming soon").
/// Clicking it shakes the card, so the player sees that it is locked.
/// </summary>
[RequireComponent(typeof(Button))]
public class LockedLevel : MonoBehaviour
{
    [SerializeField] private float shakeDuration = 0.4f;
    [SerializeField] private float shakeAngle = 10f;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Shake);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Shake);
        transform.DOKill();
        transform.localRotation = Quaternion.identity;
    }

    private void Shake()
    {
        transform.DOKill(true);
        transform.localRotation = Quaternion.identity;
        transform.DOShakeRotation(shakeDuration, new Vector3(0f, 0f, shakeAngle), 14, 90f)
            .SetUpdate(true);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }
    }
}
