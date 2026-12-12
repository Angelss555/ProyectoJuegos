using UnityEngine;

/// <summary>Parpadeo suave para antorchas, faroles y cristales.</summary>
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public float amount = 0.25f;
    public float speed = 3f;

    private Light lt;
    private float baseIntensity;
    private float seed;

    private void Awake()
    {
        lt = GetComponent<Light>();
        baseIntensity = lt.intensity;
        seed = Random.value * 100f;
    }

    private void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
        lt.intensity = baseIntensity * (1f + n * 2f * amount);
    }
}
