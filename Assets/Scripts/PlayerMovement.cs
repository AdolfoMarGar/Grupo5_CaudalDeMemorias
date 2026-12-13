using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("Gira automáticamente el sprite en X según la dirección horizontal del movimiento")]
    [SerializeField] private bool autoFlipX = true;
    [SerializeField] public PlayerDepthScaling depthScaling;
    public bool canMove = true;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip footstepSfx;


    private Rigidbody2D rb;
    private Vector2 movementInput;

    public float Speed => speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = 0f;
        }

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (depthScaling == null) depthScaling = GetComponent<PlayerDepthScaling>();
    }

    private void Update()
    {
        bool isMoving;

        if (!canMove)
        {
            movementInput = Vector2.zero;
            isMoving = false;
        }
        else
        {
            movementInput = ReadMovementInput();
            isMoving = movementInput.sqrMagnitude > 0.0025f;

        }
        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
        }

        if (autoFlipX && spriteRenderer != null)
        {
            if (movementInput.x < -0.05f) spriteRenderer.flipX = false;
            else if (movementInput.x > 0.05f) spriteRenderer.flipX = false;
        }

    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = movementInput * speed;
        }
        else
        {
            transform.position += new Vector3(movementInput.x * speed * Time.fixedDeltaTime, movementInput.y * speed * Time.fixedDeltaTime, 0f);
        }
    }

    private Vector2 ReadMovementInput()
    {
        Vector2 input = Vector2.zero;
        bool isVertical;
        bool isDown;
        bool isLeft;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                input.x -= 1f;
                isLeft = true;
                animator.SetBool("isLeft", isLeft);
                isVertical = false;
                animator.SetBool("isVertical", isVertical);
            }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                input.x += 1f;
                isLeft = false;
                animator.SetBool("isLeft", isLeft);
                isVertical = false;
                animator.SetBool("isVertical", isVertical);
            }
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                input.y -= 1f;
                isDown = true;
                animator.SetBool("isDown", isDown);
                isVertical = true;
                animator.SetBool("isVertical", isVertical);

            }
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                input.y += 1f;
                isDown = false;
                animator.SetBool("isDown", isDown);
                isVertical = true;
                animator.SetBool("isVertical", isVertical);
            }
        }

        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            if (stick.sqrMagnitude > 0.04f)
            {
                input = stick;
            }
        }

        if (input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }

        return input;
    }

    public void SetLimitsPosition(Transform top, Transform bottom)
    {
        if (depthScaling == null) depthScaling = GetComponent<PlayerDepthScaling>();
        if (depthScaling != null)
        {
            depthScaling.SetLimitsPosition(top, bottom);
        }
    }
    public void SetScaleValue(float maxScale, float minScale)
    {
        if (depthScaling == null) depthScaling = GetComponent<PlayerDepthScaling>();
        if (depthScaling != null)
        {
            depthScaling.MaxScale = maxScale;
            depthScaling.MinScale = minScale;
        }
    }

    public void SetLimits(float topY, float bottomY)
    {
        if (depthScaling == null) depthScaling = GetComponent<PlayerDepthScaling>();
        if (depthScaling != null)
        {
            depthScaling.SetLimits(topY, bottomY);
        }
    }
}
