using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EfectosInmersion : MonoBehaviour
{
    [Header("Referencias")]
    public Volume volumenGlobal;
    public AudioSource audioLatidos;
    public SistemaSaludJugador sistemaSalud;
    public EsconditeOxigeno sistemaEscondite;

    private FilmGrain filmGrain;
    private Vignette vignette;
    private float intensidadBaseVignette = 0.274f;

    [Header("Ajustes de Tensión")]
    public float intensidadGranoEscondido = 0.65f;
    public float segundosParaLatidosEnCasillero = 10f;
    public float velocidadPulsoBase = 4f;

    void Start()
    {
        if (audioLatidos != null) audioLatidos.Stop();

        if (volumenGlobal != null && volumenGlobal.profile != null)
        {
            volumenGlobal.profile.TryGet(out filmGrain);
            if (volumenGlobal.profile.TryGet(out vignette))
            {
                intensidadBaseVignette = vignette.intensity.value;
            }
        }
    }

    void Update()
    {
        ActualizarGranoCasillero();
        ActualizarTensionYLatidos();
    }

    void ActualizarGranoCasillero()
    {
        if (filmGrain == null || sistemaEscondite == null) return;

        if (sistemaEscondite.EstaEscondido())
        {
            // Calcula cuánto CO2 hay acumulado (de 0 al entrar hasta 1 al vaciarse el aire)
            float nivelCO2 = 1f - sistemaEscondite.PorcentajeOxigeno();
            // Empieza en 0.55 y sube hasta 1.0 (máximo grano) conforme te quedas sin aire
            filmGrain.intensity.value = Mathf.Lerp(0.55f, 1.0f, nivelCO2);
        }
        else
        {
            filmGrain.intensity.value = 0f;
        }
    }


    void ActualizarTensionYLatidos()
    {
        bool vidaCritica = (sistemaSalud != null && sistemaSalud.vidaActual <= 30 && sistemaSalud.vidaActual > 0);
        bool faltaAireEnCasillero = (sistemaEscondite != null && sistemaEscondite.EstaEscondido() && sistemaEscondite.TiempoEncerrado() >= segundosParaLatidosEnCasillero);

        // 1. Viñeta pulsante si la vida es <= 30 o si llevas >= 10s encerrado
        if (vignette != null)
        {
            if (vidaCritica || faltaAireEnCasillero)
            {
                float factor = vidaCritica
                    ? 1f - ((float)sistemaSalud.vidaActual / 30f)
                    : 1f - (sistemaEscondite.PorcentajeOxigeno() / 0.5f);
                factor = Mathf.Clamp01(factor);

                float velocidadPulso = velocidadPulsoBase + (factor * 5f);
                float pulso = (Mathf.Sin(Time.time * velocidadPulso) + 1f) * 0.5f;
                vignette.intensity.value = Mathf.Lerp(0.40f, 0.68f, pulso * (0.5f + factor * 0.5f));
            }
            else
            {
                vignette.intensity.value = intensidadBaseVignette;
            }
        }

        // 2. Audio de latidos: empieza a los 10s en casillero (y sube fuerte bajo la mitad de oxígeno) o con vida <= 30
        if (audioLatidos != null)
        {
            if (faltaAireEnCasillero || vidaCritica)
            {
                float intensidadAudio = 0.35f;

                if (faltaAireEnCasillero)
                {
                    float oxigeno = sistemaEscondite.PorcentajeOxigeno();
                    // Al bajar de la mitad (0.5 -> 0.0), el volumen sube de 0.55 hasta 1.0 y se acelera
                    intensidadAudio = (oxigeno <= 0.5f)
                        ? Mathf.Lerp(0.55f, 1.0f, 1f - (oxigeno / 0.5f))
                        : 0.35f;
                }

                if (vidaCritica)
                {
                    float factorVida = 1f - ((float)sistemaSalud.vidaActual / 30f);
                    intensidadAudio = Mathf.Max(intensidadAudio, Mathf.Lerp(0.45f, 1.0f, factorVida));
                }

                if (!audioLatidos.isPlaying) audioLatidos.Play();
                audioLatidos.volume = intensidadAudio;
                audioLatidos.pitch = Mathf.Lerp(1.0f, 1.35f, intensidadAudio);
            }
            else
            {
                if (audioLatidos.isPlaying) audioLatidos.Stop();
            }
        }
    }
}
