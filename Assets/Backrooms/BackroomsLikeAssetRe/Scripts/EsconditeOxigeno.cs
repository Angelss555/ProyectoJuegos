using UnityEngine;
using UnityEngine.UI;

public class EsconditeOxigeno : MonoBehaviour
{
    public NextbotAI nextbot;
    public Slider barraOxigenoUI;
    public float oxigenoMaximo = 18f;
    private float oxigenoActual;

    private bool cercaDeEscondite = false;
    private bool estaEscondido = false;
    private Transform puntoEscondite;
    private Vector3 posicionAnterior;

    void Start()
    {
        oxigenoActual = oxigenoMaximo;
        if (barraOxigenoUI != null) barraOxigenoUI.gameObject.SetActive(false);
    }

    void Update()
    {
        if (cercaDeEscondite && Input.GetKeyDown(KeyCode.E))
        {
            AlternarEscondite();
        }

        if (estaEscondido)
        {
            oxigenoActual -= Time.deltaTime;
            if (barraOxigenoUI != null) barraOxigenoUI.value = oxigenoActual / oxigenoMaximo;

            if (oxigenoActual <= 0f)
            {
                SalirDelEscondite();
            }
        }
        else if (oxigenoActual < oxigenoMaximo)
        {
            oxigenoActual += Time.deltaTime * 3f;
        }
    }

    void AlternarEscondite()
    {
        if (!estaEscondido)
        {
            posicionAnterior = transform.position;
            transform.position = puntoEscondite.position;
            estaEscondido = true;
            if (nextbot != null) nextbot.jugadorEscondido = true;
            if (barraOxigenoUI != null) barraOxigenoUI.gameObject.SetActive(true);
        }
        else
        {
            SalirDelEscondite();
        }
    }

    void SalirDelEscondite()
    {
        transform.position = posicionAnterior;
        estaEscondido = false;
        if (nextbot != null) nextbot.jugadorEscondido = false;
        if (barraOxigenoUI != null) barraOxigenoUI.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Escondite"))
        {
            cercaDeEscondite = true;
            puntoEscondite = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Escondite") && !estaEscondido)
        {
            cercaDeEscondite = false;
        }
    }
}
