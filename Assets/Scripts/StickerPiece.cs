using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// One sticker on the gift box. It knows which face of the box it is on, where it is on that face
/// and how high it is in the pile, and it plays the peel and rip animations.
/// To know exactly where the sticker is, it reads its own picture: the see-through edge and the soft
/// shadow around the sticker do not count, only the sticker itself (its "body").
/// </summary>
public class StickerPiece : MonoBehaviour
{
    private const int Grid = 24;               // the picture is checked on a 24 x 24 grid
    private const float BodyAlpha = 0.5f;      // more opaque than this = the sticker itself

    public string StickerId { get; private set; }
    public int Face { get; private set; }
    public int Order { get; private set; }             // a higher number lies on top
    public Vector2 FacePosition { get; private set; }  // the middle of the sticker on its face
    public float Reach { get; private set; }           // no part of the sticker is further away than this
    public bool Peeled { get; private set; }

    /// <summary>Points on the body of the sticker, in the coordinates of its face.</summary>
    public IReadOnlyList<Vector2> BodyPoints => bodyPoints;

    /// <summary>The direction the face of this sticker looks to, in the world.</summary>
    public Vector3 Outward => -transform.parent.forward;

    private SpriteRenderer spriteRenderer;
    private BoxCollider hitArea;
    private Sprite sprite;
    private float angle;
    private float scale;
    private Vector2 pictureMin;    // the corner of the whole picture, in the sticker's own units
    private Vector2 pictureSize;   // the size of the whole picture (with its see-through edge)
    private bool canRead;
    private readonly List<Vector2> bodyPoints = new List<Vector2>();

    public void Setup(string id, Sprite stickerSprite, int face, int order, Vector2 facePosition, float size, float rotation)
    {
        StickerId = id;
        Face = face;
        Order = order;
        FacePosition = facePosition;
        sprite = stickerSprite;
        angle = rotation;

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = order;

        // the whole picture, also its see-through edge (the part Unity draws can be smaller)
        pictureSize = sprite.rect.size / sprite.pixelsPerUnit;
        pictureMin = -sprite.pivot / sprite.pixelsPerUnit;
        scale = size / Mathf.Max(pictureSize.x, pictureSize.y);
        transform.localScale = Vector3.one * scale;
        // a little bit out of the face for every sticker under it, so the pile never flickers
        transform.localPosition = new Vector3(facePosition.x, facePosition.y, -0.003f - order * 0.0015f);
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        Reach = 0.5f * scale * pictureSize.magnitude;

        hitArea = gameObject.AddComponent<BoxCollider>();
        hitArea.center = pictureMin + pictureSize * 0.5f;
        hitArea.size = new Vector3(pictureSize.x, pictureSize.y, 0.01f);

        // the picture can only be read when Read/Write is on in its import settings
        canRead = sprite.texture != null && sprite.texture.isReadable;
        if (canRead)
        {
            try
            {
                sprite.texture.GetPixelBilinear(0.5f, 0.5f);
            }
            catch (UnityException)
            {
                canRead = false;
            }
        }
        FindBodyPoints();
    }

    /// <summary>Is this point of the face on the body of the sticker?</summary>
    public bool HasBodyAt(Vector2 facePoint)
    {
        // from the face to the sticker's own picture: undo the position, the turn and the size
        Vector2 d = facePoint - FacePosition;
        float r = -angle * Mathf.Deg2Rad;
        Vector2 local = new Vector2(d.x * Mathf.Cos(r) - d.y * Mathf.Sin(r), d.x * Mathf.Sin(r) + d.y * Mathf.Cos(r)) / scale;
        float u = (local.x - pictureMin.x) / pictureSize.x;
        float v = (local.y - pictureMin.y) / pictureSize.y;
        if (u < 0f || u > 1f || v < 0f || v > 1f)
        {
            return false;
        }
        return AlphaAt(u, v) >= BodyAlpha;
    }

    /// <summary>Is this point (in the world) on the body of the sticker?</summary>
    public bool Contains(Vector3 worldPoint)
    {
        Vector3 local = transform.parent.InverseTransformPoint(worldPoint);
        return HasBodyAt(new Vector2(local.x, local.y));
    }

    private float AlphaAt(float u, float v)
    {
        if (!canRead)
        {
            // without Read/Write on the picture, the sticker is treated as a circle
            Vector2 c = new Vector2(u - 0.5f, v - 0.5f);
            return c.sqrMagnitude <= 0.33f * 0.33f ? 1f : 0f;
        }
        Texture2D texture = sprite.texture;
        Rect rect = sprite.textureRect;
        return texture.GetPixelBilinear((rect.x + u * rect.width) / texture.width,
                                        (rect.y + v * rect.height) / texture.height).a;
    }

    private void FindBodyPoints()
    {
        bodyPoints.Clear();
        float r = angle * Mathf.Deg2Rad;
        for (int y = 0; y < Grid; y++)
        {
            for (int x = 0; x < Grid; x++)
            {
                float u = (x + 0.5f) / Grid;
                float v = (y + 0.5f) / Grid;
                if (AlphaAt(u, v) < BodyAlpha)
                {
                    continue;
                }
                // from the picture to the face: size, turn, position
                Vector2 local = new Vector2(pictureMin.x + u * pictureSize.x, pictureMin.y + v * pictureSize.y) * scale;
                Vector2 turned = new Vector2(local.x * Mathf.Cos(r) - local.y * Mathf.Sin(r), local.x * Mathf.Sin(r) + local.y * Mathf.Cos(r));
                bodyPoints.Add(FacePosition + turned);
            }
        }
    }

    /// <summary>The sticker comes off the box, flies to the sticker bar and gets smaller.</summary>
    public void PlayPeel(Vector3 target, float duration)
    {
        Peeled = true;
        hitArea.enabled = false;
        spriteRenderer.sortingOrder = 1000 + Order;
        transform.DOKill(true);
        Vector3 lifted = transform.localPosition + new Vector3(0f, 0f, -0.25f);
        DOTween.Sequence()
            .Append(transform.DOLocalMove(lifted, 0.15f).SetEase(Ease.OutQuad))
            .Join(transform.DOScale(transform.localScale * 1.2f, 0.15f))
            .Append(transform.DOMove(target, duration).SetEase(Ease.InQuad))
            .Join(transform.DOScale(Vector3.zero, duration).SetEase(Ease.InQuad))
            .Join(transform.DOLocalRotate(new Vector3(0f, 0f, 360f), duration, RotateMode.LocalAxisAdd))
            .OnComplete(() => Destroy(gameObject))
            .SetLink(gameObject);
    }

    /// <summary>The sticker was pulled while another one was on it: it shakes and flashes red.</summary>
    public void PlayRip()
    {
        transform.DOKill(true);
        spriteRenderer.DOKill(true);
        transform.DOPunchRotation(new Vector3(0f, 0f, 18f), 0.4f, 12, 0.6f).SetLink(gameObject);
        spriteRenderer.DOColor(new Color(1f, 0.55f, 0.55f), 0.12f).SetLoops(2, LoopType.Yoyo).SetLink(gameObject);
    }
}
