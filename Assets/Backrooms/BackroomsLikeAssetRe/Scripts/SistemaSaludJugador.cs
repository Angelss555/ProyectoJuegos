using UnityEngine;
using UnityEngine.SceneManagement;

public class SistemaSaludJugador : MonoBehaviour
{
    public int vida = 100;

    public void RecibirDaño(int cantidad)
    {
        vida -= cantidad;
        if (vida <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
