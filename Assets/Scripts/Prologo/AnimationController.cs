using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    [Header("Estado")]
    public bool Andando = true;
    public bool Juntos = false;
    public bool right = true;

    [Header("Sprites Base (Izquierda / Derecha)")]
    [SerializeField] private Sprite baseIzquierda;
    [SerializeField] private Sprite baseDerecha;

    [Header("Animación Andando (4 frames cada lado)")]
    [SerializeField] private Sprite[] andandoIzquierda = new Sprite[4];
    [SerializeField] private Sprite[] andandoDerecha = new Sprite[4];

    [Header("Animación Juntos (4 frames cada lado)")]
    [SerializeField] private Sprite[] juntosIzquierda = new Sprite[4];
    [SerializeField] private Sprite[] juntosDerecha = new Sprite[4];

    [Header("Configuración")]
    [SerializeField] private float frameDuration = 0.4f; // 400 ms por frame

    private SpriteRenderer sr;
    private float timer;
    private int currentFrame;
    private EstadoAnimacion estadoActual = EstadoAnimacion.Base;

    private enum EstadoAnimacion
    {
        Base,
        Andando,
        Juntos
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        AplicarEstadoInmediato();
    }

    private void Update()
    {
        EstadoAnimacion nuevoEstado = ObtenerEstadoActual();

        if (nuevoEstado != estadoActual)
        {
            estadoActual = nuevoEstado;
            currentFrame = 0;
            timer = 0f;
            ActualizarSprite();
            return;
        }

        if (estadoActual == EstadoAnimacion.Base)
        {
            ActualizarSprite();
            return;
        }

        timer += Time.deltaTime;
        if (timer >= frameDuration)
        {
            timer -= frameDuration;
            currentFrame = (currentFrame + 1) % 4;
            ActualizarSprite();
        }
    }

    // --- Métodos públicos para controlar desde fuera ---

    public void AndarR()
    {
        right = true;
        Andando = true;
        Juntos = false;
        AplicarEstadoInmediato();
    }

    public void AndarL()
    {
        right = false;
        Andando = true;
        Juntos = false;
        AplicarEstadoInmediato();
    }

    public void JuntosR()
    {
        right = true;
        Juntos = true;
        Andando = false;
        AplicarEstadoInmediato();
    }

    public void JuntosL()
    {
        right = false;
        Juntos = true;
        Andando = false;
        AplicarEstadoInmediato();
    }

    public void BaseR()
    {
        right = true;
        Andando = false;
        Juntos = false;
        AplicarEstadoInmediato();
    }

    public void BaseL()
    {
        right = false;
        Andando = false;
        Juntos = false;
        AplicarEstadoInmediato();
    }

    // --- Lógica interna ---

    private EstadoAnimacion ObtenerEstadoActual()
    {
        if (Andando) return EstadoAnimacion.Andando;
        if (Juntos) return EstadoAnimacion.Juntos;
        return EstadoAnimacion.Base;
    }

    private void AplicarEstadoInmediato()
    {
        estadoActual = ObtenerEstadoActual();
        currentFrame = 0;
        timer = 0f;
        ActualizarSprite();
    }

    private void ActualizarSprite()
    {
        if (sr == null) return;

        switch (estadoActual)
        {
            case EstadoAnimacion.Base:
                Sprite baseSprite = right ? baseDerecha : baseIzquierda;
                if (baseSprite != null) sr.sprite = baseSprite;
                break;

            case EstadoAnimacion.Andando:
                Sprite[] framesAndar = right ? andandoDerecha : andandoIzquierda;
                AsignarFrameSeguro(framesAndar);
                break;

            case EstadoAnimacion.Juntos:
                Sprite[] framesJuntos = right ? juntosDerecha : juntosIzquierda;
                AsignarFrameSeguro(framesJuntos);
                break;
        }
    }

    private void AsignarFrameSeguro(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0) return;

        int index = Mathf.Clamp(currentFrame, 0, frames.Length - 1);
        if (frames[index] != null)
        {
            sr.sprite = frames[index];
        }
    }
}