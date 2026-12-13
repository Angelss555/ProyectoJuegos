using UnityEngine;

/// <summary>Persona 5 — Orbe que persigue al jugador (lo crea la entidad).</summary>
public class P5_ProyectilVacio : MonoBehaviour
{
    public Transform objetivo;
    public float velocidad = 3.5f;
    [Tooltip("Qué tan rápido corrige el rumbo (radianes por segundo)")]
    public float giro = 0f;
    public float duracion = 10f;
    public int dano = 15;

    private Vector3 direccion;

    private void Start()
    {
        if (objetivo != null) direccion = (Centro() - transform.position).normalized;
        Destroy(gameObject, duracion);
    }

    private Vector3 Centro()
    {
        return objetivo.position + Vector3.up * 0.3f;
    }

    private void Update()
    {
        if (objetivo == null) { Destroy(gameObject); return; }
        if (PlayerControlLock.IsLocked) return;

        Vector3 hacia = Centro() - transform.position;
        direccion = Vector3.RotateTowards(direccion, hacia.normalized, giro * Time.deltaTime, 0f);
        transform.position += direccion * velocidad * Time.deltaTime;

        if (hacia.magnitude < 1f)
        {
            var v = objetivo.GetComponent<P5_VidaJugador>();
            if (v != null) v.Recibir(dano, transform.position, 7f);
            Destroy(gameObject);
        }
    }
}
