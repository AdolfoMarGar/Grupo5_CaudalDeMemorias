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
        yield return TextoInteractable(ab, canvaFondoBlanco, textScreenFondoBlanco, -1, mantenerAbierto, idTextGroup);
    }

    IEnumerator SecuenciaPrologo()
    {
        //  Fundido desde negro inicial 

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 2f)); // Fundido a negro

        animatorMc.AndarR();
        yield return new WaitForSeconds(1.5f);

        yield return Hablar(mc, CloseUp.Mc); // mc [0]
        yield return new WaitForSeconds(3f); // Pausa breve mientras sigue caminando

        yield return Hablar(mc, CloseUp.Mc); // mc [1]
        yield return new WaitForSeconds(2f); // Pausa de silencio mientras avanza para interiorizar el entorno

        yield return Hablar(mc, CloseUp.Mc); // mc [2]

        var rend = scroll2DFg[0].GetComponent<Renderer>();
        yield return new WaitUntil(() =>
        {
            float x = rend.material.mainTextureOffset.x;
            return Mathf.Abs(x - 0.7f) <= 0.01f || (x >= 0.7f && x < 0.75f);
        });

        yield return StartCoroutine(IntroducirArbol()); // Aparece el árbol en escena y paramos el scroll
        //  Mc se detiene en seco al presenciar el árbol
        animatorMc.BaseR();

        yield return Hablar(mc, CloseUp.Mc); // mc [3]

        //  Mc camina lentamente hacia el árbol
        animatorMc.AndarR();
        yield return StartCoroutine(AndarMcAlArbol());
        animatorMc.BaseR();
        //  Mc mira el árbol unos segundos en silencio y lo abraza sentidamente

        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f)); // Fundido a negro
        yield return new WaitForSeconds(1f);

        yield return TextoNegro(); // mc [4]
        //  Mc se aparta y mira hacia arriba, aún sosteniendo el tronco
        yield return new WaitForSeconds(1f);

        yield return TextoNegro(); // mc [5]
        //  Pausa larga en negro acompañada de música
        //yield return new WaitForSeconds(2.5f);

        Debug.Log("Activamos abuelo");
        ab.gameObject.SetActive(true); // Activamos abuelo en posición detrás de Mc

        yield return Hablar(ab, CloseUp.AbPre); // ab [0]
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0.3f)); // Fundido desde negro

        yield return new WaitForSeconds(1f);

        yield return Hablar(mc, CloseUp.Mc, true); // mc [6]
        //  Mc se gira lentamente, incrédula, hacia su Iaio
        animatorMc.BaseL();

        yield return Hablar(mc, CloseUp.Mc, true); // mc [7]

        //  Mc corre hacia el Iaio
        animatorMc.AndarL();
        yield return StartCoroutine(CorrerMcAlAb());
        animatorMc.BaseL();
        //  Mc abraza al Iaio con energía y él la rodea con ternura

        yield return Hablar(mc, CloseUp.Mc, true); // mc [8]
        yield return Hablar(ab, CloseUp.Ab, true); // ab [1]

        //  Mc se aparta un poco del abrazo, aún sujetando al Iaio por los brazos
        yield return StartCoroutine(SepararMcAlAb());

        yield return Hablar(mc, CloseUp.Mc, true); // mc [9]
        yield return Hablar(ab, CloseUp.Ab, true); // ab [2]
        //  El Iaio la observa en silencio con una sonrisa; Mc mantiene la mirada expectante y confusa
        yield return Hablar(ab, CloseUp.Ab, true); // ab [3]
        yield return Hablar(mc, CloseUp.Mc, true); // mc [10]
        //  El Iaio ríe con ternura y posa una mano sobre la cabeza de la niña
        //  El Iaio mira al árbol tras Mc
        yield return Hablar(ab, CloseUp.Ab, true); // ab [4]
        yield return Hablar(mc, CloseUp.Mc, true); // mc [11]
        yield return Hablar(ab, CloseUp.Ab, true); // ab [5]

        //  El Iaio camina lentamente hacia el árbol mientras Mc permanece quieta observándolo
        yield return Hablar(ab, CloseUp.Ab, true); // ab [6]

        //  Mc se acerca al árbol y a su Iaio
        yield return Hablar(mc, CloseUp.Mc, true); // mc [12]
        //  El Iaio no aparta la mirada del árbol, sus ojos se tornan un poco cristalinos
        yield return Hablar(ab, CloseUp.Ab, true); // ab [7]
        //  Mc mira a su alrededor, apenada
        yield return Hablar(mc, CloseUp.Mc, true); // mc [13]
        yield return Hablar(ab, CloseUp.Ab, true); // ab [8]

        //  Mientras su Iaio le sonríe, Mc no puede parar de temblar
        yield return Hablar(mc, CloseUp.Mc); // mc [14]
        //  Mc se lanza una vez más en brazos de su Iaio llorando desconsoladamente

        // Fundido a negro
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f));
        yield return TextoNegro(); // mc [15]

        // Fundido a blanco (Flashback)
        yield return StartCoroutine(FundidoBloque(cuadradoBlanco, 1f, 1.5f));
        yield return TextoBlanco(); // ab [9]

        // Fundido de blanco a negro
        yield return StartCoroutine(FundidoBloque(cuadradoBlanco, 0f, 0.5f));
        yield return TextoNegro(); // mc [16]

        //  Texto fading y 1er flash amarillo
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 0.3f));
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 0.3f));
        yield return TextoNegro(); // mc [17]

        // 2º flash amarillo
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 0.3f));
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 0.3f));
        yield return TextoNegro(); // mc [18]

        // Pantalla en amarillo
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 1f, 1.5f));
        yield return TextoInteractable(mc, canvaFondoBlanco, textScreenFondoBlanco, -1); //texto de mc pero quiero letras negras en fondo amarillo

        // Fundido desde amarillo [ LA RUTA - ÁRBOL CENTENARIO ]
        CentrarCamaraEnX(cam, arbol.gameObject.transform); // La cámara se centra en el árbol
        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0f));
        yield return StartCoroutine(FundidoBloque(cuadradoAmarillo, 0f, 1.5f));

        // Luz tenue del árbol
        yield return Hablar(mc, CloseUp.Mc); // mc [20]
        yield return Hablar(ab, CloseUp.Ab); // ab [10]
        yield return Hablar(mc, CloseUp.Mc); // mc [21]
        yield return Hablar(ab, CloseUp.Ab); // ab [11]
        yield return Hablar(mc, CloseUp.Mc); // mc [22]
        yield return Hablar(ab, CloseUp.Ab); // ab [12]
        yield return Hablar(mc, CloseUp.Mc); // mc [23]

        // Mc se acerca al árbol
        animatorMc.AndarR();
        yield return CorrerMcAlArbol();
        animatorMc.BaseR();

        // Círculo de luz amarilla crece desde el árbol cubriendo la pantalla
        yield return StartCoroutine(LuzCrecienteWaves(CirculoAmarilloArbol, 50, 4));
        ToggleCamera(); // Cambio a pantalla de minijuego

        yield return StartCoroutine(FundidoBloque(CirculoAmarilloArbol, 0f, 1.5f));

        // Esperamos a que se limpien las ramas y termine el minijuego
        yield return new WaitUntil(() => treeMinigame.ramasLimpias);
        yield return new WaitUntil(() => treeMinigame.ended);

        //  Fade Out de vuelta a [ LA RUTA - ÁRBOL CENTENARIO ] con el olivo brillante y sano
        ToggleCamera();

        yield return Hablar(mc, CloseUp.Mc); // mc [24]
        yield return Hablar(ab, CloseUp.Ab); // ab [13]
        //  Mc se gira ligeramente a mirar a su Iaio
        yield return Hablar(ab, CloseUp.Ab); // ab [14]

        //  La niña lagrimea y alza sus manos al cielo observando sus palmas bajo el olivo
        yield return Hablar(mc, CloseUp.Mc); // mc [25]
        //  Mc baja los brazos con sus palmas mirando al verdor
        yield return Hablar(mc, CloseUp.Mc); // mc [26]
        //  El Iaio posa una mano sobre el hombro de Mc y ella la acuna en su mejilla
        yield return Hablar(mc, CloseUp.Mc); // mc [27]

        //  MUSIC IN [ INTRO BG ]
        //  Mc camina hacia la izquierda mientras su Iaio la observa
        animatorMc.AndarL();
        yield return new WaitForSeconds(1.5f);
        animatorMc.BaseL();

        yield return Hablar(ab, CloseUp.Ab); // ab [15]

        //  La niña se gira sonriendo y le tiende la mano a su Iaio
        yield return Hablar(mc, CloseUp.Mc); // mc [28]

        //  El Iaio toma la mano de su nieta y caminan juntos hacia Benlloch
        //  CAMERA VERTICAL [ TÍTULO ]
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f)); // Fundido a negro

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
            tiempo += Time.unscaledDeltaTime;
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
