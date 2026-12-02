using System;
using System.Collections.Generic;
using UnityEngine;

public class InspectionManager : MonoBehaviour
{
    [SerializeField] private InspectionPoint[] inspectionPoints;
    [SerializeField] private bool startOnAwake = true;

    private readonly List<InspectionPoint> orderedPoints = new();
    private readonly List<InspectionSection> orderedSections = new();
    private readonly HashSet<InspectionPoint> completedPoints = new();

    public IReadOnlyList<InspectionPoint> InspectionPoints => orderedPoints;
    public InspectionPoint ActivePoint { get; private set; }
    public int CompletedCount { get; private set; }
    public int TotalCount => orderedPoints.Count;
    public int CompletedSectionCount { get; private set; }
    public int TotalSectionCount => orderedSections.Count;
    public bool IsSessionActive { get; private set; }

    public event Action<int, int> ProgressChanged;
    public event Action<InspectionPoint> ActiveItemChanged;
    public event Action SessionStarted;
    public event Action SessionCompleted;
    public event Action SessionEnded;

    private void Start()
    {
        if (startOnAwake)
            StartSession();
    }

    public void StartSession()
    {
        IsSessionActive = true;
        completedPoints.Clear();
        orderedPoints.Clear();

        if (inspectionPoints != null)
        {
            foreach (InspectionPoint point in inspectionPoints)
            {
                if (point != null)
                    orderedPoints.Add(point);
            }
        }

        orderedPoints.Sort(ComparePoints);
        BuildOrderedSections();
        ValidateConfiguration();

        RecalculateProgress();
        SetActivePoint(FindNextIncompletePoint());
        SessionStarted?.Invoke();
        Debug.Log($"Inspection started: 0/{TotalCount}");
        ProgressChanged?.Invoke(CompletedCount, TotalCount);
    }

    public void ResetSession()
    {
        StartSession();
    }

    public void EndSession()
    {
        if (!IsSessionActive)
            return;

        IsSessionActive = false;
        SessionEnded?.Invoke();
    }

    public bool ConfirmInspection(InspectionItem item)
    {
        if (!IsSessionActive || item == null)
            return false;

        foreach (InspectionPoint point in orderedPoints)
        {
            if (point == null || point.Item != item || completedPoints.Contains(point))
                continue;

            completedPoints.Add(point);
            RecalculateProgress();
            SetActivePoint(FindNextIncompletePoint());
            ProgressChanged?.Invoke(CompletedCount, TotalCount);

            Debug.Log($"Inspection progress: {CompletedCount}/{TotalCount}");
            if (TotalCount > 0 && CompletedCount == TotalCount)
            {
                Debug.Log("All inspection items completed!");
                SessionCompleted?.Invoke();
            }

            return true;
        }

        return false;
    }

    public bool IsComplete(InspectionPoint point)
    {
        return point != null && completedPoints.Contains(point);
    }

    public int GetSectionItemCount(InspectionSection section)
    {
        if (section == null)
            return 0;

        int count = 0;
        foreach (InspectionPoint point in orderedPoints)
        {
            if (point.Item != null && point.Item.section == section)
                count++;
        }

        return count;
    }

    public int GetSectionCompletedCount(InspectionSection section)
    {
        if (section == null)
            return 0;

        int count = 0;
        foreach (InspectionPoint point in orderedPoints)
        {
            if (point.Item != null && point.Item.section == section && IsComplete(point))
                count++;
        }

        return count;
    }

    private InspectionPoint FindNextIncompletePoint()
    {
        foreach (InspectionPoint point in orderedPoints)
        {
            if (!IsComplete(point))
                return point;
        }

        return null;
    }

    private void SetActivePoint(InspectionPoint point)
    {
        if (ActivePoint == point)
            return;

        ActivePoint = point;
        ActiveItemChanged?.Invoke(ActivePoint);
    }

    private void BuildOrderedSections()
    {
        orderedSections.Clear();
        foreach (InspectionPoint point in orderedPoints)
        {
            InspectionSection section = point.Item != null ? point.Item.section : null;
            if (section != null && !orderedSections.Contains(section))
                orderedSections.Add(section);
        }
    }

    private void RecalculateProgress()
    {
        CompletedCount = completedPoints.Count;
        CompletedSectionCount = 0;

        foreach (InspectionSection section in orderedSections)
        {
            int itemCount = GetSectionItemCount(section);
            if (itemCount > 0 && GetSectionCompletedCount(section) == itemCount)
                CompletedSectionCount++;
        }
    }

    private static int ComparePoints(InspectionPoint left, InspectionPoint right)
    {
        if (left == right) return 0;
        if (left == null) return 1;
        if (right == null) return -1;

        InspectionItem leftItem = left.Item;
        InspectionItem rightItem = right.Item;
        if (leftItem == rightItem) return 0;
        if (leftItem == null) return 1;
        if (rightItem == null) return -1;

        int sectionOrder = CompareSections(leftItem.section, rightItem.section);
        if (sectionOrder != 0) return sectionOrder;

        int itemOrder = leftItem.order.CompareTo(rightItem.order);
        if (itemOrder != 0) return itemOrder;

        return string.CompareOrdinal(leftItem.itemId, rightItem.itemId);
    }

    private static int CompareSections(InspectionSection left, InspectionSection right)
    {
        if (left == right) return 0;
        if (left == null) return 1;
        if (right == null) return -1;

        int flowOrder = left.flowOrder.CompareTo(right.flowOrder);
        if (flowOrder != 0) return flowOrder;

        return string.CompareOrdinal(left.sectionId, right.sectionId);
    }

    private void ValidateConfiguration()
    {
        var itemIds = new HashSet<string>();
        foreach (InspectionPoint point in orderedPoints)
        {
            if (point.Item == null)
            {
                Debug.LogError($"Inspection point '{point.name}' has no inspection item.", point);
                continue;
            }

            if (!itemIds.Add(point.Item.itemId))
                Debug.LogError($"Duplicate inspection item ID '{point.Item.itemId}'.", point.Item);

            if (point.TargetRenderers == null || point.TargetRenderers.Length == 0)
                Debug.LogWarning($"Inspection item '{point.Item.itemId}' has no renderer targets.", point);
        }
    }
}
