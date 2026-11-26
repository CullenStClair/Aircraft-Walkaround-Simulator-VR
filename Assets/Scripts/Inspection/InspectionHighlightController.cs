using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Displays a temporary, obstruction-independent outline for the active inspection point.
/// The aircraft's original renderers and materials are never modified.
/// </summary>
public class InspectionHighlightController : MonoBehaviour
{
    [SerializeField] private InspectionManager inspectionManager;
    [SerializeField] private bool highlightingEnabled = true;
    [SerializeField, Min(0.1f)] private float highlightDurationSeconds = 4f;
    [SerializeField, Min(0f)] private float outlineWidth = 0.015f;
    [SerializeField] private Color outlineColor = new(1f, 0.72f, 0.05f, 1f);
    [SerializeField, Min(0f)] private float pulseSpeed = 5f;
    [SerializeField, Range(0f, 1f)] private float pulseAmount = 0.35f;

    private readonly List<GameObject> outlineObjects = new();
    private Material outlineMaskMaterial;
    private Material outlineMaterial;
    private InspectionPoint highlightedPoint;
    private float highlightEndTime;

    public bool IsHighlightingEnabled => highlightingEnabled;
    public bool CanHighlightActiveItem => CanHighlight(inspectionManager != null ? inspectionManager.ActivePoint : null);
    public event Action<bool> EnabledChanged;

    private void Awake()
    {
        if (inspectionManager == null)
            inspectionManager = FindAnyObjectByType<InspectionManager>();

        CreateOutlineMaterial();
    }

    private void OnEnable()
    {
        if (inspectionManager == null)
            inspectionManager = FindAnyObjectByType<InspectionManager>();

        if (inspectionManager != null)
        {
            inspectionManager.ActiveItemChanged += OnActiveItemChanged;
            inspectionManager.SessionStarted += OnSessionStarted;
        }
    }

    private void Start()
    {
        if (highlightingEnabled && inspectionManager != null && inspectionManager.ActivePoint != null)
            ShowHighlight(inspectionManager.ActivePoint);
    }

    private void OnDisable()
    {
        if (inspectionManager != null)
        {
            inspectionManager.ActiveItemChanged -= OnActiveItemChanged;
            inspectionManager.SessionStarted -= OnSessionStarted;
        }

        ClearHighlight();
    }

    private void OnDestroy()
    {
        if (outlineMaskMaterial != null)
            Destroy(outlineMaskMaterial);
        if (outlineMaterial != null)
            Destroy(outlineMaterial);
    }

    private void Update()
    {
        if (highlightedPoint != null && Time.unscaledTime >= highlightEndTime)
            ClearHighlight();
    }

    public void SetHighlightingEnabled(bool enabled)
    {
        if (highlightingEnabled == enabled)
            return;

        highlightingEnabled = enabled;
        if (!highlightingEnabled)
            ClearHighlight();
        else if (inspectionManager != null && inspectionManager.ActivePoint != null)
            ShowHighlight(inspectionManager.ActivePoint);

        EnabledChanged?.Invoke(highlightingEnabled);
    }

    public bool ReplayActiveHighlight()
    {
        if (!highlightingEnabled || inspectionManager == null || !CanHighlightActiveItem)
            return false;

        ShowHighlight(inspectionManager.ActivePoint);
        return true;
    }

    private void OnActiveItemChanged(InspectionPoint point)
    {
        if (highlightingEnabled)
            ShowHighlight(point);
    }

    private void OnSessionStarted()
    {
        if (highlightingEnabled && inspectionManager != null)
            ShowHighlight(inspectionManager.ActivePoint);
    }

    private void ShowHighlight(InspectionPoint point)
    {
        ClearHighlight();
        if (!highlightingEnabled || !CanHighlight(point))
            return;

        highlightedPoint = point;
        highlightEndTime = Time.unscaledTime + Mathf.Max(0.1f, highlightDurationSeconds);

        foreach (Renderer sourceRenderer in point.TargetRenderers)
        {
            if (sourceRenderer == null || !sourceRenderer.gameObject.activeInHierarchy)
                continue;

            GameObject outlineObject = CreateOutlineObject(sourceRenderer);
            if (outlineObject != null)
                outlineObjects.Add(outlineObject);
        }

        if (outlineObjects.Count == 0)
            highlightedPoint = null;
    }

    private GameObject CreateOutlineObject(Renderer sourceRenderer)
    {
        GameObject outlineObject = new($"Inspection Outline - {sourceRenderer.name}");
        outlineObject.hideFlags = HideFlags.HideAndDontSave;
        outlineObject.transform.SetParent(sourceRenderer.transform, false);
        outlineObject.layer = sourceRenderer.gameObject.layer;

        Renderer maskRenderer;
        Renderer outlineRenderer;
        if (sourceRenderer is SkinnedMeshRenderer sourceSkinned)
        {
            maskRenderer = CreateSkinnedRenderer(outlineObject, sourceSkinned);
            outlineRenderer = CreateSkinnedRenderer(outlineObject, sourceSkinned);
        }
        else if (sourceRenderer is MeshRenderer)
        {
            MeshFilter sourceFilter = sourceRenderer.GetComponent<MeshFilter>();
            if (sourceFilter == null || sourceFilter.sharedMesh == null)
            {
                Debug.LogWarning($"Inspection target '{sourceRenderer.name}' has a MeshRenderer but no MeshFilter.", sourceRenderer);
                Destroy(outlineObject);
                return null;
            }

            maskRenderer = CreateMeshRenderer(outlineObject, sourceFilter);
            outlineRenderer = CreateMeshRenderer(outlineObject, sourceFilter);
        }
        else
        {
            Debug.LogWarning($"Inspection target renderer '{sourceRenderer.name}' is not supported by the outline renderer.", sourceRenderer);
            Destroy(outlineObject);
            return null;
        }

        ConfigureProxyRenderer(maskRenderer, outlineMaskMaterial, sourceRenderer.enabled);
        ConfigureProxyRenderer(outlineRenderer, outlineMaterial, sourceRenderer.enabled);
        return outlineObject;
    }

    private static SkinnedMeshRenderer CreateSkinnedRenderer(GameObject parent, SkinnedMeshRenderer source)
    {
        GameObject child = new("Skinned Outline Pass");
        child.hideFlags = HideFlags.HideAndDontSave;
        child.transform.SetParent(parent.transform, false);

        SkinnedMeshRenderer renderer = child.AddComponent<SkinnedMeshRenderer>();
        renderer.sharedMesh = source.sharedMesh;
        renderer.bones = source.bones;
        renderer.rootBone = source.rootBone;
        renderer.localBounds = source.localBounds;
        renderer.updateWhenOffscreen = true;
        return renderer;
    }

    private static MeshRenderer CreateMeshRenderer(GameObject parent, MeshFilter source)
    {
        GameObject child = new("Mesh Outline Pass");
        child.hideFlags = HideFlags.HideAndDontSave;
        child.transform.SetParent(parent.transform, false);

        MeshFilter filter = child.AddComponent<MeshFilter>();
        filter.sharedMesh = source.sharedMesh;
        return child.AddComponent<MeshRenderer>();
    }

    private static void ConfigureProxyRenderer(Renderer renderer, Material material, bool enabled)
    {
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        renderer.allowOcclusionWhenDynamic = false;
        renderer.enabled = enabled;
    }

    private bool CanHighlight(InspectionPoint point)
    {
        if (!highlightingEnabled || point == null || outlineMaskMaterial == null || outlineMaterial == null || point.TargetRenderers == null)
            return false;

        foreach (Renderer renderer in point.TargetRenderers)
        {
            if (renderer != null && renderer.gameObject.activeInHierarchy && renderer.enabled)
                return true;
        }

        return false;
    }

    private void ClearHighlight()
    {
        foreach (GameObject outlineObject in outlineObjects)
        {
            if (outlineObject != null)
                Destroy(outlineObject);
        }

        outlineObjects.Clear();
        highlightedPoint = null;
    }

    private void CreateOutlineMaterial()
    {
        Shader maskShader = Shader.Find("Aircraft Walkaround/Inspection Outline Mask");
        Shader outlineShader = Shader.Find("Aircraft Walkaround/Inspection Outline");
        if (maskShader == null || outlineShader == null)
        {
            Debug.LogError("Inspection outline shader could not be found.", this);
            return;
        }

        outlineMaskMaterial = new Material(maskShader)
        {
            name = "Runtime Inspection Outline Mask Material",
            hideFlags = HideFlags.HideAndDontSave
        };

        outlineMaterial = new Material(outlineShader)
        {
            name = "Runtime Inspection Outline Material",
            hideFlags = HideFlags.HideAndDontSave
        };
        outlineMaterial.SetColor("_OutlineColor", outlineColor);
        outlineMaterial.SetFloat("_OutlineWidth", outlineWidth);
        outlineMaterial.SetFloat("_PulseSpeed", pulseSpeed);
        outlineMaterial.SetFloat("_PulseAmount", pulseAmount);
    }
}
