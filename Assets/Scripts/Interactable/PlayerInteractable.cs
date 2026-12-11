using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInteractable : MonoBehaviour
{
    public event Action<Interactable> OnPlayerInteractRequest;
    public bool puedeInteractuar = true;

    [Header("=== Collider de Interacción ===")]
    [Tooltip("Asigna aquí el BoxCollider2D (Trigger) encargado de detectar objetos interactuables")]
    [SerializeField] private BoxCollider2D interactionTrigger;

    private List<Interactable> interactablesEnRango = new List<Interactable>();
    private List<Collider2D> collidersDetectados = new List<Collider2D>();
    private ContactFilter2D contactFilter;

    private void Awake()
    {
        // Si no se asigna en el inspector, busca automáticamente el BoxCollider2D del objeto
        if (interactionTrigger == null)
        {
            interactionTrigger = GetComponent<BoxCollider2D>();
        }

        // Configuramos el filtro para que detecte también otros colliders que sean Trigger
        contactFilter = new ContactFilter2D();
        contactFilter.useTriggers = true;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || !puedeInteractuar) return;

        bool spacePressed = Input.GetKeyDown(KeyCode.Space);
        bool mousePressed = Input.GetMouseButtonDown(0);
        if (mousePressed && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            mousePressed = false;
        }

        if (spacePressed || mousePressed)
        {
            ActualizarInteractablesEnRango();

            if (interactablesEnRango.Count > 0)
            {
                Interactable objetivo = interactablesEnRango[interactablesEnRango.Count - 1];

                if (objetivo != null && objetivo.IsActive())
                {
                    OnPlayerInteractRequest?.Invoke(objetivo);
                }
            }
        }
    }

    private void ActualizarInteractablesEnRango()
    {
        interactablesEnRango.Clear();
        if (interactionTrigger == null) return;

        collidersDetectados.Clear();
        interactionTrigger.Overlap(contactFilter, collidersDetectados);

        foreach (Collider2D col in collidersDetectados)
        {
            if (col == null || col.gameObject == gameObject) continue;

            if (col.TryGetComponent(out Interactable interactable) && !interactablesEnRango.Contains(interactable))
            {
                interactablesEnRango.Add(interactable);
            }
        }
    }
}