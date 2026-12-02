using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChecklistUI : MonoBehaviour
{
    [SerializeField] private InspectionManager inspectionManager;
    [SerializeField] private InspectionHighlightController highlightController;
    [SerializeField] private TrainingSessionController trainingSessionController;

    private TextMeshProUGUI progressText;
    private TextMeshProUGUI currentSectionProgressText;
    private TextMeshProUGUI sectionHeadingText;
    private TextMeshProUGUI itemTitleText;
    private TextMeshProUGUI descriptionText;
    private Button confirmButton;
    private TextMeshProUGUI confirmButtonText;
    private RectTransform confirmButtonTransform;
    private Button highlightButton;
    private TextMeshProUGUI highlightButtonText;
    private RectTransform highlightButtonTransform;
    private Button optionsButton;
    private InspectionPoint activePoint;
    private InspectionSection displayedSection;

    private readonly Color panelColor = new(0.035f, 0.055f, 0.08f, 0.96f);
    private readonly Color accentColor = new(0.2f, 0.65f, 1f, 1f);
    private readonly Color completedColor = new(0.3f, 0.9f, 0.45f, 1f);

    private void Awake()
    {
        if (inspectionManager == null)
            inspectionManager = FindAnyObjectByType<InspectionManager>();
        if (highlightController == null)
            highlightController = FindAnyObjectByType<InspectionHighlightController>();
        if (trainingSessionController == null)
            trainingSessionController = FindAnyObjectByType<TrainingSessionController>();

        BuildUI();
    }

    private void OnEnable()
    {
        if (inspectionManager != null)
        {
            inspectionManager.ProgressChanged += OnProgressChanged;
            inspectionManager.ActiveItemChanged += OnActiveItemChanged;
        }
        if (highlightController != null)
            highlightController.EnabledChanged += OnHighlightingEnabledChanged;
        if (trainingSessionController != null)
            trainingSessionController.StateChanged += OnTrainingStateChanged;

        RefreshUI();
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        if (inspectionManager != null)
        {
            inspectionManager.ProgressChanged -= OnProgressChanged;
            inspectionManager.ActiveItemChanged -= OnActiveItemChanged;
        }
        if (highlightController != null)
            highlightController.EnabledChanged -= OnHighlightingEnabledChanged;
        if (trainingSessionController != null)
            trainingSessionController.StateChanged -= OnTrainingStateChanged;
    }

    private void OnProgressChanged(int completed, int total)
    {
        RefreshUI();
    }

    private void OnActiveItemChanged(InspectionPoint point)
    {
        RefreshUI();
    }

    private void OnHighlightingEnabledChanged(bool enabled)
    {
        RefreshUI();
    }

    private void OnTrainingStateChanged(TrainingSessionState newState)
    {
        RefreshUI();
    }

    private void OpenTrainingOptions()
    {
        if (trainingSessionController != null)
            trainingSessionController.OpenOptions();
    }

    private void ConfirmActiveItem()
    {
        if (inspectionManager == null || activePoint == null)
            return;

        inspectionManager.ConfirmInspection(activePoint.Item);
    }

    private void HighlightActiveItem()
    {
        if (highlightController == null)
            return;

        highlightController.ReplayActiveHighlight();
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (inspectionManager == null || progressText == null)
            return;

        bool sessionActive = inspectionManager.IsSessionActive;
        if (!sessionActive)
        {
            progressText.text = "Training session not started";
            currentSectionProgressText.text = string.Empty;
            sectionHeadingText.text = "Training options";
            itemTitleText.text = "Start a training session";
            descriptionText.text = "Choose a preset and start training from the configuration menu.";
            descriptionText.color = Color.white;
            descriptionText.fontStyle = FontStyles.Normal;
            confirmButtonText.text = "Unavailable";
            confirmButton.interactable = false;
            if (highlightButton != null)
                highlightButton.gameObject.SetActive(false);
            if (optionsButton != null)
                optionsButton.gameObject.SetActive(false);
            return;
        }

        activePoint = inspectionManager.ActivePoint;
        if (activePoint != null && activePoint.Item != null && activePoint.Item.section != null)
            displayedSection = activePoint.Item.section;

        int currentSectionCompleted = inspectionManager.GetSectionCompletedCount(displayedSection);
        int currentSectionTotal = inspectionManager.GetSectionItemCount(displayedSection);
        progressText.text = $"Sections completed: {inspectionManager.CompletedSectionCount}/{inspectionManager.TotalSectionCount}";
        currentSectionProgressText.text = $"Items in section: {currentSectionCompleted}/{currentSectionTotal}";

        bool canHighlight = highlightController != null
            && highlightController.IsHighlightingEnabled
            && activePoint != null
            && highlightController.CanHighlightActiveItem;
        if (highlightButton != null)
        {
            highlightButton.gameObject.SetActive(canHighlight);
            highlightButton.interactable = canHighlight;
        }
        SetActionButtonLayout(canHighlight);
        if (optionsButton != null)
            optionsButton.gameObject.SetActive(trainingSessionController != null);

        if (activePoint == null)
        {
            sectionHeadingText.text = "Inspection complete";
            itemTitleText.text = "Inspection complete";
            descriptionText.text = "All checklist items have been confirmed.";
            descriptionText.color = completedColor;
            descriptionText.fontStyle = FontStyles.Italic;
            descriptionText.alignment = TextAlignmentOptions.BottomLeft;
            confirmButtonText.text = "Completed";
            confirmButton.interactable = false;
            return;
        }

        InspectionItem item = activePoint.Item;
        sectionHeadingText.text = item != null && item.section != null
            ? item.section.displayName
            : "Inspection";
        itemTitleText.text = item != null ? item.title : "Unnamed inspection item";
        descriptionText.text = item != null ? item.description : "No description available.";
        descriptionText.color = Color.white;
        descriptionText.fontStyle = FontStyles.Normal;
        descriptionText.alignment = TextAlignmentOptions.TopLeft;
        confirmButtonText.text = "Confirm inspection";
        confirmButton.interactable = item != null;
    }

    private void SetActionButtonLayout(bool showHighlightButton)
    {
        if (confirmButtonTransform != null)
        {
            confirmButtonTransform.anchorMin = new Vector2(0.08f, 0.05f);
            confirmButtonTransform.anchorMax = showHighlightButton
                ? new Vector2(0.48f, 0.14f)
                : new Vector2(0.92f, 0.14f);
            confirmButtonTransform.offsetMin = Vector2.zero;
            confirmButtonTransform.offsetMax = Vector2.zero;
        }

        if (highlightButtonTransform != null)
        {
            highlightButtonTransform.anchorMin = new Vector2(0.52f, 0.05f);
            highlightButtonTransform.anchorMax = new Vector2(0.92f, 0.14f);
            highlightButtonTransform.offsetMin = Vector2.zero;
            highlightButtonTransform.offsetMax = Vector2.zero;
        }
    }

    private void BuildUI()
    {
        RectTransform root = CreateRectTransform("ChecklistPanel", transform, new Vector2(0.08f, 0.06f), new Vector2(0.92f, 0.94f));
        Image panelImage = root.gameObject.AddComponent<Image>();
        panelImage.color = panelColor;

        progressText = CreateText("Progress", root, new Vector2(0.08f, 0.87f), new Vector2(0.76f, 0.93f), 24, FontStyles.Normal, Color.white);
        currentSectionProgressText = CreateText("CurrentSectionProgress", root, new Vector2(0.08f, 0.80f), new Vector2(0.92f, 0.86f), 22, FontStyles.Normal, Color.white);
        sectionHeadingText = CreateText("SectionHeading", root, new Vector2(0.08f, 0.73f), new Vector2(0.92f, 0.79f), 24, FontStyles.Bold, accentColor);
        itemTitleText = CreateText("ItemTitle", root, new Vector2(0.08f, 0.43f), new Vector2(0.92f, 0.71f), 36, FontStyles.Bold, Color.white);
        itemTitleText.alignment = TextAlignmentOptions.TopLeft;
        descriptionText = CreateText("Description", root, new Vector2(0.08f, 0.15f), new Vector2(0.92f, 0.41f), 28, FontStyles.Normal, Color.white);
        descriptionText.alignment = TextAlignmentOptions.TopLeft;

        ConfigureAutoSizing(progressText, 14f, 24f);
        ConfigureAutoSizing(currentSectionProgressText, 14f, 22f);
        ConfigureAutoSizing(sectionHeadingText, 14f, 24f);
        ConfigureAutoSizing(itemTitleText, 14f, 36f);
        ConfigureAutoSizing(descriptionText, 14f, 28f);

        confirmButtonTransform = CreateRectTransform("ConfirmButton", root, new Vector2(0.08f, 0.05f), new Vector2(0.48f, 0.14f));
        Image buttonImage = confirmButtonTransform.gameObject.AddComponent<Image>();
        buttonImage.color = accentColor;
        confirmButton = confirmButtonTransform.gameObject.AddComponent<Button>();
        confirmButton.targetGraphic = buttonImage;
        confirmButton.onClick.AddListener(ConfirmActiveItem);
        confirmButtonText = CreateText("ButtonLabel", confirmButtonTransform, Vector2.zero, Vector2.one, 26, FontStyles.Bold, Color.white);
        confirmButtonText.alignment = TextAlignmentOptions.Center;
        ConfigureAutoSizing(confirmButtonText, 10f, 18f);

        if (highlightController != null)
        {
            highlightButtonTransform = CreateRectTransform("HighlightButton", root, new Vector2(0.52f, 0.05f), new Vector2(0.92f, 0.14f));
            Image highlightImage = highlightButtonTransform.gameObject.AddComponent<Image>();
            highlightImage.color = new Color(1f, 0.72f, 0.08f, 1f);
            highlightButton = highlightButtonTransform.gameObject.AddComponent<Button>();
            highlightButton.targetGraphic = highlightImage;
            highlightButton.onClick.AddListener(HighlightActiveItem);
            highlightButtonText = CreateText("ButtonLabel", highlightButtonTransform, Vector2.zero, Vector2.one, 26, FontStyles.Bold, Color.white);
            highlightButtonText.alignment = TextAlignmentOptions.Center;
            highlightButtonText.text = "Highlight target";
            ConfigureAutoSizing(highlightButtonText, 10f, 18f);
            highlightButton.gameObject.SetActive(false);
        }

        if (trainingSessionController != null)
        {
            RectTransform optionsButtonTransform = CreateRectTransform("OptionsButton", root, new Vector2(0.78f, 0.865f), new Vector2(0.92f, 0.945f));
            Image optionsImage = optionsButtonTransform.gameObject.AddComponent<Image>();
            optionsImage.color = new Color(0.1f, 0.35f, 0.58f, 1f);
            optionsButton = optionsButtonTransform.gameObject.AddComponent<Button>();
            optionsButton.targetGraphic = optionsImage;
            optionsButton.onClick.AddListener(OpenTrainingOptions);
            TextMeshProUGUI optionsText = CreateText("ButtonLabel", optionsButtonTransform, Vector2.zero, Vector2.one, 18, FontStyles.Bold, Color.white);
            optionsText.alignment = TextAlignmentOptions.Center;
            optionsText.text = "Options";
            ConfigureAutoSizing(optionsText, 10f, 18f);
        }
    }

    private static void ConfigureAutoSizing(TextMeshProUGUI text, float minimumSize, float maximumSize)
    {
        text.enableAutoSizing = true;
        text.fontSizeMin = minimumSize;
        text.fontSizeMax = maximumSize;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Masking;
    }

    private static RectTransform CreateRectTransform(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject child = new(objectName, typeof(RectTransform));
        child.transform.SetParent(parent, false);

        RectTransform rectTransform = child.GetComponent<RectTransform>();
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        return rectTransform;
    }

    private static TextMeshProUGUI CreateText(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, int fontSize, FontStyles fontStyle, Color color)
    {
        RectTransform rectTransform = CreateRectTransform(objectName, parent, anchorMin, anchorMax);
        TextMeshProUGUI text = rectTransform.gameObject.AddComponent<TextMeshProUGUI>();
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

}
