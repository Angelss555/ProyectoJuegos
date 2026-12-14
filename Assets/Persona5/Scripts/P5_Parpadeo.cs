using UnityEngine;

/// <summary>Persona 5 — Luz que alterna entre dos colores (luces de rescate en el final).</summary>
[RequireComponent(typeof(Light))]
public class P5_Parpadeo : MonoBehaviour
{
    public Color colorA = Color.red;
    public Color colorB = Color.blue;
    public float intervalo = 0.5f;

    private Light luz;
    private float desfase;

    private void Awake()
    {
        luz = GetComponent<Light>();
        desfase = Random.value * intervalo;
    }

    private void Update()
    {
        bool a = Mathf.Repeat(Time.time + desfase, intervalo * 2f) < intervalo;
        luz.color = a ? colorA : colorB;
    }
}
