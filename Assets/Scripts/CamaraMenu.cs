using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CamaraMenu : MonoBehaviour
{
    [Header("Canvas (World Space) que la cámara debe encuadrar")]
    [SerializeField] private RectTransform canvas;

    [Header("Paneles/puntos a los que puede ir la cámara")]
    [SerializeField] private Transform[] puntos;

    [Header("Suavidad (segundos que tarda en llegar)")]
    [SerializeField] private float suavizado = 0.4f;

    private Camera cam;
    private Vector3 posicionInicial;
    private Vector3 destino;
    private Vector3 velocidad;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;

        posicionInicial = transform.position;
        destino = posicionInicial;

        AjustarTamano();
    }

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, destino, ref velocidad, suavizado);
    }

    // Hace que la cámara encuadre exactamente la altura del Canvas,
    // sin importar la escala que tenga.
    private void AjustarTamano()
    {
        if (canvas == null) return;
        float alturaMundo = canvas.rect.height * canvas.lossyScale.y;
        cam.orthographicSize = alturaMundo / 2f;
    }

    // Úsalo en el OnClick de un botón: IrAPunto(0), IrAPunto(1), ...
    public void IrAPunto(int indice)
    {
        if (indice < 0 || indice >= puntos.Length) return;
        Vector3 p = puntos[indice].position;
        destino = new Vector3(p.x, p.y, posicionInicial.z);
    }

    // Úsalo en el botón "Regresar"
    public void Regresar()
    {
        destino = posicionInicial;
    }

    // Lo usa el script de la cinemática al volver al menú
    public void RegresarInstantaneo()
    {
        destino = posicionInicial;
        transform.position = posicionInicial;
        velocidad = Vector3.zero;
    }


}
