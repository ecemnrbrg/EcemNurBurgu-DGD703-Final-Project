using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// One sticker on the gift box. It knows which face of the box it is on, where it is on that face
/// and how high it is in the pile.
/// The sticker is a soft grid (a mesh) that can bend: when you pull it, the back edge lifts, rolls
/// over and shows the white back of the sticker, like a real sticker.
/// To know exactly where the sticker is, it reads its own picture: the see-through edge and the soft
/// shadow around the sticker do not count, only the sticker itself (its "body").
/// </summary>
public class StickerPiece : MonoBehaviour
{
    private const int Grid = 24;               // the picture is checked on a 24 x 24 grid
    private const float BodyAlpha = 0.5f;      // more opaque than this = the sticker itself
    private const int Cells = 20;              // the bendable sticker is 20 x 20 little squares
    private const float PullToPeel = 0.75f;    // how much the sticker peels for every unit you pull

    // the four ways a peeled sticker can fly to the sticker bar
    private enum FlyStyle { Spin, Flip, Flutter, Roll }
    private static int lastStyle = -1;

    public string StickerId { get; private set; }
    public int Face { get; private set; }
    public int Order { get; private set; }             // a higher number lies on top
    public Vector2 FacePosition { get; private set; }  // the middle of the sticker on its face
    public float Reach { get; private set; }           // no part of the sticker is further away than this
    public bool Peeled { get; private set; }
    public float PeelAmount { get; private set; }      // 0 = flat on the box, 1 = all of it peeled off
    public float ArriveIn { get; private set; }        // seconds until a peeled sticker reaches the sticker bar

    /// <summary>Points on the body of the sticker, in the coordinates of its face.</summary>
    public IReadOnlyList<Vector2> BodyPoints => bodyPoints;

    /// <summary>The direction the face of this sticker looks to, in the world.</summary>
    public Vector3 Outward => -transform.parent.forward;

    private Sprite sprite;
    private float angle;
    private float scale;
    private Vector2 pictureMin;    // the corner of the whole picture, in the sticker's own units
    private Vector2 pictureSize;   // the size of the whole picture (with its see-through edge)
    private bool canRead;
    private readonly List<Vector2> bodyPoints = new List<Vector2>();

    private Mesh mesh;
    private MeshRenderer meshRenderer;
    private BoxCollider hitArea;
    private Vector3[] flat;        // the points of the mesh when the sticker lies flat
    private Vector3[] bent;        // the same points while the sticker bends
    private Color[] colours;
    private int[] triangles;
    private float[] quadHeight;
    private int[] quadOrder;
    private Vector2 peelDirection = new Vector2(0.8f, 0.6f);
    private Color tint = Color.white;
    private float curl;        // how round the bend is: every sticker peels a little differently
    private float liftAngle;   // how far the peeled part goes back over the sticker (in radians)

    public void Setup(string id, Sprite stickerSprite, Material material, int face, int order, Vector2 facePosition, float size, float rotation)
    {
        StickerId = id;
        Face = face;
        Order = order;
        FacePosition = facePosition;
        sprite = stickerSprite;
        angle = rotation;
        curl = Random.Range(0.016f, 0.026f);
        liftAngle = Random.Range(2.55f, 2.85f);

        // the whole picture, also its see-through edge (the part Unity draws can be smaller)
        pictureSize = sprite.rect.size / sprite.pixelsPerUnit;
        pictureMin = -sprite.pivot / sprite.pixelsPerUnit;
        scale = size / Mathf.Max(pictureSize.x, pictureSize.y);
        Reach = 0.5f * scale * pictureSize.magnitude;
        // a little bit out of the face for every sticker under it, so the pile never flickers
        transform.localPosition = new Vector3(facePosition.x, facePosition.y, -0.003f - order * 0.0015f);
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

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
        BuildMesh(material);
    }

    // ------------------------------------------------------------------ where the sticker is

    /// <summary>Is this point of the face on the body of the sticker?</summary>
    public bool HasBodyAt(Vector2 facePoint)
    {
        // from the face to the sticker's own picture: undo the position, the turn and the size
        Vector2 local = Rotate(facePoint - FacePosition, -angle) / scale;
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
        for (int y = 0; y < Grid; y++)
        {
            for (int x = 0; x < Grid; x++)
            {
                float u = (x + 0.5f) / Grid;
                float v = (y + 0.5f) / Grid;
                if (AlphaAt(u, v) >= BodyAlpha)
                {
                    bodyPoints.Add(FacePosition + PicturePoint(u, v));
                }
            }
        }
    }

    // a point of the picture (u, v from 0 to 1) on the face, measured from the middle of the sticker
    private Vector2 PicturePoint(float u, float v)
    {
        return Rotate((pictureMin + new Vector2(u * pictureSize.x, v * pictureSize.y)) * scale, angle);
    }

    private static Vector2 Rotate(Vector2 p, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(r);
        float sin = Mathf.Sin(r);
        return new Vector2(p.x * cos - p.y * sin, p.x * sin + p.y * cos);
    }

    // ------------------------------------------------------------------ the bendable mesh

    private void BuildMesh(Material material)
    {
        int n = Cells + 1;
        flat = new Vector3[n * n];
        bent = new Vector3[n * n];
        colours = new Color[n * n];
        Vector2[] uv = new Vector2[n * n];
        Rect rect = sprite.textureRect;
        Texture texture = sprite.texture;
        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float u = x / (float)Cells;
                float v = y / (float)Cells;
                Vector2 p = PicturePoint(u, v);
                int i = y * n + x;
                flat[i] = new Vector3(p.x, p.y, 0f);
                uv[i] = new Vector2((rect.x + u * rect.width) / texture.width, (rect.y + v * rect.height) / texture.height);
                colours[i] = Color.white;
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
        }
        triangles = new int[Cells * Cells * 6];
        quadHeight = new float[Cells * Cells];
        quadOrder = new int[Cells * Cells];
        for (int q = 0; q < quadOrder.Length; q++)
        {
            quadOrder[q] = q;
        }
        mesh = new Mesh { name = StickerId };
        mesh.MarkDynamic();
        mesh.vertices = flat;
        mesh.uv = uv;
        mesh.colors = colours;
        WriteTriangles();
        mesh.RecalculateBounds();

        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = gameObject.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.sortingOrder = Order;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        hitArea = gameObject.AddComponent<BoxCollider>();
        hitArea.center = (min + max) * 0.5f;
        hitArea.size = new Vector3(max.x - min.x, max.y - min.y, 0.01f);
    }

    // the little squares in quadOrder, each one as two triangles that look out of the box
    private void WriteTriangles()
    {
        int n = Cells + 1;
        int t = 0;
        foreach (int q in quadOrder)
        {
            int bottomLeft = (q / Cells) * n + q % Cells;
            int topLeft = bottomLeft + n;
            triangles[t++] = bottomLeft;
            triangles[t++] = topLeft;
            triangles[t++] = topLeft + 1;
            triangles[t++] = bottomLeft;
            triangles[t++] = topLeft + 1;
            triangles[t++] = bottomLeft + 1;
        }
        mesh.triangles = triangles;
    }

    /// <summary>
    /// Bends the sticker: the edge at the back (seen from the pull direction) lifts, rolls over a
    /// little round bend and stands up over the rest of the sticker, showing its white back.
    /// </summary>
    private void Bend()
    {
        Vector2 d = peelDirection;
        float start = float.MaxValue;
        float end = float.MinValue;
        foreach (Vector2 p in bodyPoints)
        {
            float s = Vector2.Dot(p - FacePosition, d);
            start = Mathf.Min(start, s);
            end = Mathf.Max(end, s);
        }
        float fold = start + PeelAmount * (end - start);   // the line where the sticker bends
        float lifted = fold - start;
        // how far the peeled part reaches over the sticker; its soft shadow goes that far
        float shadowReach = Mathf.Max(0f, lifted - liftAngle * curl) * -Mathf.Cos(liftAngle) + 0.03f;

        int n = Cells + 1;
        for (int i = 0; i < flat.Length; i++)
        {
            Vector2 p = flat[i];
            float s = Vector2.Dot(p, d);
            Vector2 side = p - d * s;          // the part of the point along the bend line
            float behind = fold - s;           // how far behind the bend line the point is
            float along = s;
            float height = 0f;
            float light = 1f;
            if (PeelAmount > 0f && behind > 0f)
            {
                float a = behind / curl;
                if (a <= liftAngle)
                {
                    // on the round bend
                    along = fold - curl * Mathf.Sin(a);
                    height = curl * (1f - Mathf.Cos(a));
                    light = 1f - 0.3f * Mathf.Abs(Mathf.Sin(a));
                }
                else
                {
                    // after the bend the peeled part goes on straight, up and over the sticker
                    float straight = behind - liftAngle * curl;
                    along = fold - curl * Mathf.Sin(liftAngle) - straight * Mathf.Cos(liftAngle);
                    height = curl * (1f - Mathf.Cos(liftAngle)) + straight * Mathf.Sin(liftAngle);
                    light = 0.9f;
                }
            }
            else if (PeelAmount > 0f && -behind < shadowReach)
            {
                light = 1f - 0.3f * (1f + behind / shadowReach);   // a soft shadow under the peeled part
            }
            Vector2 q = side + d * along;
            bent[i] = new Vector3(q.x, q.y, -height);   // -z is out of the box
            colours[i] = new Color(tint.r * light, tint.g * light, tint.b * light, tint.a);
        }

        // draw the lifted squares last, so the rolled part is drawn over the part that is still stuck
        for (int q = 0; q < quadHeight.Length; q++)
        {
            int bottomLeft = (q / Cells) * n + q % Cells;
            quadHeight[q] = -(bent[bottomLeft].z + bent[bottomLeft + 1].z + bent[bottomLeft + n].z + bent[bottomLeft + n + 1].z);
            quadOrder[q] = q;
        }
        System.Array.Sort(quadHeight, quadOrder);
        mesh.vertices = bent;
        mesh.colors = colours;
        WriteTriangles();
        mesh.RecalculateBounds();
    }

    private void SetPeel(float amount)
    {
        PeelAmount = Mathf.Clamp01(amount);
        Bend();
    }

    private void SetCurl(float radius)
    {
        curl = radius;
        Bend();
    }

    private void SetLiftAngle(float radians)
    {
        liftAngle = radians;
        Bend();
    }

    // ------------------------------------------------------------------ peeling

    /// <summary>The player pulls the sticker: pull is from where it was grabbed to the mouse, on the face.</summary>
    public void Pull(Vector2 pull)
    {
        if (Peeled)
        {
            return;
        }
        DOTween.Kill(this);
        meshRenderer.sortingOrder = 500 + Order;   // over its neighbours while it is peeled
        if (pull.sqrMagnitude < 0.0004f)
        {
            SetPeel(0f);   // back where it was grabbed: flat again
            return;
        }
        // turn the pull direction smoothly, so the bend does not jump around
        Vector2 direction = PeelAmount > 0.02f ? Vector2.Lerp(peelDirection, pull.normalized, 0.35f) : pull.normalized;
        if (direction.sqrMagnitude > 0.0001f)
        {
            peelDirection = direction.normalized;
        }
        SetPeel(pull.magnitude * PullToPeel / BodyLength(peelDirection));
    }

    /// <summary>The player let go too early: the sticker sticks back on the box.</summary>
    public void LetGo()
    {
        if (Peeled)
        {
            return;
        }
        DOTween.Kill(this);
        DOTween.To(() => PeelAmount, SetPeel, 0f, 0.25f).SetEase(Ease.OutQuad).SetTarget(this).SetLink(gameObject)
            .OnComplete(() => meshRenderer.sortingOrder = Order);
    }

    private float BodyLength(Vector2 direction)
    {
        float start = float.MaxValue;
        float end = float.MinValue;
        foreach (Vector2 p in bodyPoints)
        {
            float s = Vector2.Dot(p - FacePosition, direction);
            start = Mathf.Min(start, s);
            end = Mathf.Max(end, s);
        }
        return Mathf.Max(0.05f, end - start);
    }

    /// <summary>A click peels the sticker from the side where it was clicked.</summary>
    public void AimFrom(Vector2 facePoint)
    {
        Vector2 toMiddle = FacePosition - facePoint;
        if (toMiddle.sqrMagnitude > 0.0009f)
        {
            peelDirection = toMiddle.normalized;
        }
    }

    /// <summary>
    /// The sticker peels all the way off the box (it goes on by itself when you let go), then it
    /// comes free and flies to the sticker bar, getting smaller. Every peel flies in another way
    /// than the one before: spinning, flipping over, fluttering like a leaf, or rolled up like a scroll.
    /// </summary>
    public void PlayPeel(Vector3 target, float duration)
    {
        Peeled = true;
        hitArea.enabled = false;
        DOTween.Kill(this);
        meshRenderer.sortingOrder = 1000 + Order;
        Sequence fly = DOTween.Sequence().SetTarget(this).SetLink(gameObject);
        float time = 0f;
        if (PeelAmount < 0.999f)
        {
            // the rest of the peel, until the whole sticker is off the box
            float rest = 0.15f + 0.35f * (1f - PeelAmount);
            fly.Append(DOTween.To(() => PeelAmount, SetPeel, 1f, rest).SetEase(Ease.InOutSine));
            time += rest;
        }

        int style = Random.Range(0, 4);
        if (style == lastStyle)
        {
            style = (style + 1) % 4;
        }
        lastStyle = style;
        if ((FlyStyle)style == FlyStyle.Roll)
        {
            // it rolls up into a little tube first
            fly.Append(DOTween.To(() => curl, SetCurl, 0.06f, 0.25f).SetEase(Ease.OutQuad))
               .Join(DOTween.To(() => liftAngle, SetLiftAngle, 6f, 0.25f).SetEase(Ease.OutQuad));
            time += 0.25f;
        }

        Vector3 lifted = transform.localPosition + new Vector3(0f, 0f, -0.2f);
        fly.Append(transform.DOLocalMove(lifted, 0.15f).SetEase(Ease.OutQuad))   // it comes free
           .Join(transform.DOScale(1.1f, 0.15f));
        time += 0.15f;
        switch ((FlyStyle)style)
        {
            case FlyStyle.Spin:
                fly.Append(transform.DOMove(target, duration).SetEase(Ease.InQuad))
                   .Join(transform.DOLocalRotate(new Vector3(0f, 0f, 360f), duration, RotateMode.LocalAxisAdd));
                break;
            case FlyStyle.Flip:
                // it turns over and over, like a coin
                fly.Append(transform.DOMove(target, duration).SetEase(Ease.InQuad))
                   .Join(transform.DOLocalRotate(new Vector3(360f, 0f, 0f), duration, RotateMode.LocalAxisAdd));
                break;
            case FlyStyle.Flutter:
                // it jumps up and swings from side to side, and gets a bit flatter, like a loose sheet
                fly.Append(transform.DOJump(target, 0.35f, 1, duration).SetEase(Ease.InOutQuad))
                   .Join(transform.DOPunchRotation(new Vector3(0f, 0f, 35f), duration, 5, 0.6f))
                   .Join(DOTween.To(() => PeelAmount, SetPeel, 0.4f, duration));
                break;
            default:
                // the little roll turns a bit on its way
                fly.Append(transform.DOMove(target, duration).SetEase(Ease.InQuad))
                   .Join(transform.DOLocalRotate(new Vector3(0f, 0f, 120f), duration, RotateMode.LocalAxisAdd));
                break;
        }
        fly.Join(transform.DOScale(0f, duration).SetEase(Ease.InQuad))
           .OnComplete(() => Destroy(gameObject));
        ArriveIn = time + duration;
    }

    /// <summary>The sticker was pulled while another one was on it: it lifts a tiny bit, shakes and flashes red.</summary>
    public void PlayRip()
    {
        if (Peeled)
        {
            return;
        }
        DOTween.Kill(this, true);
        meshRenderer.sortingOrder = Order;
        DOTween.Sequence().SetTarget(this).SetLink(gameObject)
            .Append(DOTween.To(() => PeelAmount, SetPeel, 0.12f, 0.08f))
            .Append(DOTween.To(() => PeelAmount, SetPeel, 0f, 0.2f).SetEase(Ease.OutBack))
            .Join(transform.DOPunchRotation(new Vector3(0f, 0f, 18f), 0.4f, 12, 0.6f))
            .Insert(0f, DOTween.To(() => tint, SetTint, new Color(1f, 0.55f, 0.55f), 0.12f).SetLoops(2, LoopType.Yoyo));
    }

    private void SetTint(Color colour)
    {
        tint = colour;
        Bend();
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
        if (mesh != null)
        {
            Destroy(mesh);
        }
    }
}
