using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SonidoPasosJugador : MonoBehaviour
{
    public AudioSource audioPasos;
    public PlayerMovement playerMovement;
    public float velocidadPitchNormal = 1.0f;
    public float velocidadPitchCorrer = 1.4f;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (playerMovement == null) playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (audioPasos == null) return;

        // Si el jugador está bloqueado (en cinemática o durmiendo), detiene los pasos
        if (playerMovement != null && !playerMovement.enabled)
        {
            if (audioPasos.isPlaying) audioPasos.Stop();
            return;
        }

        float moverX = Input.GetAxis("Horizontal");
        float moverZ = Input.GetAxis("Vertical");
        bool seEstaMoviendo = controller.isGrounded && (Mathf.Abs(moverX) > 0.1f || Mathf.Abs(moverZ) > 0.1f);

        if (seEstaMoviendo)
        {
            if (!audioPasos.isPlaying) audioPasos.Play();
            audioPasos.pitch = Input.GetKey(KeyCode.LeftShift) ? velocidadPitchCorrer : velocidadPitchNormal;
        }
        else
        {
            if (audioPasos.isPlaying) audioPasos.Stop();
        }
    }
}
