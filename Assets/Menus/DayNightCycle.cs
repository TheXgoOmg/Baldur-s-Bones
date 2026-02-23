using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Colores de Ambiente")]
    public Gradient ambientColor;
    
    [Header("Referencias de Luces")]
    public Light sunLight;
    public Light moonLight;

    [Header("Configuración de Tiempo")]
    [Tooltip("Duración de un día completo en segundos reales")]
    public float dayDuration = 120f;
    [Range(0, 1)]
    public float currentTime = 0.25f;

    [Header("Ajustes de Intensidad")]
    public float maxSunIntensity = 1.2f;
    public float maxMoonIntensity = 0.4f;

    void Update()
    {
        // 1. Progresión del tiempo
        currentTime += Time.deltaTime / dayDuration;
        if (currentTime >= 1f) currentTime = 0f;

        // 2. Rotación del Sol (Eje X)
        float sunRotation = (currentTime * 360f) - 90f;
        sunLight.transform.localRotation = Quaternion.Euler(sunRotation, 170f, 0f);

        // 3. Rotación de la Luna (Siempre opuesta al Sol)
        moonLight.transform.localRotation = Quaternion.Euler(sunRotation + 180f, 170f, 0f);

        // 4. Control de Intensidad (Evita luz desde el suelo)
        AdjustLightIntensity();
        RenderSettings.ambientLight = ambientColor.Evaluate(currentTime);
    }

    void AdjustLightIntensity()
    {
        // El "Dot Product" del eje hacia abajo nos dice si el sol está sobre el horizonte
        float sunDot = Vector3.Dot(sunLight.transform.forward, Vector3.down);
        
        // El sol brilla si apunta hacia abajo (valor positivo)
        sunLight.intensity = Mathf.Lerp(0, maxSunIntensity, Mathf.Clamp01(sunDot));
        
        // La luna brilla si el sol NO brilla (valor negativo del sol)
        float moonDot = Vector3.Dot(moonLight.transform.forward, Vector3.down);
        moonLight.intensity = Mathf.Lerp(0, maxMoonIntensity, Mathf.Clamp01(moonDot));

        // Habilitar/Deshabilitar sombras para optimizar
        sunLight.enabled = sunLight.intensity > 0.05f;
        moonLight.enabled = moonLight.intensity > 0.05f;
    }
}