using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Every background colour of the main menu has its own theme: the colours of the two title words
/// and of the buttons. When a sticker is peeled off, the title fades to the new colours and the
/// buttons pop into theirs, one after another.
/// The Play button always gets the colour that stands out most from the background.
/// </summary>
public class MenuTheme : MonoBehaviour
{
    [Serializable]
    public class ButtonSprites
    {
        public Sprite frame;   // the dark frame around the key
        public Sprite key;
        public Sprite front;   // the front edge under the key
    }

    [Serializable]
    public class Theme
    {
        public string name;
        public Color firstWordColour = Color.white;
        public Color secondWordColour = Color.white;
        public ButtonSprites mainButton;     // Play
        public ButtonSprites otherButtons;   // Settings and Quit
    }

    [Serializable]
    public class ThemedButton
    {
        public RectTransform button;
        public Image frame;
        public Image key;
        public Image front;
        public bool isMain;
    }

    [SerializeField] private BackgroundPeel background;
    [SerializeField] private TMP_Text title;
    [SerializeField] private string firstWord = "PEEL";
    [SerializeField] private string secondWord = "PARTY";
    [SerializeField] private ThemedButton[] buttons;
    [SerializeField] private Theme[] themes;   // one for each background colour, in the same order
    [SerializeField] private float titleFadeDuration = 0.4f;
    [SerializeField] private float buttonPopDelay = 0.07f;
    [SerializeField] private float buttonPopStrength = 0.12f;

    private Color firstColour;
    private Color secondColour;

    private void OnEnable()
    {
        if (background != null)
        {
            background.StickerChanged += OnStickerChanged;
        }
    }

    private void OnDisable()
    {
        if (background != null)
        {
            background.StickerChanged -= OnStickerChanged;
        }
        DOTween.Kill(this);
    }

    private void Start()
    {
        Apply(background != null ? background.CurrentColour : 0, false);
    }

    private void OnStickerChanged(int colourIndex)
    {
        Apply(colourIndex, true);
    }

    private void Apply(int colourIndex, bool animate)
    {
        if (themes == null || themes.Length == 0)
        {
            return;
        }
        Theme theme = themes[colourIndex % themes.Length];
        DOTween.Kill(this, true);   // finish a change that is still running first

        if (animate)
        {
            Color fromFirst = firstColour;
            Color fromSecond = secondColour;
            DOVirtual.Float(0f, 1f, titleFadeDuration, t => SetTitle(
                    Color.Lerp(fromFirst, theme.firstWordColour, t),
                    Color.Lerp(fromSecond, theme.secondWordColour, t)))
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetTarget(this);
        }
        else
        {
            SetTitle(theme.firstWordColour, theme.secondWordColour);
        }

        if (buttons == null)
        {
            return;
        }
        for (int i = 0; i < buttons.Length; i++)
        {
            ThemedButton button = buttons[i];
            ButtonSprites sprites = button.isMain ? theme.mainButton : theme.otherButtons;
            if (!animate)
            {
                SetSprites(button, sprites);
                continue;
            }
            DOVirtual.DelayedCall(i * buttonPopDelay, () => PopInto(button, sprites))
                .SetUpdate(true)
                .SetTarget(this);
        }
    }

    // The button gets its new colour with a little bounce
    private void PopInto(ThemedButton button, ButtonSprites sprites)
    {
        SetSprites(button, sprites);
        if (button.button == null)
        {
            return;
        }
        button.button.DOKill(true);
        button.button.DOPunchScale(Vector3.one * buttonPopStrength, 0.35f, 8, 0.8f)
            .SetUpdate(true)
            .SetLink(button.button.gameObject);
    }

    private static void SetSprites(ThemedButton button, ButtonSprites sprites)
    {
        if (sprites == null)
        {
            return;
        }
        SetSprite(button.frame, sprites.frame);
        SetSprite(button.key, sprites.key);
        SetSprite(button.front, sprites.front);
    }

    private static void SetSprite(Image image, Sprite sprite)
    {
        if (image != null && sprite != null)
        {
            image.sprite = sprite;
        }
    }

    private void SetTitle(Color first, Color second)
    {
        firstColour = first;
        secondColour = second;
        if (title != null)
        {
            title.text = $"<color=#{ColorUtility.ToHtmlStringRGB(first)}>{firstWord}</color> " +
                         $"<color=#{ColorUtility.ToHtmlStringRGB(second)}>{secondWord}</color>";
        }
    }
}
