using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Plays the splash screen:
/// 1. The logo scales up and fades in, then the tagline fades in.
/// 2. The loading bar fills from empty to full. While it fills, the page goes through the four theme
///    colours: the new colour comes in from the left with a soft edge, and the letters of PEEL PARTY
///    hop one after the other like a wave and turn into the new colours in the air. The small stickers
///    around the page spin away and the stickers of the new theme pop in.
///    It ends on the Christmas colours of the main menu.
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
    [SerializeField] private float fillDuration = 3.6f;
    [SerializeField] private float punchStrength = 0.08f;
    [SerializeField] private float punchDuration = 0.35f;

    [Header("Colours and title letters")]
    [SerializeField] private Image background;          // the page colour
    [SerializeField] private Image backgroundNext;      // the next colour comes in on top of it, from left to right
    [SerializeField] private UISoftWipe backgroundWipe; // gives that a soft edge
    [SerializeField] private Sprite[] backgrounds;      // one for each theme, in the order they are shown
    [SerializeField] private RectTransform[] letterWhites;    // every letter of PEEL PARTY is its own sticker,
    [SerializeField] private RectTransform[] letterOutlines;  // in three layers, so a white border never
    [SerializeField] private Image[] letterColours;           // covers the dark outline of the letter next to it
    [SerializeField] private int peelLetters = 4;       // the first 4 letters are PEEL, the rest are PARTY
    [SerializeField] private Color[] peelColours;       // the colour of PEEL in every theme
    [SerializeField] private Color[] partyColours;
    [SerializeField] private float wipeDuration = 0.8f;
    [SerializeField] private float letterDelay = 0.06f; // the letters hop one after the other, like a wave
    [SerializeField] private float hopHeight = 70f;
    [SerializeField] private Image[] stickerSlots;      // small stickers around the page
    [SerializeField] private Sprite[] themeStickers;    // one sticker for every slot, theme after theme
    [SerializeField] private float stickerWave = 0.55f; // the left stickers change first, like the colour

    private float[] slotTilt;

    [Header("Fade out")]
    [SerializeField] private CanvasGroup fadeOverlay;   // looks like the first main menu background
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Awake()
    {
        // the splash and the game move many things at once (every letter has 3 layers that hop),
        // so DOTween gets room for enough tweens from the start
        DOTween.SetTweensCapacity(800, 100);

        // Hide everything before the first frame is drawn
        logo.localScale = Vector3.one * 0.6f;
        logoGroup.alpha = 0f;
        taglineGroup.alpha = 0f;
        loadingBarFill.fillAmount = 0f;
        fadeOverlay.alpha = 0f;
        slotTilt = new float[stickerSlots.Length];
        for (int i = 0; i < stickerSlots.Length; i++)
        {
            slotTilt[i] = stickerSlots[i].rectTransform.localEulerAngles.z;
            stickerSlots[i].rectTransform.localScale = Vector3.zero;
        }
        ShowTheme(0);
    }

    private void Start()
    {
        Sequence splash = DOTween.Sequence();

        // 1. Logo comes in
        splash.Append(logo.DOScale(1f, logoInDuration).SetEase(Ease.OutBack));
        splash.Join(logoGroup.DOFade(1f, logoInDuration * 0.8f));
        splash.Append(taglineGroup.DOFade(1f, 0.4f));
        for (int i = 0; i < stickerSlots.Length; i++)
        {
            // the first stickers pop in with the logo
            splash.Insert(0.25f + i * 0.05f, stickerSlots[i].rectTransform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        }

        // 2. Loading bar fills, and the colours change on the way
        float fillStart = splash.Duration();
        splash.Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad));
        // pink, lavender, yellow and then Christmas, the colour of the first page of the main menu
        int changes = backgrounds != null ? backgrounds.Length - 1 : 0;
        for (int i = 1; i <= changes; i++)
        {
            int theme = i;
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

    // everything in one theme
    private void ShowTheme(int theme)
    {
        if (backgrounds == null || backgrounds.Length == 0)
        {
            return;
        }
        background.sprite = backgrounds[theme];
        backgroundWipe.Progress = 0f;
        for (int i = 0; i < letterColours.Length; i++)
        {
            letterColours[i].color = LetterColour(i, theme);
        }
        for (int i = 0; i < stickerSlots.Length; i++)
        {
            stickerSlots[i].sprite = ThemeSticker(i, theme);
        }
    }

    private Sprite ThemeSticker(int slot, int theme)
    {
        int index = theme * stickerSlots.Length + slot;
        return themeStickers != null && index < themeStickers.Length ? themeStickers[index] : null;
    }

    private Color LetterColour(int letter, int theme)
    {
        return letter < peelLetters ? peelColours[theme] : partyColours[theme];
    }

    // the next colour comes in from the left with a soft edge, and the letters hop in a wave with it
    private void ChangeTheme(int theme)
    {
        backgroundNext.sprite = backgrounds[theme];
        DOTween.Kill(backgroundWipe);
        backgroundWipe.Progress = 0f;
        DOTween.To(() => backgroundWipe.Progress, p => backgroundWipe.Progress = p, 1f, wipeDuration)
            .SetEase(Ease.InOutSine).SetTarget(backgroundWipe).SetLink(gameObject)
            .OnComplete(() =>
            {
                background.sprite = backgrounds[theme];
                backgroundWipe.Progress = 0f;
            });
        for (int i = 0; i < letterColours.Length; i++)
        {
            Hop(i, LetterColour(i, theme), i * letterDelay);
        }
        for (int i = 0; i < stickerSlots.Length; i++)
        {
            SwapSticker(i, ThemeSticker(i, theme));
        }
    }

    // the sticker spins away, and the sticker of the new theme pops in at the same place
    private void SwapSticker(int slot, Sprite next)
    {
        Image image = stickerSlots[slot];
        RectTransform rt = image.rectTransform;
        float width = ((RectTransform)rt.parent).rect.width;
        float delay = Mathf.Clamp01((rt.anchoredPosition.x / width) + 0.5f) * stickerWave;
        float tilt = slotTilt[slot];
        float spin = slot % 2 == 0 ? 35f : -35f;
        rt.DOKill(true);
        Sequence swap = DOTween.Sequence().SetTarget(rt).SetLink(gameObject);
        swap.AppendInterval(delay);
        swap.Append(rt.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        swap.Join(rt.DOLocalRotate(new Vector3(0f, 0f, tilt + spin), 0.2f));
        swap.AppendCallback(() =>
        {
            image.sprite = next;
            rt.localEulerAngles = new Vector3(0f, 0f, tilt - spin);
        });
        swap.Append(rt.DOScale(1f, 0.38f).SetEase(Ease.OutBack));
        swap.Join(rt.DOLocalRotate(new Vector3(0f, 0f, tilt), 0.38f).SetEase(Ease.OutBack));
    }

    private void Hop(int letter, Color colour, float delay)
    {
        RectTransform[] layers = { letterWhites[letter], letterOutlines[letter], letterColours[letter].rectTransform };
        float tilt = letter % 2 == 0 ? -8f : 8f;
        foreach (RectTransform layer in layers)
        {
            layer.DOKill(true);
            Vector2 home = layer.anchoredPosition;
            Sequence hop = DOTween.Sequence().SetTarget(layer).SetLink(gameObject);
            hop.AppendInterval(delay);
            hop.Append(layer.DOScale(new Vector3(1.12f, 0.82f, 1f), 0.08f).SetEase(Ease.OutQuad));       // crouch
            hop.Append(layer.DOAnchorPosY(home.y + hopHeight, 0.24f).SetEase(Ease.OutQuad));            // up
            hop.Join(layer.DOScale(new Vector3(0.94f, 1.08f, 1f), 0.24f));
            hop.Join(layer.DOLocalRotate(new Vector3(0f, 0f, tilt), 0.24f));
            hop.Append(layer.DOAnchorPosY(home.y, 0.22f).SetEase(Ease.InQuad));                         // down
            hop.Join(layer.DOScale(Vector3.one, 0.22f));
            hop.Join(layer.DOLocalRotate(Vector3.zero, 0.22f));
            hop.Append(layer.DOScale(new Vector3(1.16f, 0.8f, 1f), 0.07f).SetEase(Ease.OutQuad));       // land: squash
            hop.Append(layer.DOScale(Vector3.one, 0.22f).SetEase(Ease.OutBack));
        }
        // the colour flows into the new one while the letter is in the air. It goes round the colour wheel
        // (lavender, pink, orange, yellow...), so it never turns grey on the way
        Image fill = letterColours[letter];
        DOTween.Kill(fill);
        Color from = fill.color;
        DOTween.To(() => 0f, t => fill.color = BlendHue(from, colour, t), 1f, 0.5f)
            .SetDelay(delay + 0.05f).SetEase(Ease.InOutSine).SetTarget(fill).SetLink(gameObject);
    }

    private static Color BlendHue(Color from, Color to, float t)
    {
        Color.RGBToHSV(from, out float h1, out float s1, out float v1);
        Color.RGBToHSV(to, out float h2, out float s2, out float v2);
        float hue = Mathf.Repeat(h1 + Mathf.DeltaAngle(h1 * 360f, h2 * 360f) / 360f * t, 1f);
        return Color.HSVToRGB(hue, Mathf.Lerp(s1, s2, t), Mathf.Lerp(v1, v2, t));
    }
}
