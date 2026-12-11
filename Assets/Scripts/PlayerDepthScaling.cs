using UnityEngine;

public class PlayerDepthScaling : MonoBehaviour
{
    [SerializeField] private Transform topPosition;
    [SerializeField] private Transform bottomPosition;
    [SerializeField] private float maxScale;
    [SerializeField] private float minScale;

    private float minY = 0f;
    private float maxY = 0f;

    public float MaxScale
    {
        get => maxScale;
        set
        {
            maxScale = value;
            ApplyDepthScale();
        }
    }

    public float MinScale
    {
        get => minScale;
        set
        {
            minScale = value;
            ApplyDepthScale();
        }
    }

    public float MinY => minY;
    public float MaxY => maxY;

    private void Start()
    {
        if (maxScale <= 0f || minScale <= 0f)
        {
            Debug.LogError($"[PlayerDepthScaling] Debes asignar 'maxScale' y 'minScale' mayores que 0 en el Inspector de {gameObject.name}.", this);
            return;
        }

        UpdateLimits();
        ApplyDepthScale();
    }

    private void Update()
    {
        ApplyDepthScale();
    }

    private void ApplyDepthScale()
    {
        if (maxScale <= 0f || minScale <= 0f) return;

        if (Mathf.Approximately(minY, maxY))
        {
            UpdateLimits();
            if (Mathf.Approximately(minY, maxY)) return;
        }

        float depthPercent = Mathf.InverseLerp(minY, maxY, transform.position.y);
        float currentScale = Mathf.Lerp(maxScale, minScale, depthPercent);
        transform.localScale = new Vector3(currentScale, currentScale, 1f);
    }

    public void SetLimitsPosition(Transform top, Transform bottom)
    {
        topPosition = top;
        bottomPosition = bottom;
        UpdateLimits();
        ApplyDepthScale();
    }

    public void SetLimits(float topY, float bottomY)
    {
        topPosition = null;
        bottomPosition = null;
        minY = bottomY;
        maxY = topY;
        ApplyDepthScale();
    }

    private void UpdateLimits()
    {
        if (topPosition != null && bottomPosition != null)
        {
            minY = bottomPosition.position.y;
            maxY = topPosition.position.y;
        }
    }
}