using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Acto1 : GameplayManager
{
    [Header("=== Canvas y TextScreens ===")]
    [Tooltip("TextScreen exclusivo para Memòria (0) e Iaio (7). El heredado 'textScreen' se usa para el resto de NPCs.")]
    [SerializeField] private TextScreen textScreenMcAb;
    [SerializeField] private Canvas canvasMcAb;
    [Tooltip("TextScreen para personajes sin closeUps.")]
    [SerializeField] private TextScreen textScreenPlano;
    [SerializeField] private Canvas canvasPlano;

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
    public bool habladoConSrEllut = false;
    public bool habladoConElCepa = false;
    public bool habladoConJ = false;
    public bool habladoConLara = false;
    public bool aljibePuebloVisto = false;
    public bool mapaRecogido = false;
    public bool enLaRuta = false;
    public bool aljibeRutaCurado = false;
    public bool acto1Terminado = false;

    private bool interactuable = true;

    [SerializeField] private Transform pos14;
    [SerializeField] private Transform pos15;
    [SerializeField] private Transform pos16;
    [SerializeField] private Sprite spriteBase;
    [SerializeField] private Sprite spriteUp;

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
        playerMovementScript.SetLimitsPosition(topPositions[3], bottomPositions[3]);

        // Ocultamos el mapa (SceneObject ID 2) solo si existe en la lista
        // SceneObject mapaObj = sceneObjects[2];
        // if (mapaObj != null && !mapaRecogido)
        // {
        //     mapaObj.gameObject.SetActive(false);
        // }

        Npcs j = GetNpc(3);
        if (j != null && !habladoConMaiteInterior) j.gameObject.SetActive(false);

        Npcs lara = GetNpc(4);
        if (lara != null && !habladoConMaiteInterior) lara.gameObject.SetActive(false);

        GameAudioHooks.PlayMusic(musicSource, puebloMusic);

        if (!introCentroVinoVista)
        {
            StartCoroutine(Cinematica_IntroCentroVino());
        }
        else if (!habladoConAle)
        {
            Npcs ale = GetNpc(1);
            if (ale != null) StartCoroutine(ConversacionAle(ale));
            else ActivarControlJugador(true);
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

    // =========================================================================
    // INTERACCIÓN DIRECTA DEL JUGADOR (CLICS EN NPCs, OBJETOS Y SALIDAS)
    // =========================================================================
    private IEnumerator DesvanecerYDesactivarNpc(Npcs npc, float duracion = 0.8f)
    {
        if (npc == null) yield break;

        // Desactivamos colliders al instante para evitar interacciones durante el desvanecimiento
        Collider2D[] colliders = npc.GetComponentsInChildren<Collider2D>(true);
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        SpriteRenderer[] renderers = npc.GetComponentsInChildren<SpriteRenderer>(true);
        Color[] coloresOriginales = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            coloresOriginales[i] = renderers[i].color;
        }

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    Color c = coloresOriginales[i];
                    renderers[i].color = new Color(c.r, c.g, c.b, Mathf.Lerp(c.a, 0f, t));
                }
            }
            yield return null;
        }

        // Movemos el NPC fuera de plano un frame físico antes de desactivarlo
        // para que Unity dispare OnTriggerExit2D limpiamente
        npc.transform.position = new Vector3(9999f, 9999f, npc.transform.position.z);
        yield return new WaitForFixedUpdate();

        // Restauramos opacidad y colliders originales antes de ocultarlo por si se reutiliza en escena
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].color = coloresOriginales[i];
            }
        }
        foreach (Collider2D col in colliders)
        {
            if (col != null) col.enabled = true;
        }

        npc.gameObject.SetActive(false);
    }

    private IEnumerator ActivarConFadeIn(GameObject objetivo, float duracion = 0.8f)
    {
        if (objetivo == null) yield break;

        SpriteRenderer[] renderers = objetivo.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                Color c = renderers[i].color;
                renderers[i].color = new Color(c.r, c.g, c.b, 0f);
            }
        }

        objetivo.SetActive(true);

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    Color c = renderers[i].color;
                    renderers[i].color = new Color(c.r, c.g, c.b, Mathf.Lerp(0f, 1f, t));
                }
            }
            yield return null;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                Color c = renderers[i].color;
                renderers[i].color = new Color(c.r, c.g, c.b, 1f);
            }
        }
    }

    public override void ManejarInteractable(Interactable objetoClickeado)
    {
        if (!interactuable || objetoClickeado == null) return;

        Debug.Log("Manejando interactuable: " + objetoClickeado.name);

        // 1. INTERACCIÓN CON NPCs SEGÚN ID
        // IDs: 0=Player(Memòria), 1=Ale, 2=Cepa, 3=J, 4=Lara, 5=Maite, 6=SrEllut, 7=Iaio, 8=Extras
        if (objetoClickeado is Npcs npc)
        {
            int id = npc.GetId();

            if (id == 1) // ALE
            {
                //StartCoroutine(ConversacionAle(npc));
                return;
            }
            if (id == 2) // EL CEPA
            {
                StartCoroutine(ConversacionElCepa(npc));
                return;
            }
            if (id == 3) // J
            {
                StartCoroutine(ConversacionJ(npc));
                return;
            }
            if (id == 4) // LARA
            {
                StartCoroutine(ConversacionLara(npc));
                return;
            }
            if (id == 5) // MAITE
            {
                //StartCoroutine(ConversacionMaite(npc));
                return;
            }
            if (id == 6) // SEÑOR ELLUT
            {
                StartCoroutine(ConversacionSrEllut(npc));
                return;
            }
            if (id == 8) // EXTRAS / PATRONES DEL BAR
            {
                //StartCoroutine(ConversacionExtraBar(npc));
                return;
            }

            if (!TieneTextoValido(npc)) return;

            if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

            // Canvas Protagonistas ('textScreenMcAb') para Player (0) e Iaio (7)
            if (id == 0 || id == 7)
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
            StartCoroutine(ProcesarSalidasNormales(exitId));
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
        Npcs iaio = GetNpc(7);

        if (!habladoConAle)
        {
            yield return HablarEnCanvas(ale, textScreen, ObtenerCloseUpNpc(1), null);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, null);
            yield return HablarEnCanvas(ale, textScreen, ObtenerCloseUpNpc(1), null);

            habladoConAle = true;
            ale.SetSelectedTextGroup(2);

            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, null);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, null);
            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, null);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, null);
            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, null);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, null);
            yield return HablarEnCanvas(iaio, textScreenMcAb, 1, null);

            // Salimos del interior del centro cultural del vino a su puerta
            yield return StartCoroutine(CambiarCamaraConFundido(9, 4));
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, null);

            if (memoria != null) memoria.SetSelectedTextGroup(6);
            if (iaio != null) iaio.SetSelectedTextGroup(4);
        }
        else
        {
            yield return HablarEnCanvas(ale, textScreen, ObtenerCloseUpNpc(1), null);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator ConversacionElCepa(Npcs elCepa)
    {
        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs memoria = GetNpc(0);
        int closeUpCepa = ObtenerCloseUpNpc(2);

        if (!habladoConElCepa)
        {
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 0);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 44);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 1);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 45);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 2);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 46);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 3);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 47);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 4);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 48);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 5);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 49);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 6);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 50);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 7);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 51);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 8);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 52);
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 9);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 53);

            habladoConElCepa = true;
            elCepa.SetSelectedTextGroup(9);
        }
        else
        {
            yield return HablarEnCanvas(elCepa, textScreen, closeUpCepa, 9);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator ConversacionJ(Npcs j)
    {
        if (!habladoConMaiteInterior) yield break;

        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs memoria = GetNpc(0);
        int closeUpJ = ObtenerCloseUpNpc(3);

        if (!habladoConJ)
        {
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 1);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 54);
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 2);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 55);
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 3);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 56);
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 4);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 57);
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 5);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 58);
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 6);

            habladoConJ = true;
            j.SetSelectedTextGroup(6);
        }
        else
        {
            yield return HablarEnCanvas(j, textScreen, closeUpJ, 6);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator ConversacionLara(Npcs lara)
    {
        if (!habladoConMaiteInterior) yield break;

        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs memoria = GetNpc(0);
        int closeUpLara = ObtenerCloseUpNpc(4);

        if (!habladoConLara)
        {
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 59);
            yield return HablarEnCanvas(lara, textScreen, closeUpLara, 0);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 60);
            yield return HablarEnCanvas(lara, textScreen, closeUpLara, 1);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 61);
            yield return HablarEnCanvas(lara, textScreen, closeUpLara, 2);

            habladoConLara = true;
            lara.SetSelectedTextGroup(2);
        }
        else
        {
            yield return HablarEnCanvas(lara, textScreen, closeUpLara, 2);
        }

        ActivarControlJugador(true);
    }

    private IEnumerator ConversacionSrEllut(Npcs srEllut)
    {
        ActivarControlJugador(false);
        if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();

        Npcs memoria = GetNpc(0);
        int closeUpEllut = ObtenerCloseUpNpc(6);

        SpriteRenderer srMemoria = memoria != null ? memoria.GetComponentInChildren<SpriteRenderer>() : null;
        Animator animMemoria = memoria != null ? memoria.GetComponentInChildren<Animator>() : null;
        bool animEstabaActivo = animMemoria != null && animMemoria.enabled;

        if (animMemoria != null) animMemoria.enabled = false;
        if (srMemoria != null) srMemoria.sprite = spriteUp;

        if (!habladoConSrEllut)
        {
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 0);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 39);
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 1);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 40);
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 2);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 41);
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 3);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 42);
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 4);
            yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 43);
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 5);

            habladoConSrEllut = true;
            srEllut.SetSelectedTextGroup(5);
        }
        else
        {
            yield return HablarEnCanvas(srEllut, textScreen, closeUpEllut, 5);
        }

        if (srMemoria != null) srMemoria.sprite = spriteBase;
        if (animMemoria != null) animMemoria.enabled = animEstabaActivo;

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

            SceneObject mapaObj = sceneObjects[2];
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
        Npcs iaio = GetNpc(7);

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
        Npcs ale = GetNpc(1);

        if (cuadradoNegro != null) cuadradoNegro.color = new Color(0, 0, 0, 1);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, null);

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 1.5f));
        introCentroVinoVista = true;

        // Encadena directamente con la conversación inicial de Ale e Iaio
        if (ale != null)
        {
            yield return StartCoroutine(ConversacionAle(ale));
        }
        else
        {
            ActivarControlJugador(true);
        }
    }

    public void TriggerCalleBar(Transform position, Transform position2 = null)
    {
        if (!habladoConAle || calleBarVista) return;
        StartCoroutine(Cinematica_CalleBar(position, position2));
    }

    private IEnumerator Cinematica_CalleBar(Transform position, Transform position2 = null)
    {
        Debug.Log("[Acto1] Cinemática de Calle Bar iniciada.");
        calleBarVista = true;
        ActivarControlJugador(false);

        Npcs memoria = GetNpc(0);
        Npcs maite = GetNpc(5);
        Npcs extra = GetNpc(8);
        int closeUpMaite = ObtenerCloseUpNpc(5);

        Coroutine dialogoInicial = StartCoroutine(HablarEnCanvas(memoria, textScreenMcAb, 0, 6, true));
        yield return StartCoroutine(AndarMcAPos(position));
        yield return dialogoInicial;

        if (textScreenMcAb != null)
        {
            textScreenMcAb.HideAllCloseUps();
            textScreenMcAb.OcultarTodo();
        }

        if (position2 != null)
        {
            dialogoInicial = StartCoroutine(HablarEnCanvas(maite, textScreen, closeUpMaite, 0, true));
            yield return StartCoroutine(AndarMcAPos(position2));
            yield return dialogoInicial;

            if (textScreen != null)
            {
                textScreen.HideAllCloseUps();
                textScreen.OcultarTodo();
            }
        }
        else
        {
            yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 0);
        }

        // Continúa el resto de la conversación normal
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 7);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 1);
        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 8);

        var grupos = extra.GetTextGroups();

        foreach (string linea in grupos[0].lines)
        {
            if (!string.IsNullOrWhiteSpace(linea))
            {
                yield return StartCoroutine(MostrarTextoPlanoEnCanvas(linea));
            }
        }

        //yield return HablarEnCanvas(extra, textScreen, ObtenerCloseUpNpc(8), 0);

        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 2);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 3);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 4);
        yield return StartCoroutine(DesvanecerYDesactivarNpc(maite, 0.8f));

        yield return HablarEnCanvas(memoria, textScreenMcAb, 0, 9);
        //aqui se me muestran textos de maite y memoria de posiciones mas hallá de la 9 de mc y de maite dentro del bar
        maite.gameObject.SetActive(false);
        yield return StartCoroutine(ActivarConFadeIn(exits[18].gameObject, 0.8f));
        //yield return StartCoroutine(Cinematica_EntrarBarColores());

        ActivarControlJugador(true);
    }

    private IEnumerator AndarMcAPos(Transform destinoTransform, float duracion = 1.4f)
    {
        Npcs memoria = GetNpc(0);
        if (memoria == null || destinoTransform == null) yield break;

        Animator anim = memoria.GetComponentInChildren<Animator>();
        Rigidbody2D rb = memoria.GetComponent<Rigidbody2D>();

        Vector3 inicio = memoria.transform.position;
        Vector3 destino = new Vector3(destinoTransform.position.x, destinoTransform.position.y, inicio.z);

        if (Vector2.Distance(inicio, destino) <= 0.03f || duracion <= 0f)
        {
            memoria.transform.position = destino;
            yield break;
        }

        // Desactivamos PlayerMovement temporalmente para que su Update() no pise el Animator
        bool movementEstabaActivo = playerMovementScript != null && playerMovementScript.enabled;
        if (playerMovementScript != null) playerMovementScript.enabled = false;

        if (anim != null)
        {
            bool bajando = destino.y < inicio.y;
            anim.SetBool("isDown", bajando);
            anim.SetBool("isMoving", true);
            anim.Play(bajando ? "Walk_DOWN" : "Walk_UP");
        }

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            Vector3 nuevaPos = Vector3.Lerp(inicio, destino, t);

            if (rb != null) rb.MovePosition(nuevaPos);
            else memoria.transform.position = nuevaPos;

            yield return null;
        }

        memoria.transform.position = destino;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (anim != null)
        {
            anim.SetBool("isMoving", false);
        }

        // Restauramos PlayerMovement (canMove sigue en false hasta que acabe la cinemática)
        if (playerMovementScript != null) playerMovementScript.enabled = movementEstabaActivo;
    }

    private IEnumerator Cinematica_EntrarBarColores()
    {
        Debug.Log("[Acto1] Cinemática de entrada al Bar Colores iniciada.");
        entradoAlBarColores = true;
        ActivarControlJugador(false);

        Npcs maite = GetNpc(5);
        Npcs j = GetNpc(3);
        Npcs lara = GetNpc(4);
        Npcs memoria = GetNpc(0);
        Npcs extra = GetNpc(8);
        int closeUpMaite = ObtenerCloseUpNpc(5);
        int closeUpJ = ObtenerCloseUpNpc(3);
        int closeUpExtra = ObtenerCloseUpNpc(8);
        int closeUpMemoria = 0; // En textScreenMcAb, Memòria es 0 (ObtenerCloseUpNpc(0) devolvía -1)

        // Fundido de entrada al interior del bar
        yield return StartCoroutine(CambiarCamaraConFundido(6, 10));

        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 5);

        // Cortes directos en el interior (sin fundido)
        var grupos = extra.GetTextGroups();
        for (int i = 1; i <= 3 && i < grupos.Count; i++)
        {
            foreach (string linea in grupos[i].lines)
            {
                if (!string.IsNullOrWhiteSpace(linea))
                {
                    yield return StartCoroutine(MostrarTextoPlanoEnCanvas(linea));
                }
            }
        }
        //yield return HablarEnCanvas(extra, textScreen, closeUpExtra, 1);
        //yield return HablarEnCanvas(extra, textScreen, closeUpExtra, 2);
        //yield return HablarEnCanvas(extra, textScreen, closeUpExtra, 3);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 6);

        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 10);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 7);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 11);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 8);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 12);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 9);
        yield return HablarEnCanvas(j, textScreen, closeUpJ, null);

        // Transición con fundido de cámara 10 a 11
        yield return StartCoroutine(CambiarCamaraConFundido(10, 11));

        // Conversación entre Memòria y Maite hasta Memòria 23 y Maite 25
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 10);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 13);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 11);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 14);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 12);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 15);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 13);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 16);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 14);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 17);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 15);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 18);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 16);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 19);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 17);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 18);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 20);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 19);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 20);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 21);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 21);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 22);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 22);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 23);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 24);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 23);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 25);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 24);
        yield return HablarEnCanvas(maite, textScreen, closeUpMaite, 26);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 25);
        yield return HablarEnCanvas(memoria, textScreenMcAb, closeUpMemoria, 26);

        // Actualizamos estados e índices para desbloquear el Aljibe del pueblo
        habladoConMaiteInterior = true;
        if (maite != null) maite.SetSelectedTextGroup(27);
        if (memoria != null) memoria.SetSelectedTextGroup(27);
        if (j != null) j.SetSelectedTextGroup(1);
        if (extra != null) extra.SetSelectedTextGroup(4);

        //if (extra != null) extra.SetSelectedTextGroup(4);

        // Fundido de salida de vuelta a la calle (desde la 11, que es la activa ahora)
        if (j != null) j.gameObject.SetActive(true);
        if (lara != null) lara.gameObject.SetActive(true);

        yield return StartCoroutine(CambiarCamaraConFundido(11, 6));
        ActivarControlJugador(true);
    }

    private IEnumerator Cinematica_EntrarALaRuta(int idExitTo, int idCamara, int idCamaraTo)
    {
        ActivarControlJugador(false);
        enLaRuta = true;

        Npcs memoria = GetNpc(0);
        Npcs iaio = GetNpc(7);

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
    // HELPERS DE DIÁLOGO, SALIDAS, CÁMARAS Y CLOSE-UPS
    // =========================================================================

    private int ObtenerCloseUpNpc(int npcId)
    {
        // IDs: 1=Ale, 2=Cepa, 3=J, 4=Lara, 5=Maite, 6=SrEllut, 8=Extras
        switch (npcId)
        {
            case 1: return 0; // Ale
            case 2: return 1; // Cepa
            case 3: return 2; // J
            case 4: return 3; // Lara
            case 5: return 4; // Maite
            case 6: return 5; // SrEllut
            case 8: return 6; // Extras
            default: return -1;
        }
    }

    private IEnumerator HablarEnCanvas(
        Interactable interact,
        TextScreen targetScreen,
        int closeUpId,
        int? idTextGroup,
        bool mantenerAbierto = false)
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
            if (!mantenerAbierto) targetScreen.OcultarTodo();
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

        if (!mantenerAbierto)
        {
            targetScreen.HideAllCloseUps();
            targetScreen.OcultarTodo();
        }

        // Si idTextGroup es null, avanza automáticamente al siguiente grupo (sin pasarse del total)
        if (!idTextGroup.HasValue)
        {
            int siguienteIndice = indice + 1;
            if (siguienteIndice < grupos.Count)
            {
                interact.SetSelectedTextGroup(siguienteIndice);
            }
        }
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

    private IEnumerator MostrarTextoPlanoEnCanvas(string mensaje, bool gestionarControl = false)
    {
        if (textScreenPlano == null) yield break;

        if (gestionarControl) ActivarControlJugador(false);

        if (canvasPlano != null && !canvasPlano.gameObject.activeSelf)
        {
            canvasPlano.gameObject.SetActive(true);
        }
        if (!textScreenPlano.gameObject.activeSelf)
        {
            textScreenPlano.gameObject.SetActive(true);
        }

        bool terminado = false;
        void AlTerminar() => terminado = true;

        textScreenPlano.OnDialogosTerminados += AlTerminar;
        textScreenPlano.MostrarTextoPlano(mensaje);

        yield return new WaitUntil(() => terminado);

        textScreenPlano.OnDialogosTerminados -= AlTerminar;
        textScreenPlano.OcultarTodo();

        if (gestionarControl) ActivarControlJugador(true);
    }

    private void EjecutarCambioCamara(int idExitTo, int idCamara, int idCamaraTo, Action alTerminar = null)
    {
        StartCoroutine(RutinaCambioCamara(idExitTo, idCamara, idCamaraTo, alTerminar));
    }

    private IEnumerator RutinaCambioCamara(int idExitTo, int idCamara, int idCamaraTo, Action alTerminar)
    {
        ActivarControlJugador(false);

        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, 0.25f));
        InteractionExit(idExitTo, idCamara, idCamaraTo);
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, 0.25f));

        if (alTerminar != null)
        {
            alTerminar.Invoke();
        }
        else
        {
            ActivarControlJugador(true);
        }
    }

    private IEnumerator CambiarCamaraConFundido(int idCamara, int idCamaraTo, float duracion = 0.35f)
    {
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 1f, duracion));
        CambiarPrioridadCamara(idCamara, idCamaraTo);
        yield return StartCoroutine(FundidoBloque(cuadradoNegro, 0f, duracion));
    }

    IEnumerator ProcesarSalidasNormales(int id)
    {
        Action alTerminar = null;

        if ((id == 4 || id == 11 || id == 18) && habladoConAle && !calleBarVista)
        {
            Transform posDir = null;
            Transform posDir2 = null;

            if (id == 4) posDir = pos16;
            else if (id == 11 || id == 18)
            {
                posDir = pos14;
                posDir2 = pos15;
            }

            alTerminar = () => TriggerCalleBar(posDir, posDir2);
        }

        if (id == 1) EjecutarCambioCamara(6, 1, 2);
        else if (id == 2) EjecutarCambioCamara(5, 1, 2);
        else if (id == 3) EjecutarCambioCamara(17, 1, 7);
        else if (id == 4) EjecutarCambioCamara(16, 1, 6, alTerminar);
        else if (id == 5) EjecutarCambioCamara(2, 2, 1);
        else if (id == 6) EjecutarCambioCamara(1, 2, 1);
        else if (id == 7) EjecutarCambioCamara(8, 2, 3);
        else if (id == 8) EjecutarCambioCamara(7, 3, 2);
        else if (id == 9) EjecutarCambioCamara(10, 3, 4);
        else if (id == 10) EjecutarCambioCamara(9, 4, 3);
        else if (id == 11) EjecutarCambioCamara(14, 4, 6, alTerminar);
        else if (id == 12) EjecutarCambioCamara(13, 4, 5);
        else if (id == 13) EjecutarCambioCamara(12, 5, 4);
        else if (id == 14) EjecutarCambioCamara(11, 6, 4);
        else if (id == 15) EjecutarCambioCamara(18, 6, 8);
        else if (id == 16) EjecutarCambioCamara(4, 6, 1);
        else if (id == 17) EjecutarCambioCamara(3, 7, 1);
        else if (id == 18) EjecutarCambioCamara(15, 8, 6, alTerminar);
        else if (id == 19)
        {
            if (!entradoAlBarColores)
                StartCoroutine(Cinematica_EntrarBarColores());
            else
                StartCoroutine(MostrarTextoPlanoEnCanvas("Se escucha el ruido de varias voces en el bar, pero decides no entrar.", true));
        }
        else if (id == 22)
        {
            ActivarControlJugador(false);
            yield return StartCoroutine(MostrarTextoPlanoEnCanvas("Ale y el Iaio siguen hablando..."));
            yield return StartCoroutine(MostrarTextoPlanoEnCanvas("Les dejare tranquilos y buscare a alguien que pueda ayudarme."));
            ActivarControlJugador(true);
        }
        else if (id == 99)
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