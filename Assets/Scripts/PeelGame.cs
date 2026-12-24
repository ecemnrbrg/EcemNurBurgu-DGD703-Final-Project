using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The rules of a level: first pull the bow to open the ribbon of the box. Then you have 2 minutes and 3 hearts to peel every sticker off the box.
/// Pulling a sticker that is under another one rips it and costs a heart.
/// It also runs the HUD (hearts, sticker bar, timer), the pause panel and the result panel,
/// and every sticker you peel goes into the Sticker Book.
/// </summary>
public class PeelGame : MonoBehaviour
{
    [SerializeField] private StickerBox box;
    [SerializeField] private float timeLimit = 120f;
    [SerializeField] private string menuScene = "MainMenu";

    [Header("HUD")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Image barFill;
    [SerializeField] private TMP_Text barText;
    [SerializeField] private RectTransform barIcon;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private CanvasGroup banner;
    [SerializeField] private string ribbonHint = "PULL THE BOW!";
    [SerializeField] private float ribbonHintY = -320f;   // under the box, so the bow stays free

    [Header("Pause")]
    [SerializeField] private CanvasGroup pauseOverlay;
    [SerializeField] private RectTransform pauseCard;
    [SerializeField] private TMP_Text pauseInfo;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseRestartButton;
    [SerializeField] private Button pauseMenuButton;
    [SerializeField] private Button settingsButton;       // opens the settings card (music, sounds, quality)
    [SerializeField] private RectTransform settingsCard;
    [SerializeField] private Button settingsBackButton;

    [Header("Result")]
    [SerializeField] private CanvasGroup resultOverlay;
    [SerializeField] private RectTransform resultCard;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultInfo;
    [SerializeField] private Image[] stars;
    [SerializeField] private Button resultRestartButton;
    [SerializeField] private Button resultMenuButton;

    private static readonly Color Warning = new Color(0.93f, 0.25f, 0.33f);
    private static readonly Color StarOff = new Color(0.17f, 0.15f, 0.31f, 0.3f);

    private float timeLeft;
    private int heartsLeft;
    private int peeled;
    private int rips;
    private bool playing;
    private bool paused;
    private int lastSecond = -1;
    private string goalText;      // the text and the place of the banner in the scene
    private Vector2 goalPosition;

    private void Awake()
    {
        Time.timeScale = 1f;
        timeLeft = timeLimit;
        heartsLeft = hearts.Length;
        HideOverlay(pauseOverlay);
        HideOverlay(resultOverlay);
    }

    private void OnEnable()
    {
        box.Peeled += OnPeeled;
        box.Ripped += OnRipped;
        box.Untied += OnUntied;
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(Resume);
        pauseRestartButton.onClick.AddListener(Restart);
        pauseMenuButton.onClick.AddListener(GoToMenu);
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
            settingsBackButton.onClick.AddListener(CloseSettings);
        }
        resultRestartButton.onClick.AddListener(Restart);
        resultMenuButton.onClick.AddListener(GoToMenu);
    }

    private void OnDisable()
    {
        box.Peeled -= OnPeeled;
        box.Ripped -= OnRipped;
        box.Untied -= OnUntied;
        pauseButton.onClick.RemoveListener(Pause);
        resumeButton.onClick.RemoveListener(Resume);
        pauseRestartButton.onClick.RemoveListener(Restart);
        pauseMenuButton.onClick.RemoveListener(GoToMenu);
        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(OpenSettings);
            settingsBackButton.onClick.RemoveListener(CloseSettings);
        }
        resultRestartButton.onClick.RemoveListener(Restart);
        resultMenuButton.onClick.RemoveListener(GoToMenu);
    }

    private void Start()
    {
        playing = true;
        PlayerPrefs.SetInt(LevelSelectMenu.Level1PlayedKey, 1);   // the Level Select may show the box now
        PlayerPrefs.Save();
        UpdateBar(false);
        UpdateTimer();
        if (box.Tied)
        {
            ShowRibbonHint();
        }
        else
        {
            ShowBanner();
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (playing && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (paused && SettingsOpen)
            {
                CloseSettings();   // Esc in the settings goes back to the pause card
            }
            else if (paused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
        if (!playing || paused || box.Tied)
        {
            return;   // the time starts when the ribbon is off the box
        }
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            UpdateTimer();
            Lose("TIME'S UP!");
            return;
        }
        UpdateTimer();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        DOTween.Kill(this);
    }

    // ------------------------------------------------------------------ the rules

    private void OnUntied()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPeel();
        }
        HideRibbonHint();
        ShowBanner();
    }

    private void OnPeeled(StickerPiece piece)
    {
        if (!playing)
        {
            return;
        }
        peeled++;
        PlayerPrefs.SetInt(StickerBook.KeyPrefix + piece.StickerId, 1);   // it goes into the Sticker Book
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPeel();
        }
        // the bar fills when the sticker arrives at it
        DOVirtual.DelayedCall(piece.ArriveIn, () => { UpdateBar(true); PunchIcon(); }).SetTarget(this);
        if (peeled >= box.Total)
        {
            PlayerPrefs.Save();
            playing = false;
            box.InputEnabled = false;
            DOVirtual.DelayedCall(piece.ArriveIn + 0.3f, Win).SetTarget(this);
        }
    }

    private void OnRipped(StickerPiece piece)
    {
        if (!playing)
        {
            return;
        }
        rips++;
        heartsLeft = Mathf.Max(0, heartsLeft - 1);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }
        if (heartsLeft < hearts.Length)
        {
            Image heart = hearts[heartsLeft];   // the last full heart breaks
            RectTransform rt = heart.rectTransform;
            rt.DOKill(true);
            rt.DOShakeRotation(0.45f, new Vector3(0f, 0f, 35f), 14).SetUpdate(true).SetLink(heart.gameObject);
            rt.DOScale(0.75f, 0.45f).SetUpdate(true).SetLink(heart.gameObject);
            heart.DOFade(0.2f, 0.45f).SetUpdate(true).SetLink(heart.gameObject);
        }
        box.Shake();
        if (heartsLeft == 0)
        {
            Lose("OUT OF HEARTS!");
        }
    }

    private void Win()
    {
        int earned = Mathf.Clamp(3 - rips, 1, 3);
        ShowResult("YOU WIN!", "Time left: " + Clock(timeLeft), earned);
    }

    private void Lose(string title)
    {
        playing = false;
        box.InputEnabled = false;
        string info = $"Stickers: {peeled} / {box.Total}";
        DOVirtual.DelayedCall(0.5f, () => ShowResult(title, info, 0)).SetTarget(this);
    }

    // ------------------------------------------------------------------ the buttons

    public void Pause()
    {
        if (!playing || paused)
        {
            return;
        }
        paused = true;
        box.InputEnabled = false;
        Time.timeScale = 0f;
        if (settingsCard != null)
        {
            settingsCard.gameObject.SetActive(false);
            pauseCard.gameObject.SetActive(true);
        }
        if (pauseInfo != null)
        {
            pauseInfo.text = $"Stickers: {peeled} / {box.Total}    Time left: {Clock(timeLeft)}";
        }
        ShowOverlay(pauseOverlay, pauseCard);
    }

    public void Resume()
    {
        if (!paused)
        {
            return;
        }
        paused = false;
        Time.timeScale = 1f;
        box.InputEnabled = true;
        CloseOverlay(pauseOverlay);
    }

    private bool SettingsOpen => settingsCard != null && settingsCard.gameObject.activeSelf;

    // the pause card makes room for the settings card, and comes back with Back
    public void OpenSettings()
    {
        pauseCard.gameObject.SetActive(false);
        settingsCard.gameObject.SetActive(true);
        PopCard(settingsCard);
    }

    public void CloseSettings()
    {
        settingsCard.gameObject.SetActive(false);
        pauseCard.gameObject.SetActive(true);
        PopCard(pauseCard);
    }

    private static void PopCard(RectTransform card)
    {
        card.DOKill();
        card.localScale = Vector3.one * 0.8f;
        card.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(card.gameObject);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    // ------------------------------------------------------------------ the HUD

    private static string Clock(float seconds)
    {
        int s = Mathf.CeilToInt(seconds);
        return $"{s / 60}:{s % 60:00}";
    }

    private void UpdateTimer()
    {
        if (timerText == null)
        {
            return;
        }
        timerText.text = Clock(timeLeft);
        int second = Mathf.CeilToInt(timeLeft);
        if (second == lastSecond)
        {
            return;
        }
        lastSecond = second;
        if (second <= 10 && second > 0)
        {
            // the last 10 seconds: the timer turns red and jumps every second
            timerText.color = Warning;
            timerText.rectTransform.DOKill(true);
            timerText.rectTransform.DOPunchScale(Vector3.one * 0.25f, 0.4f, 6, 0.6f).SetUpdate(true).SetLink(timerText.gameObject);
        }
    }

    private void UpdateBar(bool animate)
    {
        float amount = box.Total > 0 ? (float)peeled / box.Total : 0f;
        if (barFill != null)
        {
            barFill.DOKill();
            if (animate)
            {
                barFill.DOFillAmount(amount, 0.35f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(barFill.gameObject);
            }
            else
            {
                barFill.fillAmount = amount;
            }
        }
        if (barText != null)
        {
            barText.text = $"{peeled} / {box.Total}";
        }
    }

    private void PunchIcon()
    {
        if (barIcon == null)
        {
            return;
        }
        barIcon.DOKill(true);
        barIcon.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(barIcon.gameObject);
    }

    // "PULL THE BOW!" stays under the box until the bow comes loose
    private void ShowRibbonHint()
    {
        TMP_Text label = banner != null ? banner.GetComponent<TMP_Text>() : null;
        if (label == null)
        {
            return;
        }
        RectTransform rt = label.rectTransform;
        goalText = label.text;
        goalPosition = rt.anchoredPosition;
        label.text = ribbonHint;
        rt.anchoredPosition = new Vector2(goalPosition.x, ribbonHintY);
        banner.alpha = 1f;
        banner.blocksRaycasts = false;
        rt.localScale = Vector3.zero;
        rt.DOScale(1f, 0.45f).SetEase(Ease.OutBack).SetLink(banner.gameObject)
            .OnComplete(() => rt.DOScale(1.06f, 0.6f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(banner.gameObject));
    }

    private void HideRibbonHint()
    {
        TMP_Text label = banner != null ? banner.GetComponent<TMP_Text>() : null;
        if (label == null || goalText == null)
        {
            return;
        }
        label.rectTransform.DOKill();
        label.text = goalText;
        label.rectTransform.anchoredPosition = goalPosition;
    }

    private void ShowBanner()
    {
        if (banner == null)
        {
            return;
        }
        RectTransform rt = (RectTransform)banner.transform;
        banner.alpha = 1f;
        banner.blocksRaycasts = false;
        rt.localScale = Vector3.zero;
        DOTween.Sequence()
            .Append(rt.DOScale(1f, 0.45f).SetEase(Ease.OutBack))
            .AppendInterval(1.3f)
            .Append(banner.DOFade(0f, 0.4f))
            .OnComplete(() => banner.gameObject.SetActive(false))
            .SetUpdate(true)
            .SetLink(banner.gameObject);
    }

    private void ShowResult(string title, string info, int earned)
    {
        if (resultTitle != null)
        {
            resultTitle.text = title;
        }
        if (resultInfo != null)
        {
            resultInfo.text = info;
        }
        ShowOverlay(resultOverlay, resultCard);
        for (int i = 0; i < stars.Length; i++)
        {
            Image star = stars[i];
            star.color = i < earned ? Color.white : StarOff;
            RectTransform rt = star.rectTransform;
            rt.DOKill();
            rt.localScale = Vector3.zero;
            // the stars pop in one by one
            rt.DOScale(1f, 0.4f).SetDelay(0.35f + i * 0.25f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(star.gameObject);
        }
    }

    private static void ShowOverlay(CanvasGroup overlay, RectTransform card)
    {
        if (overlay == null)
        {
            return;
        }
        overlay.gameObject.SetActive(true);
        overlay.DOKill();
        overlay.alpha = 0f;
        overlay.interactable = true;
        overlay.blocksRaycasts = true;
        overlay.DOFade(1f, 0.2f).SetUpdate(true).SetLink(overlay.gameObject);
        if (card != null)
        {
            card.DOKill();
            card.localScale = Vector3.one * 0.8f;
            card.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(card.gameObject);
        }
    }

    private static void CloseOverlay(CanvasGroup overlay)
    {
        if (overlay == null)
        {
            return;
        }
        overlay.DOKill();
        overlay.interactable = false;
        overlay.blocksRaycasts = false;
        overlay.DOFade(0f, 0.15f).SetUpdate(true).SetLink(overlay.gameObject)
            .OnComplete(() => overlay.gameObject.SetActive(false));
    }

    private static void HideOverlay(CanvasGroup overlay)
    {
        if (overlay == null)
        {
            return;
        }
        overlay.DOKill();
        overlay.alpha = 0f;
        overlay.interactable = false;
        overlay.blocksRaycasts = false;
        overlay.gameObject.SetActive(false);
    }
}
