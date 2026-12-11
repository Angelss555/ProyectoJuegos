using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class JugadorFPS : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCaminar = 6f;
    public float velocidadCorrer = 13f;
    public float gravedad = -15f;
    public bool puedeCaminar = true;

    [Header("Cámara y Sacudida")]
    public Transform camaraJugador;
    public float sensibilidadMouse = 2f;
    private float tiempoSacudida = 0f;
    private float fuerzaSacudida = 0f;
    private Vector3 posInicialCamara;

    [Header("Embestida (Knockback)")]
    public float friccionKnockback = 8f;
    private Vector3 knockbackVelocity;

    private CharacterController controller;
    private float velocidadY;
    private float rotacionX = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (camaraJugador != null) posInicialCamara = camaraJugador.localPosition;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        ProcesarCamaraYSacudida();

        if (!controller.enabled) return;

        // 1. Procesar retroceso por golpe (Knockback)
        if (knockbackVelocity.sqrMagnitude > 0.001f)
        {
            controller.Move(knockbackVelocity * Time.deltaTime);
            knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, friccionKnockback * Time.deltaTime);
        }
        else
        {
            knockbackVelocity = Vector3.zero;
        }

        if (!puedeCaminar) return;

        // 2. Movimiento normal del jugador
        float moverX = Input.GetAxis("Horizontal");
        float moverZ = Input.GetAxis("Vertical");
        float velocidadActual = Input.GetKey(KeyCode.LeftShift) ? velocidadCorrer : velocidadCaminar;

        Vector3 movimiento = (transform.right * moverX + transform.forward * moverZ) * velocidadActual;

        if (controller.isGrounded && velocidadY < 0)
        {
            velocidadY = -2f;
        }
        velocidadY += gravedad * Time.deltaTime;
        movimiento.y = velocidadY;

        controller.Move(movimiento * Time.deltaTime);
    }

    void ProcesarCamaraYSacudida()
    {
        if (!puedeCaminar && rotacionX >= 65f) return; // Bloquea giro si está desmayado en el piso

        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -85f, 85f);

        if (camaraJugador != null)
        {
            camaraJugador.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);

            if (tiempoSacudida > 0f)
            {
                camaraJugador.localPosition = posInicialCamara + Random.insideUnitSphere * fuerzaSacudida;
                tiempoSacudida -= Time.deltaTime;
            }
            else
            {
                camaraJugador.localPosition = posInicialCamara;
            }
        }
        transform.Rotate(Vector3.up * mouseX);
    }

    public void AplicarEmbestida(Vector3 direccion, float fuerza, float duracionShake = 0.25f)
    {
        direccion.y = 0.1f;
        knockbackVelocity = direccion.normalized * fuerza;
        tiempoSacudida = duracionShake;
        fuerzaSacudida = 0.18f;
    }

    public void SimularDesmayoSuelo()
    {
        puedeCaminar = false;
        rotacionX = 70f;
        if (camaraJugador != null)
        {
            camaraJugador.localRotation = Quaternion.Euler(70f, 0f, 15f);
        }
    }
}
