using System.Collections;
using UnityEngine;

/// <summary>
/// Teleporter hacia la escena de Backrooms.
/// Va en un objeto con un Collider "Is Trigger". Al entrar el jugador hace
/// fundido a negro y carga la escena. La escena debe estar en File > Build Settings.
/// </summary>
[RequireComponent(typeof(Collider))]
public class BackroomsPortal : MonoBehaviour
{
    [Header("Escena destino (nombre exacto, sin .unity)")]
    public string sceneName = "BACKROOMS";
    public float fadeTime = 1.5f;

    [Header("Requisito opcional")]
    [Tooltip("Puntaje mínimo para usar el portal (0 = sin requisito)")]
    public int requiredScore = 0;

    [Header("Efectos (opcionales)")]
    public Light glowLight;
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.6f;
    public Transform spinObject;
    public float spinSpeed = 30f;
    public AudioClip enterSound;
    [TextArea] public string enterMessage = "...";

    private float baseIntensity;
    private bool used;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        if (glowLight != null) baseIntensity = glowLight.intensity;
    }

    private void Update()
    {
        if (glowLight != null)
            glowLight.intensity = baseIntensity * (1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount);
        if (spinObject != null)
            spinObject.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used || !other.CompareTag("Player")) return;

        if (requiredScore > 0)
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
            if (score < requiredScore)
            {
                InteractionPrompt.Show($"Algo bloquea el paso... ({score}/{requiredScore})");
                return;
            }
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"[BackroomsPortal] La escena '{sceneName}' no existe o no está en File > Build Settings.");
            StartCoroutine(ShowMessage($"(Falta agregar la escena '{sceneName}' en Build Settings)"));
            return;
        }

        used = true;
        PlayerControlLock.SetLocked(other.gameObject, true);
        if (enterSound != null) AudioSource.PlayClipAtPoint(enterSound, transform.position);
        ScreenFader.Instance.SetSubtitle(enterMessage);
        ScreenFader.Instance.LoadSceneWithFade(sceneName, fadeTime);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) InteractionPrompt.Hide();
    }

    private IEnumerator ShowMessage(string msg)
    {
        ScreenFader.Instance.SetSubtitle(msg);
        yield return new WaitForSeconds(3f);
        ScreenFader.Instance.SetSubtitle("");
    }
}
