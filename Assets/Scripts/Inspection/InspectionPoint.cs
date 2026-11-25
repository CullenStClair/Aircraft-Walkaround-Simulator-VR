
using System;
using UnityEngine;

public class InspectionPoint : MonoBehaviour
{
    [SerializeField] private InspectionItem item;

    public InspectionItem Item => item;
    public bool IsComplete { get; private set; }

    public event Action<InspectionPoint> Completed;

    public void ConfirmInspection()
    {
        if (IsComplete || item == null)
            return;

        IsComplete = true;

        Debug.Log($"Completed: {item.title}");

        Completed?.Invoke(this);
    }

    public void ResetInspection()
    {
        IsComplete = false;
    }
}
