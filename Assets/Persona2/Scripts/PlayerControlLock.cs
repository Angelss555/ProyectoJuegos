using UnityEngine;

/// <summary>
/// Bloquea/desbloquea el control del jugador (movimiento y cámara) durante
/// cinemáticas, y lo teletransporta sin que el CharacterController lo devuelva.
/// </summary>
public static class PlayerControlLock
{
    // Scripts del jugador que se apagan durante la cinemática
    private static readonly string[] ControlScripts =
    {
        "PlayerMovement", "MouseLook", "HeadBob", "PlayerCrouchCamera"
    };

    public static bool IsLocked { get; private set; }

    public static void SetLocked(GameObject player, bool locked)
    {
        if (player == null) return;
        IsLocked = locked;

        foreach (var mb in player.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue;
            if (System.Array.IndexOf(ControlScripts, mb.GetType().Name) >= 0)
                mb.enabled = !locked;
        }
    }

    public static void Teleport(GameObject player, Transform target)
    {
        if (player == null || target == null) return;

        var cc = player.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        player.transform.SetPositionAndRotation(
            target.position,
            Quaternion.Euler(0f, target.eulerAngles.y, 0f));

        if (cc) cc.enabled = true;
    }
}
