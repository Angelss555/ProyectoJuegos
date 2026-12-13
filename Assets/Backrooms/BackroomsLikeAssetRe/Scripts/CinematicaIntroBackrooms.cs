using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CinematicaIntroBackrooms : MonoBehaviour
{
    // Recuerda durante toda la sesión si ya viste la intro para no repetirla al morir
    public static bool introYaVista = false;

    [Header("Referencias Principales")]
    public Transform camaraJugador;
    public JugadorFPS jugadorFPS;
    public NextbotAI nextbotAI;
    public Image destelloBlancoUI;
    public TMP_Text textoSubtituloUI;
    public GameObject hudJuego;

    [Header("Puntos de Cámara (En orden narrativo)")]
    public Transform puntoCuartos;
    public Transform puntoLibro;
    public Transform puntoCasillero;
    public Transform puntoNextbot;

    [Header("Tiempos de cada toma (en segundos)")]
    public float duracionDestello = 1.2f;
    public float tiempoCuartos = 3.2f;
    public float tiempoLibro = 3.2f;
    public float tiempoCasillero = 3.2f;
    public float tiempoNextbot = 2.8f;
    public float tiempoEntrarAlJugador = 1.2f;

    private Vector3 posLocalOriginalCamara;
    private Quaternion rotLocalOriginalCamara;
    private MonoBehaviour[] scriptsCamara;

    void Start()
    {
        if (camaraJugador != null)
        {
            posLocalOriginalCamara = camaraJugador.localPosition;
            rotLocalOriginalCamara = camaraJugador.localRotation;
            scriptsCamara = camaraJugador.GetComponents<MonoBehaviour>();
        }

        // Si ya moriste y reiniciaste la escena, salta la cinemática y entra directo a jugar
        if (introYaVista)
        {
            SaltarIntroDirectoAlJuego();
            return;
        }

        introYaVista = true;
        StartCoroutine(EjecutarIntro());
    }

    void SaltarIntroDirectoAlJuego()
    {
        if (destelloBlancoUI != null) destelloBlancoUI.gameObject.SetActive(false);
        if (textoSubtituloUI != null) textoSubtituloUI.gameObject.SetActive(false);
        if (hudJuego != null) hudJuego.SetActive(true);
        if (jugadorFPS != null) jugadorFPS.enabled = true;
        if (nextbotAI != null) nextbotAI.enabled = true;

        if (scriptsCamara != null)
        {
            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = true;
            }
        }
    }

    IEnumerator EjecutarIntro()
    {
        if (jugadorFPS != null) jugadorFPS.enabled = false;
        if (nextbotAI != null) nextbotAI.enabled = false;
        if (hudJuego != null) hudJuego.SetActive(false);

        if (scriptsCamara != null)
        {
            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = false;
            }
        }

        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.gameObject.SetActive(true);
            textoSubtituloUI.text = "";
        }

        // TOMA 1: Destello blanco + Cuartos amarillos
        if (puntoCuartos != null && camaraJugador != null)
        {
            camaraJugador.position = puntoCuartos.position;
            camaraJugador.rotation = puntoCuartos.rotation;
        }

        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.text = "Aparecí en una serie de cuartos con olor a alfombra húmeda...";
        }

        if (destelloBlancoUI != null)
        {
            destelloBlancoUI.gameObject.SetActive(true);
            Color c = destelloBlancoUI.color;
            c.a = 1f;
            destelloBlancoUI.color = c;

            float t = 0f;
            while (t < duracionDestello)
            {
                t += Time.deltaTime;
                c.a = 1f - Mathf.Clamp01(t / duracionDestello);
                destelloBlancoUI.color = c;
                yield return null;
            }
            destelloBlancoUI.gameObject.SetActive(false);
        }

        yield return StartCoroutine(AvanceSuaveCamara(tiempoCuartos, 0.35f));

        // TOMA 2: Enfoca el libro en el suelo
        if (puntoLibro != null && camaraJugador != null)
        {
            camaraJugador.position = puntoLibro.position;
            camaraJugador.rotation = puntoLibro.rotation;
        }
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.text = "Vi un libro que me dio curiosidad...";
        }
        yield return StartCoroutine(AvanceSuaveCamara(tiempoLibro, 0.25f));

        // TOMA 3: Enfoca los casilleros
        if (puntoCasillero != null && camaraJugador != null)
        {
            camaraJugador.position = puntoCasillero.position;
            camaraJugador.rotation = puntoCasillero.rotation;
        }
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.text = "Vi unos casilleros que olían mucho a óxido...";
        }
        yield return StartCoroutine(AvanceSuaveCamara(tiempoCasillero, 0.25f));

        // TOMA 4: Enfoca al Nextbot (Firebrand)
        if (puntoNextbot != null && camaraJugador != null)
        {
            camaraJugador.position = puntoNextbot.position;
            camaraJugador.rotation = puntoNextbot.rotation;
        }
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.text = "Y sentía que algo no andaba bien...";
        }
        yield return StartCoroutine(AvanceSuaveCamara(tiempoNextbot, 0.35f));

        // TOMA 5: La cámara se mete suavemente dentro de la cabeza del jugador
        if (textoSubtituloUI != null)
        {
            textoSubtituloUI.gameObject.SetActive(false);
        }

        if (camaraJugador != null)
        {
            Vector3 posInicioTransicion = camaraJugador.localPosition;
            Quaternion rotInicioTransicion = camaraJugador.localRotation;

            float t = 0f;
            while (t < tiempoEntrarAlJugador)
            {
                t += Time.deltaTime;
                float progreso = Mathf.SmoothStep(0f, 1f, t / tiempoEntrarAlJugador);
                camaraJugador.localPosition = Vector3.Lerp(posInicioTransicion, posLocalOriginalCamara, progreso);
                camaraJugador.localRotation = Quaternion.Slerp(rotInicioTransicion, rotLocalOriginalCamara, progreso);
                yield return null;
            }

            camaraJugador.localPosition = posLocalOriginalCamara;
            camaraJugador.localRotation = rotLocalOriginalCamara;
        }

        // Reactiva el HUD, los scripts de cámara y devuelve el control total al jugador
        if (scriptsCamara != null)
        {
            foreach (MonoBehaviour s in scriptsCamara)
            {
                if (s != null) s.enabled = true;
            }
        }
        if (hudJuego != null) hudJuego.SetActive(true);
        if (jugadorFPS != null) jugadorFPS.enabled = true;
        if (nextbotAI != null) nextbotAI.enabled = true;
    }

    IEnumerator AvanceSuaveCamara(float duracion, float velocidadAvance)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            if (camaraJugador != null)
            {
                camaraJugador.position += camaraJugador.forward * velocidadAvance * Time.deltaTime;
            }
            yield return null;
        }
    }
}
