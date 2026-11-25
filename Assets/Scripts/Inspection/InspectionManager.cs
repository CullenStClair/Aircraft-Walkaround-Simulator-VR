
using System;
using UnityEngine;

public class InspectionManager : MonoBehaviour
{
    [SerializeField] private InspectionPoint[] inspectionPoints;

    public InspectionPoint[] InspectionPoints => inspectionPoints;
    public int CompletedCount { get; private set; }
    public int TotalCount { get; private set; }

    public event Action<int, int> ProgressChanged;
    public event Action SessionCompleted;

    private void Start()
    {
        StartSession();
    }

    public void StartSession()
    {
        UnsubscribeFromInspectionPoints();

        CompletedCount = 0;
        TotalCount = 0;

        if (inspectionPoints == null)
        {
            Debug.LogWarning("Inspection started without any inspection points.");
            ProgressChanged?.Invoke(CompletedCount, TotalCount);
            return;
        }

        foreach (var point in inspectionPoints)
        {
            if (point == null) continue;

            point.ResetInspection();
            point.Completed += OnInspectionCompleted;
            TotalCount++;
        }

        Debug.Log($"Inspection started: 0/{TotalCount}");
        ProgressChanged?.Invoke(CompletedCount, TotalCount);
    }

    public bool ConfirmInspection(InspectionItem item)
    {
        if (item == null || inspectionPoints == null)
            return false;

        foreach (var point in inspectionPoints)
        {
            if (point == null || point.Item != item)
                continue;

            bool wasComplete = point.IsComplete;
            point.ConfirmInspection();
            return !wasComplete && point.IsComplete;
        }

        return false;
    }

    private void OnInspectionCompleted(InspectionPoint point)
    {
        CompletedCount = 0;
        TotalCount = 0;

        if (inspectionPoints == null)
        {
            ProgressChanged?.Invoke(CompletedCount, TotalCount);
            return;
        }

        foreach (var p in inspectionPoints)
        {
            if (p == null) continue;

            TotalCount++;

            if (p.IsComplete)
                CompletedCount++;
        }

        Debug.Log($"Inspection progress: {CompletedCount}/{TotalCount}");
        ProgressChanged?.Invoke(CompletedCount, TotalCount);

        if (TotalCount > 0 && CompletedCount == TotalCount)
        {
            Debug.Log("All inspection items completed!");
            SessionCompleted?.Invoke();
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromInspectionPoints();
    }

    private void UnsubscribeFromInspectionPoints()
    {
        if (inspectionPoints == null)
            return;

        foreach (var point in inspectionPoints)
        {
            if (point != null)
                point.Completed -= OnInspectionCompleted;
        }
    }
}
