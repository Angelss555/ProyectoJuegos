using System.Collections;
using UnityEngine;

/// <summary>
/// Persona 5 — Ataque de la entidad: marca un círculo rojo en el suelo
/// y después cae una roca. Si el jugador sigue dentro del círculo, recibe daño.
/// </summary>
public class P5_Meteoro : MonoBehaviour
{
    public int dano = 25;
    public float radio = 2.6f;
    public float espera = 1.4f;
    public float altura = 22f;
    public float tiempoCaida = 0.35f;
    public Material materialAviso;
    public Material materialRoca;

    private IEnumerator Start()
    {
        var aviso = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        aviso.name = "Aviso";
        Destroy(aviso.GetComponent<Collider>());
        aviso.transform.SetParent(transform, false);
        aviso.transform.localPosition = Vector3.up * 0.03f;
        if (materialAviso != null) aviso.GetComponent<Renderer>().sharedMaterial = materialAviso;

        float t = 0f;
        while (t < espera)
        {
            t += Time.deltaTime;
            float d = radio * 2f * Mathf.Lerp(0.3f, 1f, t / espera);
            aviso.transform.localScale = new Vector3(d, 0.01f, d);
            yield return null;
        }

        var roca = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roca.name = "Roca";
        Destroy(roca.GetComponent<Collider>());
        roca.transform.SetParent(transform, false);
        roca.transform.localScale = Vector3.one * 1.6f;
        roca.transform.rotation = Random.rotation;
        if (materialRoca != null) roca.GetComponent<Renderer>().sharedMaterial = materialRoca;

        t = 0f;
        while (t < tiempoCaida)
        {
            t += Time.deltaTime;
            float k = t / tiempoCaida;
            roca.transform.localPosition = Vector3.up * Mathf.Lerp(altura, 0.8f, k * k);
            yield return null;
        }

        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            Vector3 d = p.transform.position - transform.position;
            d.y = 0f;
            float dy = Mathf.Abs(p.transform.position.y - transform.position.y);
            if (d.magnitude <= radio && dy < 3f)
            {
                var vida = p.GetComponent<P5_VidaJugador>();
                if (vida != null) vida.Recibir(dano, transform.position, 10f);
            }
        }

        var luz = new GameObject("Impacto").AddComponent<Light>();
        luz.transform.SetParent(transform, false);
        luz.transform.localPosition = Vector3.up;
        luz.color = new Color(1f, 0.3f, 0.6f);
        luz.range = 8f;
        luz.intensity = 5f;

        Destroy(aviso);
        t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            luz.intensity = Mathf.Lerp(5f, 0f, t / 0.6f);
            roca.transform.localScale = Vector3.one * Mathf.Lerp(1.6f, 0f, t / 0.6f);
            yield return null;
        }
        Destroy(gameObject);
    }
}
