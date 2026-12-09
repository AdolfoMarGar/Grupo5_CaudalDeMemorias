using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InteriorHotspot : MonoBehaviour
{
    [SerializeField] private string hotspotId;
    [SerializeField] private string roomId;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float hoverScaleMultiplier = 1.04f;
    [SerializeField] private Color hoverTint = new Color(1f, 0.97f, 0.86f, 1f);

    private InteriorMenuController controller;
    private Collider2D col2D;
    private Vector3 baseScale;
    private Color baseColor = Color.white;
    private bool isHovered;

    public string HotspotId
    {
        get => hotspotId;
        set => hotspotId = value;
    }

    public string RoomId
    {
        get => roomId;
        set => roomId = value;
    }

    public SpriteRenderer SpriteRenderer
    {
        get => spriteRenderer;
        set => spriteRenderer = value;
    }

    public InteriorMenuController Controller
    {
        get => controller;
        set => controller = value;
    }

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        col2D = GetComponent<Collider2D>();
        baseScale = transform.localScale;
        if (spriteRenderer != null) baseColor = spriteRenderer.color;
    }

    private void OnDisable()
    {
        ClearHover();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || controller == null || controller.IsInConversation)
        {
            ClearHover();
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            ClearHover();
            return;
        }

        Mouse mouse = Mouse.current;
        Camera cam = Camera.main;
        if (mouse == null || cam == null || col2D == null)
        {
            ClearHover();
            return;
        }

        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
        bool hit = col2D.OverlapPoint(new Vector2(worldPos.x, worldPos.y));

        if (hit != isHovered)
        {
            isHovered = hit;
            if (isHovered)
            {
                transform.localScale = baseScale * hoverScaleMultiplier;
                if (spriteRenderer != null) spriteRenderer.color = hoverTint;
                controller.NotifyHover();
            }
            else
            {
                ClearHover();
            }
        }

        if (isHovered && mouse.leftButton.wasPressedThisFrame)
        {
            controller.InteractWithHotspot(hotspotId);
        }
    }

    private void ClearHover()
    {
        if (!isHovered) return;
        isHovered = false;
        transform.localScale = baseScale;
        if (spriteRenderer != null) spriteRenderer.color = baseColor;
    }
}
