using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

/// <summary>
/// Rejects teleport requests when the XR Origin's CharacterController would
/// overlap scene geometry at the destination.
/// </summary>
public sealed class SafeTeleportationProvider : TeleportationProvider
{
    [SerializeField]
    LayerMask m_BlockingLayers = ~0;

    const float k_GroundClearance = 0.02f;
    readonly Collider[] m_OverlapResults = new Collider[32];

    public override bool QueueTeleportRequest(TeleportRequest teleportRequest)
    {
        return IsDestinationClear(teleportRequest.destinationPosition) &&
            base.QueueTeleportRequest(teleportRequest);
    }

    public bool IsDestinationClear(Vector3 destination)
    {
        var characterController = GetComponentInParent<CharacterController>();
        if (characterController == null)
            return true;

        var currentGroundPosition = new Vector3(
            characterController.bounds.center.x,
            characterController.bounds.min.y,
            characterController.bounds.center.z);
        var destinationOffset = destination - currentGroundPosition;
        var capsuleCenter = characterController.bounds.center + destinationOffset +
            Vector3.up * k_GroundClearance;
        var radius = characterController.radius;
        var halfSegment = Mathf.Max(0f, characterController.height * 0.5f - radius);
        var bottom = capsuleCenter + Vector3.down * halfSegment;
        var top = capsuleCenter + Vector3.up * halfSegment;

        var overlapCount = Physics.OverlapCapsuleNonAlloc(
            bottom,
            top,
            radius,
            m_OverlapResults,
            m_BlockingLayers,
            QueryTriggerInteraction.Ignore);

        for (var i = 0; i < overlapCount; ++i)
        {
            var collider = m_OverlapResults[i];
            if (collider == null || collider == characterController ||
                collider.transform.IsChildOf(characterController.transform))
                continue;

            return false;
        }

        return true;
    }
}
