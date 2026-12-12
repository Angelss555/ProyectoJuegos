using UnityEngine;
using TMPro;

public class LibroInteractivo : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camaraJugador;
    public GameObject panelLibroUI;
    public TMP_Text textoContenidoLibro;
    public GameObject textoAvisoLeer;
    public float distanciaLectura = 2.5f;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoLibro;

    private bool leyendo = false;
    private JugadorFPS scriptMovimiento;

    private string textoBase = "¡Felicidades acabas de caer en los backrooms! Puedes escapara pero no será fácil... <color=#B80000><b>{0}</b></color> te estará persiguiendo.\n\nUsa los casilleros en caso de emergencia para esconderse, pero no te quedes mucho tiempo: tienen altas concentraciones de CO2.\n\nEncuentra las 3 hojas del bosque para conseguir la llave y escapar, y sobrevive 5 minutos.\n\n<size=20><color=#AAAAAA>[Presiona E para cerrar]</color></size>";
    private string[] palabrasGlitch = { "F#R3@B&ND", "??_???_??", "X̸X̷X̵X̶X̸", "01000110", "E̷R̸R̷O̸R̷", "F1R3BR4ND", "###_###" };
    private float timerGlitch = 0f;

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
            AnimarTextoMaldito();

            if (Input.GetKeyDown(KeyCode.E))
            {
                leyendo = false;
                if (audioEfectos != null && sonidoLibro != null) audioEfectos.PlayOneShot(sonidoLibro);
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
            if (audioEfectos != null && sonidoLibro != null) audioEfectos.PlayOneShot(sonidoLibro);
            if (panelLibroUI != null) panelLibroUI.SetActive(true);
            if (textoAvisoLeer != null) textoAvisoLeer.SetActive(false);
            if (scriptMovimiento != null) scriptMovimiento.puedeCaminar = false;
        }
    }

    void AnimarTextoMaldito()
    {
        if (textoContenidoLibro == null) return;

        timerGlitch -= Time.deltaTime;
        if (timerGlitch <= 0f)
        {
            timerGlitch = 0.08f;
            string glitchRandom = palabrasGlitch[Random.Range(0, palabrasGlitch.Length)];
            textoContenidoLibro.text = string.Format(textoBase, glitchRandom);
        }
    }
}
