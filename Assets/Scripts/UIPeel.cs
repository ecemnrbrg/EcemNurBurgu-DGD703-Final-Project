using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Peels a UI image like a sticker. The image is cut into a grid, and every point past the fold line
/// is rolled around a small tube and then laid flat upside down, so you see the white back of the sticker.
/// A soft shadow falls under the part that is lifted.
/// Amount 0 = flat on the page, 1 = peeled all the way off.
/// Needs the "Peel Party/UI Peel" material (it draws the back white and the shadow dark).
/// </summary>
[RequireComponent(typeof(Graphic))]
public class UIPeel : BaseMeshEffect
{
    [SerializeField, Range(0f, 1f)] private float amount;
    [SerializeField] private Vector2 corner = new Vector2(1f, -1f);   // where the peel starts: bottom right
    [SerializeField] private float radius = 28f;                      // the size of the roll
    [SerializeField] private Vector2 shadowOffset = new Vector2(10f, -14f);
    [SerializeField] private int columns = 32;
    [SerializeField] private int rows = 12;

    private struct Point
    {
        public Vector3 position;
        public Vector2 uv;
        public float height;   // 0 = on the page, 1 = up in the roll or flipped over
        public float back;     // 1 = we see the back of the sticker
        public float shade;
    }

    private struct Cell
    {
        public int index;
        public float height;
    }

    private readonly List<UIVertex> source = new List<UIVertex>();
    private readonly List<Cell> cells = new List<Cell>();
    private Point[] points = new Point[0];

    public float Amount
    {
        get => amount;
        set
        {
            amount = Mathf.Clamp01(value);
            if (graphic != null)
            {
                graphic.SetVerticesDirty();
            }
        }
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount < 4)
        {
            return;
        }
        vh.GetUIVertexStream(source);

        // the rectangle of the image and its texture coordinates
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        Vector2 uvMin = min;
        Vector2 uvMax = max;
        foreach (UIVertex v in source)
        {
            min = Vector2.Min(min, v.position);
            max = Vector2.Max(max, v.position);
            uvMin = Vector2.Min(uvMin, v.uv0);
            uvMax = Vector2.Max(uvMax, v.uv0);
        }
        Color32 colour = source[0].color;
        vh.Clear();

        Vector2 size = max - min;
        Vector2 centre = (min + max) * 0.5f;
        Vector2 dir = new Vector2(corner.x * size.x, corner.y * size.y).normalized;
        float half = 0.5f * (Mathf.Abs(dir.x) * size.x + Mathf.Abs(dir.y) * size.y);
        float roll = Mathf.PI * radius;
        float fold = half - amount * (2f * half + roll);   // moves from the corner past the other corner

        int cols = Mathf.Max(2, columns);
        int rws = Mathf.Max(2, rows);
        int count = (cols + 1) * (rws + 1);
        if (points.Length != count)
        {
            points = new Point[count];
        }
        for (int y = 0; y <= rws; y++)
        {
            for (int x = 0; x <= cols; x++)
            {
                Vector2 t = new Vector2((float)x / cols, (float)y / rws);
                Vector2 p = min + Vector2.Scale(t, size);
                float s = Vector2.Dot(p - centre, dir);
                Point point = new Point { uv = uvMin + Vector2.Scale(t, uvMax - uvMin), shade = 1f };
                float newS = s;
                if (s > fold)
                {
                    float arc = s - fold;
                    if (arc < roll)
                    {
                        float angle = arc / radius;
                        newS = fold + radius * Mathf.Sin(angle);
                        point.height = (1f - Mathf.Cos(angle)) * 0.5f;
                        point.back = angle > Mathf.PI * 0.5f ? 1f : 0f;
                        point.shade = point.back > 0.5f ? 0.82f + 0.18f * Mathf.Sin(angle) : 1f - 0.3f * Mathf.Sin(angle);
                    }
                    else
                    {
                        newS = fold - (arc - roll);
                        point.height = 1f;
                        point.back = 1f;
                        point.shade = 0.96f;
                    }
                }
                point.position = p + dir * (newS - s);
                points[y * (cols + 1) + x] = point;
            }
        }

        // draw the flat part first, then the lifted part from low to high
        cells.Clear();
        for (int y = 0; y < rws; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                int i = y * (cols + 1) + x;
                float h = (points[i].height + points[i + 1].height + points[i + cols + 1].height + points[i + cols + 2].height) * 0.25f;
                cells.Add(new Cell { index = i, height = h });
            }
        }
        cells.Sort((a, b) => a.height.CompareTo(b.height));

        // the shadow under the lifted part
        foreach (Cell cell in cells)
        {
            if (cell.height > 0.02f)
            {
                AddCell(vh, cell.index, cols, colour, true);
            }
        }
        foreach (Cell cell in cells)
        {
            AddCell(vh, cell.index, cols, colour, false);
        }
    }

    private void AddCell(VertexHelper vh, int i, int cols, Color32 colour, bool shadow)
    {
        int start = vh.currentVertCount;
        int[] corners = { i, i + cols + 1, i + cols + 2, i + 1 };
        foreach (int c in corners)
        {
            Point p = points[c];
            Color32 col = colour;
            Vector3 pos = p.position;
            float side;
            if (shadow)
            {
                pos += (Vector3)(shadowOffset * p.height);
                col.a = (byte)(colour.a * Mathf.Clamp01(p.height * 2f));
                side = 2f;
            }
            else
            {
                col.r = (byte)(colour.r * p.shade);
                col.g = (byte)(colour.g * p.shade);
                col.b = (byte)(colour.b * p.shade);
                side = p.back;
            }
            vh.AddVert(pos, col, new Vector4(p.uv.x, p.uv.y, 0f, 0f), new Vector4(side, 0f, 0f, 0f), Vector3.back, new Vector4(1f, 0f, 0f, -1f));
        }
        vh.AddTriangle(start, start + 1, start + 2);
        vh.AddTriangle(start, start + 2, start + 3);
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();
        if (graphic != null)
        {
            graphic.SetVerticesDirty();
        }
    }
#endif
}
