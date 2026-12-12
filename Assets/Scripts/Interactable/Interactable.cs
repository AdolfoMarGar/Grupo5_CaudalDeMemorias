using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class DialogueLineGroup
{
    public List<string> lines = new List<string>();
}
public class Interactable : MonoBehaviour
{
    [SerializeField] private int id;
    [SerializeField] private bool active = true;
    [SerializeField] protected List<DialogueLineGroup> textGroups = new List<DialogueLineGroup>();
    [SerializeField] private int selectedTextGroup = 0;
    protected Color defaultColor;
    private Collider2D col2D;
    protected bool inRange = false;
    public event Action<Interactable> OnClicked;

    void Awake()
    {

        col2D = GetComponent<Collider2D>();
        if (col2D == null)
            Debug.LogWarning("No Collider2D en " + gameObject.name);
        if (this.id == 0)
            Debug.LogWarning("Interactable has unassigned id on GameObject " + gameObject.name);

        var sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr != null)
            defaultColor = sr.color;
        else
            Debug.LogWarning("No SpriteRenderer en " + gameObject.name);

        if (this.active == false && sr != null)
        {
            //sr.color = Color.gray;
        }
        if (active == false)
        {
            col2D.enabled = false;
        }
    }

    public int GetId()
    {
        return id;
    }

    public bool IsActive()
    {
        return active;
    }

    public void SetActive(bool active)
    {
        this.active = active;
        var sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = gameObject.GetComponentInChildren<SpriteRenderer>();
        }

        if (!active)
        {
            if (sr != null)
                sr.enabled = false;

            if (col2D != null)
                col2D.enabled = false;
        }
        else
        {
            if (sr != null)
                sr.enabled = true;

            if (col2D != null)
                col2D.enabled = true;
        }
    }

    public int GetSelectedTextGroup()
    {
        return selectedTextGroup;
    }

    public void SetSelectedTextGroup(int index)
    {
        if (textGroups == null)
        {
            Debug.LogError("Text groups list is null in Interactable with id " + this.id);
            return;
        }

        if (index >= textGroups.Count)
        {
            Debug.LogWarning("Index more than total count in Interactable with id " + this.id);

            this.selectedTextGroup = textGroups.Count - 1; // Set to last valid index
            return;
        }

        if (index < 0)
        {
            Debug.LogError("Index less thanbounds in Interactable with id " + this.id);
            return;
        }
        if (textGroups[index] == null || textGroups[index].lines == null)
        {
            Debug.LogError("Selected text group is null in Interactable with id " + this.id);
            return;
        }

        this.selectedTextGroup = index;
    }

    public List<string> GetTexts()
    {
        if (textGroups == null || selectedTextGroup < 0 || selectedTextGroup >= textGroups.Count)
        {
            Debug.LogError("Text groups list is null or selected index is out of bounds in Interactable with id " + this.id);
            return new List<string>();
        }
        return textGroups[selectedTextGroup].lines;
    }
    public List<DialogueLineGroup> GetTextGroups()
    {
        return textGroups;
    }
    public DialogueLineGroup GetTextGroup()
    {
        if (textGroups == null || textGroups.Count == 0)
        {
            Debug.LogWarning($"No hay grupos de texto en Interactable con id {this.id}", this);
            return null;
        }

        if (selectedTextGroup < 0 || selectedTextGroup >= textGroups.Count)
        {
            Debug.LogError($"selectedTextGroup fuera de rango en Interactable con id {this.id}", this);
            return null;
        }

        return textGroups[selectedTextGroup];
    }

    public DialogueLineGroup GetTextGroup(int pos)
    {
        if (textGroups == null || pos < 0 || pos >= textGroups.Count)
        {
            Debug.LogError($"Índice {pos} fuera de rango en Interactable con id {this.id}", this);
            return null;
        }

        return textGroups[pos];
    }

    public virtual void Interact()
    {
        if (Time.timeScale == 0f) return;
        //Debug.Log("Interactuando con objeto genérico ID : " + id);
        OnClicked?.Invoke(this);
    }

}
