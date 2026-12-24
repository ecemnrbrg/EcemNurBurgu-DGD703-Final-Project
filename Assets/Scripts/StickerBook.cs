using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The sticker book shows every sticker of the game. A sticker you have not collected yet is only a
/// dark shape. You collect a sticker by peeling it off an object in a level (PeelGame saves it).
/// They are saved with PlayerPrefs.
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

    [SerializeField] private Slot[] slots;
    [SerializeField] private TMP_Text counter;
    [SerializeField] private Color lockedColour = new Color(0.17f, 0.15f, 0.31f, 0.3f);
    [SerializeField] private float popDelay = 0.015f;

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

    private static string Key(Slot slot)
    {
        return KeyPrefix + slot.id;
    }
}
