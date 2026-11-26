
using UnityEngine;

[CreateAssetMenu(
    fileName = "InspectionItem",
    menuName = "Aircraft Walkaround/Inspection Item"
)]
public class InspectionItem : ScriptableObject
{
    public string itemId;
    public string title;

    public InspectionSection section;
    public int order;

    [TextArea(2, 4)]
    public string description;
}
