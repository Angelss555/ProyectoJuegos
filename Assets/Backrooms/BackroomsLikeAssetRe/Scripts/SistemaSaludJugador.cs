using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SistemaSaludJugador : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int vidaMaxima = 100;
    public int vidaActual;

    [Header("Interfaz UI")]
    public Slider barraVidaUI;
    public TMP_Text textoVidaUI;

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarUI();
    }

    public void RecibirDaño(int cantidad)
    {
        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);
        ActualizarUI();

        if (vidaActual <= 0)
        {
            Morir();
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

    void Morir()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
