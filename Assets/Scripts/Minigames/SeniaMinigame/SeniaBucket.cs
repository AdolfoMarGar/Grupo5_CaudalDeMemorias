using UnityEngine;
using TMPro;

public class SeniaBucket : MonoBehaviour
{
    public enum BucketSequenceType
    {
        None,
        Single,
        DoubleTap,
        DirtyTrap
    }

    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private SpriteRenderer waterRenderer;
    [SerializeField] private SpriteRenderer highlightRenderer;
    [SerializeField] private TextMeshPro badgeText;

    private float angleDeg;
    private BucketSequenceType sequenceType = BucketSequenceType.None;
    private int remainingTaps;
    private bool wasJudged;

    public float AngleDeg
    {
        get => angleDeg;
        set => angleDeg = value;
    }

    public BucketSequenceType SequenceType => sequenceType;
    public int RemainingTaps => remainingTaps;
    public bool WasJudged => wasJudged;

    public SpriteRenderer BodyRenderer
    {
        get => bodyRenderer;
        set => bodyRenderer = value;
    }

    public SpriteRenderer WaterRenderer
    {
        get => waterRenderer;
        set => waterRenderer = value;
    }

    public SpriteRenderer HighlightRenderer
    {
        get => highlightRenderer;
        set => highlightRenderer = value;
    }

    public TextMeshPro BadgeText
    {
        get => badgeText;
        set => badgeText = value;
    }

    public void SetSequenceType(BucketSequenceType type)
    {
        sequenceType = type;
        wasJudged = false;
        remainingTaps = type == BucketSequenceType.DoubleTap ? 2 : (type == BucketSequenceType.Single ? 1 : 0);
        UpdateVisuals();
    }

    public bool RegisterTap()
    {
        if (remainingTaps <= 0) return true;
        remainingTaps--;
        if (remainingTaps <= 0)
        {
            MarkJudged();
            return true;
        }
        UpdateVisuals();
        return false;
    }

    public void MarkJudged()
    {
        wasJudged = true;
        sequenceType = BucketSequenceType.None;
        remainingTaps = 0;
        UpdateVisuals();
    }

    public void SetWaterVisible(bool hasWater)
    {
        if (waterRenderer != null)
        {
            waterRenderer.enabled = hasWater;
        }
    }

    public void UpdatePositionOnWheel(Vector3 center, float radius, float currentAngleDeg)
    {
        angleDeg = Mathf.Repeat(currentAngleDeg, 360f);
        float rad = angleDeg * Mathf.Deg2Rad;
        transform.position = center + new Vector3(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius, 0f);

        float tipAmount = 0f;
        float distFromTop = Mathf.Abs(Mathf.DeltaAngle(angleDeg, 90f));
        if (distFromTop < 28f)
        {
            tipAmount = Mathf.Lerp(45f, 0f, distFromTop / 28f);
        }
        transform.rotation = Quaternion.Euler(0f, 0f, tipAmount);

        bool hasWater = angleDeg > 85f && angleDeg < 270f;
        SetWaterVisible(hasWater && !wasJudged && sequenceType != BucketSequenceType.DirtyTrap);
    }

    private void UpdateVisuals()
    {
        if (highlightRenderer != null)
        {
            highlightRenderer.enabled = sequenceType != BucketSequenceType.None;
            if (sequenceType == BucketSequenceType.Single)
            {
                highlightRenderer.color = new Color(1f, 0.85f, 0.20f, 0.95f);
            }
            else if (sequenceType == BucketSequenceType.DoubleTap)
            {
                highlightRenderer.color = new Color(0.75f, 0.42f, 1f, 0.95f);
            }
            else if (sequenceType == BucketSequenceType.DirtyTrap)
            {
                highlightRenderer.color = new Color(0.95f, 0.22f, 0.22f, 0.95f);
            }
        }

        if (bodyRenderer != null)
        {
            if (sequenceType == BucketSequenceType.Single)
            {
                bodyRenderer.color = new Color(1f, 0.92f, 0.45f, 1f);
            }
            else if (sequenceType == BucketSequenceType.DoubleTap)
            {
                bodyRenderer.color = new Color(0.82f, 0.62f, 1f, 1f);
            }
            else if (sequenceType == BucketSequenceType.DirtyTrap)
            {
                bodyRenderer.color = new Color(0.52f, 0.22f, 0.22f, 1f);
            }
            else
            {
                bodyRenderer.color = new Color(0.68f, 0.54f, 0.38f, 1f);
            }
        }

        if (badgeText != null)
        {
            if (sequenceType == BucketSequenceType.DoubleTap)
            {
                badgeText.gameObject.SetActive(true);
                badgeText.text = "x" + remainingTaps;
                badgeText.color = Color.white;
            }
            else if (sequenceType == BucketSequenceType.DirtyTrap)
            {
                badgeText.gameObject.SetActive(true);
                badgeText.text = "X";
                badgeText.color = new Color(1f, 0.35f, 0.35f, 1f);
            }
            else
            {
                badgeText.gameObject.SetActive(false);
            }
        }
    }
}
