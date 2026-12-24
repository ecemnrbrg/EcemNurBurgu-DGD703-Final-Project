using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Plays the splash screen:
/// 1. The logo scales up and fades in, then the tagline fades in.
/// 2. The loading bar fills from empty to full. While it fills, the page goes through the four theme
///    colours, and every time the PEEL and PARTY stickers peel off one after the other and show
///    new stickers in the new colours under them. It ends on the Christmas colours of the main menu.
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
    [SerializeField] private float fillDuration = 3.4f;
    [SerializeField] private float punchStrength = 0.08f;
    [SerializeField] private float punchDuration = 0.35f;

    [Header("Colours and title stickers")]
    [SerializeField] private Image background;          // the page colour
    [SerializeField] private Image backgroundNext;      // the next colour fades in on top of it
    [SerializeField] private Sprite[] backgrounds;      // one for each theme, in the order they are shown
    [SerializeField] private Image peelTop;             // the PEEL sticker on top (it peels off)
    [SerializeField] private Image peelUnder;           // the PEEL sticker under it (the next colour)
    [SerializeField] private UIPeel peelEffect;
    [SerializeField] private Sprite[] peelWords;        // PEEL in every theme colour
    [SerializeField] private Image partyTop;
    [SerializeField] private Image partyUnder;
    [SerializeField] private UIPeel partyEffect;
    [SerializeField] private Sprite[] partyWords;
    [SerializeField] private float peelDuration = 0.6f;
    [SerializeField] private float partyDelay = 0.18f;   // PARTY peels a moment after PEEL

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
        ShowTheme(0);
    }

    private void Start()
    {
        Sequence splash = DOTween.Sequence();

        // 1. Logo comes in
        splash.Append(logo.DOScale(1f, logoInDuration).SetEase(Ease.OutBack));
        splash.Join(logoGroup.DOFade(1f, logoInDuration * 0.8f));
        splash.Append(taglineGroup.DOFade(1f, 0.4f));

        // 2. Loading bar fills, and the colours change on the way
        float fillStart = splash.Duration();
        splash.Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad));
        int changes = backgrounds != null ? backgrounds.Length : 0;
        for (int i = 1; i <= changes; i++)
        {
            int theme = i % changes;   // the last change goes back to the first colour
            float at = fillStart + fillDuration * (i - 0.9f) / changes;
            splash.InsertCallback(at, () => ChangeTheme(theme));
        }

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

    // everything in one theme, with nothing peeling
    private void ShowTheme(int theme)
    {
        if (backgrounds == null || backgrounds.Length == 0)
        {
            return;
        }
        background.sprite = backgrounds[theme];
        SetAlpha(backgroundNext, 0f);
        peelTop.sprite = peelWords[theme];
        peelUnder.sprite = peelWords[theme];
        partyTop.sprite = partyWords[theme];
        partyUnder.sprite = partyWords[theme];
        peelEffect.Amount = 0f;
        partyEffect.Amount = 0f;
    }

    // the next colour fades in, and the title stickers peel off one after the other
    private void ChangeTheme(int theme)
    {
        backgroundNext.sprite = backgrounds[theme];
        backgroundNext.DOKill();
        SetAlpha(backgroundNext, 0f);
        backgroundNext.DOFade(1f, peelDuration).SetEase(Ease.InOutSine).SetLink(gameObject).OnComplete(() =>
        {
            background.sprite = backgrounds[theme];
            SetAlpha(backgroundNext, 0f);
        });
        PeelOff(peelTop, peelUnder, peelEffect, peelWords[theme], 0f);
        PeelOff(partyTop, partyUnder, partyEffect, partyWords[theme], partyDelay);
    }

    private void PeelOff(Image top, Image under, UIPeel effect, Sprite next, float delay)
    {
        under.sprite = next;
        DOTween.Kill(effect);
        top.DOKill();
        top.rectTransform.localScale = Vector3.one;
        under.rectTransform.localScale = Vector3.one;
        Sequence peel = DOTween.Sequence().SetTarget(effect).SetLink(gameObject);
        peel.AppendInterval(delay);
        peel.Append(DOTween.To(() => effect.Amount, a => effect.Amount = a, 1f, peelDuration).SetEase(Ease.InSine));
        peel.Insert(delay + peelDuration * 0.65f, top.DOFade(0f, peelDuration * 0.35f));
        peel.AppendCallback(() =>
        {
            // the new sticker is now the top one, ready to peel next time
            top.sprite = next;
            effect.Amount = 0f;
            SetAlpha(top, 1f);
        });
        peel.Append(top.rectTransform.DOPunchScale(Vector3.one * 0.04f, 0.25f, 6, 0.5f));
        peel.Join(under.rectTransform.DOPunchScale(Vector3.one * 0.04f, 0.25f, 6, 0.5f));
    }

    private static void SetAlpha(Graphic graphic, float alpha)
    {
        Color c = graphic.color;
        c.a = alpha;
        graphic.color = c;
    }
}
