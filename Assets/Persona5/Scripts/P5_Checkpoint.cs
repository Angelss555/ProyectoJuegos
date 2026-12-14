using UnityEngine;

/// <summary>
/// Persona 5 — Punto de control. Al pasar por el trigger, el jugador
/// reaparece aquí si cae al vacío o se queda sin vida.
/// </summary>
[RequireComponent(typeof(Collider))]
public class P5_Checkpoint : MonoBehaviour
{
    [Tooltip("Dónde reaparece el jugador. Vacío = este mismo objeto")]
    public Transform puntoReaparicion;
    public bool avisar = true;

    private bool usado;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var vida = other.GetComponent<P5_VidaJugador>();
        if (vida == null) return;

        vida.FijarCheckpoint(puntoReaparicion != null ? puntoReaparicion : transform);
        if (!usado && avisar) StartCoroutine(Aviso());
        usado = true;
    }

    private System.Collections.IEnumerator Aviso()
    {
        if (PlayerControlLock.IsLocked) yield break;
        ScreenFader.Instance.SetSubtitle("<size=70%>[ Punto de control ]</size>");
        yield return new WaitForSeconds(1.8f);
        if (!PlayerControlLock.IsLocked) ScreenFader.Instance.SetSubtitle("");
    }
}
