using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MisionEscape : MonoBehaviour
{
    [Header("Progreso")]
    public int hojasRecolectadas = 0;
    public int hojasNecesarias = 3;
    public float distanciaRecoger = 2.5f;
    private bool llaveActivada = false;
    private bool tieneLlave = false;
    private bool escapando = false;

    [Header("Interfaz UI y Cámara")]
    public Transform camaraJugador;
    public TMP_Text textoHojasUI;
    public GameObject textoAvisoRecoger;
    public Image pantallaNegraFade;
    public GameObject textoFinalCaida;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoRecogerHoja;
    public AudioClip sonidoAgarrarLlave;
    public AudioClip sonidoAbrirPuertaFinal;

    [Header("Referencias de Escena")]
    public GameObject objetoLlave;
    public string nombreEscenaSiguiente = "TEMPLO";

    void Start()
    {
        ActualizarTextoUI();

        if (objetoLlave != null)
        {
            objetoLlave.SetActive(false);
        }
        if (textoAvisoRecoger != null)
        {
            textoAvisoRecoger.SetActive(false);
        }
        if (textoFinalCaida != null)
        {
            textoFinalCaida.SetActive(false);
        }
    }

    void Update()
    {
        if (escapando) return;

        RevisarMiradaEnHoja();
        RevisarLlaveYSalida();
    }

    void RevisarMiradaEnHoja()
    {
        if (hojasRecolectadas >= hojasNecesarias || llaveActivada || camaraJugador == null)
        {
            if (textoAvisoRecoger != null && textoAvisoRecoger.activeSelf)
            {
                textoAvisoRecoger.SetActive(false);
            }
            return;
        }

        GameObject hojaMirada = null;
        RaycastHit hit;

        if (Physics.Raycast(camaraJugador.position, camaraJugador.forward, out hit, distanciaRecoger))
        {
            if (hit.collider.CompareTag("Foto"))
            {
                hojaMirada = hit.collider.gameObject;
            }
        }

        if (textoAvisoRecoger != null)
        {
            textoAvisoRecoger.SetActive(hojaMirada != null);
        }

        if (hojaMirada != null && Input.GetKeyDown(KeyCode.E))
        {
            hojasRecolectadas++;
            if (audioEfectos != null && sonidoRecogerHoja != null) audioEfectos.PlayOneShot(sonidoRecogerHoja);
            Destroy(hojaMirada);
            ActualizarTextoUI();

            if (textoAvisoRecoger != null)
            {
                textoAvisoRecoger.SetActive(false);
            }

            if (hojasRecolectadas >= hojasNecesarias)
            {
                CompletarFaseHojas();
            }
        }
    }

    void RevisarLlaveYSalida()
    {
        if (llaveActivada && !tieneLlave && objetoLlave != null && objetoLlave.activeSelf)
        {
            if (Vector3.Distance(transform.position, objetoLlave.transform.position) <= distanciaRecoger)
            {
                tieneLlave = true;
                if (audioEfectos != null && sonidoAgarrarLlave != null) audioEfectos.PlayOneShot(sonidoAgarrarLlave);
                objetoLlave.SetActive(false);
                if (textoHojasUI != null)
                {
                    textoHojasUI.text = "¡Tienes la llave! Ve a la salida";
                }
            }
        }

        if (tieneLlave)
        {
            GameObject[] salidas = GameObject.FindGameObjectsWithTag("Salida");
            foreach (GameObject salida in salidas)
            {
                if (Vector3.Distance(transform.position, salida.transform.position) <= distanciaRecoger + 1f)
                {
                    StartCoroutine(SecuenciaEscapeFinal());
                    break;
                }
            }
        }
    }

    void ActualizarTextoUI()
    {
        if (textoHojasUI != null)
        {
            textoHojasUI.text = "Hojas: " + hojasRecolectadas + "/" + hojasNecesarias;
        }
    }

    void CompletarFaseHojas()
    {
        if (textoHojasUI != null)
        {
            textoHojasUI.text = "Hojas: 3/3 - ¡Ahora sobrevive!";
        }
    }

    public void ActivarLlavePorTiempo()
    {
        if (llaveActivada) return;

        llaveActivada = true;
        if (objetoLlave != null)
        {
            objetoLlave.SetActive(true);
        }

        if (textoHojasUI != null)
        {
            textoHojasUI.text = "¡Busca la llave y escapa!";
        }
    }

    IEnumerator SecuenciaEscapeFinal()
    {
        escapando = true;
        if (audioEfectos != null && sonidoAbrirPuertaFinal != null) audioEfectos.PlayOneShot(sonidoAbrirPuertaFinal);

        JugadorFPS fps = GetComponent<JugadorFPS>();
        if (fps != null) fps.puedeCaminar = false;

        if (pantallaNegraFade != null)
        {
            float duracion = 1.5f;
            float tiempo = 0f;
            Color c = pantallaNegraFade.color;
            while (tiempo < duracion)
            {
                tiempo += Time.deltaTime;
                c.a = Mathf.Clamp01(tiempo / duracion);
                pantallaNegraFade.color = c;
                yield return null;
            }
        }

        if (textoFinalCaida != null)
        {
            textoFinalCaida.SetActive(true);
        }
        yield return new WaitForSeconds(3.5f);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(nombreEscenaSiguiente);
    }
}
