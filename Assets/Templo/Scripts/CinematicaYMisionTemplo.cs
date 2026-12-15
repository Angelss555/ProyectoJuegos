using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CinematicaYMisionTemplo : MonoBehaviour
{
    [Header("Referencias del Jugador y Cámara")]
    public Transform jugador;
    public Transform camaraJugador;
    public MonoBehaviour scriptMovimientoJugador;
    public AudioSource audioPasosJugador; // Arrastra aquí "Player" para callar sus pasos

    [Header("Interfaz UI")]
    public TMP_Text textoObjetivoArriba;
    public TMP_Text textoSubtituloAbajo;
    public Image destelloBlancoUI;

    [Header("Cinemática de la Estatua")]
    public Transform puntoCamaraEstatua;
    public float duracionPorFrase = 3.5f;
    public float tiempoRegresoCamara = 1.2f;

    [Header("Interacción Final [E] y Escena")]
    public Transform puntoEstatua;
    public float distanciaParaAyudar = 5.0f;
    public string nombreEscenaFinal = "DIMENSION_JEFE";

    [TextArea(2, 3)]
    public string[] dialogoDios = new string[]
    {
        "Has escapado del Nivel 0, viajero. Este Templo es el punto de encuentro entre dimensiones.",
        "Una entidad cósmica sin forma amenaza este plano. Para enfrentarla, debemos realizar un antiguo hechizo.",
        "Ayúdanos a canalizar el poder de las gemas sagradas para detenerla y alcanzar la trascendencia."
    };

    private bool cinematicaIniciada = false;
    private bool listoParaAyudar = false;
    private bool activandoFinal = false;

    private Vector3 posLocalOriginal;
    private Quaternion rotLocalOriginal;
    private MonoBehaviour[] scriptsCamara;

    void Start()
    {
        if (destelloBlancoUI != null) destelloBlancoUI.gameObject.SetActive(false);
        if (textoSubtituloAbajo != null) textoSubtituloAbajo.gameObject.SetActive(false);

        if (textoObjetivoArriba != null)
        {
            textoObjetivoArriba.gameObject.SetActive(true);
            textoObjetivoArriba.text = "Ve al templo y entra";
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!cinematicaIniciada && other.CompareTag("Player"))
        {
            cinematicaIniciada = true;
            StartCoroutine(EjecutarCinematicaDios());
        }
    }

    IEnumerator EjecutarCinematicaDios()
    {
        if (textoObjetivoArriba != null) textoObjetivoArriba.gameObject.SetActive(false);

        // Detiene en seco el sonido de los pasos al empezar la cinemática
        if (audioPasosJugador != null) audioPasosJugador.Stop();

        if (camaraJugador != null)
        {
            posLocalOriginal = camaraJugador.localPosition;
            rotLocalOriginal = camaraJugador.localRotation;
            scriptsCamara = camaraJugador.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = false;
            }
        }
        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;

        if (puntoCamaraEstatua != null && camaraJugador != null)
        {
            camaraJugador.position = puntoCamaraEstatua.position;
            camaraJugador.rotation = puntoCamaraEstatua.rotation;
        }

        if (textoSubtituloAbajo != null)
        {
            textoSubtituloAbajo.gameObject.SetActive(true);

            for (int i = 0; i < dialogoDios.Length; i++)
            {
                textoSubtituloAbajo.text = dialogoDios[i];
                float t = 0f;
                while (t < duracionPorFrase)
                {
                    t += Time.deltaTime;
                    if (camaraJugador != null)
                    {
                        camaraJugador.position += camaraJugador.forward * 0.2f * Time.deltaTime;
                    }
                    yield return null;
                }
            }

            textoSubtituloAbajo.gameObject.SetActive(false);
        }

        if (camaraJugador != null)
        {
            Vector3 posInicio = camaraJugador.localPosition;
            Quaternion rotInicio = camaraJugador.localRotation;

            float t = 0f;
            while (t < tiempoRegresoCamara)
            {
                t += Time.deltaTime;
                float progreso = Mathf.SmoothStep(0f, 1f, t / tiempoRegresoCamara);
                camaraJugador.localPosition = Vector3.Lerp(posInicio, posLocalOriginal, progreso);
                camaraJugador.localRotation = Quaternion.Slerp(rotInicio, rotLocalOriginal, progreso);
                yield return null;
            }

            camaraJugador.localPosition = posLocalOriginal;
            camaraJugador.localRotation = rotLocalOriginal;

            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = true;
            }
        }

        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = true;

        listoParaAyudar = true;
        if (textoObjetivoArriba != null)
        {
            textoObjetivoArriba.gameObject.SetActive(true);
            textoObjetivoArriba.text = "Acércate a la estatua del Dios";
        }
    }

    void Update()
    {
        if (!listoParaAyudar || activandoFinal || jugador == null || puntoEstatua == null) return;

        float distancia = Vector3.Distance(jugador.position, puntoEstatua.position);
        bool estaCerca = distancia <= distanciaParaAyudar;

        if (textoSubtituloAbajo != null)
        {
            textoSubtituloAbajo.gameObject.SetActive(estaCerca);
            if (estaCerca)
            {
                textoSubtituloAbajo.text = "Presione [E] para ayudar";
            }
        }

        if (estaCerca && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(DestelloYEscenaFinal());
        }
    }

    IEnumerator DestelloYEscenaFinal()
    {
        activandoFinal = true;
        if (audioPasosJugador != null) audioPasosJugador.Stop();
        if (textoSubtituloAbajo != null) textoSubtituloAbajo.gameObject.SetActive(false);
        if (textoObjetivoArriba != null) textoObjetivoArriba.gameObject.SetActive(false);
        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;

        if (destelloBlancoUI != null)
        {
            destelloBlancoUI.gameObject.SetActive(true);
            float duracion = 2.0f;
            float t = 0f;
            Color c = destelloBlancoUI.color;
            c.a = 0f;
            destelloBlancoUI.color = c;

            while (t < duracion)
            {
                t += Time.deltaTime;
                c.a = Mathf.Clamp01(t / duracion);
                destelloBlancoUI.color = c;
                yield return null;
            }
        }

        yield return new WaitForSeconds(1.0f);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(nombreEscenaFinal);
    }
}
