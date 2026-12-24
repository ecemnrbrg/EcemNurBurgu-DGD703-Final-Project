using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Builds the gift box of a level with its stickers, and handles the input:
/// - first pull the bow: the ribbon around the box unties and falls off (a click works too),
/// - pull a sticker with the mouse: it peels off like a real sticker, all the way (a click works too),
/// - drag next to the box (or with the right button) to turn it freely, A / D and W / S turn it too,
/// - the mouse wheel zooms in and out, R puts the box back to how it was at the start.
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
    [SerializeField] private Shader stickerShader;
    [SerializeField] private Texture2D bodyTexture;
    [SerializeField] private Texture2D lidTexture;
    [SerializeField] private Color bodyColour = new Color(0.11f, 0.71f, 0.56f);   // the box, when it has no texture
    [SerializeField] private Color lidColour = new Color(0.95f, 0.29f, 0.36f);
    [SerializeField] private Texture2D ribbonTexture;     // empty = no ribbon around the box
    [SerializeField] private Color knotColour = new Color(1f, 0.73f, 0.16f);
    [SerializeField] private float pullToUntie = 170f;    // pixels you pull the bow until it comes loose
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Sprite groundShadowSprite;
    [SerializeField] private StickerType[] stickerTypes;
    [SerializeField] private RectTransform peelTarget;    // the stickers fly to this HUD element
    [SerializeField] private int stickersPerFace = 6;
    [SerializeField] private int seed = 24;
    [SerializeField] private float dragToPeel = 12f;      // pixels before a pull counts
    [SerializeField] private float peelOffAt = 1f;        // pulled this far, the sticker is all off the box
    [SerializeField] private float finishPeelAt = 0.35f;  // let go after this much, and it peels the rest by itself
    [SerializeField] private float turnSpeed = 0.35f;     // degrees per pixel of mouse drag
    [SerializeField] private float keyTurnSpeed = 120f;   // degrees per second with the keys
    [SerializeField] private float startYaw = 35f;
    [SerializeField] private float startPitch = -8f;
    [SerializeField] private float minDistance = 3f;      // the closest the camera can zoom in
    [SerializeField] private float maxDistance = 8.5f;    // the furthest the camera can zoom out

    public event Action<StickerPiece> Peeled;
    public event Action<StickerPiece> Ripped;
    public event Action Untied;                           // the bow came loose
    public bool InputEnabled { get; set; } = true;
    public bool Tied => ribbon != null && !ribbon.Open;   // no sticker can be peeled while the ribbon is on
    public int Total { get; private set; }

    // the four sides (below the lid) and the top of the lid
    private static readonly Vector3[] FaceCentres =
    {
        new Vector3(0f, -0.08f, -0.5f), new Vector3(0.5f, -0.08f, 0f), new Vector3(0f, -0.08f, 0.5f),
        new Vector3(-0.5f, -0.08f, 0f), new Vector3(0f, 0.5625f, 0f),
    };
    private static readonly Vector3[] FaceNormals = { Vector3.back, Vector3.right, Vector3.forward, Vector3.left, Vector3.up };

    // where the six stickers of every face are: x, y, size and turn. Every face has its own loose layout,
    // like stickers that a child put on by hand. On every face three stickers lie partly under another one.
    private static readonly Vector4[,] Layouts =
    {
        {
            new Vector4(-0.325f, -0.178f, 0.42f, -4), new Vector4(-0.05f, -0.163f, 0.49f, -6),   // front
            new Vector4(0.37f, 0.079f, 0.554f, 15), new Vector4(0.276f, -0.14f, 0.516f, -14),
            new Vector4(-0.001f, 0.116f, 0.547f, -24), new Vector4(-0.256f, 0.165f, 0.438f, -14),
        },
        {
            new Vector4(0.3f, -0.19f, 0.481f, -7), new Vector4(-0.325f, 0.027f, 0.546f, 26),   // right
            new Vector4(0.024f, -0.058f, 0.516f, -20), new Vector4(0.275f, 0.189f, 0.513f, 21),
            new Vector4(-0.147f, -0.162f, 0.547f, 25), new Vector4(-0.113f, 0.122f, 0.556f, -18),
        },
        {
            new Vector4(0.017f, 0.163f, 0.503f, 26), new Vector4(0.255f, -0.154f, 0.524f, -12),   // back
            new Vector4(-0.231f, 0.142f, 0.482f, -16), new Vector4(0.353f, 0.096f, 0.494f, -18),
            new Vector4(-0.299f, -0.111f, 0.516f, 2), new Vector4(-0.114f, -0.175f, 0.492f, -15),
        },
        {
            new Vector4(-0.295f, -0.129f, 0.482f, 15), new Vector4(0.036f, -0.1f, 0.551f, -24),   // left
            new Vector4(0.358f, -0.182f, 0.462f, 8), new Vector4(-0.244f, 0.161f, 0.503f, -17),
            new Vector4(0.313f, 0.03f, 0.464f, -8), new Vector4(0.13f, 0.201f, 0.47f, 0),
        },
        {
            new Vector4(0.344f, 0.12f, 0.531f, -15), new Vector4(-0.125f, -0.143f, 0.482f, -18),   // lid
            new Vector4(-0.305f, 0.253f, 0.545f, -8), new Vector4(0.134f, -0.278f, 0.551f, -1),
            new Vector4(-0.371f, -0.221f, 0.509f, 16), new Vector4(0.046f, 0.044f, 0.441f, 16),
        },
    };
    private const float CoverShare = 0.03f;   // 3% of a sticker under another one = covered

    private readonly List<StickerPiece> pieces = new List<StickerPiece>();
    private Transform boxRoot;
    private GiftRibbon ribbon;
    private Quaternion startRotation;
    private Tween shake;

    // the mouse
    private StickerPiece pressed;    // the sticker the mouse is holding
    private Vector2 grabPoint;       // where that sticker was grabbed, on its face
    private bool pulling;
    private bool untying;            // the mouse is holding the bow
    private bool turning;
    private Vector2 pressPosition;
    private Vector2 lastPointer;
    private Vector2 spin;            // pixels per second: the box keeps turning a bit after you let go

    // the camera zoom
    private Vector3 lookPoint;
    private float distance;
    private float targetDistance;
    private float startDistance;

    private void Awake()
    {
        Build();
        if (viewCamera != null)
        {
            // the camera looks at a point in front of it; zooming moves it closer or further on that line
            Transform cam = viewCamera.transform;
            distance = Vector3.Dot(transform.position - cam.position, cam.forward);
            lookPoint = cam.position + cam.forward * distance;
            targetDistance = startDistance = distance;
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (viewCamera == null)
        {
            return;
        }
        if (!InputEnabled)
        {
            Release(false);
            spin = Vector2.zero;
            return;
        }
        TurnWithKeys();
        if (mouse == null)
        {
            return;
        }
        Vector2 pointer = mouse.position.ReadValue();
        Zoom(mouse);

        if (mouse.leftButton.wasPressedThisFrame)
        {
            Release(false);
            spin = Vector2.zero;
            if (!PointerOverUI())
            {
                pressPosition = pointer;
                if (Tied)
                {
                    // first the ribbon: hold the bow, or turn the box (touching a sticker wiggles the bow)
                    untying = ribbon.BowAt(viewCamera.ScreenPointToRay(pointer));
                    turning = !untying;
                    if (turning && StickerAt(pointer, out _) != null)
                    {
                        ribbon.Wiggle();
                    }
                }
                else
                {
                    pressed = StickerAt(pointer, out grabPoint);
                    turning = pressed == null;
                }
            }
        }
        else if (mouse.leftButton.isPressed)
        {
            if (untying)
            {
                PullBow(pointer);
            }
            else if (pressed != null)
            {
                PullSticker(pointer);
            }
            else if (turning)
            {
                Turn(pointer - lastPointer);
            }
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        {
            Release(true, pointer);
        }

        if (mouse.rightButton.isPressed && !mouse.rightButton.wasPressedThisFrame)
        {
            Turn(pointer - lastPointer);
        }
        else if (!turning && !untying)
        {
            // after you let go, the box slows down and stops
            spin *= Mathf.Exp(-6f * Time.deltaTime);
            if (spin.sqrMagnitude > 1f)
            {
                Rotate(-spin.x * turnSpeed * Time.deltaTime, spin.y * turnSpeed * Time.deltaTime);
            }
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
        Part("Body", PrimitiveType.Cube, Vector3.zero, Vector3.zero, Vector3.one,
             MakeMaterial(shader, bodyTexture, bodyTexture != null ? Color.white : bodyColour));
        Part("LidRim", PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), Vector3.zero, new Vector3(1.06f, 0.22f, 1.06f),
             MakeMaterial(shader, null, lidColour));
        // the top of the lid is a flat quad lying on the rim, so a pattern on it never shows on the edges
        Part("LidTop", PrimitiveType.Quad, new Vector3(0f, 0.5615f, 0f), new Vector3(90f, 0f, 0f), new Vector3(1.06f, 1.06f, 1f),
             MakeMaterial(shader, lidTexture, lidTexture != null ? Color.white : lidColour));
        startRotation = Quaternion.AngleAxis(startPitch, Vector3.right) * Quaternion.AngleAxis(startYaw, Vector3.up);
        boxRoot.localRotation = startRotation;
        BuildBackground();
        BuildStickers();
        if (ribbonTexture != null)
        {
            ribbon = GiftRibbon.Tie(boxRoot, MakeMaterial(shader, ribbonTexture, Color.white), MakeMaterial(shader, null, knotColour), startYaw);
        }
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
            float far = 30f;
            t.localPosition = new Vector3(0f, 0f, far);
            float height = 2f * far * Mathf.Tan(viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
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
        // one material for every kind of sticker; the sticker shader shows a white back when it bends
        Shader shader = stickerShader != null ? stickerShader : Shader.Find("Peel Party/Sticker");
        if (shader == null || !shader.isSupported)
        {
            shader = Shader.Find("Sprites/Default");
        }
        Dictionary<Sprite, Material> materials = new Dictionary<Sprite, Material>();

        System.Random random = new System.Random(seed);
        int typeIndex = 0;
        for (int face = 0; face < FaceCentres.Length; face++)
        {
            Transform anchor = new GameObject("Face" + face).transform;
            anchor.SetParent(boxRoot, false);
            anchor.localPosition = FaceCentres[face];
            Vector3 up = face == 4 ? Vector3.forward : Vector3.up;
            anchor.localRotation = Quaternion.LookRotation(-FaceNormals[face], up);

            int count = Mathf.Min(stickersPerFace, Layouts.GetLength(1));
            int[] order = Shuffle(count, random);
            for (int i = 0; i < count; i++)
            {
                StickerType type = stickerTypes[typeIndex % stickerTypes.Length];
                typeIndex++;
                Vector4 place = Layouts[face, i];
                if (!materials.TryGetValue(type.sprite, out Material material))
                {
                    material = new Material(shader) { mainTexture = type.sprite.texture };
                    materials[type.sprite] = material;
                }
                StickerPiece piece = new GameObject(type.id).AddComponent<StickerPiece>();
                piece.transform.SetParent(anchor, false);
                piece.Setup(type.id, type.sprite, material, face, order[i], new Vector2(place.x, place.y), place.z, place.w);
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

    // ------------------------------------------------------------------ the ribbon

    private void PullBow(Vector2 pointer)
    {
        float amount = (pointer - pressPosition).magnitude / pullToUntie;
        ribbon.Pull(amount);
        if (amount >= 1f)
        {
            Untie();
        }
    }

    // let go of the bow: a click or a long pull unties it, a short pull does not
    private void ReleaseBow(bool mouseUp, Vector2 pointer)
    {
        untying = false;
        if (ribbon == null || ribbon.Untying)
        {
            return;
        }
        bool click = (pointer - pressPosition).sqrMagnitude < dragToPeel * dragToPeel;
        if (mouseUp && (click || ribbon.PullAmount >= finishPeelAt))
        {
            Untie();
        }
        else
        {
            ribbon.LetGo();
        }
    }

    private void Untie()
    {
        untying = false;
        ribbon.Untie();
        Untied?.Invoke();
    }

    // ------------------------------------------------------------------ peeling

    private void PullSticker(Vector2 pointer)
    {
        if (!pulling)
        {
            if ((pointer - pressPosition).sqrMagnitude < dragToPeel * dragToPeel)
            {
                return;
            }
            if (IsCovered(pressed))
            {
                Rip(pressed);
                pressed = null;
                return;
            }
            pulling = true;
        }
        if (FacePoint(pressed, pointer, out Vector2 now))
        {
            pressed.Pull(now - grabPoint);
            if (pressed.PeelAmount >= peelOffAt)
            {
                Peel(pressed);
                pressed = null;
                pulling = false;
            }
        }
    }

    // let go of the mouse: a sticker that is peeled far enough comes off, a click peels it too
    private void Release(bool mouseUp, Vector2 pointer = default)
    {
        if (untying)
        {
            ReleaseBow(mouseUp, pointer);
        }
        if (pressed != null)
        {
            if (pulling)
            {
                if (mouseUp && pressed.PeelAmount >= finishPeelAt)
                {
                    Peel(pressed);
                }
                else
                {
                    pressed.LetGo();
                }
            }
            else if (mouseUp && StickerAt(pointer, out _) == pressed)
            {
                if (IsCovered(pressed))
                {
                    Rip(pressed);
                }
                else
                {
                    pressed.AimFrom(grabPoint);
                    Peel(pressed);
                }
            }
        }
        pressed = null;
        pulling = false;
        turning = false;
    }

    private void Peel(StickerPiece piece)
    {
        piece.PlayPeel(PeelTargetPoint(), 0.5f);
        Peeled?.Invoke(piece);
    }

    private void Rip(StickerPiece piece)
    {
        piece.PlayRip();
        Ripped?.Invoke(piece);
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

    // The sticker under the mouse: the highest one in the pile, on a face that looks at the camera
    private StickerPiece StickerAt(Vector2 pointer, out Vector2 facePoint)
    {
        Physics.SyncTransforms();   // the box may have turned since the last physics step
        Ray ray = viewCamera.ScreenPointToRay(pointer);
        StickerPiece best = null;
        facePoint = Vector2.zero;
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
                Vector3 local = piece.transform.parent.InverseTransformPoint(hit.point);
                facePoint = new Vector2(local.x, local.y);
            }
        }
        return best;
    }

    // where the mouse is on the face of a sticker
    private bool FacePoint(StickerPiece piece, Vector2 pointer, out Vector2 facePoint)
    {
        Transform face = piece.transform.parent;
        Ray ray = viewCamera.ScreenPointToRay(pointer);
        Plane plane = new Plane(piece.Outward, face.position);
        if (plane.Raycast(ray, out float enter))
        {
            Vector3 local = face.InverseTransformPoint(ray.GetPoint(enter));
            facePoint = new Vector2(local.x, local.y);
            return true;
        }
        facePoint = Vector2.zero;
        return false;
    }

    // A point in front of the camera, right where the HUD target is on the screen
    private Vector3 PeelTargetPoint()
    {
        Vector3 screen = peelTarget != null
            ? (Vector3)RectTransformUtility.WorldToScreenPoint(null, peelTarget.position)
            : new Vector3(Screen.width * 0.5f, Screen.height * 0.92f, 0f);
        screen.z = Mathf.Min(2.5f, distance * 0.45f);   // always in front of the box
        return viewCamera.ScreenToWorldPoint(screen);
    }

    // ------------------------------------------------------------------ turning and zooming

    private void TurnWithKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }
        if (keyboard.rKey.wasPressedThisFrame)
        {
            ResetView();
        }
        float left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f;
        float right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f;
        float up = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f;
        float down = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f;
        if (left != right || up != down)
        {
            Rotate((left - right) * keyTurnSpeed * Time.deltaTime, (up - down) * keyTurnSpeed * Time.deltaTime);
        }
    }

    private void Turn(Vector2 pixels)
    {
        Rotate(-pixels.x * turnSpeed, pixels.y * turnSpeed);
        // remember how fast the mouse moved, so the box can keep turning after you let go
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        spin = Vector2.Lerp(spin, pixels / dt, 0.5f);
    }

    // turns the box around the screen's up and right directions, so it can turn every way
    private void Rotate(float sideways, float upwards)
    {
        Transform cam = viewCamera.transform;
        boxRoot.rotation = Quaternion.AngleAxis(sideways, cam.up) * Quaternion.AngleAxis(upwards, cam.right) * boxRoot.rotation;
    }

    private void Zoom(Mouse mouse)
    {
        float wheel = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(wheel) > 20f)
        {
            wheel /= 120f;   // some mice give 120 for one step of the wheel
        }
        wheel = Mathf.Clamp(wheel, -3f, 3f);
        if (wheel != 0f && !PointerOverUI())
        {
            targetDistance = Mathf.Clamp(targetDistance * Mathf.Pow(0.88f, wheel), minDistance, maxDistance);
        }
        if (!Mathf.Approximately(distance, targetDistance))
        {
            distance = Mathf.Lerp(distance, targetDistance, 1f - Mathf.Exp(-12f * Time.deltaTime));
            if (Mathf.Abs(distance - targetDistance) < 0.001f)
            {
                distance = targetDistance;
            }
            viewCamera.transform.position = lookPoint - viewCamera.transform.forward * distance;
        }
    }

    /// <summary>The box turns back to how it was at the start, and the zoom too.</summary>
    public void ResetView()
    {
        spin = Vector2.zero;
        targetDistance = startDistance;
        boxRoot.DOKill();
        boxRoot.DOLocalRotateQuaternion(startRotation, 0.4f).SetEase(Ease.OutQuad).SetLink(boxRoot.gameObject);
    }

    /// <summary>A little shake of the box, when a sticker rips.</summary>
    public void Shake()
    {
        if (shake != null && shake.IsActive())
        {
            shake.Complete();
        }
        shake = boxRoot.DOShakePosition(0.25f, 0.035f, 20).SetLink(boxRoot.gameObject);
    }

    private static bool PointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
