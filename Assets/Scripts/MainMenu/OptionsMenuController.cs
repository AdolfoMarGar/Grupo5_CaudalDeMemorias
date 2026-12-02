using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>
/// Controlador independiente del panel de opciones.
/// Puede utilizarse tanto en el menú principal como en el menú de pausa de la Demo.
/// </summary>
public class OptionsMenuController : MonoBehaviour
{
    [Header("Botón de Cierre")]
    public Button closeButton;

    [Header("Opciones Avanzadas (Desplegable)")]
    public GameObject advancedOptionsSection;
    public Button advancedOptionsToggleButton;
    public GameObject advancedOptionsContent;
    public Image advancedOptionsArrow;
    public Sprite arrowUpSprite;
    public Sprite arrowDownSprite;
    public bool isAdvancedOptionsOpen = false;

    [Header("Diseño y Controles")]
    public RectTransform controlsImageTransform;
    public bool inGameCompactMode = false;

    [Header("Eventos")]
    public UnityEvent onClosed = new UnityEvent();
    // preparado para sonidos y musica
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip openCloseSfx;
    [SerializeField] private AudioClip toggleSfx;

    private void Awake()
    {
        // Conexión defensiva: solo añadir si no existe ya un listener persistente en el Inspector
        if (closeButton != null && closeButton.onClick.GetPersistentEventCount() == 0)
        {
            closeButton.onClick.AddListener(CloseOptions);
        }

        if (advancedOptionsToggleButton != null && advancedOptionsToggleButton.onClick.GetPersistentEventCount() == 0)
        {
            advancedOptionsToggleButton.onClick.AddListener(ToggleAdvancedOptions);
        }

        UpdateAdvancedOptionsUI();
    }

    public void OpenOptions()
    {
        OpenOptions(inGameCompactMode);
    }

    public void OpenOptions(bool inGameMode)
    {
        inGameCompactMode = inGameMode;
        gameObject.SetActive(true);
        ApplyLayoutMode(inGameMode);
        SetAdvancedOptions(false);
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, openCloseSfx);
    }

    private void ApplyLayoutMode(bool inGameMode)
    {
        if (advancedOptionsSection != null)
        {
            advancedOptionsSection.SetActive(!inGameMode);
        }

        RectTransform rt = GetComponent<RectTransform>();
        if (rt != null)
        {
            if (inGameMode)
            {
                rt.offsetMin = new Vector2(240f, 20f);
                rt.offsetMax = new Vector2(-240f, -20f);
            }
            else
            {
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
        }

        if (controlsImageTransform != null)
        {
            controlsImageTransform.anchoredPosition = inGameMode ? new Vector2(200f, 0f) : Vector2.zero;
        }
    }

    public void CloseOptions()
    {
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, openCloseSfx);
        gameObject.SetActive(false);
        onClosed?.Invoke();
    }

    public void ToggleAdvancedOptions()
    {
        SetAdvancedOptions(!isAdvancedOptionsOpen);
    }

    public void SetAdvancedOptions(bool open)
    {
        isAdvancedOptionsOpen = open;
        Debug.Log($"[OptionsMenu] Opciones avanzadas: {(isAdvancedOptionsOpen ? "Desplegado (Abierto)" : "Plegado (Cerrado)")}");
        UpdateAdvancedOptionsUI();
    }

    public void UpdateAdvancedOptionsUI()
    {
        if (advancedOptionsContent != null)
        {
            advancedOptionsContent.SetActive(isAdvancedOptionsOpen);
        }

        if (advancedOptionsArrow != null)
        {
            advancedOptionsArrow.sprite = isAdvancedOptionsOpen ? arrowUpSprite : arrowDownSprite;
        }
    }
}
