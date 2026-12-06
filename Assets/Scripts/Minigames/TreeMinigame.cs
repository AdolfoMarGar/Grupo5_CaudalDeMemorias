using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeMinigame : MonoBehaviour
{
    private int treeCount;
    private int dirtCount;
    private bool glyphsActivated = false;
    public bool ended = false;
    [SerializeField] private List<TreeBranch> treeBranch = new List<TreeBranch>();
    [SerializeField] private List<DirtSpots> dirtSpots = new List<DirtSpots>();
    [SerializeField] private List<Glyphs> glyphs = new List<Glyphs>();
    public bool ramasLimpias = false;

    [SerializeField] private bool _textOngoing = false;
    private bool _ultimoTextOngoing = false;

    public bool textOngoing
    {
        get => _textOngoing;
        set
        {
            if (_textOngoing == value) return;
            _textOngoing = value;
            _ultimoTextOngoing = value;
            PropagarTextOngoingATodos(_textOngoing);
        }
    }

    public int fallosGlyphs = 0;
    int glyphPosition = 0;
    [SerializeField] private ReproductorSonido sonidoErrorGlyph;

    private List<int> idsAleatorios = new List<int>();

    private void Awake()
    {
        _ultimoTextOngoing = _textOngoing;
        RegistrarEventosInteractables();
        foreach (var glyph in glyphs)
        {
            if (glyph != null)
            {
                glyph.SetActive(false);
                glyph.EnableBoxCollider2D(false);
                SetGlyphChildSpriteRenderer(glyph, false);
            }
        }
        //PropagarTextOngoingATodos(_textOngoing);
    }

    private void OnEnable()
    {
        ReiniciarMinijuego();
        //PropagarTextOngoingATodos(_textOngoing);
    }

    public void ReiniciarMinijuego()
    {
        ended = false;
        glyphsActivated = false;
        glyphPosition = 0;

        treeCount = treeBranch.Count;
        dirtCount = dirtSpots.Count;
        Debug.Log("treebranch count= " + treeCount + " dirtcount: " + dirtCount);

        foreach (var branch in treeBranch)
        {
            if (branch != null) branch.SetActive(true);
        }

        foreach (var dirt in dirtSpots)
        {
            if (dirt != null) dirt.SetActive(true);
        }

        foreach (var glyph in glyphs)
        {
            if (glyph != null)
            {
                glyph.SetActive(false);
                glyph.EnableBoxCollider2D(false);
                SetGlyphChildSpriteRenderer(glyph, false);
            }
        }
    }

    private void SetGlyphChildSpriteRenderer(Glyphs glyph, bool estado)
    {
        if (glyph == null) return;

        foreach (Transform hijo in glyph.transform)
        {
            SpriteRenderer sr = hijo.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.enabled = estado;
            }
        }
    }

    private void PropagarTextOngoingATodos(bool estado)
    {
        foreach (var branch in treeBranch)
        {
            if (branch != null)
            {
                branch.textOngoing = estado;
            }
        }

        foreach (var dirt in dirtSpots)
        {
            if (dirt != null)
            {
                //dirtSpots.textOngoing = estado;

            }
        }

        foreach (var glyph in glyphs)
        {
            if (glyph != null)
            {
                glyph.textOngoing = estado;
            }
        }
    }

    private void RegistrarEventosInteractables()
    {
        if (treeBranch != null && dirtSpots != null && glyphs != null)
        {
            foreach (var dirtSpot in dirtSpots)
            {
                if (dirtSpot != null)
                {
                    Interactable interactableComponent = dirtSpot.GetComponent<Interactable>();
                    interactableComponent.OnClicked += ManejarInteractable;
                }
            }

            foreach (var branch in treeBranch)
            {
                if (branch != null)
                {
                    Interactable interactableComponent = branch.GetComponent<Interactable>();
                    interactableComponent.OnClicked += ManejarInteractable;
                }
            }

            foreach (var glyph in glyphs)
            {
                if (glyph != null)
                {
                    Interactable interactableComponent = glyph.GetComponent<Interactable>();
                    interactableComponent.OnClicked += ManejarInteractable;
                }
            }
        }
    }

    public void ManejarInteractable(Interactable objetoClickeado)
    {
        Debug.Log("textOngoing: " + textOngoing);
        if (textOngoing) return;
        Debug.Log("Manejando interactuable: " + objetoClickeado.name + " con ID: " + objetoClickeado.GetId());

        Debug.Log("Se hizo clic en un objeto interactuable: " + objetoClickeado.name);
        if (objetoClickeado is TreeBranch treeBranch)
        {
            if (textOngoing) return;
            treeBranch.Interact();
            //treeBranch.SetActive(false);
            treeCount--;
        }
        else if (objetoClickeado is DirtSpots dirtSpot)
        {
            dirtSpot.SetActive(false);
            dirtCount--;
        }
        else if (objetoClickeado is Glyphs glyphClickeado)
        {
            Debug.Log("Se hizo clic en un Glyphs: " + glyphClickeado.name);
            if (glyphClickeado.IsGlowing())
                return;
            if (glyphClickeado.GetId() == idsAleatorios[glyphPosition])
            {
                glyphPosition++;
                glyphClickeado.GlowGlyph();
            }
            else
            {
                Debug.Log("Glyph incorrecto. Reiniciando secuencia.");
                fallosGlyphs++;
                glyphPosition = 0;
                foreach (var glyph in glyphs)
                {
                    if (glyph.IsGlowing() == true)
                    {
                        glyph.GlowGlyph();
                        glyph.FlashRed(0.3f);
                    }
                }
                glyphClickeado.FlashRed(0.3f);
                sonidoErrorGlyph.ReproducirUnaVez();
            }
        }
        Debug.Log("Contadores actuales - TreeCount: " + treeCount + ", DirtCount: " + dirtCount);
    }

    private void OnDestroy()
    {
        foreach (var dirtSpot in dirtSpots)
        {
            if (dirtSpot != null && dirtSpot.gameObject != null)
            {
                Interactable interactableComponent = dirtSpot.GetComponent<Interactable>();
                if (interactableComponent != null)
                {
                    interactableComponent.OnClicked -= ManejarInteractable;
                }
            }
        }
        foreach (var branch in treeBranch)
        {
            if (branch != null && branch.gameObject != null)
            {
                Interactable interactableComponent = branch.GetComponent<Interactable>();
                if (interactableComponent != null)
                {
                    interactableComponent.OnClicked -= ManejarInteractable;
                }
            }
        }
        foreach (var glyph in glyphs)
        {
            if (glyph != null && glyph.gameObject != null)
            {
                Interactable interactableComponent = glyph.GetComponent<Interactable>();
                if (interactableComponent != null)
                {
                    interactableComponent.OnClicked -= ManejarInteractable;
                }
            }
        }
    }

    void Update()
    {
        if (_textOngoing != _ultimoTextOngoing)
        {
            _ultimoTextOngoing = _textOngoing;
            PropagarTextOngoingATodos(_textOngoing);
            Debug.Log("textOngoing actualizado desde Inspector: " + _textOngoing);
        }

        if (glyphsActivated == false && treeCount <= 0 && dirtCount <= 0)
        {
            ramasLimpias = true;
            GenerarIdsAleatorios(glyphs.Count);
            StartCoroutine(RutinaAlternarEstado());
            glyphsActivated = true;
        }

        if (glyphsActivated && glyphPosition >= glyphs.Count && !ended)
        {
            Debug.Log("Secuencia de Glyphs completada. Minijuego del árbol finalizado.");
            ended = true;
        }
    }

    private IEnumerator RutinaAlternarEstado()
    {
        Debug.Log("Esperando fin de diálogo para activar glifos...");

        yield return new WaitUntil(() => !textOngoing);
        yield return new WaitForSeconds(0.5f);
        yield return new WaitUntil(() => !textOngoing);

        foreach (var glyph in glyphs)
        {
            if (glyph != null)
            {
                glyph.SetActive(true);
                glyph.EnableBoxCollider2D(false);
                SetGlyphChildSpriteRenderer(glyph, true);
            }
        }

        for (int i = 0; i < glyphs.Count; i++)
        {
            glyphs[i].GlowGlyph();
            if (i > 0)
                glyphs[i - 1].GlowGlyph();
            yield return new WaitForSeconds(0.5f);
        }
        glyphs[glyphs.Count - 1].GlowGlyph();

        foreach (var glyph in glyphs)
        {
            if (glyph != null)
            {
                glyph.EnableBoxCollider2D(true);
            }
        }
    }

    private void GenerarIdsAleatorios(int cantidad)
    {
        List<int> listaIds = new List<int>();

        for (int i = 1; i <= cantidad; i++)
        {
            listaIds.Add(i);
        }

        for (int i = 0; i < listaIds.Count; i++)
        {
            int indiceAleatorio = UnityEngine.Random.Range(i, listaIds.Count);
            int temp = listaIds[i];
            listaIds[i] = listaIds[indiceAleatorio];
            listaIds[indiceAleatorio] = temp;
        }
        Debug.Log("IDs aleatorios generados: " + string.Join(", ", listaIds));
        idsAleatorios = listaIds;
    }
}