using UnityEngine;
using TMPro;

public class DialogoEstatuaSimple : MonoBehaviour
{
    public Transform jugador;
    public TMP_Text textoSubtituloUI;
    public float distanciaHablar = 4.0f;

    [TextArea(2, 3)]
    public string[] frases = new string[]
    {
        "[E] Hablar con la estatua del Dios",
        "Has escapado del Nivel 0. Este Templo es el punto de encuentro entre dimensiones.",
        "Una entidad cósmica sin forma amenaza este plano. Debemos realizar un antiguo hechizo.",
        "Viaja por las dimensiones, supera sus peligros y reúne las gemas sagradas."
    };

    private int indice = 0;

    void Start()
    {
        if (textoSubtituloUI != null) textoSubtituloUI.gameObject.SetActive(false);
    }

    void Update()
    {
        if (jugador == null || textoSubtituloUI == null) return;

        float distancia = Vector3.Distance(jugador.position, transform.position);

        if (distancia <= distanciaHablar)
        {
            textoSubtituloUI.gameObject.SetActive(true);
            textoSubtituloUI.text = frases[indice];

            if (Input.GetKeyDown(KeyCode.E))
            {
                indice++;
                if (indice >= frases.Length) indice = 1; // Repite las frases del Dios al volver a pulsar E
            }
        }
        else
        {
            indice = 0;
            textoSubtituloUI.gameObject.SetActive(false);
        }
    }
}

