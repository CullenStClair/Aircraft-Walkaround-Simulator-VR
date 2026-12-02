using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

/// <summary>
/// Keeps a flashlight prop aligned with the active right-hand tracking or
/// controller pose and owns the flashlight's toggleable spot light.
/// </summary>
[DisallowMultipleComponent]
public sealed class HandheldFlashlight : MonoBehaviour
{
    [Header("Hand attachment")]
    [SerializeField] private GameObject flashlightModel;
    [SerializeField] private string rightHandName = "Right Hand";
    [SerializeField] private string rightHandTrackingPoseName = "R_Palm";
    [SerializeField] private string rightControllerName = "Right Controller";
    [SerializeField, Range(0f, 1f)] private float rightControllerOpacity = 0.15f;
    [SerializeField] private Vector3 localPosition = new(0f, 0f, 0.02f);
    [SerializeField] private Vector3 localEulerAngles;
    [SerializeField] private Vector3 modelLocalPosition;
    [SerializeField] private Vector3 modelLocalEulerAngles = new(-90f, 0f, 0f);
    [SerializeField, Min(0.01f)] private float modelLongestDimensionMeters = 0.25f;

    [Header("Beam")]
    [SerializeField] private Vector3 beamLocalPosition = new(0f, 0f, 0.12f);
    [SerializeField] private Vector3 beamLocalEulerAngles;
    [SerializeField] private Color beamColor = new(1f, 0.93f, 0.78f, 1f);
    [SerializeField, Min(0f)] private float beamIntensity = 12f;
    [SerializeField, Min(0.01f)] private float beamRange = 18f;
    [SerializeField, Range(1f, 179f)] private float beamSpotAngle = 28f;
    [SerializeField, Range(0f, 1f)] private float beamInnerSpotAngle = 0.65f;
    [SerializeField] private LightShadows beamShadows = LightShadows.None;

    [Header("State and input")]
    [FormerlySerializedAs("flashlightEnabled")]
    [SerializeField] private bool featureEnabled;
    [SerializeField] private bool beamEnabled;
    [SerializeField] private string toggleBinding = "<XRController>{RightHand}/{SecondaryButton}";
    [SerializeField] private string keyboardToggleBinding = "<Keyboard>/f";

    private Transform rightController;
    private readonly ControllerVisualOpacity rightControllerVisualOpacity = new();
    private GameObject modelRoot;
    private Light beamLight;
    private InputAction toggleAction;
    private bool presentationVisible = true;

    public bool IsFeatureEnabled => featureEnabled;
    public bool IsBeamEnabled => beamEnabled;
    public event Action<bool> EnabledChanged;

    private void Awake()
    {
        rightController = FindTransform(rightControllerName);
        ConfigureRightControllerVisual();

        CreateModel();
        CreateBeamLight();
        CreateToggleAction();
        ApplyFeatureState();
    }

    private void Start()
    {
        CreatePoseAttachment();
    }

    private void OnDestroy()
    {
        if (toggleAction == null)
            return;

        toggleAction.performed -= OnTogglePerformed;
        toggleAction.Disable();
        toggleAction.Dispose();
    }

    public void SetFeatureEnabled(bool enabled)
    {
        if (featureEnabled == enabled)
            return;

        featureEnabled = enabled;
        ApplyFeatureState();
        EnabledChanged?.Invoke(featureEnabled);
    }

    public void SetBeamEnabled(bool enabled)
    {
        if (beamEnabled == enabled)
            return;

        beamEnabled = enabled;
        ApplyBeamState();
    }

    public void ToggleBeam()
    {
        SetBeamEnabled(!beamEnabled);
    }

    public void SetPresentationVisible(bool visible)
    {
        presentationVisible = visible;
        SetRightControllerVisualOpacity(presentationVisible && featureEnabled ? rightControllerOpacity : 1f);

        if (modelRoot != null)
            modelRoot.SetActive(presentationVisible && featureEnabled);

        if (beamLight != null)
            beamLight.gameObject.SetActive(presentationVisible && featureEnabled);

        if (toggleAction != null)
        {
            if (presentationVisible && featureEnabled)
                toggleAction.Enable();
            else
                toggleAction.Disable();
        }

        ApplyBeamState();
    }

    private void OnTogglePerformed(InputAction.CallbackContext context)
    {
        ToggleBeam();
    }

    private void CreateToggleAction()
    {
        if (string.IsNullOrWhiteSpace(toggleBinding))
            return;

        toggleAction = new InputAction("Flashlight Toggle", InputActionType.Button, toggleBinding);
        if (!string.IsNullOrWhiteSpace(keyboardToggleBinding))
            toggleAction.AddBinding(keyboardToggleBinding);

        toggleAction.performed += OnTogglePerformed;
        toggleAction.Enable();
    }

    private void CreateModel()
    {
        if (flashlightModel == null)
        {
            Debug.LogWarning("Handheld flashlight has no flashlight model assigned.", this);
            return;
        }

        modelRoot = new GameObject("Flashlight Model Root");
        modelRoot.transform.SetParent(transform, false);
        GameObject model = Instantiate(flashlightModel, modelRoot.transform);
        model.name = "Flashlight Model";
        model.transform.SetLocalPositionAndRotation(
            modelLocalPosition,
            Quaternion.Euler(modelLocalEulerAngles));

        FitModelToPhysicalSize(model);
    }

    private void FitModelToPhysicalSize(GameObject model)
    {
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        float longestDimension = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (longestDimension <= 0.0001f)
            return;

        model.transform.localScale *= modelLongestDimensionMeters / longestDimension;
    }

    private void CreateBeamLight()
    {
        GameObject beamObject = new("Flashlight Beam");
        beamObject.transform.SetParent(transform, false);
        beamObject.transform.SetLocalPositionAndRotation(
            beamLocalPosition,
            Quaternion.Euler(beamLocalEulerAngles));

        beamLight = beamObject.AddComponent<Light>();
        beamLight.type = LightType.Spot;
        beamLight.color = beamColor;
        beamLight.intensity = beamIntensity;
        beamLight.range = beamRange;
        beamLight.spotAngle = beamSpotAngle;
        beamLight.innerSpotAngle = beamSpotAngle * beamInnerSpotAngle;
        beamLight.shadows = beamShadows;
        beamLight.renderMode = LightRenderMode.Auto;
    }

    private void ApplyFeatureState()
    {
        SetRightControllerVisualOpacity(presentationVisible && featureEnabled ? rightControllerOpacity : 1f);

        if (modelRoot != null)
            modelRoot.SetActive(presentationVisible && featureEnabled);

        if (beamLight != null)
            beamLight.gameObject.SetActive(presentationVisible && featureEnabled);

        if (toggleAction != null)
        {
            if (presentationVisible && featureEnabled)
                toggleAction.Enable();
            else
                toggleAction.Disable();
        }

        ApplyBeamState();
    }

    private void ApplyBeamState()
    {
        if (beamLight != null)
            beamLight.enabled = featureEnabled && beamEnabled && beamLight.gameObject.activeSelf;
    }

    private void CreatePoseAttachment()
    {
        GameObject driverObject = new("Flashlight Pose Attachment");
        HandheldPoseAttachment attachment = driverObject.AddComponent<HandheldPoseAttachment>();
        attachment.Initialize(
            transform,
            rightHandName,
            rightHandTrackingPoseName,
            rightControllerName,
            localPosition,
            localEulerAngles);
    }

    private void ConfigureRightControllerVisual()
    {
        rightControllerVisualOpacity.SetController(rightController);
    }

    private void SetRightControllerVisualOpacity(float opacity)
    {
        ConfigureRightControllerVisual();
        rightControllerVisualOpacity.SetOpacity(opacity);
    }

    private Transform FindTransform(string objectName)
    {
        if (string.IsNullOrWhiteSpace(objectName))
            return null;

        Transform[] transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include);
        Transform inactiveMatch = null;
        foreach (Transform candidate in transforms)
        {
            if (candidate == transform || candidate.name != objectName)
                continue;

            if (candidate.gameObject.activeInHierarchy)
                return candidate;

            inactiveMatch = candidate;
        }

        return inactiveMatch;
    }

}
