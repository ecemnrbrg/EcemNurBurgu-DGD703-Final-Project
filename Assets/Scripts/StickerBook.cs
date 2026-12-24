using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The sticker book is an album with one page for every theme (Christmas, Sweet, Magic, Summer).
/// The left side of a page shows its name, a big sticker of the theme and how many of its stickers
/// you have; the right side has a place for each of its 9 stickers. A sticker you have not collected
/// yet is only a faint shape in its place. The arrow buttons turn the page like a real book: the
/// page lifts with the old stickers on it (the new ones are already under it), gets darker while it
/// stands up, and lands on the other side showing the new title; a soft shadow follows its edge.
/// You collect a sticker by peeling it off an object in a level (PeelGame saves it with PlayerPrefs).
/// </summary>
public class StickerBook : MonoBehaviour
{
    [Serializable]
    public class Slot
    {
        public string id;      // saved under this name
        public Image image;
    }

    /// <summary>A collected sticker is saved as KeyPrefix + its id.</summary>
    public const string KeyPrefix = "Collected_";

    [SerializeField] private Slot[] slots;                 // all stickers, page after page
    [SerializeField] private TMP_Text counter;             // "5 / 9" on the left side
    [SerializeField] private RectTransform[] pages;        // the grid of every page (right side)
    [SerializeField] private string[] pageNames;
    [SerializeField] private Sprite[] pageHeroes;          // the big sticker on the left side
    [SerializeField] private TMP_Text pageTitle;
    [SerializeField] private Image pageHero;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [Header("Turning the page")]
    [SerializeField] private RectTransform frontFace;      // the right side lifting up (pivot on the spine)
    [SerializeField] private Image[] frontStickers;        // it shows the stickers of the page it belongs to
    [SerializeField] private Image frontShade;
    [SerializeField] private RectTransform backFace;       // the same page coming down on the left side
    [SerializeField] private TMP_Text backTitle;
    [SerializeField] private Image backHero;
    [SerializeField] private TMP_Text backCounter;
    [SerializeField] private Image backShade;
    [SerializeField] private Image turnShadow;             // falls on the page under the turning one
    [SerializeField] private Color lockedColour = new Color(0.17f, 0.15f, 0.31f, 0.18f);
    [SerializeField] private float popDelay = 0.04f;
    [SerializeField] private float flipDuration = 0.6f;

    private int page;
    private bool turning;

    private int SlotsPerPage => pages.Length > 0 ? slots.Length / pages.Length : slots.Length;

    private void OnEnable()
    {
        previousButton.onClick.AddListener(PreviousPage);
        nextButton.onClick.AddListener(NextPage);
    }

    private void OnDisable()
    {
        previousButton.onClick.RemoveListener(PreviousPage);
        nextButton.onClick.RemoveListener(NextPage);
        DOTween.Kill(this);
        turning = false;
        frontFace.gameObject.SetActive(false);
        backFace.gameObject.SetActive(false);
        SetAlpha(turnShadow, 0f);
        previousButton.interactable = true;
        nextButton.interactable = true;
    }

    /// <summary>Opens the album on the first page and pops its stickers in.</summary>
    public void Refresh()
    {
        ShowPage(0);
        PopStickers();
    }

    public void NextPage()
    {
        Turn(1);
    }

    public void PreviousPage()
    {
        Turn(-1);
    }

    private static bool Collected(Slot slot)
    {
        return PlayerPrefs.GetInt(KeyPrefix + slot.id, 0) == 1;
    }

    // puts everything of one page in place (no animation)
    private void ShowPage(int index)
    {
        page = Mathf.Clamp(index, 0, pages.Length - 1);
        ShowRight(page);
        ShowLeft(page);
        UpdateArrows();
    }

    private void ShowRight(int index)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].gameObject.SetActive(i == index);
        }
        int first = index * SlotsPerPage;
        for (int i = first; i < first + SlotsPerPage && i < slots.Length; i++)
        {
            slots[i].image.color = Collected(slots[i]) ? Color.white : lockedColour;
        }
    }

    private void ShowLeft(int index)
    {
        FillLeft(index, pageTitle, pageHero, counter);
    }

    private void FillLeft(int index, TMP_Text title, Image hero, TMP_Text count)
    {
        title.text = index < pageNames.Length ? pageNames[index] : "";
        if (index < pageHeroes.Length)
        {
            hero.sprite = pageHeroes[index];
        }
        count.text = $"{Found(index)} / {SlotsPerPage}";
    }

    private int Found(int index)
    {
        int found = 0;
        int first = index * SlotsPerPage;
        for (int i = first; i < first + SlotsPerPage && i < slots.Length; i++)
        {
            if (Collected(slots[i]))
            {
                found++;
            }
        }
        return found;
    }

    // the stickers of a page, on the front of the turning page
    private void FillFront(int index)
    {
        int first = index * SlotsPerPage;
        for (int k = 0; k < frontStickers.Length && first + k < slots.Length; k++)
        {
            Slot slot = slots[first + k];
            frontStickers[k].sprite = slot.image.sprite;
            frontStickers[k].color = Collected(slot) ? Color.white : lockedColour;
        }
    }

    private void UpdateArrows()
    {
        previousButton.gameObject.SetActive(page > 0);
        nextButton.gameObject.SetActive(page < pages.Length - 1);
    }

    // the stickers of the page pop in one by one
    private void PopStickers()
    {
        int first = page * SlotsPerPage;
        for (int i = first; i < first + SlotsPerPage && i < slots.Length; i++)
        {
            RectTransform rt = slots[i].image.rectTransform;
            rt.DOKill();
            rt.localScale = Vector3.zero;
            rt.DOScale(1f, 0.3f).SetDelay((i - first) * popDelay).SetEase(Ease.OutBack).SetUpdate(true).SetTarget(this);
        }
        RectTransform heroRt = pageHero.rectTransform;
        heroRt.DOKill();
        heroRt.localScale = Vector3.one * 0.6f;
        heroRt.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetTarget(this);
    }

    // Turning to the next page: the right side lifts and comes down on the left.
    // Turning back: the left side lifts and comes down on the right.
    private void Turn(int direction)
    {
        int next = page + direction;
        if (turning || next < 0 || next >= pages.Length)
        {
            return;
        }
        turning = true;
        previousButton.interactable = false;
        nextButton.interactable = false;
        int old = page;
        float half = flipDuration * 0.5f;
        RectTransform lifting = direction > 0 ? frontFace : backFace;
        RectTransform landing = direction > 0 ? backFace : frontFace;
        Image liftShade = direction > 0 ? frontShade : backShade;
        Image landShade = direction > 0 ? backShade : frontShade;

        // what is on the two sides of the turning page, and what is already under it
        if (direction > 0)
        {
            FillFront(old);
            FillLeft(next, backTitle, backHero, backCounter);
            ShowRight(next);
        }
        else
        {
            FillLeft(old, backTitle, backHero, backCounter);
            FillFront(next);
            ShowLeft(next);
        }
        lifting.gameObject.SetActive(true);
        lifting.localScale = Vector3.one;
        landing.gameObject.SetActive(false);
        SetAlpha(liftShade, 0f);

        Sequence turn = DOTween.Sequence().SetTarget(this).SetUpdate(true);
        // 1. the page lifts and stands up (it gets narrower and darker, and a little taller)
        turn.Append(DOTween.To(() => 1f, s => Bend(lifting, liftShade, s, direction), 0f, half).SetEase(Ease.InSine));
        turn.AppendCallback(() =>
        {
            lifting.gameObject.SetActive(false);
            landing.gameObject.SetActive(true);
            Bend(landing, landShade, 0f, -direction);
        });
        // 2. it comes down on the other side
        turn.Append(DOTween.To(() => 0f, s => Bend(landing, landShade, s, -direction), 1f, half).SetEase(Ease.OutSine));
        turn.AppendCallback(() =>
        {
            landing.gameObject.SetActive(false);
            SetAlpha(turnShadow, 0f);
            page = next;
            if (direction > 0)
            {
                ShowLeft(next);
            }
            else
            {
                ShowRight(next);
            }
            UpdateArrows();
            previousButton.interactable = true;
            nextButton.interactable = true;
            turning = false;
            RectTransform heroRt = pageHero.rectTransform;
            heroRt.DOKill();
            heroRt.localScale = Vector3.one;
            heroRt.DOPunchScale(Vector3.one * 0.12f, 0.35f, 6, 0.5f).SetUpdate(true).SetTarget(this);
        });
    }

    // open = 1: the face lies flat; open = 0: it stands up on the spine
    private void Bend(RectTransform face, Image shade, float open, int side)
    {
        face.localScale = new Vector3(open, 1f + 0.04f * (1f - open), 1f);
        SetAlpha(shade, 0.35f * (1f - open));
        // the shadow lies on the page under the turning one, just past its edge
        RectTransform sh = turnShadow.rectTransform;
        float width = face.rect.width;
        bool right = face == frontFace;
        sh.pivot = new Vector2(0f, 0.5f);
        sh.localScale = new Vector3(right ? 1f : -1f, 1f, 1f);
        sh.anchoredPosition = new Vector2((right ? 1f : -1f) * Mathf.Abs(face.anchoredPosition.x) + (right ? 1f : -1f) * width * open, face.anchoredPosition.y);
        sh.sizeDelta = new Vector2(30f + 120f * (1f - open), sh.sizeDelta.y);
        SetAlpha(turnShadow, 0.3f * Mathf.Sin(open * Mathf.PI));
    }

    private static void SetAlpha(Graphic graphic, float alpha)
    {
        if (graphic == null)
        {
            return;
        }
        Color c = graphic.color;
        c.a = alpha;
        graphic.color = c;
    }
}
