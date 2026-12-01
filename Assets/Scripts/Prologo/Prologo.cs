using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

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
    [SerializeField] private InfiniteQuadScroll scroll2D;
    [SerializeField] private InfiniteQuadScroll scroll2D2;
    [SerializeField] private SpriteRenderer cuadradoNegro;
    [SerializeField] private SpriteRenderer cuadradoBlanco;
    [SerializeField] private SpriteRenderer cuadradoAmarillo;
    [SerializeField] private Canvas canvaFondoNegro;
    [SerializeField] private Canvas canvaFondoBlanco;
    [SerializeField] private TextScreen textScreenFondoNegro;
    [SerializeField] private TextScreen textScreenFondoBlanco;
    [SerializeField] private Camera cam;






    void Start()
    {
        //canvaText.gameObject.SetActive(false);
        //canvaFondoNegro.gameObject.SetActive(false);
        ab.gameObject.SetActive(false);
        arbol.gameObject.SetActive(false);
        StartCoroutine(SecuenciaPrologo());

    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator SecuenciaPrologo()
    {

        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 0));
        yield return new WaitForSeconds(3f);//pausa drama
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 4));
        yield return StartCoroutine(IntroducirArbol());//aparece arbol en escena y paramos el scroll
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 5));
        yield return StartCoroutine(AndarMcAlArbol());//mc anda al arbol
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 1f, 1.5f));//fundido a negro
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, 8));//texto en negro
        yield return new WaitForSeconds(1f);

        ab.gameObject.SetActive(true);//activamos abuelo en posicion

        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 2, 0));//texto fundido negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 0f, 0.3f));//deshacemos fundido a negro

        yield return new WaitForSeconds(1f);//pausa drama

        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 9, true));//texto mc
        mc.gameObject.GetComponent<SpriteRenderer>().flipX = true;

        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 10, true));//texto mc
        StartCoroutine(CorrerMcAlAb());//corre al abuelo mientras texto mc
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 11, true));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 1, true));//texto abuelo
        yield return StartCoroutine(SepararMcAlAb());//
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 12, true));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 4, true));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 13, true));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 6, true));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 14, true));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 8, true));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 15, true));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 9, true ));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 16, true));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 10, true));//texto abuelo
        //mc tiembla
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 20));
        //fundido a negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 1f, 1.5f));//fundido a negro
        yield return StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, 25));
        //fundido a blanco
        yield return StartCoroutine(FundidoNegroSprite(cuadradoBlanco, 1f, 1.5f));//fundido a blanco
        yield return StartCoroutine(TextoInteractable(mc, canvaFondoBlanco, textScreenFondoBlanco, -1, 30));
        //Fundido a negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoBlanco, 0f, 0.5f));//fundido a blanco

        yield return StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, 34));
        //flash amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 0.3f));//flash amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 0f, 0.3f));//flash amarillo

        yield return StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, 35));

        //flash amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 0.3f));//fundido a amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 0f, 0.3f));//fundido a amarillo

        yield return StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, 36));
        //Pantalla en  amarillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 1.5f));//fundido a amarillo

        yield return StartCoroutine(TextoInteractable(mc, canvaFondoNegro, textScreenFondoNegro, -1, 37));
        //Desfundio de amarillo 
        CentrarCamaraEnX(cam, arbol.gameObject.transform);        //se centra en arbol


        yield return StartCoroutine(FundidoNegroSprite(cuadradoNegro, 0f, 0f));//fundido a negro
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 0f, 1.5f));//fundido a amarillo


        //Luz tenue del arbol
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 39));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 11));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 40));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 12));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 41));
        yield return StartCoroutine(TextoInteractable(ab, canvaText, textScreen, 1, 14));//texto abuelo
        yield return StartCoroutine(TextoInteractable(mc, canvaText, textScreen, 0, 42));
        // mc se acerca al arbol
        mc.gameObject.GetComponent<SpriteRenderer>().flipX = false;
        yield return CorrerMcAlArbol();
        //flash into fundido a a marillo
        yield return StartCoroutine(FundidoNegroSprite(cuadradoAmarillo, 1f, 1.5f));//fundido a negro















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
        arbol.gameObject.SetActive(true);

        // La velocidad real en unidades del mundo equivale a: scrollSpeed * ancho del Quad
        float anchoEscenario = scroll2D.GetComponent<Renderer>().bounds.size.x;
        float velocidad = scroll2D.scrollSpeed * anchoEscenario;

        float tiempo = 0f;
        while (tiempo < 4.5f)
        {
            arbol.gameObject.transform.Translate(Vector3.left * velocidad * Time.deltaTime, Space.World);
            tiempo += Time.deltaTime;
            yield return null;
        }
        scroll2D.scrollSpeed = 0f;
        scroll2D2.scrollSpeed = 0f;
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
    TextScreen textScreen,
    int closeUpId,
    int endTextId,
    bool mantenerAbierto = false)
    {
        bool dialogosTerminados = false;
        textScreen.OnDialogosTerminados += TerminoElTexto;

        // 1. Se preparan CloseUp y Diálogo en el MISMO frame (sin yield return null entre medias)
        if (closeUpId >= 0)
        {
            textScreen.ShowCloseUp(closeUpId);
        }
        else
        {
            textScreen.HideAllCloseUps();
        }

        textScreen.MostrarDialogos(interact.GetTexts(), interact.GetSelectedText(), endTextId);

        // 2. Esperamos a que el jugador termine de leer
        yield return new WaitUntil(() => dialogosTerminados);

        textScreen.OnDialogosTerminados -= TerminoElTexto;
        interact.SetSelectedText(endTextId + 1);

        // 3. Si NO se mantiene abierto (ej. viene una cinemática o fundido), ocultamos todo
        if (!mantenerAbierto)
        {
            textScreen.OcultarTodo(); // <-- Método nuevo en TextScreen (ver abajo)
        }

        void TerminoElTexto()
        {
            dialogosTerminados = true;
        }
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

}
