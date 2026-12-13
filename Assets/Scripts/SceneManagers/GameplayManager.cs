using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using Unity.Cinemachine;


public class GameplayManager : MonoBehaviour
{
    protected int scenarioId;
    [SerializeField]  private List<Scenarios> scenarios = new List<Scenarios>();
    protected List<Npcs> npcs = new List<Npcs>();
    protected List<SceneObject> sceneObjects = new List<SceneObject>();
    protected List<Exits> exits = new List<Exits>();
    [SerializeField] protected TextScreen textScreen;
    [SerializeField] protected Canvas canvas;
    [SerializeField] protected List<CinemachineCamera> cameras;
    [SerializeField] protected PlayerMovement playerMovementScript;
    [SerializeField] protected PlayerInteractable playerInteractableScript;
    [SerializeField] protected List<Transform> topPositions;
    [SerializeField] protected List<Transform> bottomPositions;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        if (textScreen == null)
        {
            Debug.LogError("¡No se encontró ningún TextScreen en la escena!");
        }

        if (scenarios == null || scenarios.Count == 0)
        {
            Debug.LogError("No hay escenarios asignados en Scene1.");
            return;
        }
        if(canvas == null)
        {
            Debug.LogError("¡No se encontró ningún Canvas en la escena!");
        }
        if(cameras == null || cameras.Count == 0)
        {
            Debug.LogError("¡No se encontraron cámaras en la escena!");
        }
        if (!FindAnyObjectByType<PlayerMovement>())
        {
            Debug.LogError("¡No se encontró ningún PlayerMovement en la escena!");
        }
        else
        {
            playerMovementScript = FindAnyObjectByType<PlayerMovement>();
        }
        if (!FindAnyObjectByType<PlayerInteractable>())
        {
            Debug.LogError("¡No se encontró ningún PlayerInteractable en la escena!");
        }
        else
        {
            playerInteractableScript = FindAnyObjectByType<PlayerInteractable>();
        }

        // Nos suscribimos al evento del jugador
        if (playerInteractableScript != null)
        {
            playerInteractableScript.OnPlayerInteractRequest += ManejarInteractable;
            Debug.Log("Suscrito correctamente al evento de interacción del jugador.");
        }
        else
        {
            Debug.LogError("¡No se encontró PlayerInteractable en la escena!");
        }
        //ponemos min y max scale del escenario actual al player depth scaling
        //if (playerMovementScript != null && scenarios.Count > 0)//el id 0 es el del puente
        //{
        //    playerMovementScript.SetScaleValue(scenarios[0].maxScale, scenarios[0].minScale);
        //}
        //else
        //{
        //    Debug.LogError("No se pudo establecer el valor de escala en PlayerDepthScaling. Asegúrate de que PlayerMovement y Scenarios estén correctamente asignados.");
        //}


        RegistrarInteractables();
    }

    private void RegistrarInteractables()
    {
        Debug.Log("Registrando eventos de interactuables para todos los escenarios.");
        if (scenarios == null || scenarios.Count == 0) return;
        {
            Debug.Log("Escenarios disponibles: " + scenarios.Count);
            foreach (var scenario in scenarios)
            {
                foreach(Npcs npc in scenario.GetNpcs())
                {
                    npcs.Add(npc);
                }
                foreach(SceneObject sceneObj in scenario.GetSceneObjects())
                {
                    sceneObjects.Add(sceneObj);
                }
                foreach (Exits exit in scenario.GetExits())
                {
                    exits.Add(exit);
                }
            }
             
           
            Debug.Log("La escenas Tienen " + scenarios.Count + " escenarios, " + npcs.Count + " NPCs, " + sceneObjects.Count + " SceneObjects y " + exits.Count + " Exits. Total elementos: " + (scenarios.Count + npcs.Count + sceneObjects.Count + exits.Count));
        }

    }

    public virtual void ManejarInteractable(Interactable objetoClickeado)
    {
        

    }

    private void OnDestroy()
    {
        if (playerMovementScript != null)
        {
            // Nos desuscribimos del jugador
            playerInteractableScript.OnPlayerInteractRequest -= ManejarInteractable;
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
    public int getScenarioId()
    {
        return scenarioId;
    }
    
    // InteractionExit(int idExit, int idExitTo, int idCamara, int idCamaraTo)

    public void InteractionExit(int idExitTo, int idCamara, int idCamaraTo)
    {
        Debug.Log("Se va a la salida con id: " + idExitTo + ", desde la cámara con id: " + idCamara + ", hacia la cámara con id: " + idCamaraTo);
        var camaraDestino = cameras[idCamaraTo - 1];
        Vector3 nuevaPosicion = exits[idExitTo - 1].transform.position;
        this.gameObject.transform.position = nuevaPosicion;

        playerMovementScript.SetLimitsPosition(topPositions[idCamaraTo - 1], bottomPositions[idCamaraTo - 1]);
        playerMovementScript.SetScaleValue(scenarios[idCamaraTo - 1].maxScale, scenarios[idCamaraTo - 1].minScale);

        camaraDestino.transform.position = new Vector3(
            nuevaPosicion.x,
            nuevaPosicion.y,
            camaraDestino.transform.position.z
        );
        camaraDestino.PreviousStateIsValid = false;

        cameras[idCamara - 1].Priority.Value -= 1;
        cameras[idCamaraTo - 1].Priority.Value += 1;

    }
    public void CambiarPrioridadCamara(int idCamara, int idCamaraTo)
    {
        if (cameras == null || idCamara < 1 || idCamara > cameras.Count || idCamaraTo < 1 || idCamaraTo > cameras.Count)
        {
            Debug.LogWarning($"[GameplayManager] Índices de cámara fuera de rango: {idCamara} -> {idCamaraTo}");
            return;
        }

        var camActual = cameras[idCamara - 1];
        var camDestino = cameras[idCamaraTo - 1];

        if (!camDestino.gameObject.activeSelf)
            camDestino.gameObject.SetActive(true);

        camActual.Priority = 0;
        camDestino.Priority = 1;

        Debug.Log($"[Camara] Bajada '{camActual.name}' (0) -> Subida '{camDestino.name}' (1)");
    }
}
