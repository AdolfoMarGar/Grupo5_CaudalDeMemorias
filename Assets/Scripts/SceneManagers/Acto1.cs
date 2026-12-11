using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Acto1 : GameplayManager
{
    [Header("=== Canvas y TextScreens ===")]
    [Tooltip("TextScreen exclusivo para Memòria (0) e Iaio (6). El heredado 'textScreen' se usa para el resto de NPCs.")]
    [SerializeField] private TextScreen textScreenMcAb;
    [SerializeField] private Canvas canvasMcAb;

    [Header("=== Escena / Transiciones ===")]
    [SerializeField] private SpriteRenderer cuadradoNegro;

    [Header("=== Audio ===")]
    public ReproductorSonido sonidoExit;
    public ReproductorSonido sonidoNpc;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip puebloMusic;

    [Header("=== Estados del Acto I (Booleanos) ===")]
    public bool introCentroVinoVista = false;
    public bool habladoConAle = false;
    public bool calleBarVista = false;
    public bool entradoAlBarColores = false;
    public bool habladoConMaiteInterior = false;
    public bool aljibePuebloVisto = false;
    public bool mapaRecogido = false;
    public bool enLaRuta = false;
    public bool aljibeRutaCurado = false;
    public bool acto1Terminado = false;

    private bool interactuable = true;

    private Npcs GetNpc(int id)
    {
        if (npcs != null && id >= 0 && id < npcs.Count)
            return npcs[id];
        return null;
    }

    protected override void Start()
    {
        Debug.Log("Iniciando Pueblo - Acto I");
        base.Start();

        // Ocultamos el mapa (SceneObject ID 2) solo si existe en escena
        SceneObject mapaObj = BuscarSceneObjectPorId(2);
        if (mapaObj != null && !mapaRecogido)
        {
            mapaObj.gameObject.SetActive(false);
        }

        GameAudioHooks.PlayMusic(musicSource, puebloMusic);

        if (!introCentroVinoVista)
        {
            StartCoroutine(Cinematica_IntroCentroVino());
        }
        else
        {
            ActivarControlJugador(true);
        }
    }

    private void ActivarControlJugador(bool estado)
    {
        interactuable = estado;
        if (playerMovementScript != null) playerMovementScript.canMove = estado;
        if (playerInteractableScript != null) playerInteractableScript.puedeInteractuar = estado;
    }

    private bool TieneTextoValido(Interactable interact)
    {
        if (interact == null)
        {
            Debug.LogWarning("[Acto1] Se intentó comprobar texto de un Interactable nulo.");
            return false;
        }

        DialogueLineGroup grupo = interact.GetTextGroup();
        if (grupo == null || grupo.lines == null || grupo.lines.Count == 0)
        {
            Debug.LogWarning($"[Acto1] '{interact.name}' no tiene líneas en el grupo seleccionado ({interact.GetSelectedTextGroup()}).");
            return false;
        }

        foreach (string linea in grupo.lines)
        {
            if (!string.IsNullOrWhiteSpace(linea)) return true;
        }

        Debug.LogWarning($"[Acto1] '{interact.name}' solo contiene líneas vacías en el grupo {interact.GetSelectedTextGroup()}.");
        return false;
    }

    // Devuelve null sin error si el SceneObject aún no está colocado en escena
    private SceneObject BuscarSceneObjectPorId(int idBuscado)
    {
        SceneObject[] objetos = FindObjectsByType<SceneObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (objetos == null || objetos.Length == 0) return null;

        foreach (SceneObject obj in objetos)
        {
            if (obj != null && obj.GetId() == idBuscado) return obj;
        }
        return null;
    }

    // =========================================================================
    // INTERACCIÓN DIRECTA DEL JUGADOR (CLICS EN NPCs, OBJETOS Y SALIDAS)
    // =========================================================================

    public override void ManejarInteractable(Interactable objetoClickeado)
    {
        if (!interactuable || objetoClickeado == null) return;

        Debug.Log("Manejando interactuable: " + objetoClickeado.name);

        // 1. INTERACCIÓN CON NPCs SEGÚN ID
        // IDs: 0=Player(Memòria), 1=Ale, 2=Cepa, 3=J, 4=Lara, 5=Maite, 6=Ellut(Iaio), 7=Extras
        if (objetoClickeado is Npcs npc)
        {
            int id = npc.GetId();

            if (id == 1) // ALE
            {
                StartCoroutine(ConversacionAle(npc));
                return;
            }
            if (id == 5) // MAITE
            {
                StartCoroutine(ConversacionMaite(npc));
                return;
            }
            if (id == 7) // EXTRAS / PATRONES DEL BAR
            {
                StartCoroutine(ConversacionPatronesBar(npc));
                return;
            }

            if (!TieneTextoValido(npc)) return;

            if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

            // Canvas Protagonistas ('textScreenMcAb') para Player (0) e Iaio (6)
            if (id == 0 || id == 6)
            {
                int closeUpProta = (id == 0) ? 0 : 1;
                StartCoroutine(TextoInteractable(npc, textScreenMcAb, closeUpProta));
            }
            else
            {
                // Canvas NPCs ('textScreen' heredado) para el resto
                StartCoroutine(TextoInteractable(npc, textScreen, ObtenerCloseUpNpc(id)));
            }
            return;
        }

        // 2. INTERACCIÓN CON OBJETOS DEL ESCENARIO (SceneObject - Nulleables)
        // IDs: 1 = Aljibe Pueblo, 2 = Mapa Ruta, 3 = Aljibe Ruta
        if (objetoClickeado is SceneObject sceneObj)
        {
            if (sceneObj == null) return;
            int objId = sceneObj.GetId();

            if (objId == 1)
            {
                StartCoroutine(InteraccionAljibePueblo(sceneObj));
                return;
            }
            if (objId == 2)
            {
                StartCoroutine(InteraccionRecogerMapa(sceneObj));
                return;
            }
            if (objId == 3)
            {
                StartCoroutine(InteraccionAljibeRuta(sceneObj));
                return;
            }
        }

        // 3. INTERACCIÓN CON SALIDAS (EXITS)
        if (objetoClickeado is Exits exit)
        {
            int exitId = exit.GetId();

            // TODO: Descomentar cuando estén montadas las salidas de La Ruta y poner sus IDs reales
            /*
            if (exitId == 99) // Salida hacia La Ruta
            {
                if (!mapaRecogido)
                {
                    Debug.Log("No puedes salir a La Ruta todavía. Explora el pueblo.");
                    return;
                }
                else if (!enLaRuta)
                {
                    if (sonidoExit != null) sonidoExit.ReproducirUnaVez();
                    StartCoroutine(Cinematica_EntrarALaRuta(100, 1, 9));
                    return;
                }
            }

            if (exitId == 100 && enLaRuta) // Salida de regreso desde La Ruta
            {
                if (aljibeRutaCurado)
                {
                    if (sonidoExit != null) sonidoExit.ReproducirUnaVez();
                    StartCoroutine(Cinematica_FinActo1());
                }
                return;
            }
            */

            if (sonidoExit != null) sonidoExit.ReproducirUnaVez();
            ProcesarSalidasNormales(exitId);
        }
    }

    // =========================================================================
    // CONVERSACIONES INTERACTIVAS POR NPC (USANDO npcs[id])
    // =========================================================================

    private IEnumerator ConversacionAle(Npcs ale)
    {
        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs memoria = GetNpc(0);
        Npcs iaio = GetNpc(6);

        if (!habladoConAle)
        {
            yield return HablarEnCanvas(ale, textScreen, ObtenerCloseUpNpc(1), 0);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 1);
            yield return HablarEnCanvas(ale, textScreen, ObtenerCloseUpNpc(1), 1);

            habladoConAle = true;
            ale.SetSelectedTextGroup(2);

            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 0);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 2);
            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 1);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 3);
            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 2);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 4);
            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 3);

            if (memoria != null) memoria.SetSelectedTextGroup(5);
            if (iaio != null) iaio.SetSelectedTextGroup(4);
        }
        else
        {
            yield return HablarEnCanvas(ale, textScreen, ObtenerCloseUpNpc(1), null);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator ConversacionPatronesBar(Npcs patron)
    {
        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs maite = GetNpc(5);

        if (calleBarVista && !habladoConMaiteInterior)
        {
            int closeUpMaite = ObtenerCloseUpNpc(5);
            int closeUpPatron = ObtenerCloseUpNpc(7);

            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 5);
            yield return HablarEnCanvas(patron, textScreen, closeUpPatron, 1);
            yield return HablarEnCanvas(patron, textScreen, closeUpPatron, 2);
            yield return HablarEnCanvas(patron, textScreen, closeUpPatron, 3);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 6);

            patron.SetSelectedTextGroup(4);
        }
        else
        {
            yield return HablarEnCanvas(patron, textScreen, ObtenerCloseUpNpc(7), null);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator ConversacionMaite(Npcs maite)
    {
        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs memoria = GetNpc(0);
        Npcs j = GetNpc(3);
        int closeUpMaite = ObtenerCloseUpNpc(5);

        if (calleBarVista && !habladoConMaiteInterior)
        {
            habladoConMaiteInterior = true;

            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 10);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 7);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 11);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 8);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 12);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 9);
            yield return HablarEnCanvas(j, textScreen, ObtenerCloseUpNpc(3), 1);

            yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 0.4f));
            // TODO: Mover posiciones a la Esquina de Juego si procede
            yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0.4f));

            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 10);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 13);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 11);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 14);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 12);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 15);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 13);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 16);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 14);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 17);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 15);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 18);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 16);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 19);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 17);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 18);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 20);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 19);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 20);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 21);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 21);

            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 22);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 22);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 23);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 24);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 23);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 25);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 24);
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 26);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 25);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 26);

            maite.SetSelectedTextGroup(27);
            if (memoria != null) memoria.SetSelectedTextGroup(27);
            if (j != null) j.SetSelectedTextGroup(2);
        }
        else
        {
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, null);
        }

        ActivarControlJugador(true);
    }

    // =========================================================================
    // INTERACCIONES CON ALJIBES Y MAPA (SceneObject Nulleables)
    // =========================================================================

    private IEnumerator InteraccionAljibePueblo(SceneObject aljibe)
    {
        if (aljibe == null) yield break;

        ActivarControlJugador(false);
        Npcs memoria = GetNpc(0);

        if (habladoConMaiteInterior && !aljibePuebloVisto)
        {
            aljibePuebloVisto = true;
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 27);

            SceneObject mapaObj = BuscarSceneObjectPorId(2);
            if (mapaObj != null) mapaObj.gameObject.SetActive(true);

            if (memoria != null) memoria.SetSelectedTextGroup(28);
        }
        else
        {
            yield return HablarEnCanvas(aljibe, textScreenMcAb, -1, 0);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator InteraccionRecogerMapa(SceneObject mapa)
    {
        if (mapa == null) yield break;

        ActivarControlJugador(false);
        Npcs memoria = GetNpc(0);
        mapaRecogido = true;

        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 28);
        mapa.gameObject.SetActive(false);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 29);

        if (memoria != null) memoria.SetSelectedTextGroup(30);
        ActivarControlJugador(true);
    }

    private IEnumerator InteraccionAljibeRuta(SceneObject aljibe)
    {
        if (aljibe == null || aljibeRutaCurado) yield break;

        ActivarControlJugador(false);
        Npcs memoria = GetNpc(0);
        Npcs iaio = GetNpc(6);

        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 32);
        yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 6);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 33);

        // TODO: Esperar a minijuego del aljibe
        // yield return new WaitUntil(() => aljibeMinigame.ended);

        aljibeRutaCurado = true;

        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 34);
        yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 7);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 35);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 36);
        yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 8);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 37);
        yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 9);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 38);

        ActivarControlJugador(true);
    }

    // =========================================================================
    // CINEMÁTICAS PUNTUALES (INICIO, BAR COLORES Y TRIGGERS DE ZONA)
    // =========================================================================

    private IEnumerator Cinematica_IntroCentroVino()
    {
        ActivarControlJugador(false);
        Npcs memoria = GetNpc(0);

        if (cuadradoNegro != null) cuadradoNegro.color = new Color(0, 0, 0, 1);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 0);

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 1.5f));

        introCentroVinoVista = true;
        ActivarControlJugador(true);
    }

    public void TriggerCalleBar()
    {
        if (!habladoConAle || calleBarVista) return;
        StartCoroutine(Cinematica_CalleBar());
    }

    private IEnumerator Cinematica_CalleBar()
    {
        calleBarVista = true;
        ActivarControlJugador(false);

        Npcs memoria = GetNpc(0);
        Npcs maite = GetNpc(5);
        Npcs patron = GetNpc(7);
        int closeUpMaite = ObtenerCloseUpNpc(5);

        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 6);
        yield return HablarEnCanvas(maite, textScreen, -1, 0);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 7);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 1);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 8);
        yield return HablarEnCanvas(patron, textScreen, ObtenerCloseUpNpc(7), 0);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 2);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 3);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 4);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 9);

        ActivarControlJugador(true);
    }

    private IEnumerator Cinematica_EntrarBarColores()
    {
        entradoAlBarColores = true;
        ActivarControlJugador(false);

        Npcs maite = GetNpc(5);
        Npcs patron = GetNpc(7);
        int closeUpMaite = ObtenerCloseUpNpc(5);
        int closeUpPatron = ObtenerCloseUpNpc(7);

        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 5);
        yield return HablarEnCanvas(patron, textScreen, closeUpPatron, 1);
        yield return HablarEnCanvas(patron, textScreen, closeUpPatron, 2);
        yield return HablarEnCanvas(patron, textScreen, closeUpPatron, 3);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 6);

        if (patron != null) patron.SetSelectedTextGroup(4);
        ActivarControlJugador(true);
    }

    private IEnumerator Cinematica_EntrarALaRuta(int idExitTo, int idCamara, int idCamaraTo)
    {
        ActivarControlJugador(false);
        enLaRuta = true;

        Npcs memoria = GetNpc(0);
        Npcs iaio = GetNpc(6);

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1f));
        InteractionExit(idExitTo, idCamara, idCamaraTo);
        if (iaio != null) iaio.gameObject.SetActive(true);
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 1f));

        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 30);
        yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 4);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 31);
        yield return HablarEnCanvas(iaio, textScreenMcAb, 1, 5);

        ActivarControlJugador(true);
    }

    private IEnumerator Cinematica_FinActo1()
    {
        ActivarControlJugador(false);
        acto1Terminado = true;

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 1.5f));
        Debug.Log("Acto I finalizado.");
    }

    // =========================================================================
    // HELPERS DE DIÁLOGO, SALIDAS Y CLOSE-UPS
    // =========================================================================

    private int ObtenerCloseUpNpc(int npcId)
    {
        // IDs: 1=ale, 2=cepa, 3=J, 4=lara, 5=Maite, 7=extras
        switch (npcId)
        {
            case 1: return 0; // Ale
            case 2: return 1; // Cepa
            case 3: return 2; // J
            case 4: return 3; // Lara
            case 5: return 4; // Maite
            case 7: return 5; // Extras
            default: return -1;
        }
    }

    private IEnumerator HablarEnCanvas(Interactable interact, TextScreen targetScreen, int closeUpId, int? idTextGroup)
    {
        if (interact == null || targetScreen == null) yield break;

        if (!targetScreen.gameObject.activeSelf) targetScreen.gameObject.SetActive(true);
        if (targetScreen == textScreenMcAb && canvasMcAb != null && !canvasMcAb.gameObject.activeSelf)
        {
            canvasMcAb.gameObject.SetActive(true);
        }

        int indice = idTextGroup.HasValue ? idTextGroup.Value : interact.GetSelectedTextGroup();
        var grupos = interact.GetTextGroups();

        if (grupos == null || indice < 0 || indice >= grupos.Count)
        {
            Debug.LogWarning($"[Acto1] '{interact.name}' no tiene grupo en el índice {indice}.");
            targetScreen.OcultarTodo();
            yield break;
        }

        DialogueLineGroup grupo = interact.GetTextGroup(indice);
        bool terminado = false;
        void AlTerminar() => terminado = true;

        targetScreen.OnDialogosTerminados += AlTerminar;

        if (closeUpId >= 0) targetScreen.ShowCloseUp(closeUpId);
        else targetScreen.HideAllCloseUps();

        targetScreen.MostrarDialogos(grupo);
        yield return new WaitUntil(() => terminado);

        targetScreen.OnDialogosTerminados -= AlTerminar;
        targetScreen.HideAllCloseUps();
        targetScreen.OcultarTodo();
    }

    private IEnumerator TextoInteractable(
        Interactable interact,
        TextScreen targetTextScreen,
        int closeUpId,
        bool mantenerAbierto = false)
    {
        ActivarControlJugador(false);

        if (!targetTextScreen.gameObject.activeSelf) targetTextScreen.gameObject.SetActive(true);
        if (targetTextScreen == textScreenMcAb && canvasMcAb != null && !canvasMcAb.gameObject.activeSelf)
        {
            canvasMcAb.gameObject.SetActive(true);
        }

        bool dialogosTerminados = false;
        void TerminoElTexto() => dialogosTerminados = true;

        targetTextScreen.OnDialogosTerminados += TerminoElTexto;

        if (closeUpId >= 0) targetTextScreen.ShowCloseUp(closeUpId);
        else targetTextScreen.HideAllCloseUps();

        targetTextScreen.MostrarDialogos(interact.GetTextGroup());

        yield return new WaitUntil(() => dialogosTerminados);

        targetTextScreen.OnDialogosTerminados -= TerminoElTexto;
        targetTextScreen.HideAllCloseUps();

        if (!mantenerAbierto)
        {
            targetTextScreen.OcultarTodo();
        }

        ActivarControlJugador(true);
    }

    private void EjecutarCambioCamara(int idExitTo, int idCamara, int idCamaraTo)
    {
        InteractionExit(idExitTo, idCamara, idCamaraTo);

        // Comprobamos idCamaraTo == 6 (tercer parámetro) al entrar al Bar Colores
        if (idCamaraTo == 6 && calleBarVista && !entradoAlBarColores)
        {
            StartCoroutine(Cinematica_EntrarBarColores());
        }
    }

    private void ProcesarSalidasNormales(int id)
    {
        if (id == 1) EjecutarCambioCamara(6, 1, 2);
        else if (id == 2) EjecutarCambioCamara(5, 1, 2);
        else if (id == 3) EjecutarCambioCamara(17, 1, 7);
        else if (id == 4) EjecutarCambioCamara(16, 1, 6);
        else if (id == 5) EjecutarCambioCamara(2, 2, 1);
        else if (id == 6) EjecutarCambioCamara(1, 2, 1);
        else if (id == 7) EjecutarCambioCamara(8, 2, 3);
        else if (id == 8) EjecutarCambioCamara(7, 3, 2);
        else if (id == 9) EjecutarCambioCamara(10, 3, 4);
        else if (id == 10) EjecutarCambioCamara(9, 4, 3);
        else if (id == 11) EjecutarCambioCamara(14, 4, 6);
        else if (id == 12) EjecutarCambioCamara(13, 4, 5);
        else if (id == 13) EjecutarCambioCamara(12, 5, 4);
        else if (id == 14) EjecutarCambioCamara(11, 6, 4);
        else if (id == 15) EjecutarCambioCamara(18, 6, 8);
        else if (id == 16) EjecutarCambioCamara(4, 6, 1);
        else if (id == 17) EjecutarCambioCamara(3, 7, 1);
        else if (id == 18) EjecutarCambioCamara(15, 8, 6);
        else if (id == 22)
        {
            Debug.Log("[Acto1] Exit 22 activado: transición de escena pendiente.");
            // SceneManager.LoadScene("NombreEscena");
        }
    }

    private IEnumerator FundidoBloque(SpriteRenderer sprite, float alphaObjetivo, float duracion)
    {
        if (sprite == null) yield break;
        sprite.gameObject.SetActive(true);
        yield return null;

        Color colorActual = sprite.color;
        float alphaInicial = colorActual.a;
        float tiempo = 0f;
        bool desvaneciendo = alphaObjetivo < alphaInicial;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            float curvaBase = desvaneciendo ? (t * t) : 1f - ((1f - t) * (1f - t));
            float tFluido = Mathf.Lerp(t, curvaBase, 0.8f);
            sprite.color = new Color(colorActual.r, colorActual.g, colorActual.b, Mathf.Lerp(alphaInicial, alphaObjetivo, tFluido));
            yield return null;
        }

        sprite.color = new Color(colorActual.r, colorActual.g, colorActual.b, alphaObjetivo);
        if (alphaObjetivo <= 0f) sprite.gameObject.SetActive(false);
    }
}