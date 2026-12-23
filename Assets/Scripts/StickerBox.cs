using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Builds the gift box of a level with its stickers, and handles the input: drag a sticker to peel
/// it (a click works too), drag anywhere else (or with the right button) to turn the box.
/// A / D and W / S (or the arrow keys) turn the box too.
/// A sticker can only be peeled when no other sticker lies on it; pulling a covered one rips it.
/// The stickers read their own pictures for this, so the rule follows exactly what you see.
/// </summary>
public class StickerBox : MonoBehaviour
{
    [Serializable]
    public class StickerType
    {
        public string id;      // the name used by the Sticker Book
        public Sprite sprite;
    }

    [SerializeField] private Camera viewCamera;
    [SerializeField] private Shader litShader;
    [SerializeField] private Texture2D bodyTexture;
    [SerializeField] private Texture2D lidTexture;
    [SerializeField] private Color lidColour = new Color(0.95f, 0.29f, 0.36f);
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Sprite groundShadowSprite;
    [SerializeField] private StickerType[] stickerTypes;
    [SerializeField] private RectTransform peelTarget;    // the stickers fly to this HUD element
    [SerializeField] private int stickersPerFace = 6;
    [SerializeField] private int seed = 24;
    [SerializeField] private float dragToPeel = 18f;      // pixels
    [SerializeField] private float turnSpeed = 0.35f;     // degrees per pixel of mouse drag
    [SerializeField] private float keyTurnSpeed = 120f;   // degrees per second with the keys
    [SerializeField] private float startYaw = 35f;
    [SerializeField] private float startPitch = -8f;

    public event Action<StickerPiece> Peeled;
    public event Action<StickerPiece> Ripped;
    public bool InputEnabled { get; set; } = true;
    public int Total { get; private set; }

    // the four sides (below the lid) and the top of the lid
    private static readonly Vector3[] FaceCentres =
    {
        new Vector3(0f, -0.08f, -0.5f), new Vector3(0.5f, -0.08f, 0f), new Vector3(0f, -0.08f, 0.5f),
        new Vector3(-0.5f, -0.08f, 0f), new Vector3(0f, 0.5625f, 0f),
    };
    private static readonly Vector3[] FaceNormals = { Vector3.back, Vector3.right, Vector3.forward, Vector3.left, Vector3.up };

    // six places on a face, in two rows: stickers next to each other (or above each other) overlap,
    // so it matters which one is on top
    private static readonly Vector2[] Places =
    {
        new Vector2(-0.22f, 0.14f), new Vector2(0f, 0.14f), new Vector2(0.22f, 0.14f),
        new Vector2(-0.22f, -0.14f), new Vector2(0f, -0.14f), new Vector2(0.22f, -0.14f),
    };
    private const float CoverShare = 0.03f;   // 3% of a sticker under another one = covered

    private readonly List<StickerPiece> pieces = new List<StickerPiece>();
    private Transform boxRoot;
    private StickerPiece pressed;
    private Vector2 pressPosition;
    private Vector2 lastPointer;
    private bool turning;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        yaw = startYaw;
        pitch = startPitch;
        Build();
    }

    private void Update()
    {
        TurnWithKeys();
        Mouse mouse = Mouse.current;
        if (mouse == null || viewCamera == null)
        {
            return;
        }
        Vector2 pointer = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            pressed = null;
            turning = false;
            if (InputEnabled && !PointerOverUI())
            {
                pressed = StickerAt(pointer);
                turning = pressed == null;
                pressPosition = pointer;
            }
        }
        else if (mouse.leftButton.isPressed)
        {
            if (!InputEnabled)
            {
                pressed = null;
                turning = false;
            }
            if (pressed != null && (pointer - pressPosition).sqrMagnitude > dragToPeel * dragToPeel)
            {
                TryPeel(pressed);
                pressed = null;
            }
            else if (turning)
            {
                Turn(pointer - lastPointer);
            }
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        {
            // a simple click on a sticker peels it too
            if (pressed != null && InputEnabled && StickerAt(pointer) == pressed)
            {
                TryPeel(pressed);
            }
            pressed = null;
            turning = false;
        }

        if (InputEnabled && mouse.rightButton.isPressed && !mouse.rightButton.wasPressedThisFrame)
        {
            Turn(pointer - lastPointer);
        }
        lastPointer = pointer;
    }

    // ------------------------------------------------------------------ building

    private void Build()
    {
        boxRoot = new GameObject("GiftBox").transform;
        boxRoot.SetParent(transform, false);
        Shader shader = litShader != null ? litShader : Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");   // never a pink box, even without URP Lit
        }
        Part("Body", PrimitiveType.Cube, Vector3.zero, Vector3.zero, Vector3.one, MakeMaterial(shader, bodyTexture, Color.white));
        Part("LidRim", PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), Vector3.zero, new Vector3(1.06f, 0.22f, 1.06f),
             MakeMaterial(shader, null, lidColour));
        // the dotted top of the lid is a flat quad lying on the rim, so its pattern never shows on the edges
        Part("LidTop", PrimitiveType.Quad, new Vector3(0f, 0.5615f, 0f), new Vector3(90f, 0f, 0f), new Vector3(1.06f, 1.06f, 1f),
             MakeMaterial(shader, lidTexture, Color.white));
        ApplyRotation();
        BuildBackground();
        BuildStickers();
    }

    private static Material MakeMaterial(Shader shader, Texture2D texture, Color colour)
    {
        Material material = new Material(shader);
        if (texture != null)
        {
            material.mainTexture = texture;   // _BaseMap in URP Lit
        }
        material.color = colour;              // _BaseColor in URP Lit
        material.SetFloat("_Smoothness", 0.2f);
        return material;
    }

    private void Part(string partName, PrimitiveType shape, Vector3 position, Vector3 rotation, Vector3 size, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = partName;
        part.transform.SetParent(boxRoot, false);
        part.transform.localPosition = position;
        part.transform.localRotation = Quaternion.Euler(rotation);
        part.transform.localScale = size;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private void BuildBackground()
    {
        if (viewCamera != null && backgroundSprite != null)
        {
            // a soft colour gradient far behind the box that always fills the screen
            SpriteRenderer background = new GameObject("Background").AddComponent<SpriteRenderer>();
            background.sprite = backgroundSprite;
            background.sortingOrder = -100;
            Transform t = background.transform;
            t.SetParent(viewCamera.transform, false);
            float distance = 30f;
            t.localPosition = new Vector3(0f, 0f, distance);
            float height = 2f * distance * Mathf.Tan(viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float width = height * viewCamera.aspect;
            Vector2 size = PictureSize(backgroundSprite);
            t.localScale = Vector3.one * (Mathf.Max(width / size.x, height / size.y) * 1.1f);
        }
        if (groundShadowSprite != null)
        {
            // a soft shadow under the floating box
            SpriteRenderer shadow = new GameObject("GroundShadow").AddComponent<SpriteRenderer>();
            shadow.sprite = groundShadowSprite;
            shadow.color = new Color(0.17f, 0.15f, 0.31f, 0.3f);
            shadow.sortingOrder = -50;
            Transform t = shadow.transform;
            t.SetParent(transform, false);
            t.localPosition = new Vector3(0f, -0.9f, 0f);
            t.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Vector2 size = PictureSize(groundShadowSprite);
            t.localScale = new Vector3(1.6f / size.x, 1.6f / size.y, 1f);
        }
    }

    // the size of a whole sprite picture in world units
    private static Vector2 PictureSize(Sprite picture)
    {
        return picture.rect.size / picture.pixelsPerUnit;
    }

    private void BuildStickers()
    {
        System.Random random = new System.Random(seed);
        int typeIndex = 0;
        for (int face = 0; face < FaceCentres.Length; face++)
        {
            Transform anchor = new GameObject("Face" + face).transform;
            anchor.SetParent(boxRoot, false);
            anchor.localPosition = FaceCentres[face];
            Vector3 up = face == 4 ? Vector3.forward : Vector3.up;
            anchor.localRotation = Quaternion.LookRotation(-FaceNormals[face], up);

            int count = Mathf.Min(stickersPerFace, Places.Length);
            int[] order = Shuffle(count, random);
            for (int i = 0; i < count; i++)
            {
                StickerType type = stickerTypes[typeIndex % stickerTypes.Length];
                typeIndex++;
                Vector2 place = Places[i] + new Vector2(Range(random, -0.012f, 0.012f), Range(random, -0.012f, 0.012f));
                float size = Range(random, 0.48f, 0.52f);
                float angle = Range(random, -12f, 12f);
                StickerPiece piece = new GameObject(type.id).AddComponent<StickerPiece>();
                piece.transform.SetParent(anchor, false);
                piece.Setup(type.id, type.sprite, face, order[i], place, size, angle);
                pieces.Add(piece);
            }
        }
        Total = pieces.Count;
    }

    private static int[] Shuffle(int count, System.Random random)
    {
        int[] list = new int[count];
        for (int i = 0; i < count; i++)
        {
            list[i] = i;
        }
        for (int i = count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            int keep = list[i];
            list[i] = list[j];
            list[j] = keep;
        }
        return list;
    }

    private static float Range(System.Random random, float min, float max)
    {
        return min + (float)random.NextDouble() * (max - min);
    }

    // ------------------------------------------------------------------ playing

    private void TurnWithKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (!InputEnabled || keyboard == null)
        {
            return;
        }
        float left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f;
        float right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f;
        float up = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f;
        float down = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f;
        if (left == right && up == down)
        {
            return;
        }
        yaw += (left - right) * keyTurnSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch + (up - down) * keyTurnSpeed * 0.6f * Time.deltaTime, -55f, 25f);
        ApplyRotation();
    }

    private void Turn(Vector2 delta)
    {
        yaw -= delta.x * turnSpeed;
        pitch = Mathf.Clamp(pitch + delta.y * turnSpeed, -55f, 25f);
        ApplyRotation();
    }

    private void ApplyRotation()
    {
        boxRoot.localRotation = Quaternion.AngleAxis(pitch, Vector3.right) * Quaternion.AngleAxis(yaw, Vector3.up);
    }

    private static bool PointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    // The sticker under the mouse: the highest one in the pile, on a face that looks at the camera
    private StickerPiece StickerAt(Vector2 pointer)
    {
        Physics.SyncTransforms();   // the box may have turned since the last physics step
        Ray ray = viewCamera.ScreenPointToRay(pointer);
        StickerPiece best = null;
        foreach (RaycastHit hit in Physics.RaycastAll(ray, 100f))
        {
            StickerPiece piece = hit.collider.GetComponent<StickerPiece>();
            if (piece == null || piece.Peeled || Vector3.Dot(piece.Outward, ray.direction) >= 0f || !piece.Contains(hit.point))
            {
                continue;
            }
            if (best == null || piece.Order > best.Order)
            {
                best = piece;
            }
        }
        return best;
    }

    private void TryPeel(StickerPiece piece)
    {
        if (piece == null || piece.Peeled)
        {
            return;
        }
        if (IsCovered(piece))
        {
            piece.PlayRip();
            Ripped?.Invoke(piece);
            return;
        }
        piece.PlayPeel(PeelTargetPoint(), 0.5f);
        Peeled?.Invoke(piece);
    }

    /// <summary>Is another sticker lying on this one?</summary>
    public bool IsCovered(StickerPiece piece)
    {
        foreach (StickerPiece other in pieces)
        {
            if (other == null || other == piece || other.Peeled || other.Face != piece.Face || other.Order <= piece.Order)
            {
                continue;
            }
            float reach = other.Reach + piece.Reach;
            if ((other.FacePosition - piece.FacePosition).sqrMagnitude > reach * reach)
            {
                continue;   // too far away to touch
            }
            int needed = Mathf.Max(3, Mathf.CeilToInt(piece.BodyPoints.Count * CoverShare));
            int under = 0;
            foreach (Vector2 point in piece.BodyPoints)
            {
                if (other.HasBodyAt(point) && ++under >= needed)
                {
                    return true;
                }
            }
        }
        return false;
    }

    // A point in front of the camera, right where the HUD target is on the screen
    private Vector3 PeelTargetPoint()
    {
        Vector3 screen = peelTarget != null
            ? (Vector3)RectTransformUtility.WorldToScreenPoint(null, peelTarget.position)
            : new Vector3(Screen.width * 0.5f, Screen.height * 0.92f, 0f);
        screen.z = 2.5f;
        return viewCamera.ScreenToWorldPoint(screen);
    }
}
