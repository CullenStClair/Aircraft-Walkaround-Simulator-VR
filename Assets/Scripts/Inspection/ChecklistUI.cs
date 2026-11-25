using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChecklistUI : MonoBehaviour
{
    [SerializeField] private InspectionManager inspectionManager;

    private TextMeshProUGUI progressText;
    private TextMeshProUGUI itemTitleText;
    private TextMeshProUGUI descriptionText;
    private TextMeshProUGUI statusText;
    private Button confirmButton;
    private TextMeshProUGUI confirmButtonText;
    private InspectionPoint activePoint;

    private readonly Color panelColor = new(0.035f, 0.055f, 0.08f, 0.96f);
    private readonly Color accentColor = new(0.2f, 0.65f, 1f, 1f);
    private readonly Color completedColor = new(0.3f, 0.9f, 0.45f, 1f);

    private void Awake()
    {
        if (inspectionManager == null)
            inspectionManager = FindAnyObjectByType<InspectionManager>();

        BuildUI();
    }

    private void OnEnable()
    {
        if (inspectionManager != null)
            inspectionManager.ProgressChanged += OnProgressChanged;
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        if (inspectionManager != null)
            inspectionManager.ProgressChanged -= OnProgressChanged;
    }

    private void OnProgressChanged(int completed, int total)
    {
        RefreshUI();
    }

    private void ConfirmActiveItem()
    {
        if (inspectionManager == null || activePoint == null)
            return;

        inspectionManager.ConfirmInspection(activePoint.Item);
    }

    private void RefreshUI()
    {
        if (inspectionManager == null || progressText == null)
            return;

        progressText.text = $"Progress: {inspectionManager.CompletedCount}/{inspectionManager.TotalCount}";
        activePoint = FindNextIncompletePoint();

        if (activePoint == null)
        {
            itemTitleText.text = "Inspection complete";
            descriptionText.text = "All checklist items have been confirmed.";
            statusText.text = "Complete";
            statusText.color = completedColor;
            confirmButtonText.text = "Completed";
            confirmButton.interactable = false;
            return;
        }

        InspectionItem item = activePoint.Item;
        itemTitleText.text = item != null ? item.title : "Unnamed inspection item";
        descriptionText.text = item != null ? item.description : "No description available.";
        statusText.text = "Not confirmed";
        statusText.color = Color.white;
        confirmButtonText.text = "Confirm inspection";
        confirmButton.interactable = item != null;
    }

    private InspectionPoint FindNextIncompletePoint()
    {
        if (inspectionManager.InspectionPoints == null)
            return null;

        foreach (var point in inspectionManager.InspectionPoints)
        {
            if (point != null && !point.IsComplete)
                return point;
        }

        return null;
    }

    private void BuildUI()
    {
        RectTransform root = CreateRectTransform("ChecklistPanel", transform, new Vector2(0.08f, 0.06f), new Vector2(0.92f, 0.94f));
        Image panelImage = root.gameObject.AddComponent<Image>();
        panelImage.color = panelColor;

        CreateText("Checklist", root, new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.96f), 42, FontStyles.Bold, accentColor);
        progressText = CreateText("Progress", root, new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.83f), 28, FontStyles.Normal, Color.white);
        itemTitleText = CreateText("ItemTitle", root, new Vector2(0.08f, 0.57f), new Vector2(0.92f, 0.70f), 34, FontStyles.Bold, Color.white);
        descriptionText = CreateText("Description", root, new Vector2(0.08f, 0.38f), new Vector2(0.92f, 0.56f), 26, FontStyles.Normal, Color.white);
        descriptionText.alignment = TextAlignmentOptions.TopLeft;
        statusText = CreateText("Status", root, new Vector2(0.08f, 0.27f), new Vector2(0.92f, 0.36f), 24, FontStyles.Italic, Color.white);

        RectTransform buttonTransform = CreateRectTransform("ConfirmButton", root, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.22f));
        Image buttonImage = buttonTransform.gameObject.AddComponent<Image>();
        buttonImage.color = accentColor;
        confirmButton = buttonTransform.gameObject.AddComponent<Button>();
        confirmButton.targetGraphic = buttonImage;
        confirmButton.onClick.AddListener(ConfirmActiveItem);
        confirmButtonText = CreateText("ButtonLabel", buttonTransform, Vector2.zero, Vector2.one, 26, FontStyles.Bold, Color.white);
        confirmButtonText.alignment = TextAlignmentOptions.Center;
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
