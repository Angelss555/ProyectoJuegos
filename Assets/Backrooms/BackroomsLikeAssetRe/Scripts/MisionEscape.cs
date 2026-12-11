using UnityEngine;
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

    [Header("Interfaz UI y Cámara")]
    public Transform camaraJugador;
    public TMP_Text textoHojasUI;
    public GameObject textoAvisoRecoger;

    [Header("Referencias de Escena")]
    public GameObject objetoLlave;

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
    }

    void Update()
    {
        RevisarMiradaEnHoja();
        RevisarLlaveYSalida();
    }

    void RevisarMiradaEnHoja()
    {
        // Si ya juntaste las 3 hojas o ya salió la llave, apaga el aviso de recoger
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
                    GanarPartida();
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

    // Al juntar las 3 hojas, NO aparece la llave todavía: te pide sobrevivir hasta los 5:00
    void CompletarFaseHojas()
    {
        if (textoHojasUI != null)
        {
            textoHojasUI.text = "Hojas: 3/3 - ¡Ahora sobrevive!";
        }
    }

    // Se llama automáticamente desde NextbotAI cuando el reloj llega a 05:00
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

    void GanarPartida()
    {
        Debug.Log("¡Felicidades sobreviviste y escapaste de los Backrooms!");
    }
}
