using UnityEngine;

public class AtmosphericFog : MonoBehaviour
{
    [Header("Fog Settings")]
    public bool fogEnabled = true;
    public Color fogColor = new Color(0.1f, 0.05f, 0.2f); // Dark blue/purple
    public FogMode fogMode = FogMode.Exponential;
    public float fogDensity = 0.05f; // Adjust for thickness

    void Start()
    {
        ApplyFogSettings();
    }

    void ApplyFogSettings()
    {
        RenderSettings.fog = fogEnabled;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = fogMode;

        if (fogMode == FogMode.Linear)
        {
            RenderSettings.fogStartDistance = 10f;
            RenderSettings.fogEndDistance = 50f;
        }
        else // Exponential or ExponentialSquared
        {
            RenderSettings.fogDensity = fogDensity;
        }
    }

    // Call this to update fog at runtime (e.g., day/night cycle)
    public void UpdateFog(Color newColor, float newDensity)
    {
        fogColor = newColor;
        fogDensity = newDensity;
        ApplyFogSettings();
    }
}