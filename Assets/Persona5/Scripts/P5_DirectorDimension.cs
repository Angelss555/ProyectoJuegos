using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Persona 5 — Controla la dimensión de la entidad cósmica de principio a fin:
///   1. Recorrido con obstáculos hasta la Gema del Vacío.
///   2. Al tomar la gema se forma el puente de luz.
///   3. Al entrar a la arena despierta la entidad y empieza la pelea.
///   (Las cinemáticas de llegada, gema y jefe son opcionales: si sus listas están vacías, no se reproducen.)
///   4. Condición de victoria: activar los 3 sellos con la gema.
///   5. Cinemática de cierre: la realidad se desmorona y se carga la escena final.
/// </summary>
[RequireComponent(typeof(P5_Cinematica))]
public class P5_DirectorDimension : MonoBehaviour
{
    public static P5_DirectorDimension Instancia { get; private set; }

    [Header("Referencias")]
    public GameObject jugador;
    public P5_EntidadCosmica entidad;
    public P5_PilarSello[] sellos;
    [Tooltip("Padre de los tramos del puente de luz (empiezan desactivados)")]
    public Transform puenteLuz;
    [Tooltip("Lo que se desmorona en el final")]
    public Transform mundo;
    public Transform checkpointArena;

    [Header("Cinemáticas")]
    public P5_Toma[] tomasLlegada;
    public P5_Toma[] tomasGema;
    public P5_Toma[] tomasJefe;
    public P5_Toma[] tomasVictoria;

    [Header("Música (opcional)")]
    public AudioSource musicaAmbiente;
    public AudioSource musicaJefe;

    [Header("HUD")]
    [Tooltip("Barra de vida de la entidad arriba al centro durante la pelea")]
    public bool mostrarBarraJefe = true;

    [Header("Al terminar")]
    public string escenaFinal = "P5_FINAL";

    public bool TieneGema { get; private set; }
    public bool JefeActivo { get; private set; }
    public int SellosActivos { get; private set; }

    private P5_Cinematica cine;
    private bool jefeIniciado;
    private bool terminado;

    private void Awake()
    {
        Instancia = this;
        cine = GetComponent<P5_Cinematica>();
        if (jugador == null) jugador = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    private void Start()
    {
        // El portal de Persona 2 deja PlayerControlLock bloqueado al cambiar de escena: se reinicia aquí.
        PlayerControlLock.SetLocked(jugador, false);
        Time.timeScale = 1f;

        P5_HUD.Crear();
        P5_HUD.Objetivo("Encuentra la Gema del Vacío.\n<size=80%>Cruza las ruinas flotantes.</size>");

        if (puenteLuz != null)
            foreach (Transform tramo in puenteLuz) tramo.gameObject.SetActive(false);

        if (musicaAmbiente != null && !musicaAmbiente.isPlaying) musicaAmbiente.Play();

        if (TieneTomas(tomasLlegada)) StartCoroutine(Llegada());
    }

    private IEnumerator Llegada()
    {
        yield return cine.Comenzar(jugador);
        yield return cine.Tomas(tomasLlegada);
        yield return cine.Terminar();
    }

    private static bool TieneTomas(P5_Toma[] tomas)
    {
        return tomas != null && tomas.Length > 0;
    }

    /// <summary>Subtítulo corto sin cinemática (no interrumpe al jugador).</summary>
    private IEnumerator Aviso(string texto, float segundos)
    {
        ScreenFader.Instance.SetSubtitle(texto);
        yield return new WaitForSeconds(segundos);
        if (!cine.EnCurso) ScreenFader.Instance.SetSubtitle("");
    }

    // ---------- Gema ----------

    public void GemaTomada()
    {
        if (TieneGema) return;
        TieneGema = true;

        // Los Devotos que cuidaban la gema dejan de atacar y desaparecen
        foreach (var d in FindObjectsOfType<P5_Devoto>()) d.Desvanecer();
        StartCoroutine(SecuenciaGema());
    }

    private IEnumerator SecuenciaGema()
    {
        if (TieneTomas(tomasGema))
        {
            yield return cine.Comenzar(jugador);
            StartCoroutine(FormarPuente());
            yield return cine.Tomas(tomasGema);
            yield return cine.Terminar();
        }
        else
        {
            StartCoroutine(FormarPuente());
            StartCoroutine(Aviso("La gema reacciona... algo se forma al fondo del santuario.", 3.5f));
        }
        P5_HUD.Objetivo("Tienes la gema.\nCruza el puente de luz.");
    }

    private IEnumerator FormarPuente()
    {
        if (puenteLuz == null) yield break;
        yield return new WaitForSeconds(0.6f);
        foreach (Transform tramo in puenteLuz)
        {
            tramo.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.18f);
        }
    }

    // ---------- Jefe ----------

    public void IniciarJefe()
    {
        if (jefeIniciado || !TieneGema) return;
        jefeIniciado = true;
        StartCoroutine(SecuenciaJefe());
    }

    private IEnumerator SecuenciaJefe()
    {
        var vida = jugador != null ? jugador.GetComponent<P5_VidaJugador>() : null;
        if (vida != null) vida.FijarCheckpoint(checkpointArena);

        bool conCine = TieneTomas(tomasJefe);
        if (conCine) yield return cine.Comenzar(jugador);
        if (musicaAmbiente != null) StartCoroutine(Fundir(musicaAmbiente, 0f, 2f));
        if (musicaJefe != null) { musicaJefe.volume = 0f; musicaJefe.Play(); StartCoroutine(Fundir(musicaJefe, 0.6f, 2f)); }

        if (entidad != null) StartCoroutine(entidad.Despertar());
        if (conCine)
        {
            yield return cine.Tomas(tomasJefe);
            yield return cine.Terminar();
        }
        else
        {
            StartCoroutine(Aviso("Tres sellos... si canalizo la gema en ellos, puedo vencerla.", 4f));
            yield return new WaitForSeconds(1.5f);
        }

        JefeActivo = true;
        if (entidad != null) entidad.Activar();
        P5_HUD.MostrarJefe(mostrarBarraJefe);
        P5_HUD.VidaJefe(1f);
        ActualizarObjetivoSellos();
    }

    public void SelloActivado(P5_PilarSello sello)
    {
        SellosActivos++;
        if (entidad != null) entidad.RecibirSello();
        int total = sellos != null && sellos.Length > 0 ? sellos.Length : 3;
        P5_HUD.VidaJefe(1f - (float)SellosActivos / total);
        ActualizarObjetivoSellos();

        // CONDICIÓN DE VICTORIA DEL DEMO
        if (SellosActivos >= total) StartCoroutine(Victoria());
    }

    private void ActualizarObjetivoSellos()
    {
        int total = sellos != null && sellos.Length > 0 ? sellos.Length : 3;
        P5_HUD.Objetivo($"Canaliza la gema en los sellos ({SellosActivos}/{total}).\n<size=80%>Esquiva los orbes y los círculos rojos.</size>");
    }

    // ---------- Victoria y cierre ----------

    private IEnumerator Victoria()
    {
        if (terminado) yield break;
        terminado = true;
        JefeActivo = false;
        P5_HUD.MostrarJefe(false);
        if (entidad != null) entidad.Desactivar();

        // Espera a que termine el rayo / reaparición antes de la cinemática
        yield return new WaitForSeconds(0.8f);
        var vida = jugador != null ? jugador.GetComponent<P5_VidaJugador>() : null;
        while (vida != null && vida.Reapareciendo) yield return null;

        yield return cine.Comenzar(jugador);
        if (musicaJefe != null) StartCoroutine(Fundir(musicaJefe, 0f, 3f));

        if (tomasVictoria != null && tomasVictoria.Length > 0)
        {
            if (entidad != null) StartCoroutine(entidad.Colapsar(tomasVictoria[0].duracion));
            yield return cine.Toma(tomasVictoria[0]);

            StartCoroutine(Desmoronar(12f));
            for (int i = 1; i < tomasVictoria.Length; i++) yield return cine.Toma(tomasVictoria[i]);
        }

        ScreenFader.Instance.SetSubtitle("");
        ScreenFader.Instance.LoadSceneWithFade(escenaFinal, 2.5f);
    }

    /// <summary>La realidad se deshace: todo sale flotando, girando, y la niebla se aclara.</summary>
    private IEnumerator Desmoronar(float duracion)
    {
        var piezas = new List<Transform>();
        var velocidades = new List<Vector3>();
        var giros = new List<Vector3>();

        if (mundo != null)
        {
            // Lo que se mueve solo dejaría de desmoronarse: se apaga
            foreach (var f in mundo.GetComponentsInChildren<P5_Flotar>()) f.enabled = false;
            foreach (var d in mundo.GetComponentsInChildren<P5_Devoto>()) d.enabled = false;

            foreach (Transform grupo in mundo)
                foreach (Transform pieza in grupo)
                {
                    piezas.Add(pieza);
                    float d = pieza.position.magnitude * 0.01f;
                    velocidades.Add(new Vector3(Random.Range(-1f, 1f), Random.Range(-3f, 1.5f), Random.Range(-1f, 1f)) * (1f + d));
                    giros.Add(Random.insideUnitSphere * 90f);
                }
        }

        Color nieblaInicial = RenderSettings.fogColor;
        float densidadInicial = RenderSettings.fogDensity;
        Color nieblaFinal = new Color(0.85f, 0.85f, 0.95f);

        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = t / duracion;
            for (int i = 0; i < piezas.Count; i++)
            {
                if (piezas[i] == null) continue;
                // Empiezan en distintos momentos para que parezca que se resquebraja
                if (k < (i % 7) * 0.05f) continue;
                piezas[i].position += velocidades[i] * Time.deltaTime * (0.5f + k * 2f);
                piezas[i].Rotate(giros[i] * Time.deltaTime, Space.World);
            }
            RenderSettings.fogColor = Color.Lerp(nieblaInicial, nieblaFinal, k);
            RenderSettings.fogDensity = Mathf.Lerp(densidadInicial, 0.06f, k);
            foreach (var c in Camera.allCameras) c.backgroundColor = RenderSettings.fogColor;
            yield return null;
        }
    }

    private IEnumerator Fundir(AudioSource fuente, float destino, float duracion)
    {
        float inicio = fuente.volume;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            fuente.volume = Mathf.Lerp(inicio, destino, t / duracion);
            yield return null;
        }
        fuente.volume = destino;
        if (destino <= 0f) fuente.Stop();
    }
}
