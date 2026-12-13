using UnityEngine;

/// <summary>
/// Persona 5 — Sello de la arena final. Con la gema, el jugador mantiene E unos segundos
/// para canalizar su poder; si recibe un golpe pierde parte del progreso.
/// Al activarse dispara un rayo contra la entidad.
/// </summary>
public class P5_PilarSello : MonoBehaviour
{
    [Header("Canalización")]
    public float distancia = 3.2f;
    public float tiempoCanalizar = 2.5f;

    [Header("Visual")]
    public Renderer cristal;
    public Material materialActivo;
    public Light luz;
    public Transform origenRayo;
    public Material materialRayo;

    [Header("Sonido")]
    public AudioClip sonidoActivar;

    public bool Activo { get; private set; }

    private Transform jugador;
    private float progreso;
    private LineRenderer rayo;

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;
        P5_VidaJugador.AlRecibirGolpe += AlGolpe;
    }

    private void OnDestroy()
    {
        P5_VidaJugador.AlRecibirGolpe -= AlGolpe;
    }

    private void AlGolpe()
    {
        progreso *= 0.4f;
    }

    private void Update()
    {
        var dir = P5_DirectorDimension.Instancia;
        if (rayo != null && dir != null && dir.entidad != null)
        {
            rayo.SetPosition(0, origenRayo != null ? origenRayo.position : transform.position);
            rayo.SetPosition(1, dir.entidad.PuntoImpacto);
        }

        if (Activo || jugador == null || dir == null || !dir.JefeActivo || PlayerControlLock.IsLocked) return;
        if (Vector3.Distance(jugador.position, transform.position) > distancia) { progreso = 0f; return; }

        if (!dir.TieneGema)
        {
            P5_HUD.Prompt("Necesitas la gema");
            return;
        }

        if (Input.GetKey(KeyCode.E)) progreso += Time.deltaTime;
        else progreso = Mathf.Max(0f, progreso - Time.deltaTime * 2f);

        P5_HUD.Prompt("Mantén E - Canalizar la gema");
        P5_HUD.Canal(progreso / tiempoCanalizar);

        if (progreso >= tiempoCanalizar) Activar();
    }

    private void Activar()
    {
        Activo = true;
        if (cristal != null && materialActivo != null) cristal.sharedMaterial = materialActivo;
        if (luz != null) { luz.intensity *= 3f; luz.range *= 1.5f; }
        if (sonidoActivar != null) AudioSource.PlayClipAtPoint(sonidoActivar, transform.position, 1f);

        var go = new GameObject("Rayo");
        go.transform.SetParent(transform, false);
        rayo = go.AddComponent<LineRenderer>();
        rayo.positionCount = 2;
        rayo.widthMultiplier = 0.35f;
        rayo.numCapVertices = 4;
        if (materialRayo != null) rayo.sharedMaterial = materialRayo;
        rayo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        P5_DirectorDimension.Instancia.SelloActivado(this);
    }
}
