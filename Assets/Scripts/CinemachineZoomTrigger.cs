using Unity.Cinemachine;
using UnityEngine;

public class CinemachineZoomTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera camara;
    [SerializeField] private float lensObjetivo = 3f;
    [SerializeField] private float velocidad = 5f;

    private float lensOriginal;
    private float lensDestino;
    private CinemachineConfiner2D confiner2D;

    private void Start()
    {
        if (camara == null)
        {
            Debug.LogError("Falta asignar la cámara en el Inspector.");
            return;
        }

        lensOriginal = camara.Lens.OrthographicSize;
        lensDestino = lensOriginal;
        confiner2D = camara.GetComponent<CinemachineConfiner2D>();
    }

    private void Update()
    {
        if (camara == null) return;
        if (Mathf.Approximately(camara.Lens.OrthographicSize, lensDestino)) return;

        var lens = camara.Lens;
        lens.OrthographicSize = Mathf.Lerp(lens.OrthographicSize, lensDestino, Time.deltaTime * velocidad);

        // Encajamos al valor exacto cuando esté muy cerca para dejar de invalidar la caché
        if (Mathf.Abs(lens.OrthographicSize - lensDestino) < 0.005f)
        {
            lens.OrthographicSize = lensDestino;
        }

        camara.Lens = lens;

        if (confiner2D != null)
        {
            confiner2D.InvalidateLensCache();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lensDestino = lensObjetivo;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lensDestino = lensOriginal;
        }
    }
}