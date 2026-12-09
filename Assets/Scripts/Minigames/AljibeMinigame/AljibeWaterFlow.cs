using UnityEngine;

public class AljibeWaterFlow : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 2.6f;
    [SerializeField] private float topY = 4.6f;
    [SerializeField] private float bottomY = -5.2f;
    [SerializeField] private Transform[] streamStrips;
    [SerializeField] private SpriteRenderer[] tintRenderers;
    [SerializeField] private Color cleanColor = new Color(0.28f, 0.78f, 0.96f, 1f);
    [SerializeField] private Color dirtyColor = new Color(0.32f, 0.52f, 0.24f, 1f);

    private float[] baseAlphas;

    public Transform[] StreamStrips
    {
        get => streamStrips;
        set => streamStrips = value;
    }

    public SpriteRenderer[] TintRenderers
    {
        get => tintRenderers;
        set
        {
            tintRenderers = value;
            CacheBaseAlphas();
        }
    }

    private void Awake()
    {
        CacheBaseAlphas();
        SetContaminationRatio(0f);
    }

    private void CacheBaseAlphas()
    {
        if (tintRenderers == null)
        {
            baseAlphas = null;
            return;
        }

        baseAlphas = new float[tintRenderers.Length];
        for (int i = 0; i < tintRenderers.Length; i++)
        {
            baseAlphas[i] = tintRenderers[i] != null ? tintRenderers[i].color.a : 0.35f;
        }
    }

    public void SetContaminationRatio(float ratio)
    {
        if (tintRenderers == null) return;
        if (baseAlphas == null || baseAlphas.Length != tintRenderers.Length)
        {
            CacheBaseAlphas();
        }

        float t = Mathf.Clamp01(ratio);
        Color tint = Color.Lerp(cleanColor, dirtyColor, t);

        for (int i = 0; i < tintRenderers.Length; i++)
        {
            if (tintRenderers[i] == null) continue;
            float baseA = baseAlphas != null ? baseAlphas[i] : tintRenderers[i].color.a;
            float alphaBoost = Mathf.Lerp(1f, 1.35f, t);
            tintRenderers[i].color = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(baseA * alphaBoost));
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || streamStrips == null) return;

        float span = Mathf.Max(0.1f, topY - bottomY);
        float delta = scrollSpeed * Time.deltaTime;

        for (int i = 0; i < streamStrips.Length; i++)
        {
            Transform strip = streamStrips[i];
            if (strip == null) continue;

            Vector3 pos = strip.localPosition;
            pos.y -= delta;
            if (pos.y < bottomY)
            {
                pos.y += span;
            }
            strip.localPosition = pos;
        }
    }
}
