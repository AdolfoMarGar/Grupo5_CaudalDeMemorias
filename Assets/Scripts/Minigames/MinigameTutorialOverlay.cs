using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MinigameTutorialOverlay : MonoBehaviour
{
    [SerializeField] private bool showOnlyInFantasyMode = true;
    [SerializeField] private float inputUnlockDelay = 0.15f;
    [SerializeField] private string minigameTitle;
    [SerializeField] [TextArea(2, 5)] private string howToPlayText;
    [SerializeField] [TextArea(2, 4)] private string controlsText;
    [SerializeField] [TextArea(2, 4)] private string loseConditionText;
    [SerializeField] private string continueHint = "Haz clic o pulsa ESPACIO para comenzar";

    [SerializeField] private GameObject overlayRoot;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private TextMeshProUGUI hintText;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip dismissSfx;

    private static int dismissedFrame = -1;

    private bool pausedByOverlay;
    private bool pendingResume;
    private float openElapsed;

    public static bool IsOpen { get; private set; }
    public static bool IsInputBlocked => IsOpen || Time.frameCount == dismissedFrame;

    public GameObject OverlayRoot
    {
        get => overlayRoot;
        set => overlayRoot = value;
    }

    public TextMeshProUGUI TitleText
    {
        get => titleText;
        set => titleText = value;
    }

    public TextMeshProUGUI BodyText
    {
        get => bodyText;
        set => bodyText = value;
    }

    public TextMeshProUGUI HintText
    {
        get => hintText;
        set => hintText = value;
    }

    public void ConfigureContent(string title, string howToPlay, string controls, string loseCondition)
    {
        minigameTitle = title;
        howToPlayText = howToPlay;
        controlsText = controls;
        loseConditionText = loseCondition;
        ApplyTexts();
    }

    public void ApplyTexts()
    {
        if (titleText != null)
        {
            titleText.text = minigameTitle;
        }

        if (bodyText != null)
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(howToPlayText))
            {
                sb.Append("<color=#FFD166><b>CÓMO JUGAR</b></color>\n");
                sb.Append(howToPlayText);
            }

            if (!string.IsNullOrEmpty(controlsText))
            {
                if (sb.Length > 0) sb.Append("\n\n");
                sb.Append("<color=#FFD166><b>CONTROLES</b></color>\n");
                sb.Append(controlsText);
            }

            if (!string.IsNullOrEmpty(loseConditionText))
            {
                if (sb.Length > 0) sb.Append("\n\n");
                sb.Append("<color=#FF7B7B><b>DERROTA</b></color>\n");
                sb.Append(loseConditionText);
            }

            bodyText.text = sb.ToString();
        }

        if (hintText != null)
        {
            hintText.text = continueHint;
        }
    }

    private void Awake()
    {
        ApplyTexts();

        if (showOnlyInFantasyMode && !MinigameSessionContext.IsFantasyMode)
        {
            if (overlayRoot != null)
            {
                overlayRoot.SetActive(false);
            }
            gameObject.SetActive(false);
            return;
        }

        if (overlayRoot != null)
        {
            overlayRoot.SetActive(true);
        }

        Time.timeScale = 0f;
        pausedByOverlay = true;
        IsOpen = true;
        openElapsed = 0f;
        pendingResume = false;
    }

    private void Update()
    {
        if (!pausedByOverlay || pendingResume) return;

        openElapsed += Time.unscaledDeltaTime;
        if (openElapsed < inputUnlockDelay) return;

        if (!WasDismissInputPressed()) return;

        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, dismissSfx);

        if (overlayRoot != null)
        {
            overlayRoot.SetActive(false);
        }

        dismissedFrame = Time.frameCount;
        pendingResume = true;
    }

    private void LateUpdate()
    {
        if (!pendingResume) return;

        pendingResume = false;
        RestoreTimeScale();
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (pausedByOverlay)
        {
            RestoreTimeScale();
        }
    }

    private void RestoreTimeScale()
    {
        if (!pausedByOverlay) return;
        pausedByOverlay = false;
        IsOpen = false;
        Time.timeScale = 1f;
    }

    private bool WasDismissInputPressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame)
        {
            return true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        Touchscreen touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }
}
