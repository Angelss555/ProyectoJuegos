using UnityEngine;

public class MisionEscape : MonoBehaviour
{
    [Header("Progreso")]
    public int fotosRecolectadas = 0;
    public int fotosNecesarias = 3;
    private bool tieneLlave = false;

    [Header("Referencias de Escena")]
    public GameObject objetoNextbot;
    public GameObject objetoLlave;
    public GameObject zonaSalida;

    void Start()
    {
        if (objetoLlave != null)
        {
            objetoLlave.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Foto"))
        {
            fotosRecolectadas++;
            Destroy(other.gameObject);

            if (fotosRecolectadas >= fotosNecesarias)
            {
                CompletarFaseFotos();
            }
        }
        else if (other.CompareTag("Llave"))
        {
            tieneLlave = true;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Salida") && tieneLlave)
        {
            GanarPartida();
        }
    }

    void CompletarFaseFotos()
    {
        if (objetoNextbot != null)
        {
            objetoNextbot.SetActive(false);
        }

        if (objetoLlave != null)
        {
            objetoLlave.SetActive(true);
        }
    }

    void GanarPartida()
    {
        Debug.Log("¡Sobreviviste y escapaste de los Backrooms!");
    }
}

