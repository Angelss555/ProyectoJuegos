using System.Collections;
using UnityEngine;

/// <summary>
/// Cinemática: el protagonista descubre la cueva.
/// Va en un objeto con un Collider "Is Trigger" frente a la entrada de la cueva.
/// Al entrar el jugador: barras de cine, la cámara recorre las tomas (con subtítulos),
/// fundido a negro y el jugador aparece dentro de la cueva (teleportTarget).
/// </summary>
[RequireComponent(typeof(Collider))]
public class CaveDiscoveryCutscene : MonoBehaviour
{
    [System.Serializable]
    public class Shot
    {
        [Tooltip("Dónde empieza la cámara")]
        public Transform from;
        [Tooltip("Dónde termina la cámara (puede ser igual a 'from' para toma fija)")]
        public Transform to;
        [Tooltip("Hacia dónde mira la cámara. Vacío = usa la rotación de from/to")]
        public Transform lookAt;
        public float duration = 3f;
        [TextArea] public string subtitle;
    }

    [Header("Tomas de cámara (en orden)")]
    public Shot[] shots;

    [Header("Al terminar")]
    [Tooltip("Punto dentro de la cueva donde aparece el jugador. Vacío = se queda donde está")]
    public Transform teleportTarget;
    [Tooltip("Opcional: en vez de teletransportar, cargar esta escena (ej. CUEVA)")]
    public string loadSceneInstead = "";
    [TextArea] public string messageAfter = "Explora la cueva...";

    [Header("Ajustes")]
    public bool playOnce = true;
    public float fadeTime = 1f;
    public AudioClip discoverySound;
    [Range(0f, 1f)] public float soundVolume = 0.8f;

    private bool played;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (played && playOnce) return;
        if (PlayerControlLock.IsLocked) return;

        played = true;
        StartCoroutine(Play(other.gameObject));
    }

    private IEnumerator Play(GameObject player)
    {
        var fader = ScreenFader.Instance;
        Camera playerCam = player.GetComponentInChildren<Camera>();

        PlayerControlLock.SetLocked(player, true);

        // Cámara de la cinemática (copia los ajustes de la del jugador)
        var camGO = new GameObject("CamaraCinematica");
        var cineCam = camGO.AddComponent<Camera>();
        if (playerCam != null)
        {
            cineCam.CopyFrom(playerCam);
            camGO.transform.SetPositionAndRotation(playerCam.transform.position, playerCam.transform.rotation);
            playerCam.enabled = false;
        }

        if (discoverySound != null)
            AudioSource.PlayClipAtPoint(discoverySound, transform.position, soundVolume);

        yield return fader.Letterbox(true, 0.6f);

        if (shots != null)
        {
            foreach (var shot in shots)
            {
                if (shot == null || shot.from == null) continue;
                yield return PlayShot(camGO.transform, shot, fader);
            }
        }

        fader.SetSubtitle("");

        if (!string.IsNullOrEmpty(loadSceneInstead))
        {
            // Pasar a otra escena (el fader sobrevive y hace el fundido)
            fader.LoadSceneWithFade(loadSceneInstead, fadeTime);
            yield break;
        }

        yield return fader.FadeTo(1f, fadeTime);

        if (teleportTarget != null) PlayerControlLock.Teleport(player, teleportTarget);

        Destroy(camGO);
        if (playerCam != null) playerCam.enabled = true;

        yield return fader.Letterbox(false, 0.01f);
        yield return new WaitForSeconds(0.3f);
        yield return fader.FadeTo(0f, fadeTime);

        PlayerControlLock.SetLocked(player, false);

        if (!string.IsNullOrEmpty(messageAfter))
        {
            fader.SetSubtitle(messageAfter);
            yield return new WaitForSeconds(3f);
            fader.SetSubtitle("");
        }
    }

    private IEnumerator PlayShot(Transform cam, Shot shot, ScreenFader fader)
    {
        fader.SetSubtitle(shot.subtitle);
        Transform end = shot.to != null ? shot.to : shot.from;
        float t = 0f;
        float dur = Mathf.Max(0.1f, shot.duration);

        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / dur);
            Vector3 pos = Vector3.Lerp(shot.from.position, end.position, k);
            cam.position = pos;

            if (shot.lookAt != null)
            {
                Vector3 dir = shot.lookAt.position - pos;
                if (dir.sqrMagnitude > 0.001f) cam.rotation = Quaternion.LookRotation(dir);
            }
            else
            {
                cam.rotation = Quaternion.Slerp(shot.from.rotation, end.rotation, k);
            }
            yield return null;
        }
    }

    private void OnDrawGizmos()
    {
        if (shots == null) return;
        Gizmos.color = Color.cyan;
        foreach (var s in shots)
        {
            if (s == null || s.from == null) continue;
            Gizmos.DrawWireSphere(s.from.position, 0.3f);
            if (s.to != null)
            {
                Gizmos.DrawWireSphere(s.to.position, 0.3f);
                Gizmos.DrawLine(s.from.position, s.to.position);
            }
            if (s.lookAt != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(s.to != null ? s.to.position : s.from.position, s.lookAt.position);
                Gizmos.color = Color.cyan;
            }
        }
        if (teleportTarget != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(teleportTarget.position, new Vector3(0.8f, 2f, 0.8f));
        }
    }
}
