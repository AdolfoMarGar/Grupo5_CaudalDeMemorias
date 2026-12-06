using System.Collections;
using UnityEngine;

public class TreeBranch : TreeInteractable
{
    [SerializeField] private float duracionFade = 0.5f;
    private bool interactuado = false;

    public override void Interact()
    {
        if (interactuado) return;
        interactuado = true;

        base.Interact(); // Ejecuta primero lo que tuviera la base

        // Desactivamos el collider al instante para evitar más interacciones durante el fade
        var col = GetComponent<BoxCollider2D>();
        if (col != null) col.enabled = false;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            StartCoroutine(FadeOutSprite(sr, duracionFade));
        }
    }

    private IEnumerator FadeOutSprite(SpriteRenderer sr, float duracion)
    {
        Color colorInicial = sr.color;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(colorInicial.a, 0f, tiempo / duracion);
            sr.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            yield return null;
        }
        sr.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, 0f);
        sr.enabled = false;
    }
}