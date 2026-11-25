using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
[RequireComponent(typeof(RectTransform))]

/// <summary>
/// Places the checklist canvas and clipboard model in the left hand.
/// The model is fitted to a real-world clipboard size so imported asset units
/// cannot accidentally create an oversized VR prop.
/// </summary>
[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(GraphicRaycaster))]
public class HandheldClipboard : MonoBehaviour
{
    [SerializeField] private GameObject clipboardModel;
    [SerializeField] private string leftHandName = "Left Hand";
    [SerializeField] private string leftHandTrackingPoseName = "L_Palm";
    [SerializeField] private string leftControllerName = "Left Controller";
    [SerializeField] private float physicalWidthMeters = 0.24f;
    [SerializeField] private float physicalHeightMeters = 0.34f;
    [SerializeField] private Vector3 localPosition = new(0f, 0f, 0.012f);
    [SerializeField] private Vector3 localEulerAngles = new(0f, 0f, 0f);
    [SerializeField] private Vector3 modelLocalEulerAngles = new(90f, 0f, 180f);
    [SerializeField] private Vector3 modelLocalPosition = new(0f, 0.05f, 0.015f);
    [SerializeField] private float canvasWidthMeters = 0.215f;
    [SerializeField] private float canvasHeightMeters = 0.285f;
    [SerializeField] private float positionSmoothTime = 0.06f;
    [SerializeField] private float rotationSmoothTime = 0.08f;
    [SerializeField, Range(0f, 1f)] private float leftControllerOpacity = 0.15f;

    private Transform leftHand;
    private Transform leftController;
    private Transform[] leftHandTrackingPoses;
    private Transform activePoseSource;
    private Vector3 positionVelocity;
    private bool hasPose;

    private void Start()
    {
        leftHand = FindTransform(leftHandName);
        leftHandTrackingPoses = FindTransforms(leftHandTrackingPoseName);
        leftController = FindTransform(leftControllerName);

        if (leftHand == null && leftController == null)
        {
            Debug.LogWarning("Handheld clipboard could not find a left hand or left controller pose.");
            return;
        }

        transform.SetParent(null, true);
        transform.localScale = Vector3.one;

        ConfigureCanvas();
        AttachModel();
        ConfigureLeftControllerVisual();
        FollowActiveLeftPose(true);
    }

    private void LateUpdate()
    {
        FollowActiveLeftPose(false);
    }

    private Transform FindTransform(string objectName)
    {
        Transform[] transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include);
        Transform inactiveMatch = null;
        foreach (Transform candidate in transforms)
        {
            if (candidate != transform && candidate.name == objectName)
            {
                if (candidate.gameObject.activeInHierarchy)
                    return candidate;

                inactiveMatch = candidate;
            }
        }

        return inactiveMatch;
    }

    private Transform[] FindTransforms(string objectName)
    {
        Transform[] transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include);
        var matches = new System.Collections.Generic.List<Transform>();
        foreach (Transform candidate in transforms)
        {
            if (candidate != transform && candidate.name == objectName)
                matches.Add(candidate);
        }

        return matches.ToArray();
    }

    private Transform FindActiveTransform(Transform[] candidates)
    {
        if (candidates == null)
            return null;

        foreach (Transform candidate in candidates)
        {
            if (candidate != null && candidate.gameObject.activeInHierarchy)
                return candidate;
        }

        return null;
    }

    private void FollowActiveLeftPose(bool snap)
    {
        Transform poseSource = FindActiveTransform(leftHandTrackingPoses);
        if (poseSource == null && leftHand != null && leftHand.gameObject.activeInHierarchy)
            poseSource = leftHand;
        if (poseSource == null && leftController != null && leftController.gameObject.activeInHierarchy)
            poseSource = leftController;

        if (poseSource == null || !poseSource.gameObject.activeInHierarchy)
            return;

        Quaternion targetRotation = poseSource.rotation * Quaternion.Euler(localEulerAngles);
        Vector3 targetPosition = poseSource.position + targetRotation * localPosition;

        if (snap || !hasPose)
        {
            transform.SetPositionAndRotation(targetPosition, targetRotation);
            positionVelocity = Vector3.zero;
            activePoseSource = poseSource;
            hasPose = true;
            return;
        }

        float deltaTime = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        if (activePoseSource != poseSource)
            positionVelocity = Vector3.zero;

        if (positionSmoothTime <= 0f)
            transform.position = targetPosition;
        else
            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPosition,
                ref positionVelocity,
                positionSmoothTime,
                Mathf.Infinity,
                deltaTime);

        if (rotationSmoothTime <= 0f)
            transform.rotation = targetRotation;
        else
        {
            float rotationBlend = 1f - Mathf.Exp(-deltaTime / rotationSmoothTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationBlend);
        }

        activePoseSource = poseSource;
    }

    private void AttachModel()
    {
        if (clipboardModel == null)
        {
            Debug.LogWarning("Handheld clipboard has no clipboard model assigned.");
            return;
        }

        GameObject modelRoot = new("Clipboard Model Root");
        modelRoot.transform.SetParent(transform, false);
        modelRoot.transform.localScale = Vector3.one / Mathf.Max(transform.localScale.x, 0.0001f);

        GameObject model = Instantiate(clipboardModel, modelRoot.transform);
        model.name = "Clipboard Model";
        model.transform.SetLocalPositionAndRotation(modelLocalPosition, Quaternion.Euler(modelLocalEulerAngles));
        model.transform.localScale = Vector3.one;

        FitModelToPhysicalSize(model);
    }

    private void ConfigureLeftControllerVisual()
    {
        if (leftController == null || leftControllerOpacity >= 1f)
            return;

        Renderer[] renderers = leftController.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer renderer in renderers)
        {
            if (renderer is LineRenderer)
                continue;

            Material[] materials = renderer.materials;
            foreach (Material material in materials)
            {
                if (material == null || !material.HasProperty("_Surface") || !material.HasProperty("_BaseColor"))
                    continue;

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

                Color color = material.GetColor("_BaseColor");
                color.a = leftControllerOpacity;
                material.SetColor("_BaseColor", color);
            }
        }
    }

    private void FitModelToPhysicalSize(GameObject model)
    {
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        float width = Mathf.Max(bounds.size.x, 0.0001f);
        float height = Mathf.Max(bounds.size.y, 0.0001f);
        float fitScale = Mathf.Min(physicalWidthMeters / width, physicalHeightMeters / height);
        model.transform.localScale = Vector3.one * fitScale;
    }

    private void ConfigureCanvas()
    {
        if (!TryGetComponent<RectTransform>(out var canvasRect))
            return;

        canvasRect.sizeDelta = new Vector2(500f, 700f);
        canvasRect.localPosition = new Vector3(0f, -0.005f, 0.018f);
        canvasRect.localRotation = Quaternion.identity;
        float canvasScale = Mathf.Min(
            canvasWidthMeters / Mathf.Max(canvasRect.sizeDelta.x, 1f),
            canvasHeightMeters / Mathf.Max(canvasRect.sizeDelta.y, 1f));
        canvasRect.localScale = Vector3.one * canvasScale;

        if (TryGetComponent<Canvas>(out var canvas))
            canvas.worldCamera = Camera.main;

        if (TryGetComponent<GraphicRaycaster>(out var raycaster))
            raycaster.enabled = true;
    }
}
