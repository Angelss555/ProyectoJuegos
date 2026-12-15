using UnityEngine;

public class MenuInicio : MonoBehaviour
{
    [Header("Interfaz y Control")]
    public GameObject panelMenuPrincipal; // Tu panel con botones Jugar / Salir
    public CinematicaInicioCampamento cinematicaInicio; // Tu gestor de cinemática
    public PlayerMovement playerMovement;

    void Start()
    {
        // 1. Muestra el menú y libera el cursor para poder hacer clic
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 2. Pausa al jugador y a la cinemática mientras el menú esté abierto
        if (playerMovement != null) playerMovement.enabled = false;
        if (cinematicaInicio != null) cinematicaInicio.enabled = false;
    }

    // Conecta este método al evento OnClick() de tu botón "Jugar"
    public void IniciarJuego()
    {
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(false);

        // Bloquea el cursor y arranca tu cinemática del campamento
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cinematicaInicio != null)
        {
            cinematicaInicio.enabled = true;
        }
        else if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }
    }

    // Conecta este método al evento OnClick() de tu botón "Salir"
    public void SalirDelJuego()
    {
        Application.Quit();
    }
}
