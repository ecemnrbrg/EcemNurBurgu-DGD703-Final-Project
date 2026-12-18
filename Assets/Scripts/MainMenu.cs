using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Connects the main menu buttons.
/// Play opens the level select panel and Level 1 loads the game.
/// Settings, How to Play and the Sticker Book pop their panels in, the Back buttons hide the panels again
/// and Quit exits the game.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;        // Back in the settings panel
    [SerializeField] private Button levelOneButton;
    [SerializeField] private Button levelBackButton;   // Back in the level select panel
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button howToPlayBackButton;   // Back in the how to play panel
    [SerializeField] private Button stickerBookButton;
    [SerializeField] private Button stickerBookBackButton; // Back in the sticker book

    [Header("Panels")]
    [SerializeField] private RectTransform settingsPanel;
    [SerializeField] private RectTransform levelSelectPanel;
    [SerializeField] private RectTransform howToPlayPanel;
    [SerializeField] private RectTransform stickerBookPanel;
    [SerializeField] private StickerBook stickerBook;
    [SerializeField] private float panelPopDuration = 0.3f;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float delayBeforeLoad = 0.25f; // lets the button punch play first

    private bool isLoading;

    private void Awake()
    {
        PreparePanel(settingsPanel);
        PreparePanel(levelSelectPanel);
        PreparePanel(howToPlayPanel);
        PreparePanel(stickerBookPanel);
    }

    private void OnEnable()
    {
        playButton.onClick.AddListener(OpenLevelSelect);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(CloseSettings);
        levelOneButton.onClick.AddListener(PlayGame);
        levelBackButton.onClick.AddListener(CloseLevelSelect);
        howToPlayButton.onClick.AddListener(OpenHowToPlay);
        howToPlayBackButton.onClick.AddListener(CloseHowToPlay);
        stickerBookButton.onClick.AddListener(OpenStickerBook);
        stickerBookBackButton.onClick.AddListener(CloseStickerBook);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(OpenLevelSelect);
        settingsButton.onClick.RemoveListener(OpenSettings);
        quitButton.onClick.RemoveListener(QuitGame);
        backButton.onClick.RemoveListener(CloseSettings);
        levelOneButton.onClick.RemoveListener(PlayGame);
        levelBackButton.onClick.RemoveListener(CloseLevelSelect);
        howToPlayButton.onClick.RemoveListener(OpenHowToPlay);
        howToPlayBackButton.onClick.RemoveListener(CloseHowToPlay);
        stickerBookButton.onClick.RemoveListener(OpenStickerBook);
        stickerBookBackButton.onClick.RemoveListener(CloseStickerBook);
    }

    public void PlayGame()
    {
        if (isLoading)
        {
            return;
        }
        isLoading = true;
        DOVirtual.DelayedCall(delayBeforeLoad, () => SceneManager.LoadScene(gameSceneName));
    }

    public void OpenSettings()
    {
        OpenPanel(settingsPanel);
    }

    public void CloseSettings()
    {
        ClosePanel(settingsPanel);
    }

    public void OpenLevelSelect()
    {
        OpenPanel(levelSelectPanel);
    }

    public void CloseLevelSelect()
    {
        ClosePanel(levelSelectPanel);
    }

    public void OpenHowToPlay()
    {
        OpenPanel(howToPlayPanel);
    }

    public void CloseHowToPlay()
    {
        ClosePanel(howToPlayPanel);
    }

    public void OpenStickerBook()
    {
        OpenPanel(stickerBookPanel);
        if (stickerBook != null)
        {
            stickerBook.Refresh();
        }
    }

    public void CloseStickerBook()
    {
        ClosePanel(stickerBookPanel);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static CanvasGroup GetGroup(RectTransform panel)
    {
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = panel.gameObject.AddComponent<CanvasGroup>();
        }
        return group;
    }

    private void PreparePanel(RectTransform panel)
    {
        GetGroup(panel);
        panel.gameObject.SetActive(false);
    }

    // The panel pops and fades in
    private void OpenPanel(RectTransform panel)
    {
        CanvasGroup group = GetGroup(panel);
        panel.DOKill();
        group.DOKill();
        panel.gameObject.SetActive(true);
        panel.localScale = Vector3.one * 0.8f;
        group.alpha = 0f;
        panel.DOScale(1f, panelPopDuration).SetEase(Ease.OutBack).SetUpdate(true);
        group.DOFade(1f, panelPopDuration * 0.8f).SetUpdate(true);
    }

    // The panel closes a bit faster than it opens
    private void ClosePanel(RectTransform panel)
    {
        CanvasGroup group = GetGroup(panel);
        panel.DOKill();
        group.DOKill();
        panel.DOScale(0.8f, panelPopDuration * 0.7f).SetEase(Ease.InBack).SetUpdate(true);
        group.DOFade(0f, panelPopDuration * 0.7f).SetUpdate(true)
            .OnComplete(() => panel.gameObject.SetActive(false));
    }
}
