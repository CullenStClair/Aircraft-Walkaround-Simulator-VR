using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Applies optional day or moonlit lighting to the current scene without
/// changing the aircraft or surrounding geometry.
/// </summary>
[DisallowMultipleComponent]
public sealed class EnvironmentLightingController : MonoBehaviour
{
    [Header("Scene light")]
    [SerializeField] private Light mainDirectionalLight;
    [SerializeField] private bool nightModeEnabled;

    [Header("Moonlit preset")]
    [SerializeField] private Color nightLightColor = new(0.34f, 0.43f, 0.68f, 1f);
    [SerializeField, Min(0f)] private float nightLightIntensity = 0.16f;
    [SerializeField] private Vector3 nightLightEulerAngles = new(35f, -145f, 0f);
    [SerializeField] private Color nightAmbientSkyColor = new(0.018f, 0.028f, 0.075f, 1f);
    [SerializeField] private Color nightAmbientEquatorColor = new(0.012f, 0.018f, 0.045f, 1f);
    [SerializeField] private Color nightAmbientGroundColor = new(0.006f, 0.008f, 0.018f, 1f);
    [SerializeField, Min(0f)] private float nightAmbientIntensity = 0.22f;
    [SerializeField] private Color nightSkyTint = new(0.006f, 0.012f, 0.045f, 1f);
    [SerializeField] private Color nightGroundColor = new(0.002f, 0.003f, 0.01f, 1f);
    [SerializeField, Range(0f, 8f)] private float nightSkyExposure = 0.1f;
    [SerializeField, Min(0f)] private float nightReflectionIntensity = 0.2f;

    public bool IsNightModeEnabled => nightModeEnabled;
    public event Action<bool> EnabledChanged;

    private Material daySkyboxMaterial;
    private Material nightSkyboxMaterial;
    private Color originalDirectionalLightColor;
    private float originalDirectionalLightIntensity;
    private Quaternion originalDirectionalLightRotation;
    private bool originalUseColorTemperature;
    private float originalColorTemperature;
    private Color originalAmbientSkyColor;
    private Color originalAmbientEquatorColor;
    private Color originalAmbientGroundColor;
    private float originalAmbientIntensity;
    private AmbientMode originalAmbientMode;
    private float originalReflectionIntensity;
    private bool originalLightingCaptured;
    private bool lightingUpdatePending;

    private void Awake()
    {
        if (mainDirectionalLight == null)
            mainDirectionalLight = FindMainDirectionalLight();

        CaptureOriginalLighting();
        nightSkyboxMaterial = CreateNightSkyboxMaterial(daySkyboxMaterial);
        ApplyLighting();
    }

    private void OnValidate()
    {
        // Unity can validate before Awake (and off the main thread).
        // Never change scene lighting until the original state is captured.
        lightingUpdatePending = true;
    }

    private void LateUpdate()
    {
        if (lightingUpdatePending && originalLightingCaptured)
            ApplyLighting();
    }

    private void OnDestroy()
    {
        RestoreOriginalLighting();

        if (nightSkyboxMaterial != null)
            Destroy(nightSkyboxMaterial);
    }

    public void SetNightModeEnabled(bool enabled)
    {
        if (nightModeEnabled == enabled)
            return;

        nightModeEnabled = enabled;
        ApplyLighting();
        EnabledChanged?.Invoke(nightModeEnabled);
    }

    public void ToggleNightMode()
    {
        SetNightModeEnabled(!nightModeEnabled);
    }

    private void ApplyLighting()
    {
        if (!originalLightingCaptured)
            return;

        lightingUpdatePending = false;
        if (!nightModeEnabled)
        {
            RestoreOriginalLighting();
            return;
        }

        if (mainDirectionalLight != null)
        {
            mainDirectionalLight.color = nightLightColor;
            mainDirectionalLight.intensity = nightLightIntensity;
            mainDirectionalLight.useColorTemperature = false;
            mainDirectionalLight.transform.rotation = Quaternion.Euler(nightLightEulerAngles);
        }

        RenderSettings.ambientSkyColor = nightAmbientSkyColor;
        RenderSettings.ambientEquatorColor = nightAmbientEquatorColor;
        RenderSettings.ambientGroundColor = nightAmbientGroundColor;
        RenderSettings.ambientIntensity = nightAmbientIntensity;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.skybox = nightSkyboxMaterial != null ? nightSkyboxMaterial : daySkyboxMaterial;
        RenderSettings.reflectionIntensity = nightReflectionIntensity;
        DynamicGI.UpdateEnvironment();
    }

    private void CaptureOriginalLighting()
    {
        daySkyboxMaterial = RenderSettings.skybox;
        if (mainDirectionalLight != null)
        {
            originalDirectionalLightColor = mainDirectionalLight.color;
            originalDirectionalLightIntensity = mainDirectionalLight.intensity;
            originalDirectionalLightRotation = mainDirectionalLight.transform.rotation;
            originalUseColorTemperature = mainDirectionalLight.useColorTemperature;
            originalColorTemperature = mainDirectionalLight.colorTemperature;
        }

        originalAmbientSkyColor = RenderSettings.ambientSkyColor;
        originalAmbientEquatorColor = RenderSettings.ambientEquatorColor;
        originalAmbientGroundColor = RenderSettings.ambientGroundColor;
        originalAmbientIntensity = RenderSettings.ambientIntensity;
        originalAmbientMode = RenderSettings.ambientMode;
        originalReflectionIntensity = RenderSettings.reflectionIntensity;
        originalLightingCaptured = true;
    }

    private void RestoreOriginalLighting()
    {
        if (!originalLightingCaptured)
            return;

        if (mainDirectionalLight != null)
        {
            mainDirectionalLight.color = originalDirectionalLightColor;
            mainDirectionalLight.intensity = originalDirectionalLightIntensity;
            mainDirectionalLight.transform.rotation = originalDirectionalLightRotation;
            mainDirectionalLight.useColorTemperature = originalUseColorTemperature;
            mainDirectionalLight.colorTemperature = originalColorTemperature;
        }

        RenderSettings.ambientSkyColor = originalAmbientSkyColor;
        RenderSettings.ambientEquatorColor = originalAmbientEquatorColor;
        RenderSettings.ambientGroundColor = originalAmbientGroundColor;
        RenderSettings.ambientIntensity = originalAmbientIntensity;
        RenderSettings.ambientMode = originalAmbientMode;
        RenderSettings.skybox = daySkyboxMaterial;
        RenderSettings.reflectionIntensity = originalReflectionIntensity;
        DynamicGI.UpdateEnvironment();
    }

    private Material CreateNightSkyboxMaterial(Material sourceMaterial)
    {
        Material material = sourceMaterial != null
            ? new Material(sourceMaterial)
            : CreateProceduralSkyboxMaterial();

        if (material == null)
            return null;

        material.name = "Moonlit Skybox (Runtime)";
        SetSkyboxColor(material, "_SkyTint", nightSkyTint);
        SetSkyboxColor(material, "_GroundColor", nightGroundColor);
        SetSkyboxFloat(material, "_SunSize", 0.0001f);
        SetSkyboxFloat(material, "_AtmosphereThickness", 0.7f);
        SetSkyboxFloat(material, "_Exposure", nightSkyExposure);
        return material;
    }

    private static Material CreateProceduralSkyboxMaterial()
    {
        Shader shader = Shader.Find("Skybox/Procedural");
        return shader == null ? null : new Material(shader);
    }

    private static void SetSkyboxColor(Material material, string propertyName, Color value)
    {
        if (material.HasProperty(propertyName))
            material.SetColor(propertyName, value);
    }

    private static void SetSkyboxFloat(Material material, string propertyName, float value)
    {
        if (material.HasProperty(propertyName))
            material.SetFloat(propertyName, value);
    }

    private static Light FindMainDirectionalLight()
    {
        Light[] lights = FindObjectsByType<Light>(FindObjectsInactive.Include);
        foreach (Light light in lights)
        {
            if (light.type == LightType.Directional)
                return light;
        }

        return null;
    }
}
