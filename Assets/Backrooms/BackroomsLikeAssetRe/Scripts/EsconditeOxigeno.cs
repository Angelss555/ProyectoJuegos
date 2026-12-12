using UnityEngine;
using UnityEngine.UI;

public class EsconditeOxigeno : MonoBehaviour
{
    [Header("Referencias")]
    public NextbotAI nextbot;
    public Slider barraOxigenoUI;
    public Slider barraCO2UI;
    public GameObject textoPresionaE;

    [Header("Sonidos")]
    public AudioSource audioEfectos;
    public AudioClip sonidoCasillero;

    [Header("Efecto Translúcido al Esconderse")]
    public Material materialTranslucido;
    private Material materialOriginalCasillero;
    private MeshRenderer mallaCasilleroActual;

    [Header("Configuración de Oxígeno, CO2 y Asfixia")]
    public float oxigenoMaximo = 18f;
    public float distanciaInteraccion = 2.5f;
    public float dañoAsfixiaPorSegundo = 40f;
    private float oxigenoActual;
    private float tiempoEncerrado = 0f;
    private float acumuladorDaño = 0f;

    private bool estaEscondido = false;
    private GameObject casilleroCercano;
    private Vector3 posicionAnterior;

    private CharacterController controller;
    private JugadorFPS scriptMovimiento;
    private SistemaSaludJugador sistemaSalud;

    void Start()
    {
        oxigenoActual = oxigenoMaximo;
        controller = GetComponent<CharacterController>();
        scriptMovimiento = GetComponent<JugadorFPS>();
        sistemaSalud = GetComponent<SistemaSaludJugador>();

        if (barraOxigenoUI != null) barraOxigenoUI.gameObject.SetActive(false);
        if (barraCO2UI != null) barraCO2UI.gameObject.SetActive(false);
        if (textoPresionaE != null) textoPresionaE.SetActive(false);
    }

    void Update()
    {
        if (sistemaSalud != null && sistemaSalud.vidaActual <= 0) return;

        if (!estaEscondido)
        {
            BuscarCasilleroCercano();

            if (casilleroCercano != null && Input.GetKeyDown(KeyCode.E))
            {
                EntrarAlEscondite();
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                SalirDelEscondite();
                return;
            }

            tiempoEncerrado += Time.deltaTime;
            oxigenoActual = Mathf.Max(0f, oxigenoActual - Time.deltaTime);
            float porcentajeOxigeno = Mathf.Clamp01(oxigenoActual / oxigenoMaximo);

            if (barraOxigenoUI != null) barraOxigenoUI.value = porcentajeOxigeno;
            if (barraCO2UI != null) barraCO2UI.value = 1f - porcentajeOxigeno;

            if (oxigenoActual <= 0f)
            {
                AplicarDañoAsfixia();
            }
        }

        if (!estaEscondido && oxigenoActual < oxigenoMaximo)
        {
            oxigenoActual += Time.deltaTime * 3f;
        }
    }

    void AplicarDañoAsfixia()
    {
        acumuladorDaño += dañoAsfixiaPorSegundo * Time.deltaTime;
        if (acumuladorDaño >= 1f)
        {
            int dañoEntero = Mathf.FloorToInt(acumuladorDaño);
            acumuladorDaño -= dañoEntero;

            if (sistemaSalud != null)
            {
                sistemaSalud.RecibirDaño(dañoEntero);
            }
        }
    }

    void BuscarCasilleroCercano()
    {
        GameObject[] todosLosEscondites = GameObject.FindGameObjectsWithTag("Escondite");
        GameObject masCercano = null;
        float distanciaMinima = distanciaInteraccion;

        foreach (GameObject escondite in todosLosEscondites)
        {
            float dist = Vector3.Distance(transform.position, escondite.transform.position);
            if (dist <= distanciaMinima)
            {
                distanciaMinima = dist;
                masCercano = escondite;
            }
        }

        casilleroCercano = masCercano;

        if (textoPresionaE != null)
        {
            textoPresionaE.SetActive(casilleroCercano != null);
        }
    }

    void EntrarAlEscondite()
    {
        posicionAnterior = transform.position;
        tiempoEncerrado = 0f;
        acumuladorDaño = 0f;

        if (audioEfectos != null && sonidoCasillero != null) audioEfectos.PlayOneShot(sonidoCasillero);

        Transform punto = casilleroCercano.transform.Find("Punto_Interior");
        Transform destino = (punto != null) ? punto : casilleroCercano.transform;

        if (controller != null) controller.enabled = false;
        if (scriptMovimiento != null) scriptMovimiento.puedeCaminar = false;

        transform.position = destino.position;
        transform.rotation = destino.rotation;

        mallaCasilleroActual = casilleroCercano.GetComponentInChildren<MeshRenderer>();
        if (mallaCasilleroActual != null && materialTranslucido != null)
        {
            materialOriginalCasillero = mallaCasilleroActual.sharedMaterial;
            mallaCasilleroActual.material = materialTranslucido;
        }

        estaEscondido = true;
        if (nextbot != null) nextbot.jugadorEscondido = true;
        if (barraOxigenoUI != null) barraOxigenoUI.gameObject.SetActive(true);
        if (barraCO2UI != null) barraCO2UI.gameObject.SetActive(true);
        if (textoPresionaE != null) textoPresionaE.SetActive(false);
    }

    void SalirDelEscondite()
    {
        transform.position = posicionAnterior;
        tiempoEncerrado = 0f;

        if (audioEfectos != null && sonidoCasillero != null) audioEfectos.PlayOneShot(sonidoCasillero);

        if (controller != null) controller.enabled = true;
        if (scriptMovimiento != null) scriptMovimiento.puedeCaminar = true;

        if (mallaCasilleroActual != null && materialOriginalCasillero != null)
        {
            mallaCasilleroActual.material = materialOriginalCasillero;
        }

        estaEscondido = false;
        if (nextbot != null) nextbot.jugadorEscondido = false;
        if (barraOxigenoUI != null) barraOxigenoUI.gameObject.SetActive(false);
        if (barraCO2UI != null) barraCO2UI.gameObject.SetActive(false);
    }

    public bool EstaEscondido()
    {
        return estaEscondido;
    }

    public float TiempoEncerrado()
    {
        return tiempoEncerrado;
    }

    public float PorcentajeOxigeno()
    {
        return Mathf.Clamp01(oxigenoActual / oxigenoMaximo);
    }
}
