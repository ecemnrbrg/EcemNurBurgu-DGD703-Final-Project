using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gives a button a quick "punch" (a springy scale bounce) and a click sound every time it is clicked.
/// Buttons with a PressableButton already click when the key goes down, so they don't click again here.
/// Add it to any GameObject that has a Button component.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchStrength = 0.15f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private int vibrato = 8;
    [SerializeField, Range(0f, 1f)] private float elasticity = 0.6f;

    private Button button;
    private Vector3 startScale;
    private bool clicksOnPress;

    private void Awake()
    {
        button = GetComponent<Button>();
        startScale = transform.localScale;
        clicksOnPress = GetComponent<PressableButton>() != null;
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Punch);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Punch);
        transform.DOKill();
        transform.localScale = startScale;
    }

    private void Punch()
    {
        // Finish any punch that is still playing, so fast clicks never make the button grow.
        transform.DOKill(true);
        transform.localScale = startScale;
        transform.DOPunchScale(Vector3.one * punchStrength, duration, vibrato, elasticity)
            .SetUpdate(true); // keeps working while the game is paused (Time.timeScale = 0)

        if (!clicksOnPress && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }
    }
}
