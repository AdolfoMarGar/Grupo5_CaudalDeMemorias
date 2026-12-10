using UnityEngine;
using UnityEngine.InputSystem;

public class AljibeFlipper : MonoBehaviour
{
    [SerializeField] private bool isRightFlipper;
    [SerializeField] private float restAngle = -38f;
    [SerializeField] private float activeAngle = 36f;
    [SerializeField] private float flipSpeed = 1280f;
    [SerializeField] private float returnSpeed = 760f;
    [SerializeField] private float apexHoldDuration = 0.06f;
    [SerializeField] private float swingCooldown = 0.22f;

    private Rigidbody2D rb;
    private bool isSwingingUp;
    private float apexHoldTimer;
    private float cooldownTimer;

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
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (pressed)
        {
            TriggerSwing();
        }
    }

    private void TriggerSwing()
    {
        if (isSwingingUp || cooldownTimer > 0f) return;

        isSwingingUp = true;
        apexHoldTimer = apexHoldDuration;
        cooldownTimer = swingCooldown;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;

        if (cooldownTimer > 0f)
        {
            cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);
        }

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        bool keyDown = isRightFlipper
            ? (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
            : (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame);

        if (keyDown)
        {
            TriggerSwing();
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        if (isSwingingUp)
        {
            float nextAngle = Mathf.MoveTowardsAngle(rb.rotation, activeAngle, flipSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(nextAngle);

            if (Mathf.Abs(Mathf.DeltaAngle(nextAngle, activeAngle)) < 1.5f)
            {
                apexHoldTimer -= Time.fixedDeltaTime;
                if (apexHoldTimer <= 0f)
                {
                    isSwingingUp = false;
                }
            }
        }
        else
        {
            float nextAngle = Mathf.MoveTowardsAngle(rb.rotation, restAngle, returnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(nextAngle);
        }

        IsActivelySwinging = isSwingingUp && apexHoldTimer >= apexHoldDuration * 0.5f;
    }
}
