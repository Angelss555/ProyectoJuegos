using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CinematicaInicioCampamento : MonoBehaviour
{
    [Header("Referencias del Jugador y UI")]
    public Transform camaraJugador;
    public PlayerMovement playerMovement;
    public Image pantallaNegraUI;
    public TMP_Text textoSubtituloUI;
    public GameObject hudMision;

    [Header("Puntos de Cámara (Empty)")]
    public Transform puntoLaguna;
    public Transform puntoCampamento;
    public Transform puntoTiendaObjetivo;

    [Header("Tiempos de cada toma (segundos)")]
    public float tiempoFadeInicio = 1.5f;
    public float tiempoLaguna = 3.5f;
    public float tiempoCampamento = 3.5f;
    public float tiempoTienda = 3.5f;
    public float tiempoEntrarJugador = 1.2f;

    private Vector3 posLocalOriginal;
    private Quaternion rotLocalOriginal;
    private MonoBehaviour[] scriptsCamara;

    void Start()
    {
        if (camaraJugador != null)
        {
            posLocalOriginal = camaraJugador.localPosition;
            rotLocalOriginal = camaraJugador.localRotation;
            scriptsCamara = camaraJugador.GetComponents<MonoBehaviour>();
        }

        StartCoroutine(EjecutarCinematicaInicio());
    }

    IEnumerator EjecutarCinematicaInicio()
    {
        if (playerMovement != null) playerMovement.enabled = false;
        if (hudMision != null) hudMision.SetActive(false);

        if (scriptsCamara != null)
        {
            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = false;
            }
        }

        // Posiciona la cámara en la Toma 1 y arranca con el texto inicial
        if (puntoLaguna != null && camaraJugador != null)
        {
            camaraJugador.position = puntoLaguna.position;
            camaraJugador.rotation = puntoLaguna.rotation;
        }

        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.gameObject.SetActive(true);
            textoSubtituloUI.text = "Decidimos venir a acampar lejos de todo, cerca de la laguna...";
        }

        // Aclara suavemente desde pantalla negra al iniciar
        if (pantallaNegraUI != null)
        {
            pantallaNegraUI.gameObject.SetActive(true);
            Color c = pantallaNegraUI.color;
            c.a = 1f;
            pantallaNegraUI.color = c;

            float t = 0f;
            while (t < tiempoFadeInicio)
            {
                t += Time.deltaTime;
                c.a = 1f - Mathf.Clamp01(t / tiempoFadeInicio);
                pantallaNegraUI.color = c;
                yield return null;
            }
        }

        yield return StartCoroutine(AvanceSuave(tiempoLaguna, 0.4f));

        // TOMA 2: Vista de las tiendas de los amigos
        if (puntoCampamento != null && camaraJugador != null)
        {
            camaraJugador.position = puntoCampamento.position;
            camaraJugador.rotation = puntoCampamento.rotation;
        }
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.text = "El lugar se sentía tranquilo mientras instalábamos el campamento.";
        }
        yield return StartCoroutine(AvanceSuave(tiempoCampamento, 0.35f));

        // TOMA 3: Enfoque hacia la marca de tu Tienda Azul
        if (puntoTiendaObjetivo != null && camaraJugador != null)
        {
            camaraJugador.position = puntoTiendaObjetivo.position;
            camaraJugador.rotation = puntoTiendaObjetivo.rotation;
        }
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.text = "Solo falta armar mi tienda antes de que caiga la noche.";
        }
        yield return StartCoroutine(AvanceSuave(tiempoTienda, 0.3f));

        // CIERRE: La cámara entra suavemente en los ojos del jugador
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.gameObject.SetActive(false);
        }

        if (camaraJugador != null)
        {
            Vector3 posInicio = camaraJugador.localPosition;
            Quaternion rotInicio = camaraJugador.localRotation;

            float t = 0f;
            while (t < tiempoEntrarJugador)
            {
                t += Time.deltaTime;
                float progreso = Mathf.SmoothStep(0f, 1f, t / tiempoEntrarJugador);
                camaraJugador.localPosition = Vector3.Lerp(posInicio, posLocalOriginal, progreso);
                camaraJugador.localRotation = Quaternion.Slerp(rotInicio, rotLocalOriginal, progreso);
                yield return null;
            }

            camaraJugador.localPosition = posLocalOriginal;
            camaraJugador.localRotation = rotLocalOriginal;
        }

        // Reactiva el HUD, cámara y controles del jugador
        if (scriptsCamara != null)
        {
            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = true;
            }
        }
        if (hudMision != null) hudMision.SetActive(true);
        if (playerMovement != null) playerMovement.enabled = true;
    }

    IEnumerator AvanceSuave(float duracion, float velocidad)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            if (camaraJugador != null)
            {
                camaraJugador.position += camaraJugador.forward * velocidad * Time.deltaTime;
            }
            yield return null;
        }
    }
}
