using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public Material skyboxMaterial;
    public float cycleDuration = 30f;

    [Header("Day")]
    public Color dayZenith = new Color(0.53f, 0.81f, 0.98f);
    public Color dayHorizon = new Color(0.73f, 0.89f, 1f);
    public float dayIntensity = 1f;

    [Header("Night")]
    public Color nightZenith = new Color(0.01f, 0.01f, 0.07f);
    public Color nightHorizon = new Color(0.01f, 0.01f, 0.05f);
    public float nightIntensity = 0.05f;

    private float timer;

    void Update()
    {
        timer = (timer + Time.deltaTime) % cycleDuration;

        float angle = (timer / cycleDuration) * 360f;
        float t = Mathf.PingPong(angle / 180f, 1f);

        sun.transform.rotation = Quaternion.Euler(angle, 0f, 0f);
        sun.intensity = Mathf.Lerp(dayIntensity, nightIntensity, t);

        if(skyboxMaterial != null)
        {
            skyboxMaterial.SetColor("_ZenithColor", Color.Lerp(dayZenith, nightZenith, t));
            skyboxMaterial.SetColor("_HorizonColor", Color.Lerp(dayHorizon, nightHorizon, t));
            skyboxMaterial.SetFloat("_AtmosphereThickness", Mathf.Lerp(0.5f, 1f, t));
            skyboxMaterial.SetFloat("_EnableStars", Mathf.Lerp(0f, 1f, t));
        }
    }
}
