using UnityEngine;

/// <summary>
/// Persona 5 — Hace daño al jugador mientras toca el trigger
/// (barras giratorias, grietas de energía, etc.).
/// El CharacterController sí dispara OnTrigger, por eso no hace falta otro script en el jugador.
/// </summary>
[RequireComponent(typeof(Collider))]
public class P5_Peligro : MonoBehaviour
{
    public int dano = 20;
    public float empuje = 9f;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other) { Danar(other); }
    private void OnTriggerStay(Collider other) { Danar(other); }

    private void Danar(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var vida = other.GetComponent<P5_VidaJugador>();
        if (vida != null) vida.Recibir(dano, transform.position, empuje);
    }
}
