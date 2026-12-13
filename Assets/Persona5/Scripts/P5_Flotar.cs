using UnityEngine;

/// <summary>Persona 5 — Hace que un objeto suba y baje suavemente (escombros, gema).</summary>
public class P5_Flotar : MonoBehaviour
{
    public float amplitud = 0.4f;
    public float velocidad = 0.8f;

    private Vector3 inicio;
    private float fase;

    private void Start()
    {
        inicio = transform.localPosition;
        fase = Random.value * 10f;
    }

    private void Update()
    {
        transform.localPosition = inicio + Vector3.up * (Mathf.Sin((Time.time + fase) * velocidad) * amplitud);
    }
}
