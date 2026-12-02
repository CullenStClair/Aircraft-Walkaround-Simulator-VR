using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Applies temporary opacity only to the controller renderers that existed
/// before handheld props attach to the controller pose.
/// </summary>
internal sealed class ControllerVisualOpacity
{
    private sealed class RendererState
    {
        public Renderer renderer;
        public Material[] originalMaterials;
    }

    private sealed class MaterialState
    {
        public Color baseColor;
    }

    private readonly List<RendererState> rendererStates = new();
    private readonly Dictionary<Material, MaterialState> runtimeMaterialStates = new();
    private readonly List<Material> runtimeMaterials = new();
    private Transform controller;
    private bool prepared;
    private bool runtimeMaterialsAssigned;

    public void SetController(Transform controllerTransform)
    {
        if (controller == controllerTransform && prepared)
            return;

        RestoreRuntimeMaterials();
        rendererStates.Clear();
        controller = controllerTransform;
        PrepareControllerRenderers();
    }

    public void SetOpacity(float opacity)
    {
        float targetOpacity = Mathf.Clamp01(opacity);
        if (targetOpacity >= 1f)
        {
            RestoreRuntimeMaterials();
            return;
        }

        PrepareControllerRenderers();
        AssignRuntimeMaterials();

        foreach (KeyValuePair<Material, MaterialState> entry in runtimeMaterialStates)
        {
            Material material = entry.Key;
            if (material == null)
                continue;

            ApplyTransparentState(material);
            Color color = entry.Value.baseColor;
            color.a = targetOpacity;
            material.SetColor("_BaseColor", color);
        }
    }

    private void PrepareControllerRenderers()
    {
        if (prepared || controller == null)
            return;

        prepared = true;
        foreach (Renderer renderer in controller.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer is LineRenderer)
                continue;

            Material[] originalMaterials = renderer.sharedMaterials;
            bool hasOpacityMaterial = false;
            foreach (Material material in originalMaterials)
            {
                if (material != null && material.HasProperty("_Surface") && material.HasProperty("_BaseColor"))
                {
                    hasOpacityMaterial = true;
                    break;
                }
            }

            if (hasOpacityMaterial)
            {
                rendererStates.Add(new RendererState
                {
                    renderer = renderer,
                    originalMaterials = originalMaterials
                });
            }
        }
    }

    private void AssignRuntimeMaterials()
    {
        if (runtimeMaterialsAssigned)
            return;

        foreach (RendererState rendererState in rendererStates)
        {
            if (rendererState.renderer == null)
                continue;

            Material[] opacityMaterials = (Material[])rendererState.originalMaterials.Clone();
            bool hasRuntimeMaterial = false;
            for (int i = 0; i < opacityMaterials.Length; i++)
            {
                Material originalMaterial = opacityMaterials[i];
                if (originalMaterial == null
                    || !originalMaterial.HasProperty("_Surface")
                    || !originalMaterial.HasProperty("_BaseColor"))
                {
                    continue;
                }

                Material runtimeMaterial = new(originalMaterial)
                {
                    name = $"{originalMaterial.name} (Controller opacity runtime)"
                };
                opacityMaterials[i] = runtimeMaterial;
                runtimeMaterials.Add(runtimeMaterial);
                runtimeMaterialStates.Add(runtimeMaterial, new MaterialState
                {
                    baseColor = originalMaterial.GetColor("_BaseColor")
                });
                hasRuntimeMaterial = true;
            }

            if (hasRuntimeMaterial)
                rendererState.renderer.sharedMaterials = opacityMaterials;
        }

        runtimeMaterialsAssigned = true;
    }

    private void RestoreRuntimeMaterials()
    {
        if (!runtimeMaterialsAssigned)
            return;

        foreach (RendererState rendererState in rendererStates)
        {
            if (rendererState.renderer != null)
                rendererState.renderer.sharedMaterials = rendererState.originalMaterials;
        }

        foreach (Material material in runtimeMaterials)
        {
            if (material != null)
                Object.Destroy(material);
        }

        runtimeMaterials.Clear();
        runtimeMaterialStates.Clear();
        runtimeMaterialsAssigned = false;
    }

    private static void ApplyTransparentState(Material material)
    {
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_AlphaToMask", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.DisableKeyword("_SURFACE_TYPE_OPAQUE");
        material.SetShaderPassEnabled("ShadowCaster", false);
        material.renderQueue = (int)RenderQueue.Transparent;
    }
}
