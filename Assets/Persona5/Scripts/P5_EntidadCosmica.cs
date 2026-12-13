using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Persona 5 — La entidad cósmica (jefe final). No tiene forma fija: su núcleo late,
/// los fragmentos y anillos se deforman con ruido y los tentáculos se ondulan.
/// Mientras está activa lanza orbes que persiguen al jugador y hace caer meteoros.
/// Cada sello activado la debilita y la vuelve más agresiva.
/// </summary>
public class P5_EntidadCosmica : MonoBehaviour
{
    [Header("Partes (las arma el constructor)")]
    public Transform nucleo;
    public Transform ojo;
    public Transform[] anillos;
    public Transform fragmentos;
    public Transform tentaculos;

    [Header("Ataques")]
    public float intervaloOrbe = 3f;
    public float intervaloMeteoro = 4.5f;
    public int danoOrbe = 15;
    public int danoMeteoro = 25;
    public float velocidadOrbe = 3.5f;
    public Material materialOrbe;
    public Material materialAviso;
    public Material materialMeteoro;

    [Header("Sonidos (opcionales)")]
    public AudioClip sonidoDisparo;
    public AudioClip sonidoDolor;
    public AudioClip sonidoColapso;

    public bool Activa { get; private set; }
    public int Fase { get; private set; }
    public Vector3 PuntoImpacto => nucleo != null ? nucleo.position : transform.position;

    private Transform jugador;
    private readonly List<Transform> piezas = new List<Transform>();
    private readonly List<Vector3> basePiezas = new List<Vector3>();
    private readonly List<Transform> segmentos = new List<Transform>();
    private Vector3 escalaNucleo;
    private Vector3 escalaOjo;
    private float aperturaOjo = 0.08f;
    private float temblor;
    private float relojOrbe;
    private float relojMeteoro;
    private bool colapsando;

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;

        if (nucleo != null) escalaNucleo = nucleo.localScale;
        if (ojo != null) escalaOjo = ojo.localScale;

        if (fragmentos != null)
            foreach (Transform f in fragmentos) { piezas.Add(f); basePiezas.Add(f.localPosition); }

        if (tentaculos != null)
            foreach (var t in tentaculos.GetComponentsInChildren<Transform>())
                if (t.name.StartsWith("Seg")) segmentos.Add(t);
    }

    private void Update()
    {
        Animar();
        if (!Activa || jugador == null || PlayerControlLock.IsLocked) return;

        float rapidez = 1f + Fase * 0.35f;
        relojOrbe += Time.deltaTime * rapidez;
        relojMeteoro += Time.deltaTime * rapidez;

        if (relojOrbe >= intervaloOrbe) { relojOrbe = 0f; LanzarOrbe(); }
        if (relojMeteoro >= intervaloMeteoro) { relojMeteoro = 0f; LanzarMeteoro(); }
    }

    // ---------- Animación "sin forma" ----------

    private void Animar()
    {
        float t = Time.time;
        float agitacion = Activa ? 1f + Fase * 0.4f : 0.5f;

        if (nucleo != null)
        {
            float latido = 1f + Mathf.Sin(t * 2.2f * agitacion) * 0.06f;
            Vector3 deform = new Vector3(
                1f + (Mathf.PerlinNoise(t * 0.7f, 0f) - 0.5f) * 0.25f,
                1f + (Mathf.PerlinNoise(0f, t * 0.7f) - 0.5f) * 0.25f,
                1f + (Mathf.PerlinNoise(t * 0.7f, 5f) - 0.5f) * 0.25f);
            nucleo.localScale = Vector3.Scale(escalaNucleo * latido, deform);
            nucleo.localPosition = Random.insideUnitSphere * temblor;
        }

        if (ojo != null)
        {
            ojo.localScale = new Vector3(escalaOjo.x, escalaOjo.y * aperturaOjo, escalaOjo.z);
            if (jugador != null && aperturaOjo > 0.3f)
            {
                Vector3 d = jugador.position - ojo.position;
                if (d.sqrMagnitude > 0.01f)
                    ojo.rotation = Quaternion.Slerp(ojo.rotation, Quaternion.LookRotation(d), 3f * Time.deltaTime);
            }
        }

        if (anillos != null)
            for (int i = 0; i < anillos.Length; i++)
                if (anillos[i] != null)
                    anillos[i].Rotate(Vector3.up, (25f + i * 15f) * agitacion * Time.deltaTime * (i % 2 == 0 ? 1f : -1f), Space.Self);

        for (int i = 0; i < piezas.Count; i++)
        {
            if (piezas[i] == null) continue;
            float n = Mathf.PerlinNoise(i * 3.1f, t * 0.5f * agitacion);
            piezas[i].localPosition = basePiezas[i] * (0.8f + n * 0.5f) + Random.insideUnitSphere * temblor * 0.5f;
            piezas[i].Rotate(new Vector3(1f, 0.6f, 0.3f), 40f * agitacion * Time.deltaTime, Space.Self);
        }

        for (int i = 0; i < segmentos.Count; i++)
        {
            float f = t * 1.3f * agitacion + i * 0.55f;
            segmentos[i].localRotation = Quaternion.Euler(Mathf.Sin(f) * 14f, 0f, Mathf.Cos(f * 0.8f) * 14f);
        }
    }

    // ---------- Control desde el Director ----------

    public IEnumerator Despertar()
    {
        float t = 0f;
        while (t < 1.5f)
        {
            t += Time.deltaTime;
            aperturaOjo = Mathf.Lerp(0.08f, 1f, t / 1.5f);
            temblor = 0.25f * (1f - t / 1.5f);
            yield return null;
        }
        aperturaOjo = 1f;
        temblor = 0f;
    }

    public void Activar()
    {
        Activa = true;
        relojOrbe = intervaloOrbe * 0.5f;
        relojMeteoro = 0f;
    }

    public void RecibirSello()
    {
        Fase++;
        if (sonidoDolor != null) AudioSource.PlayClipAtPoint(sonidoDolor, PuntoImpacto, 1f);
        StartCoroutine(Sacudida(0.8f, 0.6f));
    }

    public void Desactivar()
    {
        Activa = false;
        foreach (var o in FindObjectsOfType<P5_ProyectilVacio>()) Destroy(o.gameObject);
        foreach (var m in FindObjectsOfType<P5_Meteoro>()) Destroy(m.gameObject);
    }

    public IEnumerator Colapsar(float duracion)
    {
        if (colapsando) yield break;
        colapsando = true;
        Desactivar();
        if (sonidoColapso != null) AudioSource.PlayClipAtPoint(sonidoColapso, PuntoImpacto, 1f);

        Vector3 escalaInicial = transform.localScale;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = t / duracion;
            temblor = Mathf.Lerp(0.2f, 1.2f, k);
            aperturaOjo = Mathf.Lerp(1f, 0.05f, k);
            transform.localScale = escalaInicial * Mathf.Lerp(1f, 0.05f, k * k);
            yield return null;
        }
        gameObject.SetActive(false);
    }

    private IEnumerator Sacudida(float fuerza, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            temblor = fuerza * (1f - t / duracion);
            yield return null;
        }
        temblor = 0f;
    }

    // ---------- Ataques ----------

    private void LanzarOrbe()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "OrbeDelVacio";
        Destroy(go.GetComponent<Collider>());
        go.transform.position = PuntoImpacto + (jugador.position - PuntoImpacto).normalized * 2.5f;
        go.transform.localScale = Vector3.one * 0.7f;
        if (materialOrbe != null) go.GetComponent<Renderer>().sharedMaterial = materialOrbe;

        var luz = go.AddComponent<Light>();
        luz.color = new Color(0.7f, 0.3f, 1f);
        luz.range = 5f;
        luz.intensity = 2f;

        var orbe = go.AddComponent<P5_ProyectilVacio>();
        orbe.objetivo = jugador;
        orbe.velocidad = velocidadOrbe + Fase * 0.5f;
        orbe.dano = danoOrbe;

        if (sonidoDisparo != null) AudioSource.PlayClipAtPoint(sonidoDisparo, PuntoImpacto, 0.7f);
    }

    private void LanzarMeteoro()
    {
        Vector3 suelo = jugador.position + Vector3.down;
        if (Physics.Raycast(jugador.position, Vector3.down, out RaycastHit hit, 6f, ~0, QueryTriggerInteraction.Ignore))
            suelo = hit.point;

        var go = new GameObject("Meteoro");
        go.transform.position = suelo;
        var m = go.AddComponent<P5_Meteoro>();
        m.dano = danoMeteoro;
        m.materialAviso = materialAviso;
        m.materialRoca = materialMeteoro;
        m.espera = Mathf.Max(0.8f, 1.4f - Fase * 0.15f);
    }
}
