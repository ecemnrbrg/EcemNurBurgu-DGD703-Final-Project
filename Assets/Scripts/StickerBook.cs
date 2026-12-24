using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The sticker book shows every sticker of the game. A sticker you have not collected yet is only a
/// dark shape. For now you collect stickers by peeling the pages of the main menu: when you peel a
/// page off, the stickers on it go into the book. They are saved with PlayerPrefs.
/// </summary>
public class StickerBook : MonoBehaviour
{
    [Serializable]
    public class Slot
    {
        public string id;      // saved under this name
        public int page = -1;  // the menu page (background colour) the sticker is on, -1 if it is not on a page
        public Image image;
    }

    [SerializeField] private BackgroundPeel background;
    [SerializeField] private Slot[] slots;
    [SerializeField] private TMP_Text counter;
    [SerializeField] private Color lockedColour = new Color(0.17f, 0.15f, 0.31f, 0.3f);
    [SerializeField] private float popDelay = 0.015f;

    private int currentPage;

    private void OnEnable()
    {
        if (background != null)
        {
            currentPage = background.CurrentColour;
            background.StickerChanged += OnPagePeeled;
        }
    }

    private void OnDisable()
    {
        if (background != null)
        {
            background.StickerChanged -= OnPagePeeled;
        }
    }

    // The page that was on top has been peeled off: its stickers go into the book
    private void OnPagePeeled(int newPage)
    {
        foreach (Slot slot in slots)
        {
            if (slot.page == currentPage)
            {
                PlayerPrefs.SetInt(Key(slot), 1);
            }
        }
        PlayerPrefs.Save();
        currentPage = newPage;
    }

    /// <summary>Shows which stickers you have and pops them in one by one.</summary>
    public void Refresh()
    {
        int found = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            Slot slot = slots[i];
            bool collected = PlayerPrefs.GetInt(Key(slot), 0) == 1;
            if (collected)
            {
                found++;
            }
            if (slot.image == null)
            {
                continue;
            }
            slot.image.color = collected ? Color.white : lockedColour;
            RectTransform rt = slot.image.rectTransform;
            rt.DOKill();
            rt.localScale = Vector3.zero;
            rt.DOScale(1f, 0.3f).SetDelay(i * popDelay).SetEase(Ease.OutBack).SetUpdate(true);
        }
        if (counter != null)
        {
            counter.text = $"{found} / {slots.Length}";
        }
    }

    /// <summary>Forgets every sticker found, so the book is empty again (for a new player or a test).</summary>
    public void ResetAll()
    {
        foreach (Slot slot in slots)
        {
            PlayerPrefs.DeleteKey(Key(slot));
        }
        PlayerPrefs.Save();
        Refresh();
    }

    private static string Key(Slot slot)
    {
        return "Sticker_" + slot.id;
    }
}
