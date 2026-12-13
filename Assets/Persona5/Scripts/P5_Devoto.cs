using UnityEngine;

/// <summary>
/// Persona 5 — "El Devoto" (GDD, sección 3.2): antiguo miembro de la secta que flota
/// entre los puntos de patrulla. Si el jugador se acerca, lo persigue; si se aleja
/// demasiado de su zona, vuelve. Hace daño al tocar. No necesita NavMesh porque flota.
/// </summary>
public class P5_Devoto : MonoBehaviour
{
    [Header("Patrulla")]
    public Transform[] puntosPatrulla;
    public float velocidadPatrulla = 2f;

    [Header("Persecución")]
    public float velocidadPersecucion = 3.6f;
    public float radioDeteccion = 9f;
    [Tooltip("Distancia máxima desde su zona antes de rendirse")]
    public float radioZona = 14f;
    public float alturaFlote = 0.3f;

    [Header("Ataque")]
    public int dano = 15;
    public float distanciaGolpe = 1.3f;

    [Header("Sonido (opcional, en loop cuando persigue)")]
    public AudioSource susurro;

    private Transform jugador;
    private P5_VidaJugador vida;
    private Vector3 centroZona;
    private int indice;

    private void Start()
    {
        centroZona = transform.position;
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            jugador = p.transform;
            vida = p.GetComponent<P5_VidaJugador>();
        }
    }

    private void Update()
    {
        if (jugador == null) return;
        bool bloqueado = PlayerControlLock.IsLocked;

        Vector3 aJugador = jugador.position - transform.position;
        bool jugadorEnZona = Vector3.Distance(jugador.position, centroZona) < radioZona;
        bool persigue = !bloqueado && jugadorEnZona && aJugador.magnitude < radioDeteccion;

        Vector3 destino;
        float vel;
        if (persigue)
        {
            destino = jugador.position + Vector3.up * alturaFlote;
            vel = velocidadPersecucion;
        }
        else if (puntosPatrulla != null && puntosPatrulla.Length > 0)
        {
            destino = puntosPatrulla[indice].position;
            vel = velocidadPatrulla;
            if (Vector3.Distance(transform.position, destino) < 0.4f)
                indice = (indice + 1) % puntosPatrulla.Length;
        }
        else
        {
            destino = centroZona;
            vel = velocidadPatrulla;
        }

        transform.position = Vector3.MoveTowards(transform.position, destino, vel * Time.deltaTime);

        Vector3 mirar = destino - transform.position;
        mirar.y = 0f;
        if (mirar.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(mirar), 5f * Time.deltaTime);

        if (susurro != null)
        {
            if (persigue && !susurro.isPlaying) susurro.Play();
            else if (!persigue && susurro.isPlaying) susurro.Stop();
        }

        if (!bloqueado && vida != null && aJugador.magnitude < distanciaGolpe)
            vida.Recibir(dano, transform.position, 10f);
    }

    /// <summary>Se llama cuando el jugador toma la gema: deja de atacar y se desvanece.</summary>
    public void Desvanecer()
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(RutinaDesvanecer());
    }

    private System.Collections.IEnumerator RutinaDesvanecer()
    {
        vida = null;            // ya no hace daño
        jugador = null;         // ya no persigue
        if (susurro != null) susurro.Stop();

        Vector3 escala = transform.localScale;
        float t = 0f;
        while (t < 1.2f)
        {
            t += Time.deltaTime;
            float k = t / 1.2f;
            transform.localScale = escala * (1f - k);
            transform.position += Vector3.up * Time.deltaTime * 1.5f;
            transform.Rotate(Vector3.up, 540f * Time.deltaTime, Space.World);
            yield return null;
        }
        gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Application.isPlaying ? centroZona : transform.position, radioZona);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}
