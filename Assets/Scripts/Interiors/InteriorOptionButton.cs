using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteriorOptionButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image highlightImage;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color hoverColor = new Color(1f, 0.94f, 0.78f, 1f);

    public Image HighlightImage
    {
        get => highlightImage;
        set => highlightImage = value;
    }

    public Image BackgroundImage
    {
        get => backgroundImage;
        set => backgroundImage = value;
    }

    private void OnEnable()
    {
        SetHighlighted(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetHighlighted(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetHighlighted(false);
    }

    private void SetHighlighted(bool highlighted)
    {
        if (highlightImage != null)
        {
            highlightImage.enabled = highlighted;
        }

        if (backgroundImage != null)
        {
            backgroundImage.color = highlighted ? hoverColor : normalColor;
        }
    }
}
