using UnityEngine;

public class TreeInteractable : Interactable
{
    public bool textOngoing = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseDown()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        Debug.Log("OnMouseDown called on " + gameObject.name);
        Debug.Log("IsActive: " + IsActive() + ", textOngoing: " + textOngoing);
        if (!IsActive()) return;
        if(textOngoing) return;
        Interact();
    }
    public override void Interact()
    {
        base.Interact();

        // Aquí puedes añadir lógica específica adicional para los objetos clickeables si lo necesitas
        Debug.Log($"Clic detectado directamente en el objeto ID: {GetId()}");
    }
}
