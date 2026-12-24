using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// The ribbon with a bow that keeps the gift box closed at the start of a level.
/// The player pulls the bow: its loops get smaller and its ends get longer, like a real bow. When it
/// is pulled far enough it unties, the four bands of the ribbon open like a flower and fall down.
/// Everything is made of soft bands (small meshes), so the ribbon can bend.
/// </summary>
public class GiftRibbon : MonoBehaviour
{
    private const float BandWidth = 0.15f;
    private const float Top = 0.585f;       // a bit above the stickers on the lid
    private const float LidSide = 0.555f;   // a bit away from the lid
    private const float BoxSide = 0.535f;   // at the bottom edge of the box
    private const float BoxBottom = -0.53f;
    private const float Bulge = 0.022f;     // the ribbon is not glued on: it stands off the box a little
    private const int ArmPoints = 48;
    private const float ShadowWidth = 0.3f;
    private const int LoopPoints = 28;
    private const int EndPoints = 14;

    // one long band: a row of points with a width, drawn on both sides
    private class Band
    {
        public Mesh Mesh;
        public Vector3[] Points;
        public Vector3 Side;       // the direction of the width
        public float[] HalfWidth;
        public float Notch;        // how deep the V at the end of the band is
    }

    public bool Untying { get; private set; }      // the bow is pulled loose
    public bool Open { get; private set; }         // the ribbon is off the box
    public float PullAmount { get; private set; }  // 0 = a nice bow, 1 = untied

    private readonly List<Band> arms = new List<Band>();
    private readonly List<Vector3[]> armsClosed = new List<Vector3[]>();
    private readonly List<Vector3> armsOutward = new List<Vector3>();
    private readonly List<Band> loops = new List<Band>();
    private readonly List<Band> ends = new List<Band>();
    private readonly List<Mesh> shadowMeshes = new List<Mesh>();
    private Transform bow;
    private Transform knot;
    private Vector3 knotSize;
    private Collider bowArea;
    private Vector3 bowRight;     // the bow looks at the player at the start of the level
    private Vector3 bowFront;
    private Material material;
    private Material shadowMaterial;
    private Texture2D shadowTexture;

    /// <summary>Ties a ribbon around the box. yaw is how far the box is turned at the start.</summary>
    public static GiftRibbon Tie(Transform box, Material material, Material knotMaterial, float yaw)
    {
        GiftRibbon ribbon = new GameObject("Ribbon").AddComponent<GiftRibbon>();
        ribbon.transform.SetParent(box, false);
        ribbon.material = material;
        ribbon.Build(knotMaterial, yaw);
        return ribbon;
    }

    // ------------------------------------------------------------------ building

    private void Build(Material knotMaterial, float yaw)
    {
        MakeShadowMaterial();
        Vector3[] directions = { Vector3.back, Vector3.right, Vector3.forward, Vector3.left };
        for (int i = 0; i < directions.Length; i++)
        {
            // the two bands that cross lie a tiny bit above each other, so they never flicker
            float lift = i % 2 == 0 ? 0f : 0.004f;
            Vector3[] closed = ArmPath(directions[i], lift);
            Band arm = NewBand("Band" + i, transform, closed.Length, Vector3.Cross(Vector3.up, directions[i]));
            closed.CopyTo(arm.Points, 0);
            for (int p = 0; p < arm.HalfWidth.Length; p++)
            {
                arm.HalfWidth[p] = BandWidth * 0.5f;
            }
            Draw(arm);
            arms.Add(arm);
            BuildShadow(directions[i]);
            armsClosed.Add(closed);
            armsOutward.Add(directions[i]);
        }

        bow = new GameObject("Bow").transform;
        bow.SetParent(transform, false);
        bow.localPosition = new Vector3(0f, Top, 0f);
        Quaternion toPlayer = Quaternion.AngleAxis(-yaw, Vector3.up);
        bowRight = toPlayer * Vector3.right;
        bowFront = toPlayer * Vector3.back;
        for (int i = 0; i < 4; i++)
        {
            loops.Add(NewBand("Loop" + i, bow, LoopPoints, Vector3.Cross(Vector3.up, LoopDirection(i))));
        }
        for (int i = 0; i < 2; i++)
        {
            Band end = NewBand("End" + i, bow, EndPoints, Vector3.Cross(Vector3.up, EndDirection(i)));
            end.Notch = 0.05f;
            ends.Add(end);
        }
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Knot";
        Collider ballArea = ball.GetComponent<Collider>();
        ballArea.enabled = false;
        ball.GetComponent<MeshRenderer>().sharedMaterial = knotMaterial;
        knot = ball.transform;
        knot.SetParent(bow, false);
        knot.localPosition = new Vector3(0f, 0.055f, 0f);
        knot.localRotation = toPlayer;
        knotSize = new Vector3(0.15f, 0.12f, 0.15f);
        knot.localScale = knotSize;

        BoxCollider area = bow.gameObject.AddComponent<BoxCollider>();
        area.center = new Vector3(0f, 0.13f, 0f);
        area.size = new Vector3(0.8f, 0.3f, 0.8f);
        bowArea = area;
        SetPull(0f);

        // the bow breathes a little, so you see that you can touch it
        bow.DOScale(1.07f, 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(bow.gameObject);
    }

    // From the middle of the lid, over its edge and straight down to the bottom of the box. The band is
    // pulled tight from edge to edge, so it does not follow the step under the lid.
    private static Vector3[] ArmPath(Vector3 outward, float lift)
    {
        List<Vector2> line = new List<Vector2>();
        const float round = 0.035f;
        for (int i = 0; i <= 12; i++)
        {
            float a = i / 12f;
            line.Add(new Vector2(a * (LidSide - round), Top + lift + Bulge * Mathf.Sin(a * Mathf.PI)));
        }
        AddCorner(line, new Vector2(LidSide - round, Top + lift - round), round, 90f, 0f);
        for (int i = 1; i <= 18; i++)
        {
            float a = i / 18f;
            line.Add(new Vector2(Mathf.Lerp(LidSide, BoxSide, a) + Bulge * Mathf.Sin(a * Mathf.PI),
                                 Mathf.Lerp(Top + lift - round, BoxBottom - lift + round, a)));
        }
        AddCorner(line, new Vector2(BoxSide - round, BoxBottom - lift + round), round, 0f, -90f);
        for (int i = 1; line.Count < ArmPoints; i++)
        {
            line.Add(new Vector2((BoxSide - round) * (1f - i / 6f), BoxBottom - lift));
        }
        Vector3[] path = new Vector3[line.Count];
        for (int i = 0; i < path.Length; i++)
        {
            path[i] = outward * line[i].x + Vector3.up * line[i].y;
        }
        return path;
    }

    private static void AddCorner(List<Vector2> line, Vector2 middle, float radius, float from, float to)
    {
        for (int i = 1; i <= 5; i++)
        {
            float a = Mathf.Lerp(from, to, i / 5f) * Mathf.Deg2Rad;
            line.Add(middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
        }
    }

    // a soft dark band on the box, under every band of the ribbon
    private void MakeShadowMaterial()
    {
        shadowTexture = new Texture2D(32, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 32; x++)
        {
            float edge = 1f - Mathf.Abs((x + 0.5f) / 16f - 1f);
            shadowTexture.SetPixel(x, 0, new Color(0.1f, 0.08f, 0.2f, 0.5f * Mathf.SmoothStep(0f, 1f, edge * 1.6f)));
        }
        shadowTexture.Apply();
        shadowMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = shadowTexture };
    }

    private void BuildShadow(Vector3 outward)
    {
        // it lies on the box itself, so it does follow the step under the lid
        Vector2[] corners =
        {
            new Vector2(0f, 0.575f), new Vector2(0.5325f, 0.575f), new Vector2(0.5325f, 0.3375f),
            new Vector2(0.513f, 0.3375f), new Vector2(0.513f, -0.505f),
        };
        // the light comes from above, so the shadow is a bit next to the ribbon
        Vector3 side = Vector3.Cross(Vector3.up, outward);
        Vector3[] vertices = new Vector3[corners.Length * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        Color[] colours = new Color[vertices.Length];
        int[] triangles = new int[(corners.Length - 1) * 6];
        int t = 0;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 middle = outward * corners[i].x + Vector3.up * corners[i].y + side * 0.02f;
            for (int k = 0; k < 2; k++)
            {
                vertices[i * 2 + k] = middle + side * (ShadowWidth * (k - 0.5f));
                uv[i * 2 + k] = new Vector2(k, 0.5f);
                colours[i * 2 + k] = Color.white;
            }
            if (i < corners.Length - 1)
            {
                t = Square(triangles, t, i * 2, i * 2 + 1, i * 2 + 3, i * 2 + 2);
            }
        }
        Mesh mesh = new Mesh { name = "RibbonShadow", vertices = vertices, uv = uv, colors = colours, triangles = triangles };
        mesh.RecalculateBounds();
        GameObject part = new GameObject("RibbonShadow");
        part.transform.SetParent(transform, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer shadow = part.AddComponent<MeshRenderer>();
        shadow.sharedMaterial = shadowMaterial;
        shadow.sortingOrder = 100;   // over the stickers
        shadow.shadowCastingMode = ShadowCastingMode.Off;
        shadowMeshes.Add(mesh);
    }

    // two big loops to the left and the right, two smaller ones behind them
    private Vector3 LoopDirection(int i)
    {
        float side = i % 2 == 0 ? 1f : -1f;
        return i < 2 ? (bowRight * side + bowFront * 0.12f).normalized : (bowRight * side * 0.75f - bowFront * 0.66f).normalized;
    }

    private Vector3 EndDirection(int i)
    {
        return (bowFront + bowRight * (i == 0 ? 0.62f : -0.62f)).normalized;
    }

    private Band NewBand(string bandName, Transform parent, int count, Vector3 side)
    {
        GameObject part = new GameObject(bandName);
        part.transform.SetParent(parent, false);
        Band band = new Band
        {
            Mesh = new Mesh { name = bandName },
            Points = new Vector3[count],
            HalfWidth = new float[count],
            Side = side.normalized,
        };
        band.Mesh.MarkDynamic();
        part.AddComponent<MeshFilter>().sharedMesh = band.Mesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;

        // three points across the band, for the front and again for the back
        Vector2[] uv = new Vector2[count * 6];
        int[] triangles = new int[(count - 1) * 24];
        int t = 0;
        for (int i = 0; i < count; i++)
        {
            for (int k = 0; k < 6; k++)
            {
                uv[i * 6 + k] = new Vector2((k % 3) * 0.5f, i / (float)(count - 1));
            }
            if (i == count - 1)
            {
                break;
            }
            for (int k = 0; k < 2; k++)
            {
                int a = i * 6 + k;
                int b = a + 6;
                t = Square(triangles, t, a, b, b + 1, a + 1);
                a += 3;
                b += 3;
                t = Square(triangles, t, a, a + 1, b + 1, b);
            }
        }
        band.Mesh.vertices = new Vector3[count * 6];
        band.Mesh.uv = uv;
        band.Mesh.triangles = triangles;
        return band;
    }

    private static int Square(int[] triangles, int t, int a, int b, int c, int d)
    {
        triangles[t++] = a;
        triangles[t++] = b;
        triangles[t++] = c;
        triangles[t++] = a;
        triangles[t++] = c;
        triangles[t++] = d;
        return t;
    }

    // puts the points of a band into its mesh
    private static void Draw(Band band)
    {
        int count = band.Points.Length;
        Vector3[] vertices = new Vector3[count * 6];
        Vector3[] normals = new Vector3[count * 6];
        for (int i = 0; i < count; i++)
        {
            Vector3 along = (band.Points[Mathf.Min(i + 1, count - 1)] - band.Points[Mathf.Max(i - 1, 0)]).normalized;
            Vector3 normal = Vector3.Cross(along, band.Side).normalized;
            Vector3 half = band.Side * band.HalfWidth[i];
            Vector3 middle = band.Points[i];
            if (i == count - 1)
            {
                middle -= along * band.Notch;   // the V at the end
            }
            for (int k = 0; k < 6; k += 3)
            {
                vertices[i * 6 + k] = band.Points[i] - half;
                vertices[i * 6 + k + 1] = middle;
                vertices[i * 6 + k + 2] = band.Points[i] + half;
                // the normals look up a bit, so the yellow stays bright on the dark side of the box too
                Vector3 n = ((k == 0 ? normal : -normal) + Vector3.up * 0.9f).normalized;
                normals[i * 6 + k] = normals[i * 6 + k + 1] = normals[i * 6 + k + 2] = n;
            }
        }
        band.Mesh.vertices = vertices;
        band.Mesh.normals = normals;
        band.Mesh.RecalculateBounds();
    }

    // ------------------------------------------------------------------ the bow

    /// <summary>Is the bow under the mouse?</summary>
    public bool BowAt(Ray ray)
    {
        Physics.SyncTransforms();   // the box may have turned since the last physics step
        return !Untying && Physics.Raycast(ray, out RaycastHit hit, 100f) && hit.collider == bowArea;
    }

    /// <summary>The player pulls the bow: 0 = not pulled, 1 = pulled loose.</summary>
    public void Pull(float amount)
    {
        if (!Untying)
        {
            DOTween.Kill(this);
            SetPull(amount);
        }
    }

    /// <summary>The player let go too early: the bow jumps back.</summary>
    public void LetGo()
    {
        if (!Untying)
        {
            DOTween.Kill(this);
            DOTween.To(() => PullAmount, SetPull, 0f, 0.35f).SetEase(Ease.OutBack).SetTarget(this).SetLink(gameObject);
        }
    }

    /// <summary>A little wiggle that says: open me first!</summary>
    public void Wiggle()
    {
        if (!Untying)
        {
            bow.DOComplete();
            bow.localRotation = Quaternion.identity;
            bow.DOPunchRotation(new Vector3(0f, 22f, 0f), 0.5f, 8, 0.6f).SetLink(bow.gameObject);
        }
    }

    // bends the loops and the ends of the bow
    private void SetPull(float amount)
    {
        PullAmount = Mathf.Clamp(amount, -0.15f, 1f);
        float size = 1f - 0.9f * PullAmount;
        for (int i = 0; i < loops.Count; i++)
        {
            bool big = i < 2;
            float length = (big ? 0.40f : 0.30f) * size;
            float height = (big ? 0.15f : 0.13f) * size;
            float rise = big ? 0.32f : 0.75f;
            Vector3 outward = LoopDirection(i);
            Band loop = loops[i];
            for (int p = 0; p < LoopPoints; p++)
            {
                // out over the top and back under it, like a drop
                float a = p / (float)(LoopPoints - 1) * Mathf.PI;
                float far = Mathf.Sin(a);
                float reach = length * far;
                loop.Points[p] = outward * reach + Vector3.up * (0.055f + rise * reach + height * Mathf.Sin(2f * a) * far);
                loop.HalfWidth[p] = Mathf.Lerp(0.03f, big ? 0.1f : 0.08f, far);
            }
            Draw(loop);
        }
        for (int i = 0; i < ends.Count; i++)
        {
            float length = 0.44f + 0.4f * PullAmount;
            Vector3 outward = EndDirection(i);
            Band end = ends[i];
            for (int p = 0; p < EndPoints; p++)
            {
                float a = p / (float)(EndPoints - 1);
                float wave = 0.05f * (1f - a) + 0.035f * Mathf.Sin(a * 7f) * a * (1f - 0.7f * PullAmount) + 0.03f * a;
                end.Points[p] = outward * (length * a) + Vector3.up * wave;
                end.HalfWidth[p] = Mathf.Lerp(0.03f, 0.065f, Mathf.Min(1f, a * 2f));
            }
            Draw(end);
        }
        if (knot != null)
        {
            knot.localScale = knotSize * (1f - 0.35f * PullAmount);
        }
    }

    // ------------------------------------------------------------------ untying

    /// <summary>The bow comes loose and the ribbon falls off the box.</summary>
    public void Untie()
    {
        if (Untying)
        {
            return;
        }
        Untying = true;
        bowArea.enabled = false;
        DOTween.Kill(this);
        bow.DOKill();
        float rest = 0.12f + 0.2f * (1f - PullAmount);
        Sequence untie = DOTween.Sequence().SetTarget(this).SetLink(gameObject);
        untie.Append(DOTween.To(() => PullAmount, SetPull, 1f, rest).SetEase(Ease.InQuad))
             .Append(bow.DOScale(0f, 0.15f).SetEase(Ease.InBack))
             .Insert(rest, DOVirtual.Float(0f, 1f, 0.75f, OpenArms).SetEase(Ease.OutSine))
             // it falls down on the screen, however the box is turned
             .Insert(rest + 0.5f, transform.DOMove(transform.position + Vector3.down * 3.4f, 0.6f).SetEase(Ease.InQuad))
             .InsertCallback(rest + 0.6f, () => Open = true)
             .OnComplete(() => Destroy(gameObject));
    }

    // the bands leave the box from the lid to the bottom, like the petals of a flower
    private void OpenArms(float time)
    {
        shadowMaterial.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - time * 3f));
        for (int i = 0; i < arms.Count; i++)
        {
            Vector3[] closed = armsClosed[i];
            Vector3 outward = armsOutward[i];
            for (int p = 0; p < closed.Length; p++)
            {
                float a = p / (float)(closed.Length - 1);   // 0 = the middle of the lid, 1 = the bottom
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time * 1.7f - a * 0.7f));
                float wave = 0.07f * Mathf.Sin(a * 9f + time * 5f);
                Vector3 open = outward * (1.2f - 0.6f * a + wave) + Vector3.up * (0.7f - 1.55f * a);
                Vector3 jump = Vector3.up * (0.35f * Mathf.Sin(k * Mathf.PI) * (1f - a));
                arms[i].Points[p] = Vector3.Lerp(closed[p], open, k) + jump;
            }
            Draw(arms[i]);
        }
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
        foreach (List<Band> bands in new[] { arms, loops, ends })
        {
            foreach (Band band in bands)
            {
                Destroy(band.Mesh);
            }
        }
        foreach (Mesh mesh in shadowMeshes)
        {
            Destroy(mesh);
        }
        Destroy(shadowMaterial);
        Destroy(shadowTexture);
    }
}
