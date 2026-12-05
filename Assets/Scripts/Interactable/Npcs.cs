using UnityEngine;
using System.Collections.Generic;

public class Npcs : Interactable
{
    [Header("Animación de Escala")]
    [SerializeField] private bool animarEscala = true;
    [SerializeField] private float amplitudEscala = 0.07f;
    [SerializeField] private float velocidadEscala = 2f;

    private Vector3 escalaInicial;

    private void Start()
    {
        escalaInicial = transform.localScale;
    }

    private void Update()
    {
        if (!animarEscala)
        {
            if (transform.localScale != escalaInicial)
            {
                transform.localScale = escalaInicial;
            }
            return;
        }

        float variacion = Mathf.Sin(Time.time * velocidadEscala) * amplitudEscala;
        transform.localScale = escalaInicial + new Vector3(variacion, variacion, variacion);
    }

    public override void Interact()
    {
        base.Interact();

        if (textGroups[GetSelectedTextGroup()] == null)
        {
            Debug.LogError("Texto nulo en NPC con id " + GetId());
            return;
        }

        Debug.Log("Npc de id" + GetId() + " dice: " + textGroups[GetSelectedTextGroup()]);
    }
}