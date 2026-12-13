using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Persona 5 — Escena final del demo (desenlace del GDD): el papel con las coordenadas,
/// la madre, el rescate en la laguna y los créditos. Al terminar vuelve al menú.
/// </summary>
public class P5_CinematicaFinal : MonoBehaviour
{
    [System.Serializable]
    public class Paso
    {
        [Tooltip("Si tiene texto, se muestra en pantalla negra (sin cámara)")]
        [TextArea] public string textoNegro;
        public P5_Toma toma;
        [Tooltip("Objetos que se activan al empezar este paso (ej. el papel)")]
        public GameObject[] activar;
    }

    public Camera camara;
    public Paso[] pasos;

    [Header("Créditos")]
    [TextArea(6, 20)] public string creditos;
    public float duracionCreditos = 14f;
    public string escenaMenu = "MENU";

    [Header("Audio (opcional)")]
    public AudioSource musica;

    private TextMeshProUGUI textoCentro;
    private RectTransform rtCreditos;
    private TextMeshProUGUI textoCreditos;
    private TextMeshProUGUI textoSaltar;

    private void Start()
    {
        // Libera el estado global que dejaron las cinemáticas anteriores
        PlayerControlLock.SetLocked(gameObject, false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ConstruirUI();
        if (pasos != null)
            foreach (var p in pasos)
                if (p.activar != null)
                    foreach (var go in p.activar) if (go != null) go.SetActive(false);

        if (musica != null && !musica.isPlaying) musica.Play();
        StartCoroutine(Secuencia());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Salir();
    }

    private IEnumerator Secuencia()
    {
        var fader = ScreenFader.Instance;

        // Si venimos de LoadSceneWithFade, el ScreenFader todavía está haciendo su fundido de entrada.
        // Mientras tanto la cámara no dibuja nada (negro) para que no se vea la escena antes de tiempo.
        int mascara = camara.cullingMask;
        var limpiar = camara.clearFlags;
        var fondo = camara.backgroundColor;
        camara.cullingMask = 0;
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = Color.black;
        while (fader.IsBusy) yield return null;
        yield return fader.FadeTo(1f, 0.01f);
        camara.cullingMask = mascara;
        camara.clearFlags = limpiar;
        camara.backgroundColor = fondo;

        // Barras de cine durante todo el desenlace
        yield return fader.Letterbox(true, 0.01f);

        bool pantallaNegra = true;
        foreach (var paso in pasos)
        {
            if (paso.activar != null)
                foreach (var go in paso.activar) if (go != null) go.SetActive(true);

            if (!string.IsNullOrEmpty(paso.textoNegro))
            {
                if (!pantallaNegra) { yield return fader.FadeTo(1f, 1f); pantallaNegra = true; }
                fader.SetSubtitle("");
                yield return TextoCentro(paso.textoNegro, 4f);
                continue;
            }

            if (paso.toma == null || paso.toma.desde == null) continue;

            camara.transform.position = paso.toma.desde.position;
            if (paso.toma.mirarA != null) camara.transform.LookAt(paso.toma.mirarA);
            if (pantallaNegra) { StartCoroutine(fader.FadeTo(0f, 1.2f)); pantallaNegra = false; }

            yield return Toma(paso.toma);
        }

        if (!pantallaNegra) yield return fader.FadeTo(1f, 1.5f);
        fader.SetSubtitle("");
        yield return Creditos();
        Salir();
    }

    private IEnumerator Toma(P5_Toma toma)
    {
        var fader = ScreenFader.Instance;
        fader.SetSubtitle(toma.subtitulo);
        Transform fin = toma.hasta != null ? toma.hasta : toma.desde;
        float t = 0f;
        float dur = Mathf.Max(0.1f, toma.duracion);
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / dur);
            Vector3 pos = Vector3.Lerp(toma.desde.position, fin.position, k);
            camara.transform.position = pos;
            if (toma.mirarA != null) camara.transform.rotation = Quaternion.LookRotation(toma.mirarA.position - pos);
            else camara.transform.rotation = Quaternion.Slerp(toma.desde.rotation, fin.rotation, k);
            yield return null;
        }
    }

    private IEnumerator TextoCentro(string texto, float duracion)
    {
        textoCentro.text = texto;
        yield return Alfa(textoCentro, 0f, 1f, 1f);
        yield return new WaitForSeconds(duracion);
        yield return Alfa(textoCentro, 1f, 0f, 1f);
    }

    private IEnumerator Alfa(TextMeshProUGUI t, float a, float b, float dur)
    {
        float x = 0f;
        while (x < dur)
        {
            x += Time.deltaTime;
            t.alpha = Mathf.Lerp(a, b, x / dur);
            yield return null;
        }
        t.alpha = b;
    }

    private IEnumerator Creditos()
    {
        textoCreditos.text = creditos;
        textoCreditos.alpha = 1f;
        float inicio = -560f;
        textoCreditos.ForceMeshUpdate();
        float fin = textoCreditos.preferredHeight - 300f;
        float t = 0f;
        while (t < duracionCreditos)
        {
            t += Time.deltaTime;
            rtCreditos.anchoredPosition = new Vector2(0f, Mathf.Lerp(inicio, Mathf.Max(fin, 200f), t / duracionCreditos));
            yield return null;
        }

        textoSaltar.text = "Presiona cualquier tecla para volver al menú";
        yield return Alfa(textoSaltar, 0f, 1f, 1f);
        float espera = 0f;
        while (!Input.anyKeyDown && espera < 20f) { espera += Time.deltaTime; yield return null; }
    }

    private bool saliendo;
    private void Salir()
    {
        if (saliendo) return;
        saliendo = true;
        StopAllCoroutines();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (musica != null) musica.Stop();
        ScreenFader.Instance.LoadSceneWithFade(escenaMenu, 1.5f);
    }

    private void ConstruirUI()
    {
        var go = new GameObject("P5_TextosFinal");
        go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // encima del fundido de ScreenFader (999)
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;

        textoCentro = Texto(go.transform, "Centro", new Vector2(1400, 400), 54);
        textoCentro.alpha = 0f;

        textoCreditos = Texto(go.transform, "Creditos", new Vector2(1400, 2400), 40);
        textoCreditos.alignment = TextAlignmentOptions.Top;
        textoCreditos.alpha = 0f;
        rtCreditos = (RectTransform)textoCreditos.transform;
        rtCreditos.pivot = new Vector2(0.5f, 1f);

        textoSaltar = Texto(go.transform, "Saltar", new Vector2(1400, 80), 30);
        ((RectTransform)textoSaltar.transform).anchoredPosition = new Vector2(0, -420);
        textoSaltar.alpha = 0f;
    }

    private static TextMeshProUGUI Texto(Transform padre, string nombre, Vector2 tam, float fuente)
    {
        var g = new GameObject(nombre, typeof(RectTransform));
        g.transform.SetParent(padre, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tam;
        var t = g.AddComponent<TextMeshProUGUI>();
        t.fontSize = fuente;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }
}
