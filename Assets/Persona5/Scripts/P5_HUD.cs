using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Persona 5 — HUD minimalista con estética Windows 95 (según el GDD):
/// ventana de objetivo, barra de la entidad, mensaje "E - ..." y barra de canalización.
/// (La barra de vida del jugador es la misma de BACKROOMS: la maneja P5_VidaJugador.) Se construye solo por código; el Director llama a P5_HUD.Crear().
/// Todos los métodos son estáticos y no fallan si el HUD no existe.
/// </summary>
public class P5_HUD : MonoBehaviour
{
    private static P5_HUD instancia;

    private static readonly Color Gris95 = new Color(0.75f, 0.75f, 0.75f, 0.95f);
    private static readonly Color Azul95 = new Color(0f, 0f, 0.5f, 1f);
    private static readonly Color BordeClaro = new Color(1f, 1f, 1f, 1f);
    private static readonly Color BordeOscuro = new Color(0.25f, 0.25f, 0.25f, 1f);

    private CanvasGroup grupo;
    private TextMeshProUGUI textoObjetivo;
    private GameObject ventanaJefe;
    private RectTransform rellenoJefe;
    private TextMeshProUGUI textoPrompt;
    private GameObject barraCanal;
    private RectTransform rellenoCanal;
    private Image destello;

    private string promptPendiente = "";
    private int framePrompt = -1;
    private float canalPendiente;
    private int frameCanal = -1;

    public static void Crear()
    {
        if (instancia != null) return;
        var go = new GameObject("P5_HUD");
        instancia = go.AddComponent<P5_HUD>();
        instancia.Construir();
    }

    // ---------- API estática ----------

    public static void Objetivo(string texto)
    {
        if (instancia != null && instancia.textoObjetivo != null) instancia.textoObjetivo.text = texto;
    }

    public static void Golpe()
    {
        if (instancia != null) instancia.destello.color = new Color(0.7f, 0f, 0f, 0.45f);
    }

    public static void MostrarJefe(bool mostrar)
    {
        if (instancia != null) instancia.ventanaJefe.SetActive(mostrar);
    }

    public static void VidaJefe(float k)
    {
        if (instancia != null) instancia.rellenoJefe.anchorMax = new Vector2(Mathf.Clamp01(k), 1f);
    }

    /// <summary>Llamar cada frame mientras se quiera mostrar el mensaje.</summary>
    public static void Prompt(string texto)
    {
        if (instancia == null) return;
        instancia.promptPendiente = texto;
        instancia.framePrompt = Time.frameCount;
    }

    /// <summary>Llamar cada frame mientras se canaliza (0..1).</summary>
    public static void Canal(float progreso)
    {
        if (instancia == null) return;
        instancia.canalPendiente = progreso;
        instancia.frameCanal = Time.frameCount;
    }

    public static void Mostrar(bool visible)
    {
        if (instancia != null) instancia.grupo.alpha = visible ? 1f : 0f;
    }

    // ---------- Ciclo ----------

    private void LateUpdate()
    {
        textoPrompt.text = framePrompt == Time.frameCount ? promptPendiente : "";

        bool canalizando = frameCanal == Time.frameCount && canalPendiente > 0f;
        barraCanal.SetActive(canalizando);
        if (canalizando) rellenoCanal.anchorMax = new Vector2(Mathf.Clamp01(canalPendiente), 1f);

        if (destello.color.a > 0f)
        {
            var c = destello.color;
            c.a = Mathf.MoveTowards(c.a, 0f, Time.deltaTime * 1.2f);
            destello.color = c;
        }
    }

    private void OnDestroy()
    {
        if (instancia == this) instancia = null;
    }

    // ---------- Construcción ----------

    private void Construir()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;
        grupo = gameObject.AddComponent<CanvasGroup>();
        grupo.interactable = false;
        grupo.blocksRaycasts = false;

        // Destello rojo al recibir daño
        destello = Rect("Destello", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
        destello.color = new Color(0.7f, 0f, 0f, 0f);
        destello.raycastTarget = false;


        // Entidad (arriba al centro)
        var jefe = Rect("Entidad", transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(700, 70));
        jefe.pivot = new Vector2(0.5f, 1f);
        jefe.anchoredPosition = new Vector2(0, -30);
        var titulo = Texto(jefe, "ENTIDAD CÓSMICA", 28, Color.white, TextAlignmentOptions.Top);
        titulo.fontStyle = FontStyles.Bold;
        var fondoBarra = Rect("Barra", jefe, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0, 26), true);
        Panel(fondoBarra, new Color(0.08f, 0.04f, 0.12f, 0.85f));
        rellenoJefe = Rect("Relleno", fondoBarra, Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3), true);
        Panel(rellenoJefe, new Color(0.55f, 0.15f, 0.85f));
        ventanaJefe = jefe.gameObject;
        ventanaJefe.SetActive(false);

        // Mensaje de interacción (centro, un poco abajo)
        var p = Rect("Prompt", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -140), new Vector2(900, 60));
        textoPrompt = p.gameObject.AddComponent<TextMeshProUGUI>();
        textoPrompt.fontSize = 34;
        textoPrompt.alignment = TextAlignmentOptions.Center;
        textoPrompt.color = Color.white;
        textoPrompt.outlineWidth = 0.2f;
        textoPrompt.outlineColor = Color.black;
        textoPrompt.raycastTarget = false;

        // Barra de canalización
        var bc = Rect("Canalizacion", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -190), new Vector2(420, 26));
        Panel(bc, Gris95);
        var interior = Rect("Interior", bc, Vector2.zero, Vector2.one, new Vector2(4, 4), new Vector2(-4, -4), true);
        Panel(interior, Color.black);
        var rel = Rect("Relleno", interior, Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, true);
        Panel(rel, new Color(0.2f, 0.85f, 1f));
        rellenoCanal = rel;
        barraCanal = bc.gameObject;
        barraCanal.SetActive(false);
    }

    /// <summary>Crea una ventana estilo Windows 95 y devuelve el área de contenido.</summary>
    private RectTransform Ventana(string nombre, string titulo, Vector2 ancla, Vector2 pos, Vector2 tam)
    {
        var v = Rect(nombre, transform, ancla, ancla, pos, tam);
        v.pivot = ancla;
        v.anchoredPosition = pos;

        // Bisel 3D: borde claro arriba/izquierda, oscuro abajo/derecha
        Panel(v, BordeOscuro);
        var claro = Rect("BordeClaro", v, Vector2.zero, Vector2.one, new Vector2(0, 2), new Vector2(-2, 0), true);
        Panel(claro, BordeClaro);
        var fondo = Rect("Fondo", v, Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-2, -2), true);
        Panel(fondo, Gris95);

        var barraTitulo = Rect("Titulo", fondo, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
        barraTitulo.pivot = new Vector2(0.5f, 1f);
        barraTitulo.offsetMin = new Vector2(3, -30);
        barraTitulo.offsetMax = new Vector2(-3, -3);
        Panel(barraTitulo, Azul95);
        var t = Texto(barraTitulo, titulo, 20, Color.white, TextAlignmentOptions.Left);
        t.fontStyle = FontStyles.Bold;
        var trt = (RectTransform)t.transform;
        trt.offsetMin = new Vector2(8, 0);

        // Botón "X" decorativo
        var x = Rect("X", barraTitulo, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(22, 20));
        Panel(x, Gris95);
        Texto(x, "x", 18, Color.black, TextAlignmentOptions.Center).fontStyle = FontStyles.Bold;

        var cuerpo = Rect("Cuerpo", fondo, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        cuerpo.offsetMin = new Vector2(10, 8);
        cuerpo.offsetMax = new Vector2(-10, -36);
        return cuerpo;
    }

    private void Barra(RectTransform cuerpo, Color color, out RectTransform relleno)
    {
        var hundido = Rect("Barra", cuerpo, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
        Panel(hundido, BordeOscuro);
        var interior = Rect("Interior", hundido, Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(0, 0), true);
        Panel(interior, new Color(0.1f, 0.1f, 0.1f));
        relleno = Rect("Relleno", interior, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
        Panel(relleno, color);
    }

    private static RectTransform Rect(string nombre, Transform padre, Vector2 aMin, Vector2 aMax, Vector2 a, Vector2 b, bool comoOffsets = false)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        if (comoOffsets || aMin != aMax)
        {
            rt.offsetMin = a;
            rt.offsetMax = b;
        }
        else
        {
            rt.anchoredPosition = a;
            rt.sizeDelta = b;
        }
        return rt;
    }

    private static Image Panel(RectTransform rt, Color c)
    {
        var img = rt.gameObject.AddComponent<Image>();
        img.color = c;
        img.raycastTarget = false;
        return img;
    }

    private static TextMeshProUGUI Texto(RectTransform padre, string texto, float tam, Color color, TextAlignmentOptions alin)
    {
        var rt = Rect("Texto", padre, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tam;
        t.color = color;
        t.alignment = alin;
        t.raycastTarget = false;
        return t;
    }
}
