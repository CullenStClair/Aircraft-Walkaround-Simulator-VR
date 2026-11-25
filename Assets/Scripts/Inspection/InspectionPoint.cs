
using System;
using UnityEngine;

public class InspectionPoint : MonoBehaviour
{
    [SerializeField] private InspectionItem item;
    [SerializeField] private Renderer markerRenderer;
    [SerializeField] private Color completedColor = Color.green;

    public InspectionItem Item => item;
    public bool IsComplete { get; private set; }

    public event Action<InspectionPoint> Completed;

    private Color originalColor;

    private void Awake()
    {
        if (markerRenderer != null)
            originalColor = markerRenderer.material.color;
    }

    public void ConfirmInspection()
    {
        if (IsComplete || item == null)
            return;

        IsComplete = true;

        if (markerRenderer != null)
            markerRenderer.material.color = completedColor;

        Debug.Log($"Completed: {item.title}");

        Completed?.Invoke(this);
    }

    public void ResetInspection()
    {
        IsComplete = false;

        if (markerRenderer != null)
            markerRenderer.material.color = originalColor;
    }
}
