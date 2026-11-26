
using UnityEngine;

public class InspectionPoint : MonoBehaviour
{
    [SerializeField] private InspectionItem item;
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private Transform[] targetTransforms;

    public InspectionItem Item => item;
    public Renderer[] TargetRenderers => targetRenderers;
    public Transform[] TargetTransforms => targetTransforms;
}
