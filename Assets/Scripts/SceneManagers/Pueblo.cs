using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pueblo : GameplayManager
{    
    private bool interactuable = true;
    public ReproductorSonido sonidoExit;
    public ReproductorSonido sonidoNpc;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip puebloMusic;
    protected override void Start()
    {
        Debug.Log("Iniciando Pueblo");
        base.Start();
        playerMovementScript.canMove = true;
        playerInteractableScript.puedeInteractuar = true;
        // preparado para sonidos y musica
        GameAudioHooks.PlayMusic(musicSource, puebloMusic);
    }
    private bool TieneTextoValido(Interactable interact)
    {
        if (interact == null) return false;
        DialogueLineGroup grupo = interact.GetTextGroup();
        if (grupo == null || grupo.lines == null || grupo.lines.Count == 0) return false;

        // Comprueba que al menos una línea no esté vacía ni sea solo espacios
        foreach (string linea in grupo.lines)
        {
            if (!string.IsNullOrWhiteSpace(linea)) return true;
        }
        return false;
    }

    public override void ManejarInteractable(Interactable objetoClickeado)
    {
        if (!interactuable || objetoClickeado == null) return;

        Debug.Log("Manejando interactuable: " + objetoClickeado.name);
        if (objetoClickeado is Npcs npc)
        {
            //ids npc:1=ale, 2=cepa 3=J 4 =lara 5 =Maite 6 =ellut 7 = extras 0 =player
            if (!TieneTextoValido(npc))
            {
                Debug.LogWarning($"El NPC {npc.name} (ID: {npc.GetId()}) no tiene texto asignado en el grupo seleccionado.");
                return;
            }

            if (sonidoNpc != null) sonidoNpc.ReproducirUnaVez();
            StartCoroutine(TextoInteractable(npc, textScreen, npc.GetId() - 1));
        }

        
        if (objetoClickeado is Exits exit)
        {
            sonidoExit.ReproducirUnaVez();
            Debug.Log("Objeto clickeado: " + exit.name + " es una salida y el jugador está colisionando con ella.");
            Debug.Log("Su id es: " + exit.GetId());
            // InteractionExit(int idExit, int idExitTo, int idCamara, int idCamaraTo)
            if (exit.GetId() == 1)
            {
                InteractionExit(6, 1, 2);
            }
            else if (exit.GetId() == 2)
            {
                InteractionExit(5 , 1, 2);
            }
            else if (exit.GetId() == 3)
            {
                InteractionExit( 17, 1, 7);
            }
            else if (exit.GetId() == 4)
            {
                InteractionExit( 16, 1, 6);
            }
            else if (exit.GetId() == 5)
            {
                InteractionExit( 2, 2, 1);
            }
            else if (exit.GetId() == 6)
            {
                InteractionExit( 1, 2, 1);
            }
            else if (exit.GetId() == 7)
            {
                InteractionExit( 8, 2, 3);
            }
            else if (exit.GetId() == 8)
            {
                InteractionExit( 7, 3, 2);
            }
            else if (exit.GetId() == 9)
            {
                InteractionExit( 10, 3, 4);
            }
            else if (exit.GetId() == 10)
            {
                InteractionExit( 9, 4, 3);
            }
            else if (exit.GetId() == 11)
            {
                InteractionExit( 14, 4, 6);
            }
            else if (exit.GetId() == 12)
            {
                InteractionExit( 13, 4, 5);
            }
            else if (exit.GetId() == 13)
            {
                InteractionExit( 12, 5, 4);
            }
            else if (exit.GetId() == 14)
            {
                InteractionExit( 11, 6, 4);
            }
            else if (exit.GetId() == 15)
            {
                InteractionExit( 18, 6, 8);
            }
            else if (exit.GetId() == 16)
            {
                InteractionExit( 4, 6, 1);
            }
            else if (exit.GetId() == 17)
            {
                InteractionExit( 3, 7, 1);
            }
            else if (exit.GetId() == 18)
            {
                InteractionExit( 15, 8, 6);
            }
            else if (exit.GetId() == 22)
            {
                SceneManager.LoadScene("Demo");
            }


        }


    }
    private IEnumerator TextoInteractable(
    Interactable interact,
    TextScreen textScreen,
    int closeUpId,
    bool mantenerAbierto = false)
    {
        playerMovementScript.canMove = false;
        interactuable = false;
        playerInteractableScript.puedeInteractuar = false;
        Debug.Log("textoSeleccionado: " + interact.GetSelectedTextGroup());
        bool dialogosTerminados = false;
        textScreen.OnDialogosTerminados += TerminoElTexto;

        if (closeUpId >= 0)
        {
            textScreen.ShowCloseUp(closeUpId);
        }
        else
        {
            textScreen.HideAllCloseUps();
        }

        textScreen.MostrarDialogos(interact.GetTextGroup());

        // 2. Esperamos a que el jugador termine de leer
        yield return new WaitUntil(() => dialogosTerminados);

        textScreen.OnDialogosTerminados -= TerminoElTexto;
        //interact.SetSelectedText(endTextId + 1); para cambiar textos ahora mismo no es necesario
        textScreen.HideAllCloseUps();
        interactuable = true;
        playerMovementScript.canMove = true;
        playerInteractableScript.puedeInteractuar = true;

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
}
