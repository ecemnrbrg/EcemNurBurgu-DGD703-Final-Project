using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows a UI image from left to right with a soft edge (no hard line).
/// The image is cut into thin strips and every strip gets its own transparency.
/// Progress 0 = hidden, 1 = fully shown.
/// </summary>
[RequireComponent(typeof(Graphic))]
public class UISoftWipe : BaseMeshEffect
{
    [SerializeField, Range(0f, 1f)] private float progress = 1f;
    [SerializeField, Range(0.05f, 1f)] private float softness = 0.45f;   // how wide the soft edge is (part of the width)
    [SerializeField] private int strips = 48;

    private readonly System.Collections.Generic.List<UIVertex> source = new System.Collections.Generic.List<UIVertex>();

    public float Progress
    {
        get => progress;
        set
        {
            progress = Mathf.Clamp01(value);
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
        if (progress <= 0f)
        {
            return;
        }

        int count = Mathf.Max(2, strips);
        for (int i = 0; i <= count; i++)
        {
            float t = (float)i / count;
            // the edge moves from left of the image to right of it, so 0 and 1 are fully hidden / shown
            float a = Mathf.Clamp01((progress * (1f + softness) - t) / softness);
            a = a * a * (3f - 2f * a);   // smooth
            Color32 c = colour;
            c.a = (byte)(colour.a * a);
            float x = Mathf.Lerp(min.x, max.x, t);
            float u = Mathf.Lerp(uvMin.x, uvMax.x, t);
            vh.AddVert(new Vector3(x, min.y), c, new Vector4(u, uvMin.y, 0f, 0f));
            vh.AddVert(new Vector3(x, max.y), c, new Vector4(u, uvMax.y, 0f, 0f));
            if (i > 0)
            {
                int s = (i - 1) * 2;
                vh.AddTriangle(s, s + 1, s + 3);
                vh.AddTriangle(s, s + 3, s + 2);
            }
        }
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
