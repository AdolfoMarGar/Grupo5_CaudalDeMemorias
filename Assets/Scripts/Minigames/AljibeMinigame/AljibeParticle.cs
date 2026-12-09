using UnityEngine;

public enum AljibeParticleType
{
    Water,
    Trash
}

public class AljibeParticle : MonoBehaviour
{
    [SerializeField] private AljibeParticleType particleType = AljibeParticleType.Trash;
    [SerializeField] private int maxHitsToBreak = 2;
    [SerializeField] private int contaminationValue = 1;
    [SerializeField] private float fillReward = 5f;
    [SerializeField] private float maxBounceSpeed = 11.5f;
    [SerializeField] private float flowSpeed = 2.85f;
    [SerializeField] private float swayAmplitude = 0.45f;
    [SerializeField] private float swayFrequency = 1.6f;
    [SerializeField] private float swatRecoveryTime = 0.55f;

    private int hitCount;
    private float lastHitTime = -1f;
    private float swatTimer;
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
        float reward)
    {
        gameController = controller;
        particleType = AljibeParticleType.Trash;
        flowSpeed = speed;
        swayAmplitude = swayAmp;
        maxHitsToBreak = Mathf.Max(1, hitsToBreak);
        contaminationValue = Mathf.Max(1, contamination);
        fillReward = Mathf.Max(1f, reward);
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
        float targetVy = -flowSpeed;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, new Vector2(targetVx, targetVy), 6f * Time.fixedDeltaTime);
        rb.angularVelocity = spinSpeed;
    }

    private void Update()
    {
        if (resolved) return;

        Vector3 pos = transform.position;
        if (wasSwatted && (pos.y > 5.0f || Mathf.Abs(pos.x) > 4.35f))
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
        if (resolved) return;

        AljibeFlipper flipper = collision.collider.GetComponentInParent<AljibeFlipper>();
        if (flipper == null) return;

        if (!flipper.IsActivelySwinging)
        {
            if (rb != null)
            {
                float centerDir = transform.position.x >= 0f ? -1f : 1f;
                rb.linearVelocity = new Vector2(centerDir * 1.4f, -flowSpeed);
            }
            return;
        }

        wasSwatted = true;
        swatTimer = swatRecoveryTime;

        if (rb != null)
        {
            float side = Mathf.Abs(transform.position.x) > 0.15f
                ? Mathf.Sign(transform.position.x)
                : (Random.value < 0.5f ? -1f : 1f);
            Vector2 vel = rb.linearVelocity;
            if (vel.y < 7.8f)
            {
                vel = new Vector2(side * Random.Range(2.4f, 4.4f), Random.Range(7.8f, 10.0f));
            }
            if (vel.magnitude > maxBounceSpeed)
            {
                vel = vel.normalized * maxBounceSpeed;
            }
            rb.linearVelocity = vel;
        }

        if (Time.time - lastHitTime < 0.08f) return;

        lastHitTime = Time.time;
        hitCount++;

        if (hitCount >= maxHitsToBreak)
        {
            if (TryMarkResolved() && gameController != null)
            {
                gameController.OnTrashBroken(this);
            }
            Destroy(gameObject);
            return;
        }

        float scaleFactor = 1f - (hitCount * 0.14f);
        transform.localScale = initialScale * scaleFactor;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.6f, 0.4f, 1f), (float)hitCount / maxHitsToBreak);
        }
    }
}
