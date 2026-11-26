# Aircraft Walkaround Simulator - Development Status

## 1. Current milestone

**Implement flashlight and environment.** Aircraft highlighting is complete.

The next milestone should preserve the existing checklist completion, aircraft geometry, and XR interaction behavior while adding the environmental features described in Phase 6 of [`PROJECT.md`](PROJECT.md).

## 2. Verified implementation baseline

- OpenXR, XR Interaction Toolkit, XR Hands, locomotion, teleportation, aircraft colliders, XR rig, dynamic checklist, and handheld clipboard are working. Preserve them.
- [`InspectionItem`](../Assets/Scripts/Inspection/InspectionItem.cs) contains the stable ID, approved checklist wording, section reference, and within-section order.
- [`InspectionSection`](../Assets/Scripts/Inspection/InspectionSection.cs) contains the stable section ID, display name, and flow order.
- [`InspectionPoint`](../Assets/Scripts/Inspection/InspectionPoint.cs) contains the item association, spatial anchor, and direct renderer/transform target references.
- [`InspectionManager`](../Assets/Scripts/Inspection/InspectionManager.cs) is the runtime authority for ordered points, active item, completion state, section/item progress, reset, and notifications.
- [`ChecklistUI`](../Assets/Scripts/Inspection/ChecklistUI.cs) displays the active section, two-row progress, checklist wording, confirmation action, and completion state.
- [`GameScene.unity`](../Assets/Scenes/GameScene.unity) contains 61 non-interactive inspection points under `InspectionPoints`.
- [`737-800 Labelled.prefab`](<../Assets/Art/Aircraft/Boeing-737-800/737-800 Labelled.prefab>) remains the authoritative aircraft hierarchy. Do not rename, restructure, or replace it.

## 3. Completed milestone: aircraft highlighting

### Aircraft highlighting

- [`InspectionHighlightController`](../Assets/Scripts/Inspection/InspectionHighlightController.cs) consumes the active [`InspectionPoint`](../Assets/Scripts/Inspection/InspectionPoint.cs) renderer targets and automatically highlights the current item for three seconds.
- The runtime outline uses synchronized stencil-mask and outline proxy renderers with [`InspectionOutline.shader`](../Assets/Shaders/InspectionOutline.shader) and [`InspectionOutlineMask.shader`](../Assets/Shaders/InspectionOutlineMask.shader), leaving the aircraft hierarchy and original materials unchanged.
- The outline is configured for yellow pulsing, overlay rendering, no-face-culling silhouette visibility through obstructions, and a clipboard replay button only while highlighting is enabled. The two clipboard actions use autosized labels so both remain readable together.
- Unity script validation passed, and Play mode testing confirmed scene loading, active-target discovery, proxy creation, replay behavior, button visibility, non-overflowing button labels, and a narrow yellow silhouette outline from a front-facing Game view. Headset-specific visual comfort and obstruction cases remain for manual verification.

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
| Aircraft highlighting | Working and tested in Play mode |
| Flashlight / environment | Not implemented |
| Training modes and menus | Not implemented |

The Unity XR Device Simulator may report a haptic capability warning; this can be ignored.

## 6. Handoff instructions

1. Read [`AGENTS.md`](../AGENTS.md) and [`PROJECT.md`](PROJECT.md).
2. Inspect the active scene, inspection scripts, point target references, and labelled aircraft hierarchy before implementation.
3. Implement Phase 6: a handheld flashlight, configurable day/night conditions, appropriate apron/environment lighting, and optional airport ambience or distractions.
4. Make incremental changes and validate compilation, Unity Console output, relevant state transitions, reset, and completion in Play mode.
5. Avoid implementing unrelated features prematurely.
6. Update this document after the next milestone is implemented and validated; do not record planned or untested functionality as complete.

## 7. STATUS.md Update Instructions (not to be changed)

When updating this file after completing and validating a milestone:

- Move completed work into the appropriate completed section.
- Record new limitations or known issues.
- Update verification results accurately.
- Identify the next logical development milestone.
- Remove outdated implementation notes.
- Keep the document concise and useful for future agent sessions, including by compacting now-unnecessary details of previously completed milestones.
- Preserve these unchanging guidelines.

Do not record planned or untested functionality as successfully implemented.
