using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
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
    [SerializeField, Range(0f, 1f)] private float leftControllerOpacity = 0.15f;

    private Transform leftController;
    private bool leftControllerVisualConfigured;

    private void Start()
    {
        leftController = FindTransform(leftControllerName);

        transform.localScale = Vector3.one;

        ConfigureCanvas();
        AttachModel();
        ConfigureLeftControllerVisual();
        CreatePoseAttachment();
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

    private void CreatePoseAttachment()
    {
        GameObject driverObject = new("Clipboard Pose Attachment");
        HandheldPoseAttachment attachment = driverObject.AddComponent<HandheldPoseAttachment>();
        attachment.Initialize(
            transform,
            leftHandName,
            leftHandTrackingPoseName,
            leftControllerName,
            localPosition,
            localEulerAngles);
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
        if (leftControllerVisualConfigured || leftController == null)
            return;

        leftControllerVisualConfigured = true;
        if (leftControllerOpacity >= 1f)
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

[DisallowMultipleComponent]
public sealed class HandheldPoseAttachment : MonoBehaviour
{
    private Transform target;
    private string handName;
    private string handTrackingPoseName;
    private string controllerName;
    private Vector3 localPosition;
    private Quaternion localRotation;

    private Transform hand;
    private Transform controller;
    private Transform[] handTrackingPoses;
    private XRInputModalityManager modalityManager;
    private bool initialized;
    private bool subscribed;
    private bool poseSourceReattachScheduled;

    public void Initialize(
        Transform targetTransform,
        string activeHandName,
        string activeHandTrackingPoseName,
        string activeControllerName,
        Vector3 attachmentLocalPosition,
        Vector3 attachmentLocalEulerAngles)
    {
        target = targetTransform;
        handName = activeHandName;
        handTrackingPoseName = activeHandTrackingPoseName;
        controllerName = activeControllerName;
        localPosition = attachmentLocalPosition;
        localRotation = Quaternion.Euler(attachmentLocalEulerAngles);
        initialized = target != null;

        if (!initialized)
            return;

        ResolvePoseSources();
        SubscribeToModalityChanges();
        AttachToActivePose();
        Invoke(nameof(AttachAfterInitialization), 0f);
    }

    private void Start()
    {
        if (!initialized)
            return;

        Invoke(nameof(AttachAfterInitialization), 0f);
    }

    private void AttachAfterInitialization()
    {
        if (!initialized)
            return;

        ResolvePoseSources();
        SubscribeToModalityChanges();
        AttachToActivePose();
    }

    private void AttachAfterPoseSourceActivation()
    {
        poseSourceReattachScheduled = false;

        if (!initialized)
            return;

        ResolvePoseSources();
        AttachToActivePose();
    }

    private void OnDestroy()
    {
        UnsubscribeFromModalityChanges();
    }

    private void OnModalityChanged()
    {
        if (!initialized)
            return;

        ResolvePoseSources();
        AttachToActivePose();
    }

    private void ResolvePoseSources()
    {
        hand = FindTransform(handName);
        controller = FindTransform(controllerName);
        handTrackingPoses = FindTransforms(handTrackingPoseName);

        InstallActivationRelay(hand);
        InstallActivationRelay(controller);
        foreach (Transform handTrackingPose in handTrackingPoses)
            InstallActivationRelay(handTrackingPose);
    }

    private void InstallActivationRelay(Transform source)
    {
        if (source == null)
            return;

        HandheldPoseActivationRelay relay = source.GetComponent<HandheldPoseActivationRelay>();
        if (relay == null)
            relay = source.gameObject.AddComponent<HandheldPoseActivationRelay>();

        relay.Initialize(this);
    }

    private void SubscribeToModalityChanges()
    {
        if (subscribed)
            return;

        modalityManager = FindAnyObjectByType<XRInputModalityManager>();
        if (modalityManager == null)
            return;

        modalityManager.trackedHandModeStarted.AddListener(OnModalityChanged);
        modalityManager.trackedHandModeEnded.AddListener(OnModalityChanged);
        modalityManager.motionControllerModeStarted.AddListener(OnModalityChanged);
        modalityManager.motionControllerModeEnded.AddListener(OnModalityChanged);
        subscribed = true;
    }

    private void UnsubscribeFromModalityChanges()
    {
        if (!subscribed || modalityManager == null)
            return;

        modalityManager.trackedHandModeStarted.RemoveListener(OnModalityChanged);
        modalityManager.trackedHandModeEnded.RemoveListener(OnModalityChanged);
        modalityManager.motionControllerModeStarted.RemoveListener(OnModalityChanged);
        modalityManager.motionControllerModeEnded.RemoveListener(OnModalityChanged);
        subscribed = false;
    }

    private void AttachToActivePose()
    {
        if (target == null)
            return;

        Transform poseSource = null;
        if (controller != null && controller.gameObject.activeInHierarchy)
            poseSource = controller;
        if (poseSource == null)
            poseSource = FindActiveTransform(handTrackingPoses);
        if (poseSource == null && hand != null && hand.gameObject.activeInHierarchy)
            poseSource = hand;

        if (poseSource == null || !poseSource.gameObject.activeInHierarchy)
            return;

        target.SetParent(poseSource, false);
        target.localPosition = localPosition;
        target.localRotation = localRotation;
    }

    private Transform FindTransform(string objectName)
    {
        if (string.IsNullOrWhiteSpace(objectName))
            return null;

        Transform[] transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include);
        Transform inactiveMatch = null;
        foreach (Transform candidate in transforms)
        {
            if (candidate == transform || candidate == target || candidate.name != objectName)
                continue;

            if (candidate.gameObject.activeInHierarchy)
                return candidate;

            inactiveMatch = candidate;
        }

        return inactiveMatch;
    }

    private Transform[] FindTransforms(string objectName)
    {
        if (string.IsNullOrWhiteSpace(objectName))
            return System.Array.Empty<Transform>();

        Transform[] transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include);
        var matches = new System.Collections.Generic.List<Transform>();
        foreach (Transform candidate in transforms)
        {
            if (candidate != transform && candidate != target && candidate.name == objectName)
                matches.Add(candidate);
        }

        return matches.ToArray();
    }

    private static Transform FindActiveTransform(Transform[] candidates)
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

    internal void OnPoseSourceActivationChanged()
    {
        if (!initialized || poseSourceReattachScheduled)
            return;

        poseSourceReattachScheduled = true;
        Invoke(nameof(AttachAfterPoseSourceActivation), 0f);
    }
}

[DisallowMultipleComponent]
internal sealed class HandheldPoseActivationRelay : MonoBehaviour
{
    private HandheldPoseAttachment attachment;

    public void Initialize(HandheldPoseAttachment poseAttachment)
    {
        attachment = poseAttachment;
    }

    private void OnEnable()
    {
        if (attachment != null)
            attachment.OnPoseSourceActivationChanged();
    }

    private void OnDisable()
    {
        if (attachment != null)
            attachment.OnPoseSourceActivationChanged();
    }
}
