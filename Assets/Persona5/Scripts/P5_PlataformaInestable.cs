using System.Collections;
using UnityEngine;

/// <summary>
/// Persona 5 — Baldosa que tiembla y cae poco después de pisarla; luego vuelve a su lugar.
/// Necesita en el mismo objeto: un BoxCollider sólido y un BoxCollider "Is Trigger" encima
/// (el constructor de la escena ya los crea).
/// </summary>
public class P5_PlataformaInestable : MonoBehaviour
{
    public float tiempoTemblor = 0.7f;
    public float tiempoCaida = 1.2f;
    public float tiempoRegreso = 3f;
    public float distanciaCaida = 30f;
    public AudioClip sonidoCrujido;

    private Vector3 inicio;
    private bool activa;
    private Collider[] colliders;
    private Renderer[] renders;

    private void Awake()
    {
        inicio = transform.position;
        colliders = GetComponents<Collider>();
        renders = GetComponentsInChildren<Renderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activa || !other.CompareTag("Player")) return;
        StartCoroutine(Caer());
    }

    private IEnumerator Caer()
    {
        activa = true;
        if (sonidoCrujido != null) AudioSource.PlayClipAtPoint(sonidoCrujido, transform.position, 0.7f);

        float t = 0f;
        while (t < tiempoTemblor)
        {
            t += Time.deltaTime;
            transform.position = inicio + Random.insideUnitSphere * 0.06f;
            yield return null;
        }

        t = 0f;
        foreach (var c in colliders) c.enabled = false;
        while (t < tiempoCaida)
        {
            t += Time.deltaTime;
            float k = t / tiempoCaida;
            transform.position = inicio + Vector3.down * (k * k * distanciaCaida);
            yield return null;
        }

        foreach (var r in renders) r.enabled = false;
        yield return new WaitForSeconds(tiempoRegreso);

        transform.position = inicio;
        foreach (var r in renders) r.enabled = true;
        foreach (var c in colliders) c.enabled = true;
        activa = false;
    }
}
