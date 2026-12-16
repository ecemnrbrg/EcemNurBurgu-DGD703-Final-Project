using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The button is a key that sits in a frame.
/// While the button is held down, the key (with its text) sinks into the frame with a click,
/// and when it is released, the key springs back up.
/// </summary>
[RequireComponent(typeof(Button))]
public class PressableButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform key;
    [SerializeField] private float pressDepth = 7f;
    [SerializeField] private float downDuration = 0.06f;
    [SerializeField] private float upDuration = 0.25f;

    private Button button;
    private Vector2 keyStart;
    private bool isDown;

    private void Awake()
    {
        button = GetComponent<Button>();
        keyStart = key.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable || eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }
        isDown = true;
        key.DOKill();
        key.DOAnchorPos(keyStart + Vector2.down * pressDepth, downDuration).SetUpdate(true);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDown)
        {
            return;
        }
        isDown = false;
        key.DOKill();
        key.DOAnchorPos(keyStart, upDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    private void OnDisable()
    {
        isDown = false;
        key.DOKill();
        key.anchoredPosition = keyStart;
    }
}
