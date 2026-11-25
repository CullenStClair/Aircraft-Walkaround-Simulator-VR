using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

/// <summary>
/// Shows the blocking teleport reticle when the current teleport destination
/// would overlap the XR Origin's CharacterController.
/// </summary>
[RequireComponent(typeof(XRRayInteractor), typeof(XRInteractorLineVisual))]
public sealed class TeleportDestinationValidityVisual : MonoBehaviour
{
    XRRayInteractor m_RayInteractor;
    XRInteractorLineVisual m_LineVisual;
    SafeTeleportationProvider m_TeleportationProvider;
    bool m_IsShowingBlockingReticle;

    void Awake()
    {
        m_RayInteractor = GetComponent<XRRayInteractor>();
        m_LineVisual = GetComponent<XRInteractorLineVisual>();
    }

    void LateUpdate()
    {
        if (m_TeleportationProvider == null)
            m_TeleportationProvider = FindAnyObjectByType<SafeTeleportationProvider>();

        var destinationIsBlocked = false;
        if (m_TeleportationProvider != null && m_RayInteractor.isActiveAndEnabled &&
            m_RayInteractor.TryGetCurrentRaycast(out var raycastHit, out _, out _, out _, out _ ) &&
            raycastHit.HasValue && raycastHit.Value.collider.GetComponentInParent<TeleportationArea>() != null)
        {
            destinationIsBlocked = !m_TeleportationProvider.IsDestinationClear(raycastHit.Value.point);
        }

        if (destinationIsBlocked == m_IsShowingBlockingReticle)
        {
            if (!destinationIsBlocked)
                return;
        }

        var validReticle = m_LineVisual.reticle;
        var blockingReticle = m_LineVisual.blockedReticle;
        if (validReticle == null || blockingReticle == null)
            return;

        m_IsShowingBlockingReticle = destinationIsBlocked;
        if (destinationIsBlocked)
        {
            blockingReticle.transform.SetPositionAndRotation(validReticle.transform.position, validReticle.transform.rotation);
            blockingReticle.SetActive(true);
            validReticle.SetActive(false);
        }
        else
        {
            blockingReticle.SetActive(false);
            validReticle.SetActive(true);
        }
    }

    void OnDisable()
    {
        if (m_LineVisual == null)
            return;

        var blockingReticle = m_LineVisual.blockedReticle;
        if (blockingReticle != null)
            blockingReticle.SetActive(false);

        m_IsShowingBlockingReticle = false;
    }
}
