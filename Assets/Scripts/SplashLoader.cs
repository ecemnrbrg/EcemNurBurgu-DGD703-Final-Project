using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fills the splash loading bar, gives it a small punch and then opens the main menu.
/// </summary>
public class SplashLoader : MonoBehaviour
{
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private float fillDuration = 1.8f;
    [SerializeField] private float punchStrength = 0.08f;
    [SerializeField] private float punchDuration = 0.35f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        loadingBarFill.fillAmount = 0f;
        DOTween.Sequence()
            .Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad))
            .Append(loadingBar.DOPunchScale(Vector3.one * punchStrength, punchDuration, 6, 0.5f))
            .AppendInterval(0.15f)
            .OnComplete(() => SceneManager.LoadScene(nextSceneName))
            .SetLink(gameObject);
    }
}
