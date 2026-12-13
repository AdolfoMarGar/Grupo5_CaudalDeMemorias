using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Prologo : MonoBehaviour
{
    [Tooltip("CanvasBase texto")]
    [SerializeField] private Canvas canvaText;
    [SerializeField] private TextScreen textScreen;

    [Header("=== Otros ===")]

    [SerializeField] private Npcs mc;
    [SerializeField] private Npcs ab;
    [SerializeField] private SceneObject arbol;
    [SerializeField] private List<InfiniteQuadScroll> scroll2DBg;
    [SerializeField] private List<InfiniteQuadScroll> scroll2DFg;
    [SerializeField] private SpriteRenderer cuadradoNegro;
    [SerializeField] private SpriteRenderer cuadradoBlanco;
    [SerializeField] private SpriteRenderer cuadradoAmarillo;
    [SerializeField] private SpriteRenderer CirculoAmarilloArbol;
    [SerializeField] private Canvas canvaFondoNegro;
    [SerializeField] private Canvas canvaFondoBlanco;
    [SerializeField] private TextScreen textScreenFondoNegro;
    [SerializeField] private TextScreen textScreenFondoBlanco;
    [SerializeField] private Camera cam;
    [SerializeField] private TreeMinigame treeMinigame;
    [SerializeField] private Camera normalCamera;
    [SerializeField] private Camera secondaryCamera;
    [SerializeField] private GameObject luzPostMinigame;
    public bool mcAndando = true;
    public bool abAndando = true;
    public bool mcJuntos = true;
    public bool abJuntos = true;
    [SerializeField] private AnimatorController animatorMc;
    [SerializeField] private AnimatorController animatorAb;

    [Header("Skip Prólogo")]
    [SerializeField] private GameObject canvaSkip;
    [SerializeField] private Button botonSkip;
    [SerializeField] private Image barraProgresoSkip;
    [SerializeField] private float tiempoHoldSkip = 3f;

    private enum ModoSkip
    {
        Ninguno,
        HaciaMinijuego,
        HaciaFinalPostMinijuego
    }

    private ModoSkip modoSkipActual = ModoSkip.Ninguno;
    private Coroutine corrutinaHoldSkip;
    private bool estaManteniendoSkip = false;
    private bool yaSaltoEnFaseActual = false;
    private bool saltandoAlMinijuego = false;
    private Coroutine corrutinaPrincipal;
    private Coroutine corrutinaTramoActual;
    private Coroutine corrutinaDialogoActual;
    private Coroutine corrutinaLuzCreciente;
    private Coroutine corrutinaFundidoPostMinigame;
    private bool prologoCancelado = false;
    private bool postMinigameCancelado = false;
    private bool cancelarDialogoEnCurso = false;

    // --- Banderas de estado de cada etapa de movimiento ---
    private bool pasoArbolIntroducido = false;
    private bool pasoMcAnduvoAlArbol = false;
    private bool abueloActivado = false;
    private bool pasoMcCorrioAlAb = false;
    private bool pasoMcSeparadaDeAb = false;
    private bool pasoAbAnduvoAlArbol = false;
    private bool pasoMcCercaDeAb = false;
    private bool pasoMcCorrioAlArbol = false;

    // --- Seguimiento del movimiento activo y la cola en segundo plano ---
    private bool movimientoActivo = false;
    private Coroutine corrutinaMovimientosBg;

    // --- Control del temblor de MC para poder cancelarlo limpiamente al hacer skip ---
    private Coroutine corrutinaTemblar;
    private Vector3 posAntesDeTemblar;
    private bool estaTemblando = false;

    private enum CloseUp
    {
        Ninguno = -1,
        Mc = 0,
        Ab = 1,
        AbPre = 2
    }

    void Start()
    {
        ab.gameObject.SetActive(false);
        arbol.gameObject.SetActive(false);
        secondaryCamera.enabled = false;
        luzPostMinigame.SetActive(false);

        ResetearBanderasCoreografia();

        ConfigurarEventosBotonSkip();
        ActivarBotonSkip(ModoSkip.HaciaMinijuego);
        corrutinaPrincipal = StartCoroutine(SecuenciaPrologo());
    }

    private void ResetearBanderasCoreografia()
    {
        pasoArbolIntroducido = false;
        pasoMcAnduvoAlArbol = false;
        abueloActivado = false;
        pasoMcCorrioAlAb = false;
        pasoMcSeparadaDeAb = false;
        pasoAbAnduvoAlArbol = false;
        pasoMcCercaDeAb = false;
        pasoMcCorrioAlArbol = false;
        movimientoActivo = false;
        cancelarDialogoEnCurso = false;
        postMinigameCancelado = false;
        corrutinaMovimientosBg = null;
        corrutinaLuzCreciente = null;
        corrutinaFundidoPostMinigame = null;
        estaTemblando = false;
        corrutinaTemblar = null;
    }

    private Coroutine LanzarMovimiento(IEnumerator rutinaMovimiento)
    {
        return StartCoroutine(rutinaMovimiento);
    }

    private Coroutine LanzarMovimientoRegistrado(IEnumerator rutinaMovimiento, System.Action alCompletar = null)
    {
        return StartCoroutine(EnvolverMovimiento(rutinaMovimiento, alCompletar));
    }

    private IEnumerator EnvolverMovimiento(IEnumerator rutinaMovimiento, System.Action alCompletar)
    {
        movimientoActivo = true;
        yield return StartCoroutine(rutinaMovimiento);
        alCompletar?.Invoke();
        movimientoActivo = false;
    }

    IEnumerator SecuenciaPrologo()
    {
        prologoCancelado = false;
        ActivarBotonSkip(ModoSkip.HaciaMinijuego);

        corrutinaTramoActual = StartCoroutine(SecuenciaPrologoSkipeable());
        yield return corrutinaTramoActual;

        if (prologoCancelado) yield break;

        corrutinaTramoActual = StartCoroutine(SecuenciaMinijuegoYFinal(venimosDeSkip: false));
        yield return corrutinaTramoActual;
    }

    private void ConfigurarEventosBotonSkip()
    {
        if (botonSkip == null) return;

        EventTrigger trigger = botonSkip.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = botonSkip.gameObject.AddComponent<EventTrigger>();
        }

        trigger.triggers.Clear();

        EventTrigger.Entry entryDown = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerDown
        };
        entryDown.callback.AddListener((_) => IniciarHoldSkip());
        trigger.triggers.Add(entryDown);

        EventTrigger.Entry entryUp = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerUp
        };
        entryUp.callback.AddListener((_) => CancelarHoldSkip());
        trigger.triggers.Add(entryUp);

        EventTrigger.Entry entryExit = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit
        };
        entryExit.callback.AddListener((_) => CancelarHoldSkip());
        trigger.triggers.Add(entryExit);
    }

    private void ActivarBotonSkip(ModoSkip nuevoModo)
    {
        modoSkipActual = nuevoModo;
        yaSaltoEnFaseActual = false;
        estaManteniendoSkip = false;

        if (corrutinaHoldSkip != null)
        {
            StopCoroutine(corrutinaHoldSkip);
            corrutinaHoldSkip = null;
        }

        if (barraProgresoSkip != null) barraProgresoSkip.fillAmount = 0f;
        if (botonSkip != null) botonSkip.interactable = true;
        if (canvaSkip != null) canvaSkip.SetActive(true);
    }

    private void DesactivarBotonSkip()
    {
        modoSkipActual = ModoSkip.Ninguno;
        estaManteniendoSkip = false;

        if (corrutinaHoldSkip != null)
        {
            StopCoroutine(corrutinaHoldSkip);
            corrutinaHoldSkip = null;
        }

        if (barraProgresoSkip != null) barraProgresoSkip.fillAmount = 0f;
        if (botonSkip != null) botonSkip.interactable = false;
        if (canvaSkip != null) canvaSkip.SetActive(false);
    }

    public void IniciarHoldSkip()
    {
        if (modoSkipActual == ModoSkip.Ninguno || yaSaltoEnFaseActual || estaManteniendoSkip) return;

        estaManteniendoSkip = true;
        if (corrutinaHoldSkip != null) StopCoroutine(corrutinaHoldSkip);
        corrutinaHoldSkip = StartCoroutine(ProcesarHoldSkip());
    }

    public void CancelarHoldSkip()
    {
        if (yaSaltoEnFaseActual) return;

        estaManteniendoSkip = false;
        if (corrutinaHoldSkip != null)
        {
            StopCoroutine(corrutinaHoldSkip);
            corrutinaHoldSkip = null;
        }

        if (barraProgresoSkip != null)
        {
            barraProgresoSkip.fillAmount = 0f;
        }
    }

    private IEnumerator ProcesarHoldSkip()
    {
        float timer = 0f;

        while (timer < tiempoHoldSkip)
        {
            if (!estaManteniendoSkip || yaSaltoEnFaseActual || modoSkipActual == ModoSkip.Ninguno)
            {
                if (barraProgresoSkip != null) barraProgresoSkip.fillAmount = 0f;
                yield break;
            }

            timer += Time.deltaTime;
            if (barraProgresoSkip != null)
            {
                barraProgresoSkip.fillAmount = Mathf.Clamp01(timer / tiempoHoldSkip);
            }

            yield return null;
        }

        if (barraProgresoSkip != null) barraProgresoSkip.fillAmount = 1f;

        if (modoSkipActual == ModoSkip.HaciaMinijuego)
        {
            SaltarDirectamenteAlMinijuegoArbol();
        }
        else if (modoSkipActual == ModoSkip.HaciaFinalPostMinijuego)
        {
            SaltarAlUltimoMensajeMc();
        }
    }

    public void SaltarDirectamenteAlMinijuegoArbol()
    {
        if (yaSaltoEnFaseActual) return;
        yaSaltoEnFaseActual = true;
        saltandoAlMinijuego = true;
        prologoCancelado = true;
        cancelarDialogoEnCurso = true;

        if (corrutinaDialogoActual != null) { StopCoroutine(corrutinaDialogoActual); corrutinaDialogoActual = null; }
        if (corrutinaLuzCreciente != null) { StopCoroutine(corrutinaLuzCreciente); corrutinaLuzCreciente = null; }
        if (corrutinaTramoActual != null) { StopCoroutine(corrutinaTramoActual); corrutinaTramoActual = null; }
        if (corrutinaPrincipal != null) { StopCoroutine(corrutinaPrincipal); corrutinaPrincipal = null; }

        // Si estaba temblando en ese instante, lo detenemos y restauramos su posición
        if (estaTemblando)
        {
            if (corrutinaTemblar != null) StopCoroutine(corrutinaTemblar);
            if (mc != null) mc.transform.position = posAntesDeTemblar;
            estaTemblando = false;
            corrutinaTemblar = null;
        }

        DesactivarBotonSkip();

        // Parar y ocultar textos al instante sin desactivar los Canvas
        LimpiarTodosLosTextos();

        // Bloqueamos el minijuego desde ya para que no sea interactuable durante la transición
        if (treeMinigame != null) treeMinigame.textOngoing = true;

        // El movimiento en curso (movimientoActivo == true) no se detiene: terminará y encadenará el resto
        corrutinaPrincipal = StartCoroutine(SecuenciaMinijuegoYFinal(venimosDeSkip: true));
    }

    public void SaltarAlUltimoMensajeMc()
    {
        if (yaSaltoEnFaseActual) return;
        yaSaltoEnFaseActual = true;
        postMinigameCancelado = true;
        cancelarDialogoEnCurso = true;

        if (corrutinaDialogoActual != null) { StopCoroutine(corrutinaDialogoActual); corrutinaDialogoActual = null; }
        if (corrutinaFundidoPostMinigame != null) { StopCoroutine(corrutinaFundidoPostMinigame); corrutinaFundidoPostMinigame = null; }
        if (corrutinaTramoActual != null) { StopCoroutine(corrutinaTramoActual); corrutinaTramoActual = null; }
        if (corrutinaPrincipal != null) { StopCoroutine(corrutinaPrincipal); corrutinaPrincipal = null; }

        DesactivarBotonSkip();
        LimpiarTodosLosTextos();

        // Aseguramos que no quede ningún bloque de pantalla tapando la escena
        if (cuadradoAmarillo != null) StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 0f));
        if (cuadradoNegro != null) StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0f));
        if (cuadradoBlanco != null) StartCoroutine(FundidoBloque(cuadradoBlanco, 0f, 0f));

        corrutinaPrincipal = StartCoroutine(SecuenciaFinalUltimoMensajeYActo1(venimosDeSkipPostMinigame: true));
    }

    private void LimpiarTodosLosTextos()
    {
        if (treeMinigame != null) treeMinigame.textOngoing = false;

        if (textScreen != null)
        {
            textScreen.HideAllCloseUps();
            textScreen.OcultarTodo();
        }
        if (textScreenFondoNegro != null)
        {
            textScreenFondoNegro.HideAllCloseUps();
            textScreenFondoNegro.OcultarTodo();
        }
        if (textScreenFondoBlanco != null)
        {
            textScreenFondoBlanco.HideAllCloseUps();
            textScreenFondoBlanco.OcultarTodo();
        }
    }

    private IEnumerator ContinuarMovimientosPendientesEnSegundoPlano()
    {
        // 0. Si al pulsar skip había un desplazamiento a medias, esperamos a que termine completamente
        yield return new WaitWhile(() => movimientoActivo);

        // 1. Introducir árbol y frenar el scroll
        if (!pasoArbolIntroducido)
        {
            yield return LanzarMovimientoRegistrado(IntroducirArbol(), () => pasoArbolIntroducido = true);
        }

        // 2. MC camina hacia el árbol
        if (!pasoMcAnduvoAlArbol)
        {
            yield return LanzarMovimientoRegistrado(AndarMcAlArbol(), () => pasoMcAnduvoAlArbol = true);
        }

        // 3. Aparece el abuelo
        if (!abueloActivado && ab != null)
        {
            ab.gameObject.SetActive(true);
            abueloActivado = true;
        }

        // 4. MC corre hacia el abuelo
        if (!pasoMcCorrioAlAb)
        {
            yield return LanzarMovimientoRegistrado(CorrerMcAlAb(), () => pasoMcCorrioAlAb = true);
        }

        // 5. MC se separa ligeramente del abuelo
        if (!pasoMcSeparadaDeAb)
        {
            yield return LanzarMovimientoRegistrado(SepararMcAlAb(), () => pasoMcSeparadaDeAb = true);
        }

        // 6. El abuelo camina hacia el árbol
        if (!pasoAbAnduvoAlArbol)
        {
            yield return LanzarMovimientoRegistrado(AndarAbAlArbol(), () => pasoAbAnduvoAlArbol = true);
        }

        // 7. MC se coloca detrás del abuelo
        if (!pasoMcCercaDeAb)
        {
            yield return LanzarMovimientoRegistrado(AcercarMcDetrasDeAb(), () => pasoMcCercaDeAb = true);
        }

        // 8. MC corre junto al árbol (posición final pre-minijuego)
        if (!pasoMcCorrioAlArbol)
        {
            yield return LanzarMovimientoRegistrado(CorrerMcAlArbol(), () => pasoMcCorrioAlArbol = true);
        }

        if (arbol != null)
        {
            CentrarCamaraEnX(cam, arbol.gameObject.transform);
        }

        corrutinaMovimientosBg = null;
    }

    public void ToggleCamera()
    {
        bool useSecondary = secondaryCamera != null && !secondaryCamera.enabled;
        if (secondaryCamera != null) secondaryCamera.enabled = useSecondary;
        if (normalCamera != null) normalCamera.enabled = !useSecondary;
    }

    void Update()
    {
    }

    private IEnumerator Hablar(Interactable personaje, CloseUp retrato, bool mantenerAbierto = false, int? idTextGroup = null)
    {
        if (prologoCancelado && !saltandoAlMinijuego) yield break;
        corrutinaDialogoActual = StartCoroutine(TextoInteractable(personaje, canvaText, textScreen, (int)retrato, mantenerAbierto, idTextGroup));
        yield return corrutinaDialogoActual;
        corrutinaDialogoActual = null;
    }

    private IEnumerator TextoNegro(bool mantenerAbierto = false, int? idTextGroup = null)
    {
        if (prologoCancelado && !saltandoAlMinijuego) yield break;
        corrutinaDialogoActual = StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, mantenerAbierto, idTextGroup));
        yield return corrutinaDialogoActual;
        corrutinaDialogoActual = null;
    }

    private IEnumerator TextoBlanco(bool mantenerAbierto = false, int? idTextGroup = null)
    {
        if (prologoCancelado && !saltandoAlMinijuego) yield break;
        corrutinaDialogoActual = StartCoroutine(TextoInteractable(ab, canvaFondoBlanco, textScreenFondoBlanco, -1, mantenerAbierto, idTextGroup));
        yield return corrutinaDialogoActual;
        corrutinaDialogoActual = null;
    }

    private IEnumerator SecuenciaPrologoSkipeable()
    {
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 2f));
        if (prologoCancelado) yield break;

        animatorMc.AndarR();
        yield return new WaitForSeconds(1.5f);
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [0]
        if (prologoCancelado) yield break;
        yield return new WaitForSeconds(3f);
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [1]
        if (prologoCancelado) yield break;
        yield return new WaitForSeconds(2f);
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [2]
        if (prologoCancelado) yield break;

        var rend = scroll2DFg[0].GetComponent<Renderer>();
        yield return new WaitUntil(() =>
        {
            float x = rend.material.mainTextureOffset.x;
            return Mathf.Abs(x - 0.7f) <= 0.01f || (x >= 0.7f && x < 0.75f);
        });
        if (prologoCancelado) yield break;

        yield return LanzarMovimientoRegistrado(IntroducirArbol(), () => pasoArbolIntroducido = true);
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [3]
        if (prologoCancelado) yield break;

        yield return LanzarMovimientoRegistrado(AndarMcAlArbol(), () => pasoMcAnduvoAlArbol = true);
        if (prologoCancelado) yield break;

        yield return new WaitForSeconds(1f);
        if (prologoCancelado) yield break;
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f));
        if (prologoCancelado) yield break;
        yield return new WaitForSeconds(1f);
        if (prologoCancelado) yield break;

        yield return TextoNegro(); // mc [4]
        if (prologoCancelado) yield break;
        yield return new WaitForSeconds(1f);
        if (prologoCancelado) yield break;

        yield return TextoNegro(); // mc [5]
        if (prologoCancelado) yield break;

        Debug.Log("Activamos abuelo");
        ab.gameObject.SetActive(true);
        abueloActivado = true;

        yield return Hablar(ab, CloseUp.AbPre); // ab [0]
        if (prologoCancelado) yield break;
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0.3f));
        if (prologoCancelado) yield break;

        yield return new WaitForSeconds(1f);
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [6]
        if (prologoCancelado) yield break;
        animatorMc.BaseL();

        yield return Hablar(mc, CloseUp.Mc, true); // mc [7]
        if (prologoCancelado) yield break;

        yield return LanzarMovimientoRegistrado(CorrerMcAlAb(), () => pasoMcCorrioAlAb = true);
        if (prologoCancelado) yield break;

        posAntesDeTemblar = mc.transform.position;
        estaTemblando = true;
        corrutinaTemblar = StartCoroutine(TemblarMc(Mathf.Infinity, 0.01f));

        yield return Hablar(mc, CloseUp.Mc); // mc [8]
        if (prologoCancelado)
        {
            if (corrutinaTemblar != null) StopCoroutine(corrutinaTemblar);
            mc.transform.position = posAntesDeTemblar;
            estaTemblando = false;
            corrutinaTemblar = null;
            yield break;
        }
        yield return Hablar(ab, CloseUp.Ab); // ab [1]

        if (corrutinaTemblar != null) StopCoroutine(corrutinaTemblar);
        mc.transform.position = posAntesDeTemblar;
        estaTemblando = false;
        corrutinaTemblar = null;
        if (prologoCancelado) yield break;

        LanzarMovimientoRegistrado(SepararMcAlAb(), () => pasoMcSeparadaDeAb = true);

        yield return Hablar(mc, CloseUp.Mc); // mc [9]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [2]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [3]
        if (prologoCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc); // mc [10]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [4]
        if (prologoCancelado) yield break;
        yield return new WaitForSeconds(1f);
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [5]
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [11]
        if (prologoCancelado) yield break;
        yield return new WaitForSeconds(1f);
        if (prologoCancelado) yield break;

        yield return Hablar(ab, CloseUp.Ab); // ab [6]
        if (prologoCancelado) yield break;

        yield return LanzarMovimientoRegistrado(AndarAbAlArbol(), () => pasoAbAnduvoAlArbol = true);
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [7]
        if (prologoCancelado) yield break;

        yield return LanzarMovimientoRegistrado(AcercarMcDetrasDeAb(), () => pasoMcCercaDeAb = true);
        if (prologoCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc); // mc [12]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [8]
        if (prologoCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc); // mc [13]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [9]
        if (prologoCancelado) yield break;

        posAntesDeTemblar = mc.transform.position;
        estaTemblando = true;
        corrutinaTemblar = StartCoroutine(TemblarMc(2f, 0.01f));
        yield return corrutinaTemblar;
        estaTemblando = false;
        corrutinaTemblar = null;
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [14]
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f));
        if (prologoCancelado) yield break;
        yield return TextoNegro(); // mc [15]
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoBlanco, 1f, 1.5f));
        if (prologoCancelado) yield break;
        yield return TextoBlanco(); // ab [10]
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoBlanco, 0f, 0.5f));
        if (prologoCancelado) yield break;
        yield return TextoNegro(); // mc [16]
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 0.3f));
        if (prologoCancelado) yield break;
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 0.3f));
        if (prologoCancelado) yield break;
        yield return TextoNegro(); // mc [17]
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 0.3f));
        if (prologoCancelado) yield break;
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 0.3f));
        if (prologoCancelado) yield break;
        yield return TextoNegro(); // mc [18]
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 1.5f));
        if (prologoCancelado) yield break;
        yield return TextoInteractable(mc, canvaFondoBlanco, textScreenFondoBlanco, -1); // mc [19]
        if (prologoCancelado) yield break;

        CentrarCamaraEnX(cam, arbol.gameObject.transform);
        yield return new WaitForSeconds(0.5f);
        if (prologoCancelado) yield break;

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0f));
        if (prologoCancelado) yield break;
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 1.5f));
        if (prologoCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc); // mc [20]
        if (prologoCancelado) yield break;
        animatorAb.BaseL();
        yield return Hablar(ab, CloseUp.Ab); // ab [11]
        if (prologoCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc); // mc [21]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [12]
        if (prologoCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc); // mc [22]
        if (prologoCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab); // ab [13]
        if (prologoCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc); // mc [23]
        if (prologoCancelado) yield break;

        yield return LanzarMovimientoRegistrado(CorrerMcAlArbol(), () => pasoMcCorrioAlArbol = true);
        if (prologoCancelado) yield break;

        corrutinaLuzCreciente = StartCoroutine(LuzCreciente(CirculoAmarilloArbol, 50, 4));
        yield return corrutinaLuzCreciente;
        corrutinaLuzCreciente = null;
    }

    private IEnumerator SecuenciaMinijuegoYFinal(bool venimosDeSkip)
    {
        DesactivarBotonSkip();

        if (venimosDeSkip)
        {
            // 1. Ocultar textos residuales y asegurar bloqueo del minijuego
            LimpiarTodosLosTextos();
            if (treeMinigame != null) treeMinigame.textOngoing = true;

            // 2. Fade in amarillo inmediato para tapar la transición
            yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 0.5f));

            // 3. Con la pantalla ya tapada en amarillo, limpiamos el resto al instante
            if (cuadradoNegro != null) StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0f));
            if (cuadradoBlanco != null) StartCoroutine(FundidoBloque(cuadradoBlanco, 0f, 0f));
            if (CirculoAmarilloArbol != null) StartCoroutine(FundidoBloque(CirculoAmarilloArbol, 0f, 0f));

            Canvas[] canvasDialogo = { canvaText, canvaFondoNegro, canvaFondoBlanco };
            foreach (Canvas c in canvasDialogo)
            {
                if (c != null)
                {
                    CanvasGroup cg = c.GetComponent<CanvasGroup>();
                    if (cg != null)
                    {
                        cg.alpha = 1f;
                        cg.interactable = true;
                        cg.blocksRaycasts = true;
                    }
                }
            }

            // 4. Cambiamos a la cámara del minijuego
            ToggleCamera();

            // 5. Lanzamos en segundo plano el resto de movimientos sin conversaciones
            corrutinaMovimientosBg = StartCoroutine(ContinuarMovimientosPendientesEnSegundoPlano());

            // 6. Fade out amarillo en paralelo mientras ya sale el primer diálogo del abuelo
            StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 1.5f));
        }
        else
        {
            if (treeMinigame != null) treeMinigame.textOngoing = true;

            ToggleCamera();
            yield return StartCoroutine(FundidoBloque(CirculoAmarilloArbol, 0f, 1.5f));
        }

        // Aparece al instante con el minijuego y mantiene textOngoing = true hasta que el jugador lo cierra
        yield return Hablar(ab, CloseUp.Ab, false, 17); // texto abuelo

        yield return new WaitUntil(() => treeMinigame.ramasLimpias);

        yield return Hablar(mc, CloseUp.Mc, false, 29); // texto mc
        yield return Hablar(ab, CloseUp.Ab, false, 18); // texto abuelo

        int ultimoAvisoFallos = 0;
        while (!treeMinigame.ended)
        {
            int fallosActuales = treeMinigame.fallosGlyphs;
            if (fallosActuales > 0 && fallosActuales % 5 == 0 && fallosActuales != ultimoAvisoFallos)
            {
                ultimoAvisoFallos = fallosActuales;
                yield return Hablar(ab, CloseUp.Ab, false, 19);
            }
            yield return null;
        }
        yield return new WaitUntil(() => treeMinigame.ended);
        yield return Hablar(ab, CloseUp.Ab, false, 20); // texto abuelo
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 1.5f));

        // Salvaguarda: si el jugador terminó el minijuego antes de que acabaran los desplazamientos de fondo
        if (corrutinaMovimientosBg != null)
        {
            yield return corrutinaMovimientosBg;
        }

        ToggleCamera();
        StartCoroutine(PulsoLuz(luzPostMinigame, 3f, 2f));

        // Reactivamos el botón de skip para saltar los diálogos post-minijuego hasta el último mensaje de MC
        postMinigameCancelado = false;
        ActivarBotonSkip(ModoSkip.HaciaFinalPostMinijuego);

        corrutinaTramoActual = StartCoroutine(SecuenciaPostMinijuegoSkipeable());
        yield return corrutinaTramoActual;
        corrutinaTramoActual = null;

        if (postMinigameCancelado) yield break;

        corrutinaTramoActual = StartCoroutine(SecuenciaFinalUltimoMensajeYActo1(venimosDeSkipPostMinigame: false));
        yield return corrutinaTramoActual;
    }

    private IEnumerator SecuenciaPostMinijuegoSkipeable()
    {
        corrutinaFundidoPostMinigame = StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 1.5f));
        yield return corrutinaFundidoPostMinigame;
        corrutinaFundidoPostMinigame = null;
        if (postMinigameCancelado) yield break;

        yield return Hablar(mc, CloseUp.Mc, false, 24); // mc [24]
        if (postMinigameCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab, false, 14); // ab [14]
        if (postMinigameCancelado) yield break;
        yield return Hablar(ab, CloseUp.Ab, false, 15); // ab [15]
        if (postMinigameCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc, false, 25); // mc [25]
        if (postMinigameCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc, false, 26); // mc [26]
        if (postMinigameCancelado) yield break;
        yield return Hablar(mc, CloseUp.Mc, false, 27); // mc [27]
        if (postMinigameCancelado) yield break;

        if (animatorMc != null) animatorMc.BaseL();

        yield return Hablar(ab, CloseUp.Ab, false, 16); // ab [16]
    }

    private IEnumerator SecuenciaFinalUltimoMensajeYActo1(bool venimosDeSkipPostMinigame)
    {
        DesactivarBotonSkip();

        if (venimosDeSkipPostMinigame)
        {
            yield return null;
        }

        if (animatorMc != null) animatorMc.BaseL();

        yield return Hablar(mc, CloseUp.Mc, false, 28); // mc [28] (último mensaje del mc)

        yield return LanzarMovimiento(AcercarMcAlAbueloParaIrse());

        LanzarMovimiento(CaminarJuntosIzquierda(10f, 2.2f));
        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f));

        SceneManager.LoadScene("Acto 1");
    }

    IEnumerator CorrerMcAlArbol()
    {
        if (animatorMc != null) animatorMc.AndarR();
        if (animatorAb != null) animatorAb.BaseR();

        float velocidad = 4f;
        Vector3 destino = new Vector3(
            arbol.transform.position.x - 0.7f,
            mc.transform.position.y,
            mc.transform.position.z
        );

        while (Mathf.Abs(mc.transform.position.x - destino.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destino,
                velocidad * Time.deltaTime
            );

            yield return null;
        }

        mc.transform.position = destino;
        if (animatorMc != null) animatorMc.BaseR();
    }

    public static void CentrarCamaraEnX(Camera camara, Transform objetivo, float offsetX = 0f)
    {
        if (camara == null || objetivo == null) return;

        Transform camTransform = camara.transform;
        camTransform.position = new Vector3(
            objetivo.position.x + offsetX,
            camTransform.position.y,
            camTransform.position.z
        );
    }

    IEnumerator CorrerMcAlAb()
    {
        if (animatorMc != null) animatorMc.AndarL();

        float velocidad = 8f;
        Vector3 destino = new Vector3(
            ab.transform.position.x + 0.3f,
            mc.transform.position.y,
            mc.transform.position.z
        );

        while (Mathf.Abs(mc.transform.position.x - destino.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destino,
                velocidad * Time.deltaTime
            );

            yield return null;
        }

        mc.transform.position = destino;
        if (animatorMc != null) animatorMc.BaseL();
    }

    IEnumerator SepararMcAlAb()
    {
        float velocidad = 10f;
        Vector3 destino = new Vector3(
            ab.transform.position.x + 0.8f,
            mc.transform.position.y,
            mc.transform.position.z
        );

        while (Mathf.Abs(mc.transform.position.x - destino.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destino,
                velocidad * Time.deltaTime
            );

            yield return null;
        }

        mc.transform.position = destino;
        if (animatorMc != null) animatorMc.BaseL();
    }

    IEnumerator IntroducirArbol()
    {
        if (animatorMc != null) animatorMc.AndarR();

        var rendererFg = scroll2DFg[0].GetComponent<Renderer>();

        arbol.gameObject.SetActive(true);

        float anchoEscenario = rendererFg.bounds.size.x;
        float velocidad = scroll2DBg[0].scrollSpeed * anchoEscenario;

        float tiempo = 0f;
        while (tiempo < 3f)
        {
            arbol.gameObject.transform.Translate(Vector3.left * velocidad * Time.deltaTime, Space.World);
            tiempo += Time.deltaTime;
            yield return null;
        }

        foreach (var scroll2D in scroll2DFg)
        {
            if (scroll2D != null) scroll2D.scrollSpeed = 0f;
        }

        foreach (var scroll2D in scroll2DBg)
        {
            if (scroll2D != null) scroll2D.scrollSpeed = 0f;
        }

        if (animatorMc != null) animatorMc.BaseR();
        pasoArbolIntroducido = true;
    }

    IEnumerator AndarMcAlArbol()
    {
        if (animatorMc != null) animatorMc.AndarR();

        float velocidad = 2f;
        Vector3 destino = new Vector3(
            arbol.transform.position.x,
            mc.transform.position.y,
            mc.transform.position.z
        );

        while (Mathf.Abs(mc.transform.position.x - destino.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destino,
                velocidad * Time.deltaTime
            );

            yield return null;
        }

        mc.transform.position = destino;
        if (animatorMc != null) animatorMc.BaseR();
    }

    private IEnumerator TextoInteractable(
        Interactable interact,
        Canvas canva,
        TextScreen targetTextScreen,
        int closeUpId,
        bool mantenerAbierto = false,
        int? idTextGroup = null)
    {
        if (prologoCancelado && !saltandoAlMinijuego) yield break;

        if (interact == null || targetTextScreen == null)
        {
            Debug.LogError("Falta asignar Interactable o TextScreen en Prologo.", this);
            yield break;
        }

        cancelarDialogoEnCurso = false;
        if (treeMinigame != null) treeMinigame.textOngoing = true;

        int indiceAMostrar = idTextGroup.HasValue ? idTextGroup.Value : interact.GetSelectedTextGroup();
        var grupos = interact.GetTextGroups();

        if (grupos == null || indiceAMostrar < 0 || indiceAMostrar >= grupos.Count)
        {
            Debug.LogWarning($"[Prologo] '{interact.name}' no tiene grupo en el índice {indiceAMostrar} (Total: {grupos?.Count ?? 0}). Saltando diálogo.", this);
            if (!mantenerAbierto)
            {
                targetTextScreen.OcultarTodo();
            }
            yield break;
        }

        DialogueLineGroup grupo = interact.GetTextGroup(indiceAMostrar);

        if (!TieneTextoValido(grupo))
        {
            Debug.LogWarning($"[Prologo] El grupo {indiceAMostrar} en '{interact.name}' está vacío. Saltando diálogo.", this);
            if (!idTextGroup.HasValue)
            {
                AvanzarSiguienteGrupo(interact, indiceAMostrar);
            }
            if (!mantenerAbierto)
            {
                targetTextScreen.OcultarTodo();
            }
            yield break;
        }

        if (treeMinigame != null) treeMinigame.textOngoing = true;

        bool dialogosTerminados = false;
        void TerminoElTexto() => dialogosTerminados = true;

        targetTextScreen.OnDialogosTerminados += TerminoElTexto;

        if (closeUpId >= 0)
        {
            targetTextScreen.ShowCloseUp(closeUpId);
        }
        else
        {
            targetTextScreen.HideAllCloseUps();
        }

        targetTextScreen.MostrarDialogos(grupo);

        yield return new WaitUntil(() => dialogosTerminados || cancelarDialogoEnCurso);

        targetTextScreen.OnDialogosTerminados -= TerminoElTexto;

        if (cancelarDialogoEnCurso)
        {
            targetTextScreen.HideAllCloseUps();
            targetTextScreen.OcultarTodo();
            if (treeMinigame != null) treeMinigame.textOngoing = false;
            yield break;
        }

        if (!idTextGroup.HasValue)
        {
            AvanzarSiguienteGrupo(interact, indiceAMostrar);
        }

        if (treeMinigame != null) treeMinigame.textOngoing = false;

        if (!mantenerAbierto)
        {
            targetTextScreen.OcultarTodo();
        }
    }

    private void AvanzarSiguienteGrupo(Interactable interact, int indiceActual)
    {
        var grupos = interact.GetTextGroups();
        if (grupos != null && indiceActual + 1 < grupos.Count)
        {
            interact.SetSelectedTextGroup(indiceActual + 1);
        }
    }

    private bool TieneTextoValido(DialogueLineGroup grupo)
    {
        if (grupo == null || grupo.lines == null || grupo.lines.Count == 0) return false;

        foreach (string linea in grupo.lines)
        {
            if (!string.IsNullOrWhiteSpace(linea)) return true;
        }
        return false;
    }

    IEnumerator FundidoBloque(SpriteRenderer sprite, float alphaObjetivo, float duracion)
    {
        if (sprite == null) yield break;

        sprite.gameObject.SetActive(true);

        yield return null;
        yield return null;

        Color colorActual = sprite.color;
        float alphaInicial = colorActual.a;
        float tiempo = 0f;

        bool desvaneciendo = alphaObjetivo < alphaInicial;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);

            float curvaBase = desvaneciendo
                ? (t * t)
                : 1f - ((1f - t) * (1f - t));

            float tFluido = Mathf.Lerp(t, curvaBase, 0.8f);

            float nuevoAlpha = Mathf.Lerp(alphaInicial, alphaObjetivo, tFluido);
            sprite.color = new Color(colorActual.r, colorActual.g, colorActual.b, nuevoAlpha);
            yield return null;
        }

        sprite.color = new Color(colorActual.r, colorActual.g, colorActual.b, alphaObjetivo);

        if (alphaObjetivo <= 0f)
        {
            sprite.gameObject.SetActive(false);
        }
    }

    public IEnumerator LuzCreciente(
        SpriteRenderer circulo,
        float escalaObjetivo = 60f,
        float duracion = 5.5f)
    {
        if (circulo == null) yield break;

        circulo.gameObject.SetActive(true);

        Transform tr = circulo.transform;
        float zInicial = tr.localScale.z;

        Color colorBase = circulo.color;
        colorBase.a = 1f;
        circulo.color = colorBase;

        tr.localScale = new Vector3(0f, 0f, zInicial);

        float duracionSegura = Mathf.Max(0.0001f, duracion);
        float tiempo = 0f;

        while (tiempo < duracionSegura)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionSegura);

            float escalaActual = Mathf.Lerp(0f, escalaObjetivo, t);
            tr.localScale = new Vector3(escalaActual, escalaActual, zInicial);

            yield return null;
        }

        tr.localScale = new Vector3(escalaObjetivo, escalaObjetivo, zInicial);
        colorBase.a = 1f;
        circulo.color = colorBase;
    }

    IEnumerator AndarAbAlArbol()
    {
        if (animatorMc != null) animatorMc.BaseR();
        float velocidad = 1.8f;
        Vector3 destino = new Vector3(
            arbol.transform.position.x - 2.5f,
            ab.transform.position.y,
            ab.transform.position.z
        );

        if (animatorAb != null)
        {
            if (destino.x >= ab.transform.position.x) animatorAb.AndarR();
            else animatorAb.AndarL();
        }

        while (Mathf.Abs(ab.transform.position.x - destino.x) > 0.01f)
        {
            ab.transform.position = Vector3.MoveTowards(
                ab.transform.position,
                destino,
                velocidad * Time.deltaTime
            );
            yield return null;
        }

        ab.transform.position = destino;
        pasoAbAnduvoAlArbol = true;

        if (animatorAb != null)
        {
            if (arbol.transform.position.x >= ab.transform.position.x) animatorAb.BaseR();
            else animatorAb.BaseL();
        }
    }

    IEnumerator AcercarMcDetrasDeAb()
    {
        float velocidad = 2.2f;
        float offsetDetras = (arbol.transform.position.x >= ab.transform.position.x) ? -0.8f : 0.8f;
        Vector3 destino = new Vector3(
            ab.transform.position.x + offsetDetras,
            mc.transform.position.y,
            mc.transform.position.z
        );

        if (animatorMc != null)
        {
            if (destino.x >= mc.transform.position.x) animatorMc.AndarR();
            else animatorMc.AndarL();
        }

        while (Mathf.Abs(mc.transform.position.x - destino.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destino,
                velocidad * Time.deltaTime
            );
            yield return null;
        }

        mc.transform.position = destino;
        pasoMcCercaDeAb = true;

        if (animatorMc != null)
        {
            if (ab.transform.position.x >= mc.transform.position.x) animatorMc.BaseR();
            else animatorMc.BaseL();
        }
    }

    IEnumerator TemblarMc(float duracion = 2f, float amplitud = 0.001f)
    {
        Vector3 posBase = mc.transform.position;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            float offsetX = Mathf.Sin(tiempo * 45f) * amplitud;
            mc.transform.position = new Vector3(posBase.x + offsetX, posBase.y, posBase.z);

            tiempo += Time.deltaTime;
            yield return null;
        }

        mc.transform.position = posBase;
    }

    IEnumerator AcercarMcAlAbueloParaIrse()
    {
        float velocidad = 2.5f;
        Vector3 destino = new Vector3(
            ab.transform.position.x - 0.57f,
            mc.transform.position.y,
            mc.transform.position.z
        );

        if (animatorMc != null) animatorMc.AndarL();

        while (Mathf.Abs(mc.transform.position.x - destino.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destino,
                velocidad * Time.deltaTime
            );
            yield return null;
        }

        mc.transform.position = destino;
    }

    IEnumerator CaminarJuntosIzquierda(float distancia = 10f, float velocidad = 2.2f)
    {
        Vector3 destinoMc = new Vector3(
            mc.transform.position.x - distancia,
            mc.transform.position.y,
            mc.transform.position.z
        );
        Vector3 destinoAb = new Vector3(
            ab.transform.position.x - distancia,
            ab.transform.position.y,
            ab.transform.position.z
        );

        if (animatorMc != null) animatorMc.JuntosL();
        if (animatorAb != null) animatorAb.JuntosL();

        while (Mathf.Abs(mc.transform.position.x - destinoMc.x) > 0.01f ||
               Mathf.Abs(ab.transform.position.x - destinoAb.x) > 0.01f)
        {
            mc.transform.position = Vector3.MoveTowards(
                mc.transform.position,
                destinoMc,
                velocidad * Time.deltaTime
            );
            ab.transform.position = Vector3.MoveTowards(
                ab.transform.position,
                destinoAb,
                velocidad * Time.deltaTime
            );
            yield return null;
        }

        mc.transform.position = destinoMc;
        ab.transform.position = destinoAb;
    }

    IEnumerator PulsoLuz(GameObject luz, float incrementoEscala = 3f, float velocidad = 2f)
    {
        luzPostMinigame.SetActive(true);

        if (luz == null) yield break;

        luz.SetActive(true);
        Transform tr = luz.transform;
        Vector3 escalaOriginal = tr.localScale;
        float tiempo = 0f;

        while (luz != null && luz.activeInHierarchy)
        {
            tiempo += Time.deltaTime * velocidad;
            float offset = Mathf.PingPong(tiempo, incrementoEscala);
            tr.localScale = new Vector3(
                escalaOriginal.x + offset,
                escalaOriginal.y + offset,
                escalaOriginal.z
            );
            yield return null;
        }
    }
}