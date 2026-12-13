using UnityEngine;

/// <summary>
/// Persona 5 — Gema del Vacío. Gira y flota sobre el altar; con E el jugador la toma
/// y el Director dispara la cinemática que forma el puente hacia la entidad.
/// </summary>
public class P5_Gema : MonoBehaviour
{
    public float distanciaTomar = 2.6f;
    public float velocidadGiro = 70f;
    public AudioClip sonidoTomar;

    [Header("Mensaje al verla")]
    public float distanciaVer = 9f;
    [TextArea] public string mensajeAlVer = "Ahí está la última gema. Con ella puedo escapar.";
    public float duracionMensaje = 3.5f;

    private Transform jugador;
    private bool tomada;
    private bool vista;

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime, Space.World);
        if (tomada || jugador == null || PlayerControlLock.IsLocked) return;

        if (!vista && Vector3.Distance(jugador.position, transform.position) <= distanciaVer)
        {
            vista = true;
            StartCoroutine(Mensaje());
        }

        if (Vector3.Distance(jugador.position, transform.position) <= distanciaTomar)
        {
            P5_HUD.Prompt("E - Tomar la gema");
            if (Input.GetKeyDown(KeyCode.E)) Tomar();
        }
    }

    private System.Collections.IEnumerator Mensaje()
    {
        ScreenFader.Instance.SetSubtitle(mensajeAlVer);
        yield return new WaitForSeconds(duracionMensaje);
        if (!tomada) ScreenFader.Instance.SetSubtitle("");
    }

    private void Tomar()
    {
        tomada = true;
        if (sonidoTomar != null) AudioSource.PlayClipAtPoint(sonidoTomar, transform.position, 1f);
        if (P5_DirectorDimension.Instancia != null) P5_DirectorDimension.Instancia.GemaTomada();
        gameObject.SetActive(false);
    }
}
