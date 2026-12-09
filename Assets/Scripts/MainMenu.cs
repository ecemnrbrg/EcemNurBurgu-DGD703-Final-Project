using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Connects the main menu buttons.
/// Play loads the game, Settings pops the settings panel in, Close (X) hides it again
/// and Quit exits the game.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button closeSettingsButton;

    [Header("Settings panel")]
    [SerializeField] private RectTransform settingsPanel;
    [SerializeField] private float panelPopDuration = 0.3f;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float delayBeforeLoad = 0.25f; // lets the button punch play first

    private CanvasGroup settingsGroup;
    private bool isLoading;

    private void Awake()
    {
        settingsGroup = settingsPanel.GetComponent<CanvasGroup>();
        if (settingsGroup == null)
        {
            settingsGroup = settingsPanel.gameObject.AddComponent<CanvasGroup>();
        }
        settingsPanel.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        playButton.onClick.AddListener(PlayGame);
        settingsButton.onClick.AddListener(OpenSettings);
        closeSettingsButton.onClick.AddListener(CloseSettings);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(PlayGame);
        settingsButton.onClick.RemoveListener(OpenSettings);
        closeSettingsButton.onClick.RemoveListener(CloseSettings);
        quitButton.onClick.RemoveListener(QuitGame);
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
        settingsPanel.DOKill();
        settingsGroup.DOKill();
        settingsPanel.gameObject.SetActive(true);
        settingsPanel.localScale = Vector3.one * 0.8f;
        settingsGroup.alpha = 0f;
        settingsPanel.DOScale(1f, panelPopDuration).SetEase(Ease.OutBack).SetUpdate(true);
        settingsGroup.DOFade(1f, panelPopDuration * 0.8f).SetUpdate(true);
    }

    public void CloseSettings()
    {
        settingsPanel.DOKill();
        settingsGroup.DOKill();
        settingsPanel.DOScale(0.8f, panelPopDuration * 0.7f).SetEase(Ease.InBack).SetUpdate(true);
        settingsGroup.DOFade(0f, panelPopDuration * 0.7f).SetUpdate(true)
            .OnComplete(() => settingsPanel.gameObject.SetActive(false));
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
