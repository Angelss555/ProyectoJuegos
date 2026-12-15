using System.Collections;
using UnityEngine;

public class GritosLejanosRandom : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public AudioClip[] clipsGritos; // Arrastra aquí 1 o varios clips de gritos/terror

    [Header("Tiempo entre gritos (segundos)")]
    public float tiempoMinimo = 8f;
    public float tiempoMaximo = 20f;

    [Header("Distancia en el vacío")]
    public float distanciaMinima = 18f;
    public float distanciaMaxima = 35f;
    [Range(0f, 1f)]
    public float volumen = 0.7f;

    private AudioSource fuenteAudio;

    void Start()
    {
        // Crea un AudioSource 3D automático en este objeto
        fuenteAudio = gameObject.AddComponent<AudioSource>();
        fuenteAudio.spatialBlend = 1.0f; // 100% 3D para que se escuche desde una dirección lejana
        fuenteAudio.rolloffMode = AudioRolloffMode.Linear;
        fuenteAudio.minDistance = 5f;
        fuenteAudio.maxDistance = 50f;
        fuenteAudio.playOnAwake = false;

        StartCoroutine(CicloGritosAleatorios());
    }

    IEnumerator CicloGritosAleatorios()
    {
        while (true)
        {
            float espera = Random.Range(tiempoMinimo, tiempoMaximo);
            yield return new WaitForSeconds(espera);

            if (jugador != null && clipsGritos != null && clipsGritos.Length > 0)
            {
                // Elige una dirección aleatoria alrededor del jugador en el vacío
                Vector3 direccionRandom = Random.onUnitSphere;
                float distancia = Random.Range(distanciaMinima, distanciaMaxima);
                transform.position = jugador.position + direccionRandom * distancia;

                // Elige un grito al azar y cambia ligeramente su tono para que nunca suene igual
                AudioClip clipElegido = clipsGritos[Random.Range(0, clipsGritos.Length)];
                fuenteAudio.pitch = Random.Range(0.85f, 1.15f);
                fuenteAudio.PlayOneShot(clipElegido, volumen);
            }
        }
    }
}
