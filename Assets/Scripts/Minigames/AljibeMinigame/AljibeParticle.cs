using UnityEngine;

public enum AljibeParticleType
{
    Water,
    Trash
}

public class AljibeParticle : MonoBehaviour
{
    [SerializeField] private AljibeParticleType particleType = AljibeParticleType.Trash;
    [SerializeField] private int maxHitsToBreak = 3;
    [SerializeField] private int contaminationValue = 1;
    [SerializeField] private float fillReward = 2f;
    [SerializeField] private float maxBounceSpeed = 12f;
    [SerializeField] private float flowSpeed = 2.65f;
    [SerializeField] private float swayAmplitude = 0.42f;
    [SerializeField] private float swayFrequency = 1.6f;
    [SerializeField] private float swatRecoveryTime = 0.65f;

    private int hitCount;
    private float lastHitTime = -1f;
    private float swatTimer;
    private float entryTimer;
    private float entryPushX;
    private bool wasSwatted;
    private bool resolved;
    private float swayPhase;
    private float spinSpeed;
    private AljibeGameController gameController;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Vector3 initialScale;

    public AljibeParticleType ParticleType
    {
        get => particleType;
        set => particleType = value;
    }

    public AljibeGameController GameController
    {
        get => gameController;
        set => gameController = value;
    }

    public int ContaminationValue => contaminationValue;
    public float FillReward => fillReward;
    public bool WasSwatted => wasSwatted;
    public bool IsResolved => resolved;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        initialScale = transform.localScale;
    }

    public void ConfigureDebris(
        AljibeGameController controller,
        Sprite sprite,
        float speed,
        float scale,
        float swayAmp,
        int hitsToBreak,
        int contamination,
        float reward,
        float initialPushX)
    {
        gameController = controller;
        particleType = AljibeParticleType.Trash;
        flowSpeed = speed;
        swayAmplitude = swayAmp;
        maxHitsToBreak = Mathf.Max(1, hitsToBreak);
        contaminationValue = Mathf.Max(1, contamination);
        fillReward = Mathf.Max(0.5f, reward);
        entryPushX = initialPushX;
        entryTimer = Mathf.Abs(initialPushX) > 0.01f ? 0.55f : 0f;
        swayPhase = Random.Range(0f, Mathf.PI * 2f);
        spinSpeed = Random.Range(-45f, 45f);
        transform.localScale = Vector3.one * scale;
        initialScale = transform.localScale;

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && sprite != null)
        {
            spriteRenderer.sprite = sprite;
        }

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col != null && sprite != null)
        {
            float minLocalDim = Mathf.Min(sprite.bounds.size.x, sprite.bounds.size.y);
            col.radius = Mathf.Clamp(minLocalDim * 0.38f, 0.25f, 3f);
        }
    }

    public bool TryMarkResolved()
    {
        if (resolved) return false;
        resolved = true;
        return true;
    }

    private void FixedUpdate()
    {
        if (rb == null || resolved) return;

        if (swatTimer > 0f)
        {
            swatTimer -= Time.fixedDeltaTime;
            if (rb.linearVelocity.magnitude > maxBounceSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxBounceSpeed;
            }
            rb.angularVelocity = spinSpeed * 2.5f;
            return;
        }

        float targetVx = Mathf.Cos(Time.time * swayFrequency + swayPhase) * swayAmplitude;
        if (entryTimer > 0f)
        {
            entryTimer -= Time.fixedDeltaTime;
            targetVx = entryPushX;
        }
        else if (Mathf.Abs(transform.position.x) > 2.65f && transform.position.y < -1.5f)
        {
            targetVx = -Mathf.Sign(transform.position.x) * 1.45f;
        }

        float targetVy = -flowSpeed;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, new Vector2(targetVx, targetVy), 5.5f * Time.fixedDeltaTime);
        rb.angularVelocity = spinSpeed;
    }

    private void Update()
    {
        if (resolved) return;

        Vector3 pos = transform.position;
        if (wasSwatted && (pos.y > 5.2f || Mathf.Abs(pos.x) > 4.6f))
        {
            if (TryMarkResolved() && gameController != null)
            {
                gameController.OnTrashExpelled(this);
            }
            Destroy(gameObject);
            return;
        }

        if (pos.y < -8f || Mathf.Abs(pos.x) > 12f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleFlipperContact(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        HandleFlipperContact(collision);
    }

    private void HandleFlipperContact(Collision2D collision)
    {
        if (resolved) return;

        AljibeFlipper flipper = collision.collider.GetComponentInParent<AljibeFlipper>();
        if (flipper == null || !flipper.IsActivelySwinging) return;

        if (Time.time - lastHitTime < 0.15f) return;

        lastHitTime = Time.time;
        wasSwatted = true;
        swatTimer = swatRecoveryTime;
        hitCount++;

        if (rb != null)
        {
            float aimToBasketX = Mathf.Clamp(-transform.position.x * 0.85f + Random.Range(-1.1f, 1.1f), -3.2f, 3.2f);
            Vector2 launchVel = new Vector2(aimToBasketX, Random.Range(9.2f, 11.4f));
            if (launchVel.magnitude > maxBounceSpeed)
            {
                launchVel = launchVel.normalized * maxBounceSpeed;
            }
            rb.linearVelocity = launchVel;
        }

        if (hitCount >= maxHitsToBreak)
        {
            if (TryMarkResolved() && gameController != null)
            {
                gameController.OnTrashBroken(this);
            }
            Destroy(gameObject);
            return;
        }

        float scaleFactor = 1f - (hitCount * 0.12f);
        transform.localScale = initialScale * scaleFactor;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.55f, 0.35f, 1f), (float)hitCount / maxHitsToBreak);
        }
    }
}
