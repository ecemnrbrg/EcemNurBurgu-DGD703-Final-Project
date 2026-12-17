using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Plays the splash screen:
/// 1. The logo scales up and fades in, then the tagline fades in.
/// 2. The loading bar fills from empty to full.
/// 3. When the bar is full, the bar and the logo punch and the text says READY!
/// 4. The screen fades out into the cream sticker of the main menu, and the main menu opens by itself.
/// </summary>
public class SplashLoader : MonoBehaviour
{
    [Header("Logo")]
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private CanvasGroup taglineGroup;
    [SerializeField] private float logoInDuration = 0.7f;

    [Header("Loading bar")]
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private float fillDuration = 2.5f;
    [SerializeField] private float punchStrength = 0.08f;
    [SerializeField] private float punchDuration = 0.35f;

    [Header("Fade out")]
    [SerializeField] private CanvasGroup fadeOverlay;   // looks like the first main menu background
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Awake()
    {
        // Hide everything before the first frame is drawn
        logo.localScale = Vector3.one * 0.6f;
        logoGroup.alpha = 0f;
        taglineGroup.alpha = 0f;
        loadingBarFill.fillAmount = 0f;
        fadeOverlay.alpha = 0f;
    }

    private void Start()
    {
        Sequence splash = DOTween.Sequence();

        // 1. Logo comes in
        splash.Append(logo.DOScale(1f, logoInDuration).SetEase(Ease.OutBack));
        splash.Join(logoGroup.DOFade(1f, logoInDuration * 0.8f));
        splash.Append(taglineGroup.DOFade(1f, 0.4f));

        // 2. Loading bar fills
        splash.Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad));

        // 3. Done: the bar and the logo punch
        splash.AppendCallback(() => loadingText.text = "READY!");
        splash.Append(loadingBar.DOPunchScale(Vector3.one * punchStrength, punchDuration, 6, 0.5f));
        splash.Join(logo.DOPunchScale(Vector3.one * punchStrength, punchDuration, 6, 0.5f));
        splash.AppendInterval(0.3f);

        // 4. Fade out, then open the main menu
        splash.Append(fadeOverlay.DOFade(1f, fadeOutDuration));
        splash.OnComplete(() => SceneManager.LoadScene(nextSceneName));
        splash.SetLink(gameObject);
    }
}
