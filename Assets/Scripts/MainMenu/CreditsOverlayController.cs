using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CreditsOverlayController : MonoBehaviour
{
    [SerializeField] private GameObject overlayRoot;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private float inputUnlockDelay = 0.15f;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip toggleSfx;

    private bool isOpen;
    private float openElapsed;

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

    public void OpenCredits()
    {
        gameObject.SetActive(true);
        if (overlayRoot != null)
        {
            overlayRoot.SetActive(true);
        }

        isOpen = true;
        openElapsed = 0f;
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, toggleSfx);
    }

    public void CloseCredits()
    {
        bool wasVisible = isOpen || (overlayRoot != null && overlayRoot.activeSelf);
        isOpen = false;
        if (overlayRoot != null)
        {
            overlayRoot.SetActive(false);
        }

        if (wasVisible)
        {
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, toggleSfx);
        }
    }

    private void Update()
    {
        if (!isOpen) return;

        openElapsed += Time.unscaledDeltaTime;
        if (openElapsed < inputUnlockDelay) return;

        if (!WasCloseInputPressed()) return;

        CloseCredits();
    }

    private bool WasCloseInputPressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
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
