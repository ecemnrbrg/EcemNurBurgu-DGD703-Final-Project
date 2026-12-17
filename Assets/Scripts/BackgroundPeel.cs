using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The main menu background is one big sticker (a colour with a white sticker border)
/// with its bottom right corner peeled up. Clicking the corner peels the whole sticker off
/// and shows the next sticker under it, then the new sticker lifts its corner again.
/// Nothing is peeled until the player clicks; the corner only moves a little to invite a click.
/// </summary>
public class BackgroundPeel : MonoBehaviour
{
    [SerializeField] private RectTransform area;      // the full screen
    [SerializeField] private RectTransform topMask;   // keeps the part of the top sticker that is not peeled yet
    [SerializeField] private Image topLayer;          // the white sticker on top
    [SerializeField] private Image topColour;         // its colour inside the white border
    [SerializeField] private Image topDots;           // polka dots on it
    [SerializeField] private Image nextColour;        // the colour of the sticker under it
    [SerializeField] private Image nextDots;
    [SerializeField] private Image topGradient;       // the soft colour gradient on the top sticker
    [SerializeField] private Image nextGradient;
    [SerializeField] private RectTransform flap;      // the back of the peeled corner
    [SerializeField] private Button peelButton;
    [SerializeField] private Color[] colours;
    [SerializeField] private Color[] dotColours;      // one for each colour
    [SerializeField] private Sprite[] gradients;      // one gradient for each colour (without one, the flat colour shows)
    [SerializeField] private GameObject[] topDecorations;   // the little stickers of each colour (Christmas ones on cream)
    [SerializeField] private GameObject[] nextDecorations;
    [SerializeField] private float cornerSize = 95f;
    [SerializeField] private float peelDuration = 0.8f;

    private static readonly Vector2 Direction = new Vector2(-1f, 1f).normalized; // from the corner to the screen
    private const float FlapSpriteScale = 560f / 512f;                           // the flap sprite has room for its shadow

    /// <summary>The colour of the sticker that is on top now.</summary>
    public int CurrentColour => topIndex;

    /// <summary>Sent with the new colour every time a sticker is peeled off.</summary>
    public event Action<int> StickerChanged;

    private float peel;           // how far the fold line is from the corner
    private int topIndex;
    private bool isPeeling;

    private void OnEnable()
    {
        peelButton.onClick.AddListener(Peel);
    }

    private void OnDisable()
    {
        peelButton.onClick.RemoveListener(Peel);
        DOTween.Kill(this);
    }

    private void Start()
    {
        ApplyColours();
        LiftCorner();
    }

    private void LateUpdate()
    {
        Rect screen = area.rect;
        Vector2 corner = new Vector2(screen.xMax, screen.yMin);

        // Fold line: the mask starts there, so the peeled part of the top sticker is hidden
        float big = (screen.width + screen.height) * 3f;
        topMask.anchoredPosition = corner + Direction * peel;
        topMask.localRotation = Quaternion.Euler(0f, 0f, 135f);
        topMask.sizeDelta = new Vector2(big, big);

        // The top sticker itself never moves
        RectTransform top = topLayer.rectTransform;
        top.position = area.position;
        top.rotation = area.rotation;
        top.sizeDelta = screen.size;

        // The back of the peeled part folds over the sticker
        float side = Mathf.Sqrt(2f) * peel * FlapSpriteScale;
        flap.anchoredPosition = corner;
        flap.sizeDelta = new Vector2(side, side);
    }

    public void Peel()
    {
        if (isPeeling)
        {
            return;
        }
        isPeeling = true;
        DOTween.Kill(this);

        Rect screen = area.rect;
        float toFarCorner = Vector2.Dot(new Vector2(-screen.width, screen.height), Direction);
        DOTween.To(() => peel, value => peel = value, toFarCorner + 60f, peelDuration)
            .SetEase(Ease.InCubic)
            .SetUpdate(true)
            .SetTarget(this)
            .OnComplete(NextSticker);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPeel();
        }
    }

    private void NextSticker()
    {
        topIndex = (topIndex + 1) % colours.Length;
        ApplyColours();
        peel = 0f;
        isPeeling = false;
        LiftCorner();
        StickerChanged?.Invoke(topIndex);
    }

    private void LiftCorner()
    {
        DOTween.To(() => peel, value => peel = value, cornerSize, 0.5f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetTarget(this)
            .OnComplete(WiggleCorner);
    }

    // The corner moves a little up and down, so the player wants to peel it
    private void WiggleCorner()
    {
        DOTween.To(() => peel, value => peel = value, cornerSize * 1.25f, 1.2f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetTarget(this);
    }

    private void ApplyColours()
    {
        int next = (topIndex + 1) % colours.Length;
        topColour.color = colours[topIndex];
        nextColour.color = colours[next];
        topDots.color = DotColour(topIndex);
        nextDots.color = DotColour(next);
        SetGradient(topGradient, topIndex);
        SetGradient(nextGradient, next);
        ShowDecorations(topDecorations, topIndex);
        ShowDecorations(nextDecorations, next);
    }

    private void SetGradient(Image image, int index)
    {
        if (image == null)
        {
            return;
        }
        Sprite gradient = gradients != null && index < gradients.Length ? gradients[index] : null;
        image.enabled = gradient != null;
        if (gradient != null)
        {
            image.sprite = gradient;
        }
    }

    // Only the stickers of the sticker's own colour are shown
    private static void ShowDecorations(GameObject[] decorations, int index)
    {
        if (decorations == null)
        {
            return;
        }
        for (int i = 0; i < decorations.Length; i++)
        {
            if (decorations[i] != null)
            {
                decorations[i].SetActive(i == index);
            }
        }
    }

    // Each colour has its own dot colour; without one, the dots are a little darker than the sticker
    private Color DotColour(int index)
    {
        if (dotColours != null && index < dotColours.Length)
        {
            return dotColours[index];
        }
        Color colour = colours[index];
        return new Color(colour.r * 0.9f, colour.g * 0.9f, colour.b * 0.9f, 1f);
    }
}
