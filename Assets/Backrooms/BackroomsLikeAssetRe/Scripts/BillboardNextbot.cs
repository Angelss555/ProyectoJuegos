using UnityEngine;

public class BillboardNextbot : MonoBehaviour
{
    private Transform camaraJugador;

    void Start()
    {
        if (Camera.main != null)
        {
            camaraJugador = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (camaraJugador == null) return;

        Vector3 direccion = camaraJugador.position - transform.position;
        direccion.y = 0f;

        if (direccion.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(-direccion);
        }
    }
}

