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
    [SerializeField] private FlowerSlider soundSlider;
    [SerializeField] private FlowerSlider brightnessSlider;
    [SerializeField] private Button creditsButton;
    [SerializeField] private CreditsOverlayController creditsOverlay;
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

        EnsureSliderReferences();

        if (soundSlider != null)
        {
            soundSlider.onValueChanged.RemoveListener(OnSoundSliderChanged);
            soundSlider.onValueChanged.AddListener(OnSoundSliderChanged);
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveListener(OnBrightnessSliderChanged);
            brightnessSlider.onValueChanged.AddListener(OnBrightnessSliderChanged);
        }

        EnsureCreditsReferences();
        if (creditsButton != null)
        {
            creditsButton.onClick.RemoveListener(OpenCredits);
            creditsButton.onClick.AddListener(OpenCredits);
        }

        GameSettingsManager.ApplySavedSettings();
        SyncSlidersWithSettings();
        UpdateAdvancedOptionsUI();
    }

    private void OnEnable()
    {
        SyncSlidersWithSettings();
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
        SyncSlidersWithSettings();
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
        if (creditsOverlay != null)
        {
            creditsOverlay.CloseCredits();
        }
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, openCloseSfx);
        gameObject.SetActive(false);
        onClosed?.Invoke();
    }

    public void OpenCredits()
    {
        EnsureCreditsReferences();
        if (creditsOverlay != null)
        {
            creditsOverlay.OpenCredits();
        }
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

    private void EnsureSliderReferences()
    {
        if (soundSlider != null && brightnessSlider != null) return;

        FlowerSlider[] sliders = GetComponentsInChildren<FlowerSlider>(true);
        for (int i = 0; i < sliders.Length; i++)
        {
            if (soundSlider == null && sliders[i].name == "Slider_Sonido")
            {
                soundSlider = sliders[i];
            }
            else if (brightnessSlider == null && sliders[i].name == "Slider_Brillo")
            {
                brightnessSlider = sliders[i];
            }
        }
    }

    private void EnsureCreditsReferences()
    {
        if (creditsOverlay == null)
        {
            creditsOverlay = GetComponentInChildren<CreditsOverlayController>(true);
        }

        if (creditsButton == null)
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].name == "Button_Credits")
                {
                    creditsButton = buttons[i];
                    break;
                }
            }
        }
    }

    private void SyncSlidersWithSettings()
    {
        EnsureSliderReferences();

        if (soundSlider != null)
        {
            soundSlider.SetValue(GameSettingsManager.SoundLevel, false);
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.SetValue(GameSettingsManager.BrightnessLevel, false);
        }
    }

    private void OnSoundSliderChanged(int value)
    {
        GameSettingsManager.SetSoundLevel(value);
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, toggleSfx);
    }

    private void OnBrightnessSliderChanged(int value)
    {
        GameSettingsManager.SetBrightnessLevel(value);
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, toggleSfx);
    }
}
