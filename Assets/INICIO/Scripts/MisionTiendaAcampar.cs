using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MisionTiendaAcampar : MonoBehaviour
{
    [Header("Referencias de la Tienda")]
    public Transform jugador;
    public PlayerMovement playerMovement;
    public GameObject zonaMarcadorTienda; // Arrastra aquí "Tienda_Fantasma"
    public GameObject tiendaArmada;       // Arrastra aquí "Tienda AZUL"
    public float distanciaInteraccion = 3.5f;

    [Header("UI, Pantalla Negra y Transición")]
    public TMP_Text textoMisionUI;
    public GameObject textoAvisoPresionarE;
    public Image pantallaNegraUI;
    public TMP_Text textoFinalDormirUI;   // Arrastra aquí "Texto_Final_Dormir"
    public string nombreEscenaSiguiente = "CAMPALT";

    [Header("Sonido (Opcional)")]
    public AudioSource audioEfectos;
    public AudioClip sonidoArmarTienda;

    private bool tiendaConstruida = false;

    void Start()
    {
        if (tiendaArmada != null) tiendaArmada.SetActive(false);
        if (zonaMarcadorTienda != null) zonaMarcadorTienda.SetActive(true);
        if (textoAvisoPresionarE != null) textoAvisoPresionarE.SetActive(false);
        if (textoFinalDormirUI != null) textoFinalDormirUI.gameObject.SetActive(false);

        if (textoMisionUI != null)
        {
            textoMisionUI.text = "Misión: Acércate a la marca y arma la tienda de acampar";
        }
    }

    void Update()
    {
        if (tiendaConstruida || jugador == null || zonaMarcadorTienda == null) return;

        float distancia = Vector3.Distance(jugador.position, zonaMarcadorTienda.transform.position);
        bool estaCerca = distancia <= distanciaInteraccion;

        if (textoAvisoPresionarE != null)
        {
            textoAvisoPresionarE.SetActive(estaCerca);
        }

        if (estaCerca && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(ConstruirTiendaYCambiarEscena());
        }
    }

    IEnumerator ConstruirTiendaYCambiarEscena()
    {
        tiendaConstruida = true;
        if (textoAvisoPresionarE != null) textoAvisoPresionarE.SetActive(false);
        if (playerMovement != null) playerMovement.enabled = false;

        // Arma la tienda real
        if (zonaMarcadorTienda != null) zonaMarcadorTienda.SetActive(false);
        if (tiendaArmada != null) tiendaArmada.SetActive(true);

        if (audioEfectos != null && sonidoArmarTienda != null)
        {
            audioEfectos.PlayOneShot(sonidoArmarTienda);
        }

        // Espera 1.5 segundos para que el jugador vea su tienda armada antes de oscurecer
        yield return new WaitForSeconds(1.5f);

        // Fundido a negro (1.5 segundos)
        if (pantallaNegraUI != null)
        {
            pantallaNegraUI.gameObject.SetActive(true);
            float duracionFade = 1.5f;
            float t = 0f;
            Color c = pantallaNegraUI.color;
            while (t < duracionFade)
            {
                t += Time.deltaTime;
                c.a = Mathf.Clamp01(t / duracionFade);
                pantallaNegraUI.color = c;
                yield return null;
            }
        }

        // Muestra la frase exacta en pantalla negra durante 4 segundos
        if (textoFinalDormirUI != null)
        {
            textoFinalDormirUI.gameObject.SetActive(true);
            textoFinalDormirUI.text = "Armé la tienda y me dormí un buen tiempo hasta que me desperté sin ninguna razón...";
        }

        yield return new WaitForSeconds(4.0f);

        // Carga automáticamente la escena CAMPALT
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(nombreEscenaSiguiente);
    }
}
