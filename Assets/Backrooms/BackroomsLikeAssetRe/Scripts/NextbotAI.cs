using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

[RequireComponent(typeof(NavMeshAgent))]
public class NextbotAI : MonoBehaviour
{
    public enum Fase { NormalLetal, ModoBestia }
    public Fase faseActual = Fase.NormalLetal;

    [Header("Referencias")]
    public Transform jugador;
    public Transform[] puntosPatrulla;
    public TMP_Text textoRelojUI;
    public GameObject textoAvisoModoBestia;
    public Volume volumenGlobal;
    public MisionEscape misionEscape;
    private NavMeshAgent agente;

    [Header("Audio Ambiente y Modo Bestia (03:00 a 05:00)")]
    public AudioSource audioAmbienteBackrooms;
    public AudioSource audioMusicaBestia;
    public AudioClip sonidoGlitchInicio;
    public AudioClip musicaTensaMetal;
    private float volumenOriginalBestia = 0.5f;
    private float volumenOriginalBackrooms = 0.3f;

    [Header("Filtro de Cámara y Luces (02:56 a 05:00)")]
    public Color colorFiltroPantallaBestia = new Color(1f, 0.25f, 0.25f);
    public Color colorLuzFuria = new Color(0.85f, 0.05f, 0.05f);
    private ColorAdjustments colorAdjustments;
    private Light[] lucesDelMapa;
    private Color[] coloresOriginalesLuces;
    private float[] intensidadesOriginalesLuces;
    private bool enModoBestiaVisual = false;
    private bool cerrandoModoBestia = false;
    private float timerParpadeo = 0f;

    [Header("Tiempo de Partida (en segundos)")]
    public float tiempoPartida = 0f;
    private bool sobrevivio5Minutos = false;

    [Header("Estado de Escondite y Ataque")]
    public bool jugadorEscondido = false;
    private bool estabaEscondidoAntes = false;
    private float cooldownAtaque = 0f;
    private int indicePatrulla = 0;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        ElegirPuntoRandom();

        if (audioMusicaBestia != null) volumenOriginalBestia = audioMusicaBestia.volume;
        if (audioAmbienteBackrooms != null) volumenOriginalBackrooms = audioAmbienteBackrooms.volume;

        if (volumenGlobal != null && volumenGlobal.profile != null)
        {
            volumenGlobal.profile.TryGet(out colorAdjustments);
            if (colorAdjustments != null)
            {
                colorAdjustments.postExposure.value = 0f;
                colorAdjustments.colorFilter.value = Color.white;
            }
        }

        lucesDelMapa = FindObjectsOfType<Light>();
        coloresOriginalesLuces = new Color[lucesDelMapa.Length];
        intensidadesOriginalesLuces = new float[lucesDelMapa.Length];

        for (int i = 0; i < lucesDelMapa.Length; i++)
        {
            coloresOriginalesLuces[i] = lucesDelMapa[i].color;
            intensidadesOriginalesLuces[i] = lucesDelMapa[i].intensity;
        }

        if (textoAvisoModoBestia != null)
        {
            textoAvisoModoBestia.SetActive(false);
        }
    }

    void Update()
    {
        if (sobrevivio5Minutos) return;

        tiempoPartida += Time.deltaTime;
        if (cooldownAtaque > 0) cooldownAtaque -= Time.deltaTime;

        ActualizarRelojUI();
        ActualizarFasePorTiempo();

        if (!sobrevivio5Minutos)
        {
            MoverConNavMesh();
        }
    }

    void ActualizarRelojUI()
    {
        if (textoRelojUI == null) return;

        float tiempoTope = Mathf.Min(tiempoPartida, 300f);
        int minutos = Mathf.FloorToInt(tiempoTope / 60f);
        int segundos = Mathf.FloorToInt(tiempoTope % 60f);
        textoRelojUI.text = string.Format("Tiempo: {0:00}:{1:00}", minutos, segundos);

        if (tiempoPartida >= 180f && tiempoPartida < 300f)
        {
            textoRelojUI.color = Color.red;
        }
        else
        {
            textoRelojUI.color = Color.white;
        }
    }

    void ActualizarFasePorTiempo()
    {
        if (tiempoPartida < 176f)
        {
            faseActual = Fase.NormalLetal;
            agente.speed = 7.5f;
            CambiarAmbienteFuria(false);
            if (colorAdjustments != null)
            {
                colorAdjustments.postExposure.value = 0f;
                colorAdjustments.colorFilter.value = Color.white;
            }
        }
        else if (tiempoPartida >= 176f && tiempoPartida < 180f)
        {
            faseActual = Fase.NormalLetal;
            agente.speed = 7.5f;
            if (colorAdjustments != null)
            {
                float t = (tiempoPartida - 176f) / 4f;
                colorAdjustments.postExposure.value = Mathf.Lerp(0f, -10f, t);
            }
        }
        else if (tiempoPartida >= 180f && tiempoPartida < 297f)
        {
            faseActual = Fase.ModoBestia;
            agente.speed = 12.5f;
            CambiarAmbienteFuria(true);
            EfectoParpadeoBestia();
        }
        // Transición suave de 3 segundos (04:57 a 05:00) para volver a la normalidad sin cortes bruscos
        else if (tiempoPartida >= 297f && tiempoPartida < 300f)
        {
            faseActual = Fase.ModoBestia;
            agente.speed = Mathf.Lerp(12.5f, 3f, (tiempoPartida - 297f) / 3f);

            if (!cerrandoModoBestia)
            {
                cerrandoModoBestia = true;
                StartCoroutine(TransicionSuaveNormalidad(3f));
            }
        }
        else
        {
            sobrevivio5Minutos = true;
            if (misionEscape != null)
            {
                misionEscape.ActivarLlavePorTiempo();
            }
            gameObject.SetActive(false);
        }
    }

    void CambiarAmbienteFuria(bool activar)
    {
        if (enModoBestiaVisual == activar) return;
        enModoBestiaVisual = activar;

        if (textoAvisoModoBestia != null)
        {
            textoAvisoModoBestia.SetActive(activar);
        }

        if (activar)
        {
            if (audioAmbienteBackrooms != null && audioAmbienteBackrooms.isPlaying)
            {
                audioAmbienteBackrooms.Pause();
            }
            if (audioMusicaBestia != null)
            {
                audioMusicaBestia.volume = volumenOriginalBestia;
                if (sonidoGlitchInicio != null) audioMusicaBestia.PlayOneShot(sonidoGlitchInicio);
                if (musicaTensaMetal != null)
                {
                    audioMusicaBestia.clip = musicaTensaMetal;
                    audioMusicaBestia.loop = true;
                    audioMusicaBestia.Play();
                }
            }
        }
        else
        {
            if (audioMusicaBestia != null && audioMusicaBestia.isPlaying)
            {
                audioMusicaBestia.Stop();
            }
            if (audioAmbienteBackrooms != null && !audioAmbienteBackrooms.isPlaying)
            {
                audioAmbienteBackrooms.volume = volumenOriginalBackrooms;
                audioAmbienteBackrooms.UnPause();
            }
        }

        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.value = 0f;
            colorAdjustments.colorFilter.value = activar ? colorFiltroPantallaBestia : Color.white;
        }

        if (lucesDelMapa == null) return;

        for (int i = 0; i < lucesDelMapa.Length; i++)
        {
            if (lucesDelMapa[i] != null)
            {
                lucesDelMapa[i].color = activar ? colorLuzFuria : coloresOriginalesLuces[i];
                lucesDelMapa[i].intensity = intensidadesOriginalesLuces[i];
                lucesDelMapa[i].enabled = true;
            }
        }
    }

    IEnumerator TransicionSuaveNormalidad(float duracion)
    {
        if (textoAvisoModoBestia != null) textoAvisoModoBestia.SetActive(false);

        // Enciende todas las luces en rojo para hacer el degradado limpio a blanco
        if (lucesDelMapa != null)
        {
            for (int i = 0; i < lucesDelMapa.Length; i++)
            {
                if (lucesDelMapa[i] != null) lucesDelMapa[i].enabled = true;
            }
        }

        if (audioAmbienteBackrooms != null && !audioAmbienteBackrooms.isPlaying)
        {
            audioAmbienteBackrooms.volume = 0f;
            audioAmbienteBackrooms.UnPause();
        }

        float tiempo = 0f;
        float expInicial = (colorAdjustments != null) ? colorAdjustments.postExposure.value : 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);

            // Desvanece la música metal y sube suave el zumbido de las lámparas
            if (audioMusicaBestia != null)
            {
                audioMusicaBestia.volume = Mathf.Lerp(volumenOriginalBestia, 0f, t);
            }
            if (audioAmbienteBackrooms != null)
            {
                audioAmbienteBackrooms.volume = Mathf.Lerp(0f, volumenOriginalBackrooms, t);
            }

            // Devuelve el filtro rojo de la cámara y la exposición a la normalidad
            if (colorAdjustments != null)
            {
                colorAdjustments.postExposure.value = Mathf.Lerp(expInicial, 0f, t);
                colorAdjustments.colorFilter.value = Color.Lerp(colorFiltroPantallaBestia, Color.white, t);
            }

            // Devuelve cada luz de rojo a su color original poco a poco
            if (lucesDelMapa != null)
            {
                for (int i = 0; i < lucesDelMapa.Length; i++)
                {
                    if (lucesDelMapa[i] != null)
                    {
                        lucesDelMapa[i].color = Color.Lerp(colorLuzFuria, coloresOriginalesLuces[i], t);
                    }
                }
            }

            yield return null;
        }

        if (audioMusicaBestia != null) audioMusicaBestia.Stop();
        enModoBestiaVisual = false;
    }

    void EfectoParpadeoBestia()
    {
        timerParpadeo -= Time.deltaTime;
        if (timerParpadeo <= 0f)
        {
            timerParpadeo = Random.Range(0.06f, 0.25f);
            bool encendidas = Random.value > 0.25f;
            if (colorAdjustments != null)
            {
                colorAdjustments.postExposure.value = encendidas ? 0f : -3.5f;
            }
            if (lucesDelMapa != null)
            {
                for (int i = 0; i < lucesDelMapa.Length; i++)
                {
                    if (lucesDelMapa[i] != null)
                    {
                        lucesDelMapa[i].enabled = encendidas;
                    }
                }
            }
        }
    }
    void MoverConNavMesh()
    {
        if (jugador == null || !agente.isOnNavMesh) return;
        if (jugadorEscondido && !estabaEscondidoAntes)
        {
            ElegirPuntoRandom();
        }
        estabaEscondidoAntes = jugadorEscondido;
        if (jugadorEscondido)
        {
            if (puntosPatrulla != null && puntosPatrulla.Length > 0)
            {
                if (!agente.pathPending && agente.remainingDistance < 1.5f)
                {
                    ElegirPuntoRandom();
                }
                agente.SetDestination(puntosPatrulla[indicePatrulla].position);
            }
        }
        else
        {
            agente.SetDestination(jugador.position);
        }
    }
    void ElegirPuntoRandom()
    {
        if (puntosPatrulla != null && puntosPatrulla.Length > 0)
        {
            indicePatrulla = Random.Range(0, puntosPatrulla.Length);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || jugadorEscondido || cooldownAtaque > 0) return;
        SistemaSaludJugador salud = other.GetComponent<SistemaSaludJugador>();
        JugadorFPS fps = other.GetComponent<JugadorFPS>();
        if (salud == null) return;
        if (faseActual == Fase.NormalLetal)
        {
            salud.RecibirDaño(100);
        }
        else
        {
            salud.RecibirDaño(20);
            cooldownAtaque = 0.85f;
            if (fps != null)
            {
                Vector3 direccionEmpuje = (other.transform.position - transform.position);
                fps.AplicarEmbestida(direccionEmpuje, 15f);
            }
        }
    }
}