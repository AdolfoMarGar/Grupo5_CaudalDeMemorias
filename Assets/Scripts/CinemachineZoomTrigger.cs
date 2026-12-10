using Unity.Cinemachine;
using UnityEngine;

public class CinemachineZoomTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera camara;

    [Header("Zoom")]
    [SerializeField] private float lensObjetivo = 3f;
    [SerializeField] private float tiempoZoomIn = 0.35f;
    [SerializeField] private float tiempoZoomOut = 0.7f;

    [Header("Desplazamiento al límite derecho")]
    [SerializeField] private bool panToRightEdgeOnTrigger = false;
    [SerializeField] private float tiempoPanDerecha = 0.5f;
    [SerializeField] private float tiempoRetornoJugador = 0.65f;
    [SerializeField] private bool seguirAlturaJugadorEnPan = true;
    [SerializeField] private string playerTag = "Player";

    private float lensOriginal;
    private float lensDestino;
    private float tiempoZoomActual;
    private float velocidadZoomRef;

    private CinemachineConfiner2D confiner2D;
    private Camera camaraPrincipal;

    private Transform followOriginal;
    private Vector3 velocidadPanRef;
    private EstadoPan estadoPan = EstadoPan.Normal;

    private enum EstadoPan
    {
        Normal,
        YendoADerecha,
        VolviendoAJugador
    }

    private void Start()
    {
        if (camara == null)
        {
            Debug.LogError("Falta asignar la cámara en el Inspector.");
            return;
        }

        lensOriginal = camara.Lens.OrthographicSize;
        lensDestino = lensOriginal;
        tiempoZoomActual = tiempoZoomIn;
        confiner2D = camara.GetComponent<CinemachineConfiner2D>();
        camaraPrincipal = Camera.main;
    }

    private void Update()
    {
        if (camara == null) return;

        ActualizarZoom();
        ActualizarMovimientoCamara();
    }

    private void ActualizarZoom()
    {
        float lensActual = camara.Lens.OrthographicSize;
        if (Mathf.Approximately(lensActual, lensDestino)) return;

        var lens = camara.Lens;
        lens.OrthographicSize = Mathf.SmoothDamp(
            lensActual,
            lensDestino,
            ref velocidadZoomRef,
            tiempoZoomActual
        );

        if (Mathf.Abs(lens.OrthographicSize - lensDestino) < 0.005f)
        {
            lens.OrthographicSize = lensDestino;
            velocidadZoomRef = 0f;
        }

        camara.Lens = lens;

        // Obligatorio mientras cambia el tamaño para que Confiner2D recalcule los bordes al instante
        if (confiner2D != null)
        {
            confiner2D.InvalidateLensCache();
        }
    }

    private void ActualizarMovimientoCamara()
    {
        if (!panToRightEdgeOnTrigger || estadoPan == EstadoPan.Normal) return;

        Vector3 posActual = camara.transform.position;

        if (estadoPan == EstadoPan.YendoADerecha)
        {
            float targetX = ObtenerLimiteDerechoX();
            float targetY = seguirAlturaJugadorEnPan && followOriginal != null
                ? ObtenerPosicionConfinada(followOriginal.position).y
                : posActual.y;

            Vector3 destino = new Vector3(targetX, targetY, posActual.z);
            camara.transform.position = Vector3.SmoothDamp(
                posActual,
                destino,
                ref velocidadPanRef,
                tiempoPanDerecha
            );
        }
        else if (estadoPan == EstadoPan.VolviendoAJugador)
        {
            if (followOriginal == null)
            {
                FinalizarRetorno();
                return;
            }

            // Calculamos la posición del jugador respetando el Confiner2D para que
            // la transición termine limpiamente incluso si el jugador está pegado al borde
            Vector3 destinoConfinado = ObtenerPosicionConfinada(followOriginal.position);
            destinoConfinado.z = posActual.z;

            camara.transform.position = Vector3.SmoothDamp(
                posActual,
                destinoConfinado,
                ref velocidadPanRef,
                tiempoRetornoJugador
            );

            if (Vector2.Distance(camara.transform.position, destinoConfinado) <= 0.08f)
            {
                FinalizarRetorno();
            }
        }
    }

    private float ObtenerLimiteDerechoX()
    {
        float xActual = camara.transform.position.x;

        if (confiner2D == null || confiner2D.BoundingShape2D == null)
            return xActual;

        Bounds bounds = confiner2D.BoundingShape2D.bounds;
        float halfHeight = camara.Lens.OrthographicSize;
        float aspect = camaraPrincipal != null
            ? camaraPrincipal.aspect
            : (float)Screen.width / Screen.height;

        float halfWidth = halfHeight * aspect;
        float maxRightCenterX = bounds.max.x - halfWidth;

        return Mathf.Max(bounds.min.x + halfWidth, maxRightCenterX);
    }

    private Vector3 ObtenerPosicionConfinada(Vector3 posicionDeseada)
    {
        if (confiner2D == null || confiner2D.BoundingShape2D == null)
            return posicionDeseada;

        Bounds bounds = confiner2D.BoundingShape2D.bounds;
        float halfHeight = camara.Lens.OrthographicSize;
        float aspect = camaraPrincipal != null
            ? camaraPrincipal.aspect
            : (float)Screen.width / Screen.height;
        float halfWidth = halfHeight * aspect;

        float minX = bounds.min.x + halfWidth;
        float maxX = bounds.max.x - halfWidth;
        float minY = bounds.min.y + halfHeight;
        float maxY = bounds.max.y - halfHeight;

        float clampedX = minX > maxX ? bounds.center.x : Mathf.Clamp(posicionDeseada.x, minX, maxX);
        float clampedY = minY > maxY ? bounds.center.y : Mathf.Clamp(posicionDeseada.y, minY, maxY);

        return new Vector3(clampedX, clampedY, posicionDeseada.z);
    }

    private void FinalizarRetorno()
    {
        estadoPan = EstadoPan.Normal;
        velocidadPanRef = Vector3.zero;

        if (camara != null && followOriginal != null)
        {
            camara.Follow = followOriginal;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        lensDestino = lensObjetivo;
        tiempoZoomActual = tiempoZoomIn;

        if (panToRightEdgeOnTrigger && camara != null)
        {
            if (followOriginal == null && camara.Follow != null)
            {
                followOriginal = camara.Follow;
            }

            camara.Follow = null;
            estadoPan = EstadoPan.YendoADerecha;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        lensDestino = lensOriginal;
        tiempoZoomActual = tiempoZoomOut;

        if (panToRightEdgeOnTrigger && estadoPan != EstadoPan.Normal)
        {
            estadoPan = EstadoPan.VolviendoAJugador;
        }
    }

    private void OnDisable()
    {
        if (estadoPan != EstadoPan.Normal)
        {
            FinalizarRetorno();
        }
    }
}