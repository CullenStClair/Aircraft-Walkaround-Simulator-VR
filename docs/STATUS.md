# Aircraft Walkaround Simulator - Development Status

## 1. Current milestone

**Implement optional aircraft highlighting and ground route guidance.**

These systems should consume the existing ordered inspection data and scene associations without changing checklist completion, aircraft geometry, or XR interaction behavior.

## 2. Verified implementation baseline

- OpenXR, XR Interaction Toolkit, XR Hands, locomotion, teleportation, aircraft colliders, XR rig, dynamic checklist, and handheld clipboard are working. Preserve them.
- [`InspectionItem`](../Assets/Scripts/Inspection/InspectionItem.cs) contains the stable ID, approved checklist wording, section reference, and within-section order.
- [`InspectionSection`](../Assets/Scripts/Inspection/InspectionSection.cs) contains the stable section ID, display name, and flow order.
- [`InspectionPoint`](../Assets/Scripts/Inspection/InspectionPoint.cs) contains the item association, spatial anchor, and direct renderer/transform target references.
- [`InspectionManager`](../Assets/Scripts/Inspection/InspectionManager.cs) is the runtime authority for ordered points, active item, completion state, section/item progress, reset, and notifications.
- [`ChecklistUI`](../Assets/Scripts/Inspection/ChecklistUI.cs) displays the active section, two-row progress, checklist wording, confirmation action, and completion state.
- [`GameScene.unity`](../Assets/Scenes/GameScene.unity) contains 61 non-interactive inspection points under `InspectionPoints`.
- [`737-800 Labelled.prefab`](<../Assets/Art/Aircraft/Boeing-737-800/737-800 Labelled.prefab>) remains the authoritative aircraft hierarchy. Do not rename, restructure, or replace it.

## 3. Next milestone scope

### Aircraft highlighting

- Add an optional highlight controller that consumes the active [`InspectionPoint`](../Assets/Scripts/Inspection/InspectionPoint.cs) targets.
- Highlight all associated renderers/transforms for the active item, including multi-target assemblies.
- Clear the previous highlight when the active item changes, and restore original materials/properties without permanently modifying the aircraft.
- Keep highlighting independent from confirmation, progress, and UI state.
- Provide a simple enable/disable setting so independent training can hide highlighting.

### Ground route guidance

- Add optional ground-level guidance using the same ordered inspection points and their spatial anchors.
- Advance guidance with the active item; do not require the trainee to follow it or interact with route markers.
- Keep route guidance independent from checklist completion and aircraft highlighting.
- Avoid visible development markers in normal training mode.

## 4. Constraints and design decisions

- Use direct serialized target references already stored on inspection points; do not add runtime name searches or duplicate item-to-component mappings.
- Do not make inspection points XR interactables or completion controls.
- Preserve the aircraft prefab hierarchy, serialized references, existing colliders, and XR configuration.
- Do not invent or revise aircraft inspection procedures. The approved item list and wording remains the content authority.
- Keep new systems small, optional (if specified), and independently testable.

## 5. Verification status

| System | Status |
| --- | --- |
| PC VR / OpenXR | Tested |
| Headset and controller tracking | Tested |
| Locomotion and teleportation | Tested |
| Aircraft model and colliders | Tested |
| Ordered 61-item inspection set | Working and tested in Play mode |
| Direct aircraft target associations | Serialized target audit passed |
| Clipboard section/progress UI | Working and tested in Play mode |
| Aircraft highlighting | Not implemented |
| Ground route guidance | Not implemented |
| Flashlight / environment | Not implemented |
| Training modes and menus | Not implemented |

The Unity XR simulator may report its existing haptic-capability warning; no inspection-system errors are known.

## 6. Handoff instructions

1. Read [`AGENTS.md`](../AGENTS.md) and [`PROJECT.md`](PROJECT.md).
2. Inspect the active scene, inspection scripts, point target references, and labelled aircraft hierarchy before implementation.
3. Implement highlighting first, then route guidance, with separate enable/disable controls.
4. Make incremental changes and validate compilation, Unity Console output, active-item transitions, target restoration, route transitions, reset, and completion in Play mode.
5. Avoid implementing unrelated features prematurely.
6. Update this document after the next milestone is implemented and validated; do not record planned or untested functionality as complete.

When updating this file after completing and validating a milestone:

- Move completed work into the appropriate completed section.
- Record new limitations or known issues.
- Update verification results accurately.
- Identify the next logical development milestone.
- Remove outdated implementation notes.
- Keep the document concise and useful for future agent sessions, including by compacting now-unnecessary details of previously completed milestones.
- Preserve these unchanging guidelines.

Do not record planned or untested functionality as successfully implemented.
