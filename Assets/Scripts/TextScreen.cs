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

    [Header("UI y Texto")]
    public TextMeshProUGUI textoUI;
    [SerializeField] private Image imageText;
    [SerializeField] private List<CloseUpPair> closeUps = new List<CloseUpPair>();

    [Header("Animación de texto")]
    [Tooltip("Tiempo en segundos entre cada letra")]
    [SerializeField] private float velocidadLetra = 0.03f;

    public event Action OnDialogosTerminados;

    private Coroutine rutinaActual;
    private Coroutine rutinaParpadeo;
    private bool estaMostrando = false;

    void Awake()
    {
        if (textoUI == null)
        {
            Debug.LogError("¡Falta asignar el componente TextMeshProUGUI en el inspector!", this);
        }

        if (imageText != null)
        {
            imageText.enabled = true;
            SetImageAlpha(imageText, 0f);
        }

        if (textoUI != null)
        {
            textoUI.enabled = true;
            SetTextAlpha(textoUI, 0f);
        }

        HideAllCloseUps();
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        if (img == null) return;
        img.canvasRenderer.SetAlpha(alpha);
    }

    private void SetTextAlpha(TextMeshProUGUI tmp, float alpha)
    {
        if (tmp == null) return;
        tmp.alpha = alpha;
    }

    private void PrepararTexto(TextMeshProUGUI tmp, string contenido, int caracteresVisibles = int.MaxValue)
    {
        if (tmp == null) return;

        if (tmp.font != null && !string.IsNullOrEmpty(contenido))
        {
            tmp.font.TryAddCharacters(contenido);
        }

        tmp.text = contenido;
        tmp.maxVisibleCharacters = caracteresVisibles;
        tmp.ForceMeshUpdate();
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

        if (pair.closeUpText != null)
        {
            PrepararTexto(pair.closeUpText, pair.closeUpText.text);
        }

        SetImageAlpha(pair.partUp, 1f);
        SetImageAlpha(pair.partDown, 1f);
        SetTextAlpha(pair.closeUpText, 1f);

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
            float tiempoEspera = MsToSeconds(pair.espera);
            float esperaAleatoria = UnityEngine.Random.Range(tiempoEspera - 0.25f, tiempoEspera + 0.5f);
            yield return new WaitForSeconds(esperaAleatoria);

            SetImageAlpha(pair.partUp, 0f);
            SetImageAlpha(pair.wink, 1f);

            float duracionParpadeo = MsToSeconds(pair.parpadeo);
            yield return new WaitForSeconds(duracionParpadeo);

            SetImageAlpha(pair.wink, 0f);
            SetImageAlpha(pair.partUp, 1f);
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

            if (pair.partUp != null) { pair.partUp.enabled = true; SetImageAlpha(pair.partUp, 0f); }
            if (pair.partDown != null) { pair.partDown.enabled = true; SetImageAlpha(pair.partDown, 0f); }
            if (pair.wink != null) { pair.wink.enabled = true; SetImageAlpha(pair.wink, 0f); }
            if (pair.closeUpText != null) { pair.closeUpText.enabled = true; SetTextAlpha(pair.closeUpText, 0f); }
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

        PrepararTexto(textoUI, texts[selectedText], 0);

        SetTextAlpha(textoUI, 1f);
        SetImageAlpha(imageText, 1f);

        rutinaActual = StartCoroutine(RutinaMostrarTextos(texts, selectedText, endText));
    }

    IEnumerator RutinaMostrarTextos(List<string> texts, int selectedText, int endText)
    {
        yield return null;
        yield return EsperarAQueSuelteClick();

        for (int i = selectedText; i <= endText; i++)
        {
            if (i > selectedText)
            {
                PrepararTexto(textoUI, texts[i], 0);
                SetTextAlpha(textoUI, 1f);
            }

            yield return StartCoroutine(EscribirTextoAnimado());

            yield return EsperarAQueSuelteClick();

            yield return EsperarAQuePresioneClick();
            yield return EsperarAQueSuelteClick();
        }

        estaMostrando = false;
        OnDialogosTerminados?.Invoke();
    }

    private IEnumerator EscribirTextoAnimado()
    {
        int totalCaracteres = textoUI.textInfo.characterCount;
        int visibles = 0;
        float temporizador = 0f;

        while (visibles < totalCaracteres)
        {
            // Si el jugador hace click mientras se escribe, mostramos todo de golpe
            if (SeHizoClick())
            {
                textoUI.maxVisibleCharacters = totalCaracteres;
                yield break;
            }

            temporizador += Time.deltaTime;
            while (temporizador >= velocidadLetra && visibles < totalCaracteres)
            {
                temporizador -= velocidadLetra;
                visibles++;
                textoUI.maxVisibleCharacters = visibles;
            }

            yield return null;
        }

        textoUI.maxVisibleCharacters = totalCaracteres;
    }

    public void OcultarTodo()
    {
        SetTextAlpha(textoUI, 0f);
        SetImageAlpha(imageText, 0f);
        if (textoUI != null)
        {
            textoUI.text = "";
            textoUI.maxVisibleCharacters = int.MaxValue;
        }
        HideAllCloseUps();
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