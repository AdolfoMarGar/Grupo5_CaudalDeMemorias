using UnityEngine;

public class FrontGroundObjects : MonoBehaviour
{
    [SerializeField] private Transform referenceChild;
    [SerializeField] private Transform player;

    private SpriteRenderer _spriteRenderer;
    private bool? _lastStateAbove;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (referenceChild == null || player == null || _spriteRenderer == null)
            return;

        bool isAboveOrEqual = player.position.y >= referenceChild.position.y;

        if (_lastStateAbove == isAboveOrEqual)
            return;

        _lastStateAbove = isAboveOrEqual;

        Color color = _spriteRenderer.color;
        color.a = isAboveOrEqual ? 1f : 0f;
        _spriteRenderer.color = color;
    }
}
