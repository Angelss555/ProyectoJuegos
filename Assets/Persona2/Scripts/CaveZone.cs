using UnityEngine;

/// <summary>
/// Zona de la cueva: mientras el jugador está adentro activa niebla oscura
/// y baja la luz ambiental. Al salir lo deja todo como estaba.
/// Va en un objeto con un Box Collider "Is Trigger" que cubra el interior.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CaveZone : MonoBehaviour
{
    public Color fogColor = new Color(0.03f, 0.03f, 0.04f);
    public float fogDensity = 0.06f;
    [Range(0f, 1f)] public float ambientMultiplier = 0.25f;
    [Tooltip("Luz direccional (sol/luna) que se apaga dentro de la cueva. Vacío = la busca sola")]
    public Light sunLight;

    private bool inside;
    private bool savedFog;
    private Color savedFogColor;
    private float savedFogDensity;
    private FogMode savedFogMode;
    private float savedAmbient;
    private float savedSun;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Awake()
    {
        if (sunLight == null)
        {
            foreach (var l in FindObjectsOfType<Light>())
                if (l.type == LightType.Directional) { sunLight = l; break; }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (inside || !other.CompareTag("Player")) return;
        inside = true;

        savedFog = RenderSettings.fog;
        savedFogColor = RenderSettings.fogColor;
        savedFogDensity = RenderSettings.fogDensity;
        savedFogMode = RenderSettings.fogMode;
        savedAmbient = RenderSettings.ambientIntensity;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.ambientIntensity = savedAmbient * ambientMultiplier;

        if (sunLight != null) { savedSun = sunLight.intensity; sunLight.intensity = 0f; }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!inside || !other.CompareTag("Player")) return;
        inside = false;

        RenderSettings.fog = savedFog;
        RenderSettings.fogColor = savedFogColor;
        RenderSettings.fogDensity = savedFogDensity;
        RenderSettings.fogMode = savedFogMode;
        RenderSettings.ambientIntensity = savedAmbient;
        if (sunLight != null) sunLight.intensity = savedSun;
    }
}
