using UnityEngine;

public class LibroInteractivo : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camaraJugador;
    public GameObject panelLibroUI;
    public GameObject textoAvisoLeer;
    public float distanciaLectura = 2.5f;

    private bool leyendo = false;
    private JugadorFPS scriptMovimiento;

    void Start()
    {
        scriptMovimiento = GetComponent<JugadorFPS>();
        if (panelLibroUI != null) panelLibroUI.SetActive(false);
        if (textoAvisoLeer != null) textoAvisoLeer.SetActive(false);
    }

    void Update()
    {
        if (camaraJugador == null) return;

        if (leyendo)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                leyendo = false;
                if (panelLibroUI != null) panelLibroUI.SetActive(false);
                if (scriptMovimiento != null) scriptMovimiento.puedeCaminar = true;
            }
            return;
        }

        bool mirandoLibro = false;
        RaycastHit hit;
        if (Physics.Raycast(camaraJugador.position, camaraJugador.forward, out hit, distanciaLectura))
        {
            if (hit.collider.CompareTag("Libro"))
            {
                mirandoLibro = true;
            }
        }

        if (textoAvisoLeer != null)
        {
            textoAvisoLeer.SetActive(mirandoLibro);
        }

        if (mirandoLibro && Input.GetKeyDown(KeyCode.E))
        {
            leyendo = true;
            if (panelLibroUI != null) panelLibroUI.SetActive(true);
            if (textoAvisoLeer != null) textoAvisoLeer.SetActive(false);
            if (scriptMovimiento != null) scriptMovimiento.puedeCaminar = false;
        }
    }
}
