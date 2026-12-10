using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class JugadorFPS : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCaminar = 6f;
    public float velocidadCorrer = 13f;
    public float gravedad = -15f;
    public bool puedeCaminar = true;

    [Header("Cámara")]
    public Transform camaraJugador;
    public float sensibilidadMouse = 2f;

    private CharacterController controller;
    private float velocidadY;
    private float rotacionX = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -85f, 85f);

        if (camaraJugador != null)
        {
            camaraJugador.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
        }
        transform.Rotate(Vector3.up * mouseX);

        if (!puedeCaminar || !controller.enabled) return;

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
}
