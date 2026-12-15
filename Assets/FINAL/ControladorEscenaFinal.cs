using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorEscenaFinal : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_Text textoDesenlaceUI;
    public GameObject botonVolverMenu;
    public string nombreEscenaMenu = "MENU";

    [Header("Tiempos (en segundos)")]
    public float duracionPorPantalla = 5.5f;

    [TextArea(3, 6)]
    public string[] pantallasFinales = new string[]
    {
        "Al caer la entidad cósmica, la realidad comenzó a desmoronarse...\n\nEntonces comprendiste la verdad: tú y tus amigos habían muerto aquella noche en el campamento.",
        "Las dimensiones recorridas eran un plano más allá de la muerte.\n\nPero gracias al hechizo de los dioses, lograste intervenir una última vez en el mundo de los vivos...",
        "Un papel con las coordenadas exactas de la laguna apareció frente a tu madre.\n\nAl entregarlo a los equipos de búsqueda, finalmente pudieron encontrar sus cuerpos y dar paz a sus familias.",
        "TRANSCENDENCE\n\nDesarrollado por:\nDaniel Alfaro Arrieta\nDavid Alejandro Altamar García\nRafael Ángel Loaiciga Chacón\nÁngel Felipe Rodríguez Vargas\nIgnacio Zumbado Gonzales\n\nGracias por jugar."
    };

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (botonVolverMenu != null) botonVolverMenu.SetActive(false);
        StartCoroutine(ReproducirDesenlace());
    }

    IEnumerator ReproducirDesenlace()
    {
        if (textoDesenlaceUI != null)
        {
            for (int i = 0; i < pantallasFinales.Length; i++)
            {
                textoDesenlaceUI.text = pantallasFinales[i];
                yield return new WaitForSeconds(duracionPorPantalla);
            }
        }

        if (botonVolverMenu != null)
        {
            botonVolverMenu.SetActive(true);
        }
    }

    public void VolverAlMenuPrincipal()
    {
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}
