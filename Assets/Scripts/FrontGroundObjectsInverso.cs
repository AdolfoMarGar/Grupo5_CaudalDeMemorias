using UnityEngine;

public class FrontGroundObjectsInverso : MonoBehaviour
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

        if(isAboveOrEqual)
        {
            _spriteRenderer.sortingLayerName = "Middleground3"; // Make the sprite invisible
        }
        else
        {
            _spriteRenderer.sortingLayerName = "Middleground"; // Make the sprite visible
        }
    }
}
