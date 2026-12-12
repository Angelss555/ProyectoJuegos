using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SistemaSaludJugador : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int vidaMaxima = 100;
    public int vidaActual;
    private bool estaMuerto = false;

    [Header("Sonido de Daño")]
    public AudioSource audioEfectos;
    public AudioClip sonidoDaño;

    [Header("Interfaz UI")]
    public Slider barraVidaUI;
    public TMP_Text textoVidaUI;

    [Header("Referencias para Animación de Muerte")]
    public Transform camaraJugador;
    private JugadorFPS scriptMovimiento;

    void Start()
    {
        vidaActual = vidaMaxima;
        scriptMovimiento = GetComponent<JugadorFPS>();
        ActualizarUI();
    }

    public void RecibirDaño(int cantidad)
    {
        if (estaMuerto) return;

        // Reproduce el sonido de daño cada vez que te golpean
        if (audioEfectos != null && sonidoDaño != null)
        {
            audioEfectos.PlayOneShot(sonidoDaño);
        }

        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);
        ActualizarUI();

        if (vidaActual <= 0)
        {
            StartCoroutine(SecuenciaDesmayoYMuerte());
        }
    }

    void ActualizarUI()
    {
        if (barraVidaUI != null)
        {
            barraVidaUI.value = (float)vidaActual / vidaMaxima;
        }
        if (textoVidaUI != null)
        {
            textoVidaUI.text = "Vida: " + vidaActual + "/" + vidaMaxima;
        }
    }

    IEnumerator SecuenciaDesmayoYMuerte()
    {
        estaMuerto = true;

        if (scriptMovimiento != null)
        {
            scriptMovimiento.puedeCaminar = false;
            scriptMovimiento.enabled = false;
        }

        float duracionCaida = 1.5f;
        float tiempo = 0f;

        Vector3 posInicial = (camaraJugador != null) ? camaraJugador.localPosition : Vector3.zero;
        Vector3 posSuelo = new Vector3(posInicial.x, -0.5f, posInicial.z);

        Quaternion rotInicial = (camaraJugador != null) ? camaraJugador.localRotation : Quaternion.identity;
        Quaternion rotDesmayo = Quaternion.Euler(75f, 0f, 35f);

        while (tiempo < duracionCaida)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracionCaida;

            if (camaraJugador != null)
            {
                camaraJugador.localPosition = Vector3.Lerp(posInicial, posSuelo, t);
                camaraJugador.localRotation = Quaternion.Slerp(rotInicial, rotDesmayo, t);
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
