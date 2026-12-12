using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class JugadorTemplo : MonoBehaviour
{
    [Header("Movimiento, Salto y Caída")]
    public float velocidadCaminar = 6f;
    public float velocidadCorrer = 12f;
    public float fuerzaSalto = 10f;
    public float gravedad = -30f;
    public bool puedeCaminar = false;

    [Header("Secuencia de Caída Inicial y Despertar")]
    public Image pantallaNegraUI;
    public float velocidadCaidaInicial = -18f;
    public float segundosInconsciente = 2.0f;
    public float duracionLevantarse = 2.0f;
    private bool enSecuenciaIntro = true;
    private bool yaTocoSueloIntro = false;

    [Header("Agacharse (Ctrl)")]
    public float alturaNormal = 2f;
    public float alturaAgachado = 1f;
    public float velocidadAgachado = 3.2f;
    public float suavizadoAgachado = 10f;
    private bool estaAgachado = false;

    [Header("Cámara")]
    public Transform camaraJugador;
    public float sensibilidadMouse = 2f;
    private float alturaCamaraNormal;
    private float alturaCamaraAgachado;

    [Header("Sonidos (Opcional)")]
    public AudioSource audioPasos;
    public AudioSource audioAterrizaje;
    public AudioClip sonidoCaerSuelo;
    public AudioClip sonidoSalto;

    private CharacterController controller;
    private float velocidadY;
    private float rotacionX = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        alturaNormal = controller.height;

        if (camaraJugador != null)
        {
            alturaCamaraNormal = camaraJugador.localPosition.y;
            alturaCamaraAgachado = alturaCamaraNormal * 0.45f;
        }

        if (pantallaNegraUI != null)
        {
            Color c = pantallaNegraUI.color;
            c.a = 0f;
            pantallaNegraUI.color = c;
        }

        velocidadY = velocidadCaidaInicial;
        puedeCaminar = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. Fase de caída libre inicial antes de impactar el suelo
        if (enSecuenciaIntro)
        {
            if (!yaTocoSueloIntro)
            {
                velocidadY += gravedad * Time.deltaTime;
                controller.Move(Vector3.up * velocidadY * Time.deltaTime);

                if (camaraJugador != null)
                {
                    camaraJugador.localRotation = Quaternion.Euler(35f, 0f, 0f);
                }

                // Detecta el contacto con el Terrain o suelo
                if (controller.isGrounded)
                {
                    yaTocoSueloIntro = true;
                    velocidadY = -2f;
                    StartCoroutine(SecuenciaCaerAcostadoYDespertar());
                }
            }
            return;
        }

        // 2. Controles normales una vez que se levanta
        ProcesarAgachado();
        ProcesarCamara();

        if (!controller.enabled || !puedeCaminar)
        {
            if (audioPasos != null && audioPasos.isPlaying) audioPasos.Stop();
            return;
        }

        float moverX = Input.GetAxis("Horizontal");
        float moverZ = Input.GetAxis("Vertical");

        float velocidadActual = velocidadCaminar;
        if (estaAgachado)
        {
            velocidadActual = velocidadAgachado;
        }
        else if (Input.GetKey(KeyCode.LeftShift))
        {
            velocidadActual = velocidadCorrer;
        }

        Vector3 movimiento = (transform.right * moverX + transform.forward * moverZ) * velocidadActual;

        if (controller.isGrounded && velocidadY < 0)
        {
            velocidadY = -2f;
        }

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space) && !estaAgachado)
        {
            velocidadY = fuerzaSalto;
            if (audioAterrizaje != null && sonidoSalto != null)
            {
                audioAterrizaje.PlayOneShot(sonidoSalto);
            }
        }

        velocidadY += gravedad * Time.deltaTime;
        movimiento.y = velocidadY;

        controller.Move(movimiento * Time.deltaTime);

        if (audioPasos != null)
        {
            bool caminando = controller.isGrounded && (Mathf.Abs(moverX) > 0.1f || Mathf.Abs(moverZ) > 0.1f);
            if (caminando)
            {
                if (!audioPasos.isPlaying) audioPasos.Play();
                if (estaAgachado) audioPasos.pitch = 0.75f;
                else if (Input.GetKey(KeyCode.LeftShift)) audioPasos.pitch = 1.4f;
                else audioPasos.pitch = 1.0f;
            }
            else if (audioPasos.isPlaying)
            {
                audioPasos.Stop();
            }
        }
    }

    IEnumerator SecuenciaCaerAcostadoYDespertar()
    {
        if (audioAterrizaje != null && sonidoCaerSuelo != null)
        {
            audioAterrizaje.PlayOneShot(sonidoCaerSuelo);
        }

        Vector3 posDePie = new Vector3(0f, alturaCamaraNormal, 0f);
        Quaternion rotImpacto = Quaternion.Euler(35f, 0f, 0f);

        // Posición acostado de lado en el piso (igual que el desmayo en Backrooms)
        Vector3 posAcostado = new Vector3(0f, 0.25f, 0f);
        Quaternion rotAcostado = Quaternion.Euler(70f, 0f, 40f);
        Quaternion rotDePie = Quaternion.identity;

        // PASO A: Toca el suelo y se desploma acostado mientras se oscurece (0.8 segundos)
        float duracionDesplome = 0.8f;
        float t = 0f;
        while (t < duracionDesplome)
        {
            t += Time.deltaTime;
            float progreso = t / duracionDesplome;

            if (camaraJugador != null)
            {
                camaraJugador.localPosition = Vector3.Lerp(posDePie, posAcostado, progreso);
                camaraJugador.localRotation = Quaternion.Slerp(rotImpacto, rotAcostado, progreso);
            }

            if (pantallaNegraUI != null)
            {
                Color c = pantallaNegraUI.color;
                c.a = Mathf.Clamp01(progreso);
                pantallaNegraUI.color = c;
            }
            yield return null;
        }

        // PASO B: Se queda tirado inconsciente en negro unos segundos
        yield return new WaitForSeconds(segundosInconsciente);

        // PASO C: Abre los ojos y se levanta del suelo suavemente
        t = 0f;
        while (t < duracionLevantarse)
        {
            t += Time.deltaTime;
            float progreso = Mathf.SmoothStep(0f, 1f, t / duracionLevantarse);

            if (pantallaNegraUI != null)
            {
                Color c = pantallaNegraUI.color;
                c.a = 1f - progreso;
                pantallaNegraUI.color = c;
            }

            if (camaraJugador != null)
            {
                camaraJugador.localPosition = Vector3.Lerp(posAcostado, posDePie, progreso);
                camaraJugador.localRotation = Quaternion.Slerp(rotAcostado, rotDePie, progreso);
            }
            yield return null;
        }

        // PASO D: Ya está de pie y recupera el movimiento total
        rotacionX = 0f;
        enSecuenciaIntro = false;
        puedeCaminar = true;
    }

    void ProcesarAgachado()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            estaAgachado = true;
        }
        else if (estaAgachado)
        {
            if (!Physics.Raycast(transform.position, Vector3.up, alturaNormal))
            {
                estaAgachado = false;
            }
        }

        float alturaObjetivo = estaAgachado ? alturaAgachado : alturaNormal;
        controller.height = Mathf.Lerp(controller.height, alturaObjetivo, suavizadoAgachado * Time.deltaTime);
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);
    }

    void ProcesarCamara()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -85f, 85f);

        if (camaraJugador != null)
        {
            camaraJugador.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);

            float alturaObjetivoCamara = estaAgachado ? alturaCamaraAgachado : alturaCamaraNormal;
            float nuevaY = Mathf.Lerp(camaraJugador.localPosition.y, alturaObjetivoCamara, suavizadoAgachado * Time.deltaTime);
            camaraJugador.localPosition = new Vector3(0f, nuevaY, 0f);
        }
        transform.Rotate(Vector3.up * mouseX);
    }
}
