using UnityEngine;

/// <summary>
/// Persona 5 — Recurso del GDD ("agua de almendras"): al acercarse, el jugador lo toma
/// automáticamente y recupera vida. Desaparece después de usarse.
/// </summary>
public class P5_AguaAlmendras : MonoBehaviour
{
    public int curacion = 40;
    public float distancia = 1.6f;
    public AudioClip sonido;

    private Transform jugador;

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
        if (jugador == null || Vector3.Distance(jugador.position, transform.position) > distancia) return;

        var vida = jugador.GetComponent<P5_VidaJugador>();
        if (vida == null || vida.Vida >= vida.vidaMaxima) return;

        vida.Curar(curacion);
        if (sonido != null) AudioSource.PlayClipAtPoint(sonido, transform.position, 0.8f);
        gameObject.SetActive(false);
    }
}
