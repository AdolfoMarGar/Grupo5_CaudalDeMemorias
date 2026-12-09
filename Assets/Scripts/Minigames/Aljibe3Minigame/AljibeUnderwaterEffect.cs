using UnityEngine;

public class AljibeUnderwaterEffect : MonoBehaviour
{
    [SerializeField] private Transform[] rippleBands;
    [SerializeField] private SpriteRenderer[] rippleRenderers;
    [SerializeField] private float driftSpeed = 0.28f;
    [SerializeField] private float driftRange = 0.65f;
    [SerializeField] private float pulseSpeed = 0.9f;

    private float[] baseX;
    private float[] baseAlphas;

    public Transform[] RippleBands
    {
        get => rippleBands;
        set
        {
            rippleBands = value;
            CacheInitialValues();
        }
    }

    public SpriteRenderer[] RippleRenderers
    {
        get => rippleRenderers;
        set
        {
            rippleRenderers = value;
            CacheInitialValues();
        }
    }

    private void Awake()
    {
        CacheInitialValues();
    }

    private void CacheInitialValues()
    {
        if (rippleBands != null)
        {
            baseX = new float[rippleBands.Length];
            for (int i = 0; i < rippleBands.Length; i++)
            {
                baseX[i] = rippleBands[i] != null ? rippleBands[i].localPosition.x : 0f;
            }
        }

        if (rippleRenderers != null)
        {
            baseAlphas = new float[rippleRenderers.Length];
            for (int i = 0; i < rippleRenderers.Length; i++)
            {
                baseAlphas[i] = rippleRenderers[i] != null ? rippleRenderers[i].color.a : 0.07f;
            }
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (rippleBands != null)
        {
            if (baseX == null || baseX.Length != rippleBands.Length) CacheInitialValues();
            for (int i = 0; i < rippleBands.Length; i++)
            {
                if (rippleBands[i] == null) continue;
                Vector3 pos = rippleBands[i].localPosition;
                pos.x = baseX[i] + Mathf.Sin(Time.time * driftSpeed + i * 1.4f) * driftRange;
                rippleBands[i].localPosition = pos;
            }
        }

        if (rippleRenderers != null)
        {
            if (baseAlphas == null || baseAlphas.Length != rippleRenderers.Length) CacheInitialValues();
            for (int i = 0; i < rippleRenderers.Length; i++)
            {
                if (rippleRenderers[i] == null) continue;
                Color c = rippleRenderers[i].color;
                c.a = baseAlphas[i] * (0.75f + 0.25f * Mathf.Sin(Time.time * pulseSpeed + i * 1.7f));
                rippleRenderers[i].color = c;
            }
        }
    }
}
