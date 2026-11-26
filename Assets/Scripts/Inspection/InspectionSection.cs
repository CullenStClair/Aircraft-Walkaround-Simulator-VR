using UnityEngine;

[CreateAssetMenu(
    fileName = "InspectionSection",
    menuName = "Aircraft Walkaround/Inspection Section"
)]
public class InspectionSection : ScriptableObject
{
    public string sectionId;
    public string displayName;
    public int flowOrder;
}
