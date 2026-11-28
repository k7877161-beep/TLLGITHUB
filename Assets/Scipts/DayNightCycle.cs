using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Настройки времени")]
    public float dayDuration = 120f; 
    [Range(0f, 1f)]
    public float timeOfDay = 0.25f; 

    [Header("Освещение")]
    public Light sun;
    public Gradient sunlightColor;
    public AnimationCurve lightIntensity;

    [Header("Небо")]
    public Material skyboxMaterial;

    private void Update()
    {
        timeOfDay += Time.deltaTime / dayDuration;
        timeOfDay %= 1f;

        float sunAngle = timeOfDay * 360f - 90f;

        if (sun != null)
        {
            sun.transform.rotation =
                Quaternion.Euler(sunAngle, 170f, 0f);

            sun.color = sunlightColor.Evaluate(timeOfDay);
            sun.intensity = lightIntensity.Evaluate(timeOfDay);
        }
    }
}
