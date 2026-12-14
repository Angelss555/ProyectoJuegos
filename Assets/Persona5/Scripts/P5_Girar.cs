using UnityEngine;

/// <summary>Persona 5 — Gira el objeto constantemente (barras, anillos, escombros).</summary>
public class P5_Girar : MonoBehaviour
{
    public Vector3 eje = Vector3.up;
    [Tooltip("Grados por segundo (negativo = al revés)")]
    public float velocidad = 60f;
    public bool espacioLocal = true;

    private void Update()
    {
        transform.Rotate(eje, velocidad * Time.deltaTime, espacioLocal ? Space.Self : Space.World);
    }
}
