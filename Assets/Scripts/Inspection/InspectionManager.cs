
using UnityEngine;

public class InspectionManager : MonoBehaviour
{
    [SerializeField] private InspectionPoint[] inspectionPoints;

    private void Start()
    {
        int total = 0;

        foreach (var point in inspectionPoints)
        {
            if (point == null) continue;

            point.ResetInspection();
            point.Completed += OnInspectionCompleted;
            total++;
        }

        Debug.Log($"Inspection started: 0/{total}");
    }

    private void OnInspectionCompleted(InspectionPoint point)
    {
        int completed = 0;
        int total = 0;

        foreach (var p in inspectionPoints)
        {
            if (p == null) continue;

            total++;

            if (p.IsComplete)
                completed++;
        }

        Debug.Log($"Inspection progress: {completed}/{total}");

        if (total > 0 && completed == total)
            Debug.Log("All inspection items completed!");
    }

    private void OnDestroy()
    {
        foreach (var point in inspectionPoints)
        {
            if (point != null)
                point.Completed -= OnInspectionCompleted;
        }
    }
}
