using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Fundido a negro, barras de cine y subtítulos.
/// No hay que ponerlo en la escena: se crea solo la primera vez que se usa
/// y sobrevive al cambio de escena (para hacer el fundido hacia Backrooms).
/// </summary>
public class ScreenFader : MonoBehaviour
{
    private static ScreenFader instance;

    private Image fadeImage;
    private RectTransform barTop;
    private RectTransform barBottom;
    private TextMeshProUGUI subtitle;

    private const float BarHeight = 130f; // en resolución de referencia 1920x1080

    public static ScreenFader Instance
    {
        get
        {
            if (instance == null) Create();
            return instance;
        }
    }

    public bool IsBusy { get; private set; }

    private static void Create()
    {
        var go = new GameObject("ScreenFader");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ScreenFader>();

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;

        instance.barTop = instance.MakeBar("BarraSuperior", top: true);
        instance.barBottom = instance.MakeBar("BarraInferior", top: false);

        // Subtítulo
        var subGO = new GameObject("Subtitulo", typeof(RectTransform));
        subGO.transform.SetParent(go.transform, false);
        var srt = (RectTransform)subGO.transform;
        srt.anchorMin = new Vector2(0.1f, 0f);
        srt.anchorMax = new Vector2(0.9f, 0f);
        srt.pivot = new Vector2(0.5f, 0f);
        srt.anchoredPosition = new Vector2(0, 150);
        srt.sizeDelta = new Vector2(0, 120);
        instance.subtitle = subGO.AddComponent<TextMeshProUGUI>();
        instance.subtitle.alignment = TextAlignmentOptions.Center;
        instance.subtitle.fontSize = 42;
        instance.subtitle.color = Color.white;
        instance.subtitle.text = "";
        instance.subtitle.raycastTarget = false;

        // Imagen negra de fundido (encima de todo)
        var fadeGO = new GameObject("Fundido", typeof(RectTransform));
        fadeGO.transform.SetParent(go.transform, false);
        var frt = (RectTransform)fadeGO.transform;
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = frt.offsetMax = Vector2.zero;
        instance.fadeImage = fadeGO.AddComponent<Image>();
        instance.fadeImage.color = new Color(0, 0, 0, 0);
        instance.fadeImage.raycastTarget = false;
    }

    private RectTransform MakeBar(string name, bool top)
    {
        var bar = new GameObject(name, typeof(RectTransform));
        bar.transform.SetParent(transform, false);
        var rt = (RectTransform)bar.transform;
        rt.anchorMin = new Vector2(0, top ? 1 : 0);
        rt.anchorMax = new Vector2(1, top ? 1 : 0);
        rt.pivot = new Vector2(0.5f, top ? 1 : 0);
        rt.sizeDelta = new Vector2(0, 0);
        var img = bar.AddComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;
        return rt;
    }

    public void SetSubtitle(string text)
    {
        subtitle.text = string.IsNullOrEmpty(text) ? "" : text;
    }

    /// <summary>Fundido: 1 = negro total, 0 = transparente.</summary>
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float start = fadeImage.color.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(start, targetAlpha, duration <= 0 ? 1 : t / duration);
            fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, targetAlpha);
    }

    /// <summary>Muestra u oculta las barras negras de cine.</summary>
    public IEnumerator Letterbox(bool show, float duration)
    {
        float start = barTop.sizeDelta.y;
        float target = show ? BarHeight : 0f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float h = Mathf.SmoothStep(start, target, duration <= 0 ? 1 : t / duration);
            barTop.sizeDelta = new Vector2(0, h);
            barBottom.sizeDelta = new Vector2(0, h);
            yield return null;
        }
        barTop.sizeDelta = new Vector2(0, target);
        barBottom.sizeDelta = new Vector2(0, target);
    }

    /// <summary>Fundido a negro, carga la escena y vuelve a aparecer.</summary>
    public void LoadSceneWithFade(string sceneName, float fadeTime)
    {
        if (!IsBusy) StartCoroutine(LoadRoutine(sceneName, fadeTime));
    }

    private IEnumerator LoadRoutine(string sceneName, float fadeTime)
    {
        IsBusy = true;
        yield return FadeTo(1f, fadeTime);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        Time.timeScale = 1f;
        SetSubtitle("");
        barTop.sizeDelta = barBottom.sizeDelta = Vector2.zero;
        yield return new WaitForSecondsRealtime(0.3f);
        yield return FadeTo(0f, fadeTime);
        IsBusy = false;
    }
}
