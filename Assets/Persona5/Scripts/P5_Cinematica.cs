using System.Collections;
using UnityEngine;

/// <summary>Persona 5 — Una toma de cámara: va de "desde" a "hasta" mirando a "mirarA".</summary>
[System.Serializable]
public class P5_Toma
{
    public Transform desde;
    [Tooltip("Vacío = toma fija en 'desde'")]
    public Transform hasta;
    [Tooltip("Vacío = usa la rotación de desde/hasta")]
    public Transform mirarA;
    public float duracion = 3f;
    [TextArea] public string subtitulo;
    [Tooltip("Sacudida de cámara (0 = nada)")]
    public float temblor = 0f;
}

/// <summary>
/// Persona 5 — Reproductor de cinemáticas dentro de la dimensión.
/// Bloquea al jugador, crea una cámara temporal, pone las barras negras (ScreenFader de Persona 2)
/// y reproduce las tomas. El Director lo usa para la llegada, la gema, el jefe y el final.
/// </summary>
public class P5_Cinematica : MonoBehaviour
{
    public bool EnCurso { get; private set; }

    private GameObject jugador;
    private Camera camJugador;
    private Transform cam;

    public IEnumerator Comenzar(GameObject jugadorGO)
    {
        EnCurso = true;
        jugador = jugadorGO;
        camJugador = jugador != null ? jugador.GetComponentInChildren<Camera>() : null;
        PlayerControlLock.SetLocked(jugador, true);
        P5_HUD.Mostrar(false);

        var go = new GameObject("CamaraCinematica");
        var c = go.AddComponent<Camera>();
        if (camJugador != null)
        {
            c.CopyFrom(camJugador);
            go.transform.SetPositionAndRotation(camJugador.transform.position, camJugador.transform.rotation);
            camJugador.enabled = false;
        }
        cam = go.transform;

        yield return ScreenFader.Instance.Letterbox(true, 0.5f);
    }

    public IEnumerator Toma(P5_Toma toma)
    {
        if (toma == null || toma.desde == null || cam == null) yield break;
        var fader = ScreenFader.Instance;
        fader.SetSubtitle(toma.subtitulo);

        Transform fin = toma.hasta != null ? toma.hasta : toma.desde;
        float dur = Mathf.Max(0.1f, toma.duracion);
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / dur);
            Vector3 pos = Vector3.Lerp(toma.desde.position, fin.position, k);

            if (toma.mirarA != null)
            {
                Vector3 d = toma.mirarA.position - pos;
                if (d.sqrMagnitude > 0.001f) cam.rotation = Quaternion.LookRotation(d);
            }
            else
            {
                cam.rotation = Quaternion.Slerp(toma.desde.rotation, fin.rotation, k);
            }

            cam.position = pos + (toma.temblor > 0f ? Random.insideUnitSphere * toma.temblor : Vector3.zero);
            yield return null;
        }
    }

    public IEnumerator Tomas(P5_Toma[] tomas)
    {
        if (tomas == null) yield break;
        foreach (var t in tomas) yield return Toma(t);
    }

    /// <summary>Devuelve el control al jugador con un fundido.</summary>
    public IEnumerator Terminar(bool conFundido = true)
    {
        var fader = ScreenFader.Instance;
        fader.SetSubtitle("");
        if (conFundido) yield return fader.FadeTo(1f, 0.5f);

        if (cam != null) Destroy(cam.gameObject);
        if (camJugador != null) camJugador.enabled = true;
        yield return fader.Letterbox(false, 0.01f);

        if (conFundido) yield return fader.FadeTo(0f, 0.6f);
        PlayerControlLock.SetLocked(jugador, false);
        P5_HUD.Mostrar(true);
        EnCurso = false;
    }
}
