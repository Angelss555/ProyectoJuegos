using UnityEngine;

/// <summary>Persona 5 — Al entrar a la arena empieza el enfrentamiento final.</summary>
[RequireComponent(typeof(Collider))]
public class P5_TriggerArena : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (P5_DirectorDimension.Instancia != null) P5_DirectorDimension.Instancia.IniciarJefe();
    }
}
