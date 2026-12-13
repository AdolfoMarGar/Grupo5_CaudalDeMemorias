using UnityEngine;

public class AljibeWaterFlow : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 2.5f;
    [SerializeField] private float topY = 5.4f;
    [SerializeField] private float bottomY = -5.4f;
    [SerializeField] private Transform[] streamStrips;
    [SerializeField] private SpriteRenderer[] tintRenderers;
    [SerializeField] private SpriteRenderer[] leftGateFlowRenderers;
    [SerializeField] private SpriteRenderer[] rightGateFlowRenderers;
    [SerializeField] private Transform[] leftGateDrops;
    [SerializeField] private Transform[] rightGateDrops;
    [SerializeField] private float gateDropTopY = -3.95f;
    [SerializeField] private float gateDropBottomY = -5.55f;
    [SerializeField] private Color cleanColor = new Color(0.28f, 0.78f, 0.96f, 1f);
    [SerializeField] private Color dirtyColor = new Color(0.32f, 0.52f, 0.24f, 1f);

    private float[] baseAlphas;
    private float[] leftGateBaseAlphas;
    private float[] rightGateBaseAlphas;
    private float leftGateAlphaFactor;
    private float rightGateAlphaFactor;
    private bool isLeftOpen;
    private bool isRightOpen;
    private float currentContaminationRatio;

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

    public SpriteRenderer[] LeftGateFlowRenderers
    {
        get => leftGateFlowRenderers;
        set
        {
            leftGateFlowRenderers = value;
            CacheGateAlphas();
        }
    }

    public SpriteRenderer[] RightGateFlowRenderers
    {
        get => rightGateFlowRenderers;
        set
        {
            rightGateFlowRenderers = value;
            CacheGateAlphas();
        }
    }

    public Transform[] LeftGateDrops
    {
        get => leftGateDrops;
        set => leftGateDrops = value;
    }

    public Transform[] RightGateDrops
    {
        get => rightGateDrops;
        set => rightGateDrops = value;
    }

    private void Awake()
    {
        CacheBaseAlphas();
        CacheGateAlphas();
        SetContaminationRatio(0f);
        SetGateStates(false, false);
        ApplyGateVisuals();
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
            baseAlphas[i] = tintRenderers[i] != null ? tintRenderers[i].color.a : 0.24f;
        }
    }

    private void CacheGateAlphas()
    {
        if (leftGateFlowRenderers != null)
        {
            leftGateBaseAlphas = new float[leftGateFlowRenderers.Length];
            for (int i = 0; i < leftGateFlowRenderers.Length; i++)
            {
                leftGateBaseAlphas[i] = leftGateFlowRenderers[i] != null ? leftGateFlowRenderers[i].color.a : 0.45f;
            }
        }

        if (rightGateFlowRenderers != null)
        {
            rightGateBaseAlphas = new float[rightGateFlowRenderers.Length];
            for (int i = 0; i < rightGateFlowRenderers.Length; i++)
            {
                rightGateBaseAlphas[i] = rightGateFlowRenderers[i] != null ? rightGateFlowRenderers[i].color.a : 0.45f;
            }
        }
    }

    public void SetContaminationRatio(float ratio)
    {
        currentContaminationRatio = Mathf.Clamp01(ratio);
        if (tintRenderers == null) return;
        if (baseAlphas == null || baseAlphas.Length != tintRenderers.Length)
        {
            CacheBaseAlphas();
        }

        Color tint = Color.Lerp(cleanColor, dirtyColor, currentContaminationRatio);

        for (int i = 0; i < tintRenderers.Length; i++)
        {
            if (tintRenderers[i] == null) continue;
            float baseA = baseAlphas != null ? baseAlphas[i] : tintRenderers[i].color.a;
            float alphaBoost = Mathf.Lerp(1f, 1.35f, currentContaminationRatio);
            tintRenderers[i].color = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(baseA * alphaBoost));
        }

        ApplyGateVisuals();
    }

    public void SetGateStates(bool leftOpen, bool rightOpen)
    {
        isLeftOpen = leftOpen;
        isRightOpen = rightOpen;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        float speedMult = (isLeftOpen && isRightOpen) ? 1.35f : ((isLeftOpen || isRightOpen) ? 0.95f : 0.25f);

        if (streamStrips != null)
        {
            float span = Mathf.Max(0.1f, topY - bottomY);
            float delta = scrollSpeed * speedMult * Time.deltaTime;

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

        leftGateAlphaFactor = Mathf.MoveTowards(leftGateAlphaFactor, isLeftOpen ? 1f : 0f, 7f * Time.deltaTime);
        rightGateAlphaFactor = Mathf.MoveTowards(rightGateAlphaFactor, isRightOpen ? 1f : 0f, 7f * Time.deltaTime);

        AnimateGateDrops(leftGateDrops, leftGateAlphaFactor);
        AnimateGateDrops(rightGateDrops, rightGateAlphaFactor);
        ApplyGateVisuals();
    }

    private void AnimateGateDrops(Transform[] drops, float factor)
    {
        if (drops == null || factor <= 0.01f) return;

        float span = Mathf.Max(0.2f, gateDropTopY - gateDropBottomY);

        for (int i = 0; i < drops.Length; i++)
        {
            Transform d = drops[i];
            if (d == null) continue;

            float speedVariance = 1.65f + (i % 3) * 0.35f;
            float delta = scrollSpeed * speedVariance * Time.deltaTime;

            Vector3 p = d.localPosition;
            p.y -= delta;
            if (p.y < gateDropBottomY)
            {
                p.y += span;
            }
            d.localPosition = p;
        }
    }

    private void ApplyGateVisuals()
    {
        Color gateTint = Color.Lerp(new Color(0.68f, 0.94f, 1f, 1f), dirtyColor, currentContaminationRatio * 0.65f);
        ApplyRendererGroup(leftGateFlowRenderers, leftGateBaseAlphas, leftGateAlphaFactor, gateTint);
        ApplyRendererGroup(rightGateFlowRenderers, rightGateBaseAlphas, rightGateAlphaFactor, gateTint);
    }

    private void ApplyRendererGroup(SpriteRenderer[] renderers, float[] alphas, float factor, Color tint)
    {
        if (renderers == null) return;
        float span = Mathf.Max(0.2f, gateDropTopY - gateDropBottomY);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            float baseA = (alphas != null && i < alphas.Length) ? alphas[i] : 0.30f;
            float edgeFade = 1f;
            if (i > 0)
            {
                float t = Mathf.Clamp01((gateDropTopY - renderers[i].transform.localPosition.y) / span);
                edgeFade = Mathf.Sin(t * Mathf.PI);
            }
            renderers[i].color = new Color(tint.r, tint.g, tint.b, baseA * factor * edgeFade);
        }
    }
}
