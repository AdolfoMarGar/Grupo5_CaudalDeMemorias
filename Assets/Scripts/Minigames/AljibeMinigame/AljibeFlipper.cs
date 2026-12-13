using UnityEngine;
using UnityEngine.InputSystem;

public class AljibeFlipper : MonoBehaviour
{
    [SerializeField] private bool isRightFlipper;
    [SerializeField] private float restAngle = 0f;
    [SerializeField] private float activeAngle = 56f;
    [SerializeField] private float flipSpeed = 1220f;
    [SerializeField] private float returnSpeed = 920f;

    private Rigidbody2D rb;
    private bool pointerHeld;
    private bool keyHeld;

    public bool IsRightFlipper
    {
        get => isRightFlipper;
        set => isRightFlipper = value;
    }

    public float RestAngle
    {
        get => restAngle;
        set => restAngle = value;
    }

    public float ActiveAngle
    {
        get => activeAngle;
        set => activeAngle = value;
    }

    public bool IsOpen { get; private set; }
    public bool IsActivelySwinging { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.rotation = restAngle;
        }
    }

    public void SetPressed(bool pressed)
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked)
        {
            pointerHeld = false;
            return;
        }
        pointerHeld = pressed;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked)
        {
            keyHeld = false;
            return;
        }

        Keyboard kb = Keyboard.current;
        if (kb == null)
        {
            keyHeld = false;
            return;
        }

        keyHeld = isRightFlipper
            ? (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
            : (kb.aKey.isPressed || kb.leftArrowKey.isPressed);
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        bool wantOpen = pointerHeld || keyHeld;
        float target = wantOpen ? activeAngle : restAngle;
        float speed = wantOpen ? flipSpeed : returnSpeed;

        float currentAngle = rb.rotation;
        float nextAngle = Mathf.MoveTowardsAngle(currentAngle, target, speed * Time.fixedDeltaTime);
        rb.MoveRotation(nextAngle);

        float distFromRest = Mathf.Abs(Mathf.DeltaAngle(nextAngle, restAngle));
        float distToActive = Mathf.Abs(Mathf.DeltaAngle(currentAngle, activeAngle));

        IsOpen = distFromRest > 14f;
        IsActivelySwinging = wantOpen && distToActive > 3f;
    }
}
