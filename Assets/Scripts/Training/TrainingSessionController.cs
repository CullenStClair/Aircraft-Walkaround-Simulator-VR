using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public enum TrainingSessionState
{
    PreSession,
    Active,
    Paused,
    Summary
}

[DisallowMultipleComponent]
public sealed class TrainingSessionController : MonoBehaviour
{
    [Header("Inspection and feature controllers")]
    [SerializeField] private InspectionManager inspectionManager;
    [SerializeField] private InspectionHighlightController highlightController;
    [SerializeField] private HandheldFlashlight flashlight;
    [SerializeField] private EnvironmentLightingController lightingController;
    [SerializeField] private GameObject checklistCanvas;

    [Header("Optional locomotion references")]
    [Tooltip("Leave empty to discover the existing XRI movement, turn, grab-move, and teleport providers at runtime.")]
    [SerializeField] private Behaviour[] locomotionBehaviours;

    [Header("Preset data")]
    [SerializeField] private TrainingPresetDefinition[] presetDefinitions;
    [SerializeField] private TrainingPresetId defaultPreset = TrainingPresetId.Guided;

    private readonly List<TrainingPresetDefinition> presets = new();
    private readonly Dictionary<TrainingPresetId, Button> presetButtons = new();
    private readonly Dictionary<TrainingPresetId, TextMeshProUGUI> presetButtonLabels = new();
    private readonly Dictionary<Behaviour, bool> originalLocomotionStates = new();

    private Canvas menuCanvas;
    private TextMeshProUGUI menuTitleText;
    private TextMeshProUGUI descriptionText;
    private TextMeshProUGUI statusText;
    private TextMeshProUGUI summaryText;
    private Toggle highlightingToggle;
    private Toggle flashlightToggle;
    private Toggle nightToggle;
    private TextMeshProUGUI highlightingLabel;
    private TextMeshProUGUI flashlightLabel;
    private TextMeshProUGUI nightLabel;
    private Button startButton;
    private Button resetButton;
    private Button endButton;
    private Button resumeButton;
    private Button customButton;
    private TextMeshProUGUI customButtonLabel;

    private TrainingPresetDefinition selectedPreset;
    private TrainingSettings currentSettings = new(true, false, false);
    private TrainingSessionState state;
    private bool locomotionWarningShown;
    private bool presetsInitialized;
    private bool menuVisible;

    public TrainingSessionState State => state;
    public bool IsSessionActive => state == TrainingSessionState.Active || state == TrainingSessionState.Paused;
    public bool IsCustomConfiguration => selectedPreset == null;
    public TrainingSettings CurrentSettings => currentSettings.Clone();
    public event Action<TrainingSessionState> StateChanged;
    public event Action<TrainingSettings> SettingsChanged;

    private void Awake()
    {
        FindReferences();
        LoadPresets();
        FindLocomotionBehaviours();
        BuildMenu();
    }

    private void OnEnable()
    {
        if (inspectionManager != null)
        {
            inspectionManager.SessionCompleted += OnInspectionCompleted;
            inspectionManager.SessionEnded += OnInspectionEnded;
        }
    }

    private void Start()
    {
        menuVisible = true;
        if (flashlight != null)
            flashlight.SetPresentationVisible(false);

        ApplyPreset(FindPreset(defaultPreset));
        SetChecklistVisible(false);
        SetLocomotionEnabled(false);
        SetState(TrainingSessionState.PreSession);
        ShowMenu();
    }

    private void OnDisable()
    {
        if (inspectionManager != null)
        {
            inspectionManager.SessionCompleted -= OnInspectionCompleted;
            inspectionManager.SessionEnded -= OnInspectionEnded;
        }
    }

    private void OnDestroy()
    {
        foreach (TrainingPresetDefinition preset in presets)
        {
            if (preset != null && preset.name.EndsWith(" (Runtime)", StringComparison.Ordinal))
                Destroy(preset);
        }
    }

    public void SelectPreset(TrainingPresetId presetId)
    {
        TrainingPresetDefinition preset = FindPreset(presetId);
        if (preset == null)
            return;

        ApplyPreset(preset);
        RefreshMenu();
    }

    public void SetHighlightingEnabled(bool enabled)
    {
        if (currentSettings.highlightingEnabled == enabled)
            return;

        ResolveFeatureReferences();
        currentSettings.highlightingEnabled = enabled;
        MarkCustomConfiguration();
        if (highlightController != null)
            highlightController.SetHighlightingEnabled(enabled);
        RaiseSettingsChanged();
    }

    public void SetFlashlightFeatureEnabled(bool enabled)
    {
        if (currentSettings.flashlightFeatureEnabled == enabled)
            return;

        ResolveFeatureReferences();
        currentSettings.flashlightFeatureEnabled = enabled;
        MarkCustomConfiguration();
        if (flashlight != null)
            flashlight.SetFeatureEnabled(enabled);
        RaiseSettingsChanged();
    }

    public void SetNightModeEnabled(bool enabled)
    {
        if (currentSettings.nightModeEnabled == enabled)
            return;

        ResolveFeatureReferences();
        currentSettings.nightModeEnabled = enabled;
        MarkCustomConfiguration();
        if (lightingController != null)
            lightingController.SetNightModeEnabled(enabled);
        RaiseSettingsChanged();
    }

    public void StartTraining()
    {
        if (inspectionManager == null)
            return;

        inspectionManager.StartSession();
        SetLocomotionEnabled(true);
        SetState(TrainingSessionState.Active);
        HideMenu();
    }

    public void ResetTraining()
    {
        if (inspectionManager == null)
            return;

        inspectionManager.ResetSession();
        SetLocomotionEnabled(true);
        SetState(TrainingSessionState.Active);
        HideMenu();
    }

    public void EndTraining()
    {
        if (inspectionManager != null)
            inspectionManager.EndSession();

        SetChecklistVisible(false);
        SetLocomotionEnabled(false);
        SetState(TrainingSessionState.Summary);
        ShowMenu();
    }

    public void ResumeTraining()
    {
        if (state != TrainingSessionState.Paused)
            return;

        SetLocomotionEnabled(true);
        SetState(TrainingSessionState.Active);
        HideMenu();
    }

    public void OpenOptions()
    {
        if (state != TrainingSessionState.Active)
            return;

        SetLocomotionEnabled(false);
        SetState(TrainingSessionState.Paused);
        ShowMenu();
    }

    private void ApplyPreset(TrainingPresetDefinition preset)
    {
        if (preset == null)
            return;

        ResolveFeatureReferences();
        selectedPreset = preset;
        currentSettings = preset.Settings.Clone();

        if (highlightController != null)
            highlightController.SetHighlightingEnabled(currentSettings.highlightingEnabled);
        if (flashlight != null)
            flashlight.SetFeatureEnabled(currentSettings.flashlightFeatureEnabled);
        if (lightingController != null)
            lightingController.SetNightModeEnabled(currentSettings.nightModeEnabled);

        RaiseSettingsChanged();
    }

    public void SelectCustomConfiguration()
    {
        selectedPreset = null;
        RefreshMenu();
    }

    private void MarkCustomConfiguration()
    {
        selectedPreset = null;
    }

    private void RaiseSettingsChanged()
    {
        SettingsChanged?.Invoke(currentSettings.Clone());
        RefreshMenu();
    }

    private void OnInspectionCompleted()
    {
        if (inspectionManager != null)
            inspectionManager.EndSession();

        SetChecklistVisible(false);
        SetLocomotionEnabled(false);
        SetState(TrainingSessionState.Summary);
        ShowMenu();
    }

    private void OnInspectionEnded()
    {
        if (state == TrainingSessionState.Active || state == TrainingSessionState.Paused)
        {
            SetChecklistVisible(false);
            SetLocomotionEnabled(false);
            SetState(TrainingSessionState.Summary);
            ShowMenu();
        }
    }

    private void SetState(TrainingSessionState newState)
    {
        state = newState;
        StateChanged?.Invoke(state);
        RefreshMenu();
    }

    private void FindReferences()
    {
        if (inspectionManager == null)
            inspectionManager = FindSceneComponent<InspectionManager>();
        if (highlightController == null)
            highlightController = FindSceneComponent<InspectionHighlightController>();
        if (flashlight == null)
            flashlight = FindSceneComponent<HandheldFlashlight>();
        if (lightingController == null)
            lightingController = FindSceneComponent<EnvironmentLightingController>();
        if (checklistCanvas == null)
        {
            GameObject checklistObject = GameObject.Find("ChecklistCanvas");
            checklistCanvas = checklistObject;
        }
    }

    private void ResolveFeatureReferences()
    {
        if (highlightController == null)
            highlightController = FindSceneComponent<InspectionHighlightController>();
        if (flashlight == null)
            flashlight = FindSceneComponent<HandheldFlashlight>();
        if (lightingController == null)
            lightingController = FindSceneComponent<EnvironmentLightingController>();
    }

    private void LoadPresets()
    {
        if (presetsInitialized)
            return;

        presetsInitialized = true;
        AddPresets(presetDefinitions);
        AddPresets(Resources.LoadAll<TrainingPresetDefinition>("TrainingPresets"));

        AddBuiltInPresetIfMissing(
            TrainingPresetId.Guided,
            "Guided",
            "Follow the checklist with aircraft highlighting enabled.",
            new TrainingSettings(true, false, false));
        AddBuiltInPresetIfMissing(
            TrainingPresetId.Independent,
            "Independent",
            "Use the checklist with aircraft highlighting disabled by default.",
            new TrainingSettings(false, false, false));

        presets.Sort((left, right) => left.PresetId.CompareTo(right.PresetId));
    }

    private void AddPresets(IEnumerable<TrainingPresetDefinition> definitions)
    {
        if (definitions == null)
            return;

        foreach (TrainingPresetDefinition definition in definitions)
        {
            if (definition != null && FindPreset(definition.PresetId) == null)
                presets.Add(definition);
        }
    }

    private void AddBuiltInPresetIfMissing(
        TrainingPresetId presetId,
        string displayName,
        string description,
        TrainingSettings settings)
    {
        if (FindPreset(presetId) == null)
            presets.Add(TrainingPresetDefinition.CreateRuntime(presetId, displayName, description, settings));
    }

    private TrainingPresetDefinition FindPreset(TrainingPresetId presetId)
    {
        LoadPresets();
        foreach (TrainingPresetDefinition preset in presets)
        {
            if (preset != null && preset.PresetId == presetId)
                return preset;
        }

        return null;
    }

    private static T FindSceneComponent<T>() where T : Component
    {
        T[] components = FindObjectsByType<T>(FindObjectsInactive.Include);
        return components.Length > 0 ? components[0] : null;
    }

    private void FindLocomotionBehaviours()
    {
        if (locomotionBehaviours == null || locomotionBehaviours.Length == 0)
        {
            List<Behaviour> discovered = new();
            Behaviour[] behaviours = FindObjectsByType<Behaviour>(FindObjectsInactive.Include);
            foreach (Behaviour behaviour in behaviours)
            {
                if (behaviour == null || !IsLocomotionBehaviour(behaviour.GetType().Name))
                    continue;

                discovered.Add(behaviour);
            }

            locomotionBehaviours = discovered.ToArray();
        }

        foreach (Behaviour behaviour in locomotionBehaviours)
        {
            if (behaviour != null && !originalLocomotionStates.ContainsKey(behaviour))
                originalLocomotionStates.Add(behaviour, behaviour.enabled);
        }

        if (locomotionBehaviours.Length == 0 && !locomotionWarningShown)
        {
            Debug.LogWarning("Training menu did not find any locomotion providers to gate.", this);
            locomotionWarningShown = true;
        }
    }

    private static bool IsLocomotionBehaviour(string typeName)
    {
        return typeName.Contains("MoveProvider", StringComparison.Ordinal)
            || typeName.Contains("TurnProvider", StringComparison.Ordinal)
            || typeName.Contains("TeleportationProvider", StringComparison.Ordinal)
            || typeName.Contains("ClimbProvider", StringComparison.Ordinal);
    }

    private void SetLocomotionEnabled(bool enabled)
    {
        foreach (Behaviour behaviour in locomotionBehaviours)
        {
            if (behaviour == null)
                continue;

            behaviour.enabled = enabled
                ? originalLocomotionStates.GetValueOrDefault(behaviour, true)
                : false;
        }
    }

    private void SetChecklistVisible(bool visible)
    {
        if (checklistCanvas != null)
        {
            HandheldClipboard clipboard = checklistCanvas.GetComponent<HandheldClipboard>();
            if (clipboard != null)
                clipboard.SetPresentationVisible(visible);
        }

        if (checklistCanvas != null)
            checklistCanvas.SetActive(visible);
    }

    private void BuildMenu()
    {
        GameObject menuObject = new("TrainingMenuCanvas");
        menuCanvas = menuObject.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.WorldSpace;
        menuCanvas.worldCamera = Camera.main;
        menuCanvas.sortingOrder = 20;

        CanvasScaler scaler = menuObject.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;
        menuObject.AddComponent<GraphicRaycaster>();
        menuObject.AddComponent<TrackedDeviceRaycaster>();

        RectTransform canvasRect = menuObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(1000f, 700f);
        canvasRect.localScale = Vector3.one * 0.001f;

        RectTransform panel = CreateRectTransform("Panel", canvasRect, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f));
        Image panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = new Color(0.025f, 0.045f, 0.075f, 0.98f);

        menuTitleText = CreateText("Title", panel, new Vector2(0.06f, 0.88f), new Vector2(0.94f, 0.96f), 42, FontStyles.Bold, Color.white);
        menuTitleText.alignment = TextAlignmentOptions.Center;
        descriptionText = CreateText("Description", panel, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.87f), 22, FontStyles.Normal, Color.white);
        descriptionText.alignment = TextAlignmentOptions.Center;

        CreatePresetButton(panel, TrainingPresetId.Guided, new Vector2(0.08f, 0.64f), new Vector2(0.30f, 0.75f));
        CreatePresetButton(panel, TrainingPresetId.Independent, new Vector2(0.39f, 0.64f), new Vector2(0.61f, 0.75f));
        CreateCustomButton(panel, new Vector2(0.70f, 0.64f), new Vector2(0.92f, 0.75f));

        highlightingToggle = CreateToggle(panel, "HighlightingToggle", "Aircraft highlighting", new Vector2(0.10f, 0.52f), new Vector2(0.90f, 0.59f), out highlightingLabel);
        flashlightToggle = CreateToggle(panel, "FlashlightToggle", "Handheld flashlight", new Vector2(0.10f, 0.44f), new Vector2(0.90f, 0.51f), out flashlightLabel);
        nightToggle = CreateToggle(panel, "NightToggle", "Night environment", new Vector2(0.10f, 0.36f), new Vector2(0.90f, 0.43f), out nightLabel);
        highlightingToggle.onValueChanged.AddListener(SetHighlightingEnabled);
        flashlightToggle.onValueChanged.AddListener(SetFlashlightFeatureEnabled);
        nightToggle.onValueChanged.AddListener(SetNightModeEnabled);

        statusText = CreateText("Status", panel, new Vector2(0.08f, 0.26f), new Vector2(0.92f, 0.34f), 20, FontStyles.Normal, new Color(0.7f, 0.85f, 1f, 1f));
        statusText.alignment = TextAlignmentOptions.Center;
        summaryText = CreateText("Summary", panel, new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.27f), 22, FontStyles.Bold, new Color(0.35f, 0.95f, 0.55f, 1f));
        summaryText.alignment = TextAlignmentOptions.Center;

        startButton = CreateButton(panel, "StartButton", "Start training", new Vector2(0.08f, 0.06f), new Vector2(0.28f, 0.15f), StartTraining);
        resetButton = CreateButton(panel, "ResetButton", "Reset session", new Vector2(0.31f, 0.06f), new Vector2(0.49f, 0.15f), ResetTraining);
        endButton = CreateButton(panel, "EndButton", "End training", new Vector2(0.52f, 0.06f), new Vector2(0.70f, 0.15f), EndTraining);
        resumeButton = CreateButton(panel, "ResumeButton", "Resume training", new Vector2(0.72f, 0.06f), new Vector2(0.92f, 0.15f), ResumeTraining);

        menuCanvas.enabled = false;
    }

    private void CreatePresetButton(Transform parent, TrainingPresetId presetId, Vector2 anchorMin, Vector2 anchorMax)
    {
        Button button = CreateButton(parent, $"{presetId}PresetButton", presetId.ToString(), anchorMin, anchorMax, () => SelectPreset(presetId));
        presetButtons[presetId] = button;
        presetButtonLabels[presetId] = button.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void CreateCustomButton(Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        customButton = CreateButton(parent, "CustomPresetButton", "Custom", anchorMin, anchorMax, SelectCustomConfiguration);
        customButtonLabel = customButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    private Button CreateButton(Transform parent, string objectName, string label, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform rect = CreateRectTransform(objectName, parent, anchorMin, anchorMax);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.10f, 0.35f, 0.58f, 1f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        TextMeshProUGUI text = CreateText("Label", rect, Vector2.zero, Vector2.one, 24, FontStyles.Bold, Color.white);
        text.alignment = TextAlignmentOptions.Center;
        text.text = label;
        ConfigureAutoSizing(text, 12f, 24f);
        return button;
    }

    private Toggle CreateToggle(Transform parent, string objectName, string label, Vector2 anchorMin, Vector2 anchorMax, out TextMeshProUGUI labelText)
    {
        RectTransform rect = CreateRectTransform(objectName, parent, anchorMin, anchorMax);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.06f, 0.12f, 0.19f, 1f);
        Toggle toggle = rect.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = image;
        toggle.isOn = false;
        labelText = CreateText("Label", rect, new Vector2(0.05f, 0f), new Vector2(0.95f, 1f), 24, FontStyles.Normal, Color.white);
        labelText.text = label;
        ConfigureAutoSizing(labelText, 12f, 24f);
        return toggle;
    }

    private void ShowMenu()
    {
        if (menuCanvas == null)
            return;

        menuVisible = true;
        UpdateEquipmentPresentation();
        PositionMenuInFrontOfCamera();
        menuCanvas.enabled = true;
        RefreshMenu();
    }

    private void HideMenu()
    {
        menuVisible = false;
        UpdateEquipmentPresentation();

        if (menuCanvas != null)
            menuCanvas.enabled = false;
    }

    private void UpdateEquipmentPresentation()
    {
        bool showTrainingEquipment = state == TrainingSessionState.Active && !menuVisible;
        SetChecklistVisible(showTrainingEquipment);

        if (flashlight != null)
            flashlight.SetPresentationVisible(showTrainingEquipment && currentSettings.flashlightFeatureEnabled);
    }

    private void PositionMenuInFrontOfCamera()
    {
        Camera camera = Camera.main;
        if (camera == null || menuCanvas == null)
            return;

        Vector3 forward = Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.001f)
            forward = camera.transform.forward.normalized;

        Transform menuTransform = menuCanvas.transform;
        menuTransform.position = camera.transform.position + forward * 1.25f;
        menuTransform.position += Vector3.down * 0.05f;
        menuTransform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }

    private void RefreshMenu()
    {
        if (menuCanvas == null)
            return;

        bool isPreSession = state == TrainingSessionState.PreSession;
        bool isPaused = state == TrainingSessionState.Paused;
        bool isSummary = state == TrainingSessionState.Summary;

        menuTitleText.text = isSummary ? "Training summary" : isPaused ? "Training options" : "Aircraft walkaround training";
        descriptionText.text = selectedPreset != null
            ? selectedPreset.Description
            : "Use the current settings as a custom configuration.";
        summaryText.text = isSummary && inspectionManager != null
            ? $"Checklist progress: {inspectionManager.CompletedCount}/{inspectionManager.TotalCount} items"
            : string.Empty;
        statusText.text = isPreSession
            ? "Choose a preset and settings, then start when ready."
            : isPaused
                ? "Training is paused while options are open."
                : isSummary
                    ? "The session has ended. Start a new session to continue."
                    : string.Empty;

        startButton.gameObject.SetActive(isPreSession || isSummary);
        resetButton.gameObject.SetActive(isPaused || isSummary);
        endButton.gameObject.SetActive(isPaused);
        resumeButton.gameObject.SetActive(isPaused);
        startButton.GetComponentInChildren<TextMeshProUGUI>().text = isSummary ? "Start new training" : "Start training";

        if (highlightingToggle != null)
            highlightingToggle.SetIsOnWithoutNotify(currentSettings.highlightingEnabled);
        if (flashlightToggle != null)
            flashlightToggle.SetIsOnWithoutNotify(currentSettings.flashlightFeatureEnabled);
        if (nightToggle != null)
            nightToggle.SetIsOnWithoutNotify(currentSettings.nightModeEnabled);

        if (highlightingLabel != null)
            highlightingLabel.text = $"Aircraft highlighting: {(currentSettings.highlightingEnabled ? "ON" : "OFF")}";
        if (flashlightLabel != null)
            flashlightLabel.text = $"Flashlight feature: {(currentSettings.flashlightFeatureEnabled ? "ON" : "OFF")}";
        if (nightLabel != null)
            nightLabel.text = $"Night environment: {(currentSettings.nightModeEnabled ? "ON" : "OFF")}";

        foreach (TrainingPresetDefinition preset in presets)
        {
            if (preset == null || !presetButtons.TryGetValue(preset.PresetId, out Button button))
                continue;

            Image image = button.targetGraphic as Image;
            if (image != null)
                image.color = preset == selectedPreset
                    ? new Color(0.15f, 0.62f, 0.32f, 1f)
                    : new Color(0.10f, 0.35f, 0.58f, 1f);

            if (presetButtonLabels.TryGetValue(preset.PresetId, out TextMeshProUGUI label))
                label.text = preset.DisplayName;
        }

        if (customButton != null)
        {
            Image image = customButton.targetGraphic as Image;
            if (image != null)
                image.color = IsCustomConfiguration
                    ? new Color(0.15f, 0.62f, 0.32f, 1f)
                    : new Color(0.10f, 0.35f, 0.58f, 1f);
        }

        if (customButtonLabel != null)
            customButtonLabel.text = "Custom";
    }

    private static RectTransform CreateRectTransform(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject child = new(objectName, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        RectTransform rect = child.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static TextMeshProUGUI CreateText(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, int fontSize, FontStyles fontStyle, Color color)
    {
        RectTransform rect = CreateRectTransform(objectName, parent, anchorMin, anchorMax);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        if (text.font == null)
            text.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Truncate;
        text.raycastTarget = false;
        return text;
    }

    private static void ConfigureAutoSizing(TextMeshProUGUI text, float minimumSize, float maximumSize)
    {
        text.enableAutoSizing = true;
        text.fontSizeMin = minimumSize;
        text.fontSizeMax = maximumSize;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Masking;
    }
}
