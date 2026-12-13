using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Persona 5 — Vida del jugador dentro de la dimensión.
/// Recibe daño de peligros y enemigos, aplica un pequeño empuje y,
/// si cae al vacío o se queda sin vida, reaparece en el último punto de control.
/// Va en el objeto "Player" (el que tiene CharacterController).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class P5_VidaJugador : MonoBehaviour
{
    public static P5_VidaJugador Instancia { get; private set; }

    /// <summary>Se dispara cada vez que el jugador recibe daño (lo usan los pilares).</summary>
    public static event Action AlRecibirGolpe;

    [Header("Vida")]
    public int vidaMaxima = 100;
    [Tooltip("Segundos sin recibir daño después de un golpe")]
    public float invulnerabilidad = 0.8f;

    [Header("Caída al vacío")]
    [Tooltip("Si el jugador baja de esta altura, cayó al vacío")]
    public float alturaMinima = -25f;
    public int danoPorCaida = 20;

    [Header("Interfaz UI (igual que en BACKROOMS)")]
    public Slider barraVidaUI;
    public TMP_Text textoVidaUI;

    [Header("Sonidos (opcionales)")]
    public AudioClip sonidoDano;
    public AudioClip sonidoCaida;

    public int Vida { get; private set; }
    public bool Reapareciendo { get; private set; }

    private CharacterController cc;
    private Vector3 puntoReaparicion;
    private float yawReaparicion;
    private float ultimoGolpe = -99f;
    private Vector3 empuje;

    private void Awake()
    {
        Instancia = this;
        cc = GetComponent<CharacterController>();
        Vida = vidaMaxima;
        puntoReaparicion = transform.position;
        yawReaparicion = transform.eulerAngles.y;
    }

    private void Start()
    {
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (barraVidaUI != null) barraVidaUI.value = (float)Vida / vidaMaxima;
        if (textoVidaUI != null) textoVidaUI.text = "Vida: " + Vida + "/" + vidaMaxima;
    }

    private void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    private void Update()
    {
        if (empuje.sqrMagnitude > 0.01f && cc.enabled)
        {
            cc.Move(empuje * Time.deltaTime);
            empuje = Vector3.Lerp(empuje, Vector3.zero, 6f * Time.deltaTime);
        }

        if (!Reapareciendo && transform.position.y < alturaMinima)
            CaerAlVacio();
    }

    public void FijarCheckpoint(Transform punto)
    {
        if (punto == null) return;
        puntoReaparicion = punto.position;
        yawReaparicion = punto.eulerAngles.y;
    }

    public void Recibir(int dano, Vector3 origen, float fuerzaEmpuje = 6f)
    {
        if (Reapareciendo || PlayerControlLock.IsLocked || dano <= 0) return;
        if (Time.time - ultimoGolpe < invulnerabilidad) return;

        ultimoGolpe = Time.time;
        Vida = Mathf.Max(Vida - dano, 0);

        Vector3 dir = transform.position - origen;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) empuje = dir.normalized * fuerzaEmpuje;

        if (sonidoDano != null) AudioSource.PlayClipAtPoint(sonidoDano, transform.position, 0.8f);
        ActualizarUI();
        P5_HUD.Golpe();
        AlRecibirGolpe?.Invoke();

        if (Vida == 0) StartCoroutine(Reaparecer(true));
    }

    public void Curar(int cantidad)
    {
        Vida = Mathf.Min(Vida + cantidad, vidaMaxima);
        ActualizarUI();
    }

    public void CaerAlVacio()
    {
        if (Reapareciendo) return;
        Vida = Mathf.Max(Vida - danoPorCaida, 0);
        ActualizarUI();
        if (sonidoCaida != null) AudioSource.PlayClipAtPoint(sonidoCaida, transform.position, 0.8f);
        StartCoroutine(Reaparecer(Vida == 0));
    }

    private IEnumerator Reaparecer(bool murio)
    {
        Reapareciendo = true;
        PlayerControlLock.SetLocked(gameObject, true);

        var fader = ScreenFader.Instance;
        fader.SetSubtitle(murio ? "El vacío casi te consume..." : "");
        yield return fader.FadeTo(1f, 0.6f);

        cc.enabled = false;
        transform.SetPositionAndRotation(puntoReaparicion, Quaternion.Euler(0f, yawReaparicion, 0f));
        cc.enabled = true;
        empuje = Vector3.zero;

        if (murio) Vida = vidaMaxima;
        ActualizarUI();

        yield return new WaitForSeconds(murio ? 1.2f : 0.3f);
        fader.SetSubtitle("");
        yield return fader.FadeTo(0f, 0.6f);

        // Un segundo extra sin daño para no morir apenas reaparece
        ultimoGolpe = Time.time + 1f;
        PlayerControlLock.SetLocked(gameObject, false);
        Reapareciendo = false;
    }
}
