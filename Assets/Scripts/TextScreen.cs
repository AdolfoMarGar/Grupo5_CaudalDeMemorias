using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[Serializable]
public class CloseUpPair
{
    public string groupName;
    public Image partUp;
    public Image partDown; // Nullable
    public Image wink; // Nullable
    public TextMeshProUGUI closeUpText; // Nullable

    [Header("Parpadeo (en milisegundos)")]
    public float espera;   // tiempo de espera antes de parpadear (ms)
    public float parpadeo; // duración del parpadeo (ms)
}

public class TextScreen : MonoBehaviour
{
    private const float ESPERA_BASE_MS = 2000f;   
    private const float PARPADEO_BASE_MS = 750f; 

    public TextMeshProUGUI textoUI;
    [SerializeField] private Image imageText;
    [SerializeField] private List<CloseUpPair> closeUps = new List<CloseUpPair>();

    public event Action OnDialogosTerminados;

    private Coroutine rutinaActual;
    private Coroutine rutinaParpadeo;
    private bool estaMostrando = false;

    void Start()
    {
        if (textoUI == null)
        {
            Debug.LogError("¡Falta asignar el componente TextMeshProUGUI en el inspector!", this);
        }

        if (imageText != null)
        {
            imageText.enabled = false;
        }

        if (textoUI != null)
        {
            textoUI.enabled = false;
        }

        HideAllCloseUps();
    }

    public void ShowCloseUp(int index)
    {
        HideAllCloseUps();

        if (closeUps == null || index < 0 || index >= closeUps.Count)
        {
            Debug.LogWarning($"Índice de CloseUp fuera de rango o lista vacía: {index}", this);
            return;
        }

        CloseUpPair pair = closeUps[index];
        if (pair == null) return;

        if (pair.partUp != null) pair.partUp.enabled = true;
        if (pair.partDown != null) pair.partDown.enabled = true;
        if (pair.closeUpText != null) pair.closeUpText.enabled = true;

        if (pair.wink != null)
        {
            rutinaParpadeo = StartCoroutine(RutinaParpadeo(pair));
        }
    }

    private float MsToSeconds(float ms) => ms / 1000f;

    private IEnumerator RutinaParpadeo(CloseUpPair pair)
    {
        string nombreGrupo = string.IsNullOrEmpty(pair.groupName) ? "Sin nombre" : pair.groupName;

        if (pair.espera <= 0f)
        {
            Debug.LogError($"[{nombreGrupo}] Falta asignar 'espera' (ms) o es <= 0. Usando valor base: {ESPERA_BASE_MS} ms.", this);
            pair.espera = ESPERA_BASE_MS;
        }

        if (pair.parpadeo <= 0f)
        {
            Debug.LogError($"[{nombreGrupo}] Falta asignar 'parpadeo' (ms) o es <= 0. Usando valor base: {PARPADEO_BASE_MS} ms.", this);
            pair.parpadeo = PARPADEO_BASE_MS;
        }

        while (true)
        {
            // 1er valor: tiempo de espera (de ms a segundos)
            float tiempoEspera = MsToSeconds(pair.espera);
            float esperaAleatoria = UnityEngine.Random.Range(tiempoEspera-0.25f, tiempoEspera+0.5f);
            yield return new WaitForSeconds(esperaAleatoria);

            // Se oculta partUp únicamente mientras wink está activo
            if (pair.partUp != null) pair.partUp.enabled = false;
            pair.wink.enabled = true;

            // 2do valor: duración del parpadeo (de ms a segundos)
            float duracionParpadeo = MsToSeconds(pair.parpadeo);
            yield return new WaitForSeconds(duracionParpadeo);

            // Vuelve a mostrarse partUp al terminar el wink
            pair.wink.enabled = false;
            if (pair.partUp != null) pair.partUp.enabled = true;
        }
    }

    public void HideAllCloseUps()
    {
        if (rutinaParpadeo != null)
        {
            StopCoroutine(rutinaParpadeo);
            rutinaParpadeo = null;
        }

        if (closeUps == null) return;

        foreach (CloseUpPair pair in closeUps)
        {
            if (pair == null) continue;
            if (pair.partUp != null) pair.partUp.enabled = false;
            if (pair.partDown != null) pair.partDown.enabled = false;
            if (pair.wink != null) pair.wink.enabled = false;
            if (pair.closeUpText != null) pair.closeUpText.enabled = false;
        }
    }

    public void MostrarDialogos(List<string> texts, int selectedText, int endText)
    {
        if (estaMostrando) return;

        if (textoUI == null || texts == null || texts.Count == 0) return;

        if (selectedText < 0 || endText >= texts.Count || selectedText > endText)
        {
            Debug.LogWarning($"Índices inválidos en MostrarDialogos: selectedText={selectedText}, endText={endText}, total={texts.Count}");
            return;
        }

        estaMostrando = true;
        textoUI.text = texts[selectedText];
        textoUI.enabled = true;

        if (imageText != null)
        {
            imageText.enabled = true;
        }

        rutinaActual = StartCoroutine(RutinaMostrarTextos(texts, selectedText, endText));
    }

    IEnumerator RutinaMostrarTextos(List<string> texts, int selectedText, int endText)
    {
        yield return null;
        yield return EsperarAQueSuelteClick();

        for (int i = selectedText; i <= endText; i++)
        {
            textoUI.text = texts[i];

            yield return null;

            yield return EsperarAQuePresioneClick();
            yield return EsperarAQueSuelteClick();
        }

        textoUI.text = "";
        textoUI.enabled = false;

        if (imageText != null)
        {
            imageText.enabled = false;
        }

        HideAllCloseUps();

        estaMostrando = false;

        OnDialogosTerminados?.Invoke();
    }

    private IEnumerator EsperarAQuePresioneClick()
    {
        while (!SeHizoClick())
        {
            yield return null;
        }
    }

    private IEnumerator EsperarAQueSuelteClick()
    {
        while (SeMantienePresionado())
        {
            yield return null;
        }
    }

    private bool SeHizoClick()
    {
        bool mouseClick = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool touchClick = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        bool spaceClick = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        return mouseClick || touchClick || spaceClick;
    }

    private bool SeMantienePresionado()
    {
        bool mouseHold = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool touchHold = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed;
        bool spaceHold = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;

        return mouseHold || touchHold || spaceHold;
    }
}