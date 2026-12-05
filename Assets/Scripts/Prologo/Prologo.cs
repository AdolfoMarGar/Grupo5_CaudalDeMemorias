using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Prologo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    public bool mcAndando = true;
    public bool abAndando = true;
    public bool mcJuntos = true;
    public bool abJuntos = true;
    [SerializeField] private AnimatorController animatorMc;
    [SerializeField] private AnimatorController animatorAb;

    private enum CloseUp
    {
        Ninguno = -1,
        Mc = 0,
        Ab = 1,
        AbPre = 2
    }





    void Start()
    {
        //canvaText.gameObject.SetActive(false);
        //canvaFondoNegro.gameObject.SetActive(false);
        ab.gameObject.SetActive(false);
        arbol.gameObject.SetActive(false);
        secondaryCamera.enabled = false;
        StartCoroutine(SecuenciaPrologo());


    }
    public void ToggleCamera()
    {
        bool useSecondary = secondaryCamera != null && !secondaryCamera.enabled;
        if (secondaryCamera != null) secondaryCamera.enabled = useSecondary;
        if (normalCamera != null) normalCamera.enabled = !useSecondary;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private IEnumerator Hablar(Interactable personaje, CloseUp retrato, bool mantenerAbierto = false, int? idTextGroup = null)
    {
        yield return TextoInteractable(personaje, canvaText, textScreen, (int)retrato, mantenerAbierto, idTextGroup);
    }

    private IEnumerator TextoNegro(bool mantenerAbierto = false, int? idTextGroup = null)
    {
        yield return TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, mantenerAbierto, idTextGroup);
    }

    private IEnumerator TextoBlanco(bool mantenerAbierto = false, int? idTextGroup = null)
    {
        yield return TextoInteractable(mc, canvaFondoBlanco, textScreenFondoBlanco, -1, mantenerAbierto, idTextGroup);
    }

    IEnumerator SecuenciaPrologo()
    {
        animatorMc.AndarR();
        yield return new WaitForSeconds(1.5f);
        // ToggleCamera();
        // yield return new WaitForSeconds(10000.5f);

        yield return Hablar(mc, CloseUp.Mc); // mc [0] (antes 0)
        yield return new WaitForSeconds(3f); // pausa drama
        yield return Hablar(mc, CloseUp.Mc); // mc [1] (antes 4)
        var rend = scroll2DFg[0].GetComponent<Renderer>();

        yield return new WaitUntil(() =>
        {
            float x = rend.material.mainTextureOffset.x;
            return Mathf.Abs(x - 0.7f) <= 0.01f || x >= 0.7f && x < 0.75;
        });
        yield return StartCoroutine(IntroducirArbol()); // aparece arbol en escena y paramos el scroll
        yield return Hablar(mc, CloseUp.Mc); // mc [2] (antes 5)
        yield return StartCoroutine(AndarMcAlArbol()); // mc anda al arbol
        animatorMc.BaseR();

        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 1f, 1.5f)); // fundido a negro
        yield return new WaitForSeconds(1f);

        yield return TextoNegro(); // mc [3] (antes 8)
        yield return new WaitForSeconds(1f);
        Debug.Log("Activamos abuelo");
        ab.gameObject.SetActive(true); // activamos abuelo en posicion

        yield return Hablar(ab, CloseUp.AbPre); // ab [0] (antes 0)
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 0f, 0.3f)); // deshacemos fundido a negro

        yield return new WaitForSeconds(1f); // pausa drama

        yield return Hablar(mc, CloseUp.Mc, true); // mc [4] (antes 9)
        animatorMc.BaseL();
        // mc.gameObject.GetComponent<SpriteRenderer>().flipX = true;

        yield return Hablar(mc, CloseUp.Mc, true); // mc [5] (antes 10)
        animatorMc.AndarL();

        yield return StartCoroutine(CorrerMcAlAb()); // corre al abuelo
        animatorMc.BaseL();
        yield return Hablar(mc, CloseUp.Mc, true); // mc [6] (antes 11)
        yield return Hablar(ab, CloseUp.Ab, true); // ab [1] (antes 1)
        yield return StartCoroutine(SepararMcAlAb());
        yield return Hablar(mc, CloseUp.Mc, true); // mc [7] (antes 12)
        yield return Hablar(ab, CloseUp.Ab, true); // ab [2] (antes 4)
        yield return Hablar(mc, CloseUp.Mc, true); // mc [8] (antes 13)
        yield return Hablar(ab, CloseUp.Ab, true); // ab [3] (antes 6)
        yield return Hablar(mc, CloseUp.Mc, true); // mc [9] (antes 14)
        yield return Hablar(ab, CloseUp.Ab, true); // ab [4] (antes 8)
        yield return Hablar(mc, CloseUp.Mc, true); // mc [10] (antes 15)
        yield return Hablar(ab, CloseUp.Ab, true); // ab [5] (antes 9)
        yield return Hablar(mc, CloseUp.Mc, true); // mc [11] (antes 16)
        yield return Hablar(ab, CloseUp.Ab, true); // ab [6] (antes 10)
                                                   // mc tiembla
        yield return Hablar(mc, CloseUp.Mc); // mc [12] (antes 20)
                                             // fundido a negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 1f, 1.5f)); // fundido a negro
        yield return TextoNegro(); // mc [13] (antes 25)
                                   // fundido a blanco
        yield return StartCoroutine(FundidoNegroSprite(cuadradoBlanco, 1f, 1.5f)); // fundido a blanco
        yield return TextoBlanco(); // mc [14] (antes 30)
                                    // Fundido a negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoBlanco, 0f, 0.5f)); // fundido a blanco

        yield return TextoNegro(); // mc [15] (antes 34)
                                   // flash amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 0.3f)); // flash amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 0f, 0.3f)); // flash amarillo

        yield return TextoNegro(); // mc [16] (antes 35)

        // flash amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 0.3f)); // fundido a amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 0f, 0.3f)); // fundido a amarillo

        yield return TextoNegro(); // mc [17] (antes 36)
                                   // Pantalla en amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 1.5f)); // fundido a amarillo

        yield return TextoBlanco(); // mc [18] (antes 37)
                                    // Desfundido de amarillo 
        CentrarCamaraEnX(cam, arbol.gameObject.transform); // se centra en arbol
        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 0f, 0f)); // fundido a negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 0f, 1.5f)); // fundido a amarillo

        // Luz tenue del arbol
        yield return Hablar(mc, CloseUp.Mc); // mc [19] (antes 39)
        yield return Hablar(ab, CloseUp.Ab); // ab [7] (antes 11)
        yield return Hablar(mc, CloseUp.Mc); // mc [20] (antes 40)
        yield return Hablar(ab, CloseUp.Ab); // ab [8] (antes 12)
        yield return Hablar(mc, CloseUp.Mc); // mc [21] (antes 41)
        yield return Hablar(ab, CloseUp.Ab); // ab [9] (antes 14)
        yield return Hablar(mc, CloseUp.Mc); // mc [22] (antes 42)
                                             // mc se acerca al arbol
        animatorMc.AndarR();
        yield return CorrerMcAlArbol();
        animatorMc.BaseR();

        // flash into fundido a amarillo
        yield return StartCoroutine(LuzCrecienteWaves(CirculoAmarilloArbol, 50, 4));
        // yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 1.5f)); // fundido a negro
        ToggleCamera();

        yield return StartCoroutine(FundidoNegroSprite(CirculoAmarilloArbol, 0f, 1.5f)); // fundido a negro
        yield return Hablar(ab, CloseUp.Ab); // ab [10] (antes 16)

        yield return new WaitUntil(() => treeMinigame.ramasLimpias);

        yield return Hablar(mc, CloseUp.Mc); // mc [23] (antes 43)
        yield return Hablar(ab, CloseUp.Ab); // ab [11] (antes 18)

        yield return new WaitUntil(() => treeMinigame.ended);
        yield return Hablar(ab, CloseUp.Ab); // ab [12] (antes 19)
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 1f, 1.5f)); // fundido a negro

        // ToggleCamera();
        SceneManager.LoadScene("Pueblo");
    }
    IEnumerator CorrerMcAlArbol()
    {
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
        float velocidad = 4f;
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

    }
    IEnumerator SepararMcAlAb()
    {
        float velocidad = 10f;
        Vector3 destino = new Vector3(
            ab.transform.position.x + 1.2f,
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

    }
    IEnumerator IntroducirArbol()
    {
        var rendererFg = scroll2DFg[0].GetComponent<Renderer>();

        arbol.gameObject.SetActive(true);

        // La velocidad real en unidades del mundo equivale a: scrollSpeed * ancho del Quad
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
            scroll2D.scrollSpeed = 0f;
        }

        foreach (var scroll2D in scroll2DBg)
        {
            scroll2D.scrollSpeed = 0f;
        }
    }

    IEnumerator AndarMcAlArbol()
    {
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

    }
    private IEnumerator TextoInteractable(
    Interactable interact,
    Canvas canva,
    TextScreen targetTextScreen,
    int closeUpId,
    bool mantenerAbierto = false,
    int? idTextGroup = null)
    {
        if (interact == null || targetTextScreen == null)
        {
            Debug.LogError("Falta asignar Interactable o TextScreen en Prologo.", this);
            yield break;
        }

        int indiceAMostrar = idTextGroup.HasValue ? idTextGroup.Value : interact.GetSelectedTextGroup();
        var grupos = interact.GetTextGroups();

        // 1. Comprobamos el rango ANTES de llamar a GetTextGroup() para no disparar Debug.LogError
        if (grupos == null || indiceAMostrar < 0 || indiceAMostrar >= grupos.Count)
        {
            Debug.LogWarning($"[Prologo] '{interact.name}' no tiene grupo en el índice {indiceAMostrar} (Total: {grupos?.Count ?? 0}). Saltando diálogo.", this);
            if (!mantenerAbierto)
            {
                targetTextScreen.OcultarTodo();
            }
            yield break;
        }

        // 2. Ahora es seguro obtener el grupo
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

        yield return new WaitUntil(() => dialogosTerminados);

        targetTextScreen.OnDialogosTerminados -= TerminoElTexto;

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
    IEnumerator FundidoNegroSprite(SpriteRenderer cuadradoNegro, float alphaObjetivo, float duracion)
    {
        cuadradoNegro.gameObject.SetActive(true);

        Color colorActual = cuadradoNegro.color;
        float alphaInicial = colorActual.a;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float nuevoAlpha = Mathf.Lerp(alphaInicial, alphaObjetivo, tiempo / duracion);
            cuadradoNegro.color = new Color(colorActual.r, colorActual.g, colorActual.b, nuevoAlpha);
            yield return null;
        }

        cuadradoNegro.color = new Color(colorActual.r, colorActual.g, colorActual.b, alphaObjetivo);

        if (alphaObjetivo <= 0f)
        {
            cuadradoNegro.gameObject.SetActive(false);
        }
    }

    public IEnumerator LuzCrecienteWaves(
        SpriteRenderer circulo,
        float escalaObjetivo = 60f,
        float duracion = 5.5f,
        float frecuenciaOndas = 5f,
        float amplitudOnda = 0.3f)
    {
        if (circulo == null) yield break;

        circulo.gameObject.SetActive(true);

        Transform tr = circulo.transform;
        float zInicial = tr.localScale.z;

        // Asegura alpha = 1f en todo momento
        Color colorBase = circulo.color;
        colorBase.a = 1f;
        circulo.color = colorBase;

        // Empieza en escala 0
        tr.localScale = new Vector3(0f, 0f, zInicial);

        float duracionSegura = Mathf.Max(0.0001f, duracion);
        float tiempo = 0f;

        while (tiempo < duracionSegura)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionSegura);

            // Avance base lento y progresivo hasta escalaObjetivo
            float escalaBase = Mathf.Lerp(0f, escalaObjetivo, t);

            // Olas marcadas: sube un poco y baja un pelín mientras crece
            float atenuacion = Mathf.Lerp(1f, 0.45f, t);
            float onda = Mathf.Sin(t * frecuenciaOndas * Mathf.PI * 2f) * amplitudOnda * atenuacion;

            float escalaActual = Mathf.Max(0f, escalaBase * (1f + onda));
            tr.localScale = new Vector3(escalaActual, escalaActual, zInicial);

            yield return null;
        }

        // Valor final exacto con alpha 1
        tr.localScale = new Vector3(escalaObjetivo, escalaObjetivo, zInicial);
        colorBase.a = 1f;
        circulo.color = colorBase;
    }
}
