using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Every background sticker (page) of the main menu has its own theme: the colours of the two title
/// words and of the buttons. The title and the buttons are on the page, so when you peel the page they
/// peel off with it. The page under it has its own copy of them in the next theme's colours, and after
/// the peel the real title and buttons take those colours.
/// The Play button always gets the colour that stands out most from the background.
/// The panels (Settings, How to Play, Sticker Book) take the colour of the page too, with their own ribbon and Back button colours,
/// and so does the polka dot page behind Select Level.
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
        public Sprite heroObject;            // the big object on the right of the page
        public Sprite panel;                 // the panel sticker in this colour
        public Sprite ribbon;                // the ribbon on top of the panels
        public Sprite sliderFill;            // the full part of the Settings sliders (same colour as the ribbon)
        public Sprite pageGradient;          // the colour of the Select Level page
        public ButtonSprites panelButtons;   // Back in the panels
    }

    [Serializable]
    public class ThemedButton
    {
        public Image frame;
        public Image key;
        public Image front;
        public bool isMain;
    }

    [SerializeField] private BackgroundPeel background;
    [SerializeField] private Graphic firstWord;        // the colour layer of "PEEL" in the title sticker
    [SerializeField] private Graphic secondWord;       // the colour layer of "PARTY"
    [SerializeField] private ThemedButton[] buttons;
    [SerializeField] private Image hero;               // the big object on the page
    [SerializeField] private Graphic nextFirstWord;    // the same, on the page under the top one
    [SerializeField] private Graphic nextSecondWord;
    [SerializeField] private ThemedButton[] nextButtons;
    [SerializeField] private Image nextHero;
    [SerializeField] private Image[] panels;           // the panels and their ribbons and Back buttons
    [SerializeField] private Image[] ribbons;
    [SerializeField] private ThemedButton[] panelButtons;
    [SerializeField] private Image[] sliderFills;
    [SerializeField] private Image[] pageGradients;    // the polka dot page behind Select Level
    [SerializeField] private Theme[] themes;           // one for each background colour, in the same order

    private void OnEnable()
    {
        if (background != null)
        {
            background.StickerChanged += Apply;
        }
    }

    private void OnDisable()
    {
        if (background != null)
        {
            background.StickerChanged -= Apply;
        }
    }

    private void Start()
    {
        Apply(background != null ? background.CurrentColour : 0);
    }

    private void Apply(int colourIndex)
    {
        if (themes == null || themes.Length == 0)
        {
            return;
        }
        Theme theme = themes[colourIndex % themes.Length];
        Theme nextTheme = themes[(colourIndex + 1) % themes.Length];
        SetLook(firstWord, secondWord, buttons, hero, theme);
        SetLook(nextFirstWord, nextSecondWord, nextButtons, nextHero, nextTheme);
        SetPanels(theme);
    }

    private void SetPanels(Theme theme)
    {
        foreach (Image panel in panels)
        {
            SetSprite(panel, theme.panel);
        }
        foreach (Image ribbon in ribbons)
        {
            SetSprite(ribbon, theme.ribbon);
        }
        foreach (Image fill in sliderFills)
        {
            SetSprite(fill, theme.sliderFill);
        }
        foreach (Image page in pageGradients)
        {
            SetSprite(page, theme.pageGradient);
        }
        foreach (ThemedButton button in panelButtons)
        {
            if (theme.panelButtons == null)
            {
                break;
            }
            SetSprite(button.frame, theme.panelButtons.frame);
            SetSprite(button.key, theme.panelButtons.key);
            SetSprite(button.front, theme.panelButtons.front);
        }
    }

    private static void SetLook(Graphic first, Graphic second, ThemedButton[] themedButtons, Image heroImage, Theme theme)
    {
        SetSprite(heroImage, theme.heroObject);
        if (first != null)
        {
            first.color = theme.firstWordColour;
        }
        if (second != null)
        {
            second.color = theme.secondWordColour;
        }
        if (themedButtons == null)
        {
            return;
        }
        foreach (ThemedButton button in themedButtons)
        {
            ButtonSprites sprites = button.isMain ? theme.mainButton : theme.otherButtons;
            if (sprites == null)
            {
                continue;
            }
            SetSprite(button.frame, sprites.frame);
            SetSprite(button.key, sprites.key);
            SetSprite(button.front, sprites.front);
        }
    }

    private static void SetSprite(Image image, Sprite sprite)
    {
        if (image != null && sprite != null)
        {
            image.sprite = sprite;
        }
    }
}
