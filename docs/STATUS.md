# Aircraft Walkaround Simulator - Development Status

## 1. Current milestone

The next implementation milestone is **optional environmental sound**.

- Validate menu and clipboard controls with physical controller rays, hands, and the XR Device Simulator.
- Refine menu placement, readability, and summary presentation based on headset testing.
- Preserve the current XR rig, session gate, presets, checklist authority, and aircraft hierarchy.
- Do not add scenery, audio, runtime aircraft-material workarounds, or automatic inspection correctness checks without a new milestone.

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

- [`InspectionHighlightController`](../Assets/Scripts/Inspection/InspectionHighlightController.cs) consumes serialized [`InspectionPoint`](../Assets/Scripts/Inspection/InspectionPoint.cs) targets and presents a temporary yellow outline for the active checklist item.
- The outline uses runtime mask/proxy renderers and dedicated shaders, leaving the aircraft hierarchy and source materials unchanged.
- Highlight replay and clipboard controls were validated in Play mode.

## 4. Constraints and design decisions

- Use direct serialized target references already stored on inspection points; do not add runtime name searches or duplicate item-to-component mappings.
- Do not make inspection points XR interactables or completion controls.
- Preserve the aircraft prefab hierarchy, serialized references, existing colliders, and XR configuration.
- Do not invent or revise aircraft inspection procedures. The approved item list and wording remains the content authority.
- Keep new systems small, optional (if specified), and independently testable.

## 5. Completed milestone: flashlight and environment

- [`HandheldFlashlight`](../Assets/Scripts/Environment/HandheldFlashlight.cs) follows the active right-hand pose, creates the aligned handheld prop and spot light, and separates feature availability from beam state.
- [`EnvironmentLightingController`](../Assets/Scripts/Environment/EnvironmentLightingController.cs) supports reversible day/night lighting changes while preserving the original scene lighting configuration.
- Flashlight alignment, beam toggling, day/night transitions, and Play mode startup/shutdown were validated. Beam shadows remain disabled.
- Aircraft backface and lighting defects remain an asset-repair task; no runtime aircraft-material workaround was added.

## 6. Completed milestone: menus and training presets

- [`TrainingPresetDefinition`](../Assets/Scripts/Training/TrainingPresetDefinition.cs) provides Guided and Independent data assets; Custom is a runtime configuration state.
- [`TrainingSessionController`](../Assets/Scripts/Training/TrainingSessionController.cs) owns the world-space XR menu, settings, preset application, session gate, and presentation state while [`InspectionManager`](../Assets/Scripts/Inspection/InspectionManager.cs) remains the checklist authority.
- The menu is shown before training and after pause, completion, or ending. It gates locomotion without teleporting the player and uses the existing XR UI input setup.
- Guided, Independent, and Custom are supported. Manual setting changes select Custom, and Practice is removed.
- The clipboard Options button is compact and preserves progress space. Menus hide the clipboard and flashlight; resume restores them without changing beam state.
- Resetting from the menu refreshes the checklist immediately. Controller-only opacity uses temporary runtime instances captured before prop attachment; source XR materials, culling, and prop opacity are preserved.
- Play mode validation covered preset/settings changes, start, pause/resume, reset, end, completion, menu presentation, and flashlight/controller transitions. Unity compilation and the final Console check passed without errors or warnings.

## 7. Verification status

| System | Status |
| --- | --- |
| PC VR / OpenXR | Tested |
| XR tracking | Tested |
| Locomotion and teleportation | Tested |
| Aircraft model and colliders | Tested |
| Ordered 61-item inspection set | Working and tested in Play mode |
| Direct aircraft target associations | Serialized target audit passed |
| Clipboard section/progress UI | Working and tested in Play mode |
| Aircraft highlighting | Working and tested in Play mode |
| Flashlight / environment | Implemented and Play mode tested |
| Training modes and menus | Working and tested in Play mode |

The Unity XR Device Simulator may report a haptic capability warning; this can be ignored.

## 8. Handoff instructions

1. Read [`AGENTS.md`](../AGENTS.md) and [`PROJECT.md`](PROJECT.md).
2. Inspect the active scene, training menu, inspection scripts, and XR locomotion wiring before the next change.
3. Keep settings separate from checklist completion and preserve the existing XR rig, aircraft hierarchy, colliders, and clipboard flow.
4. Avoid implementing unrelated features prematurely.
5. Update this document after the next milestone is implemented and validated; do not record planned or untested functionality as complete.

## 9. STATUS.md Update Instructions (not to be changed)

When updating this file after completing and validating a milestone:

- Move completed work into the appropriate completed section.
- Record new limitations or known issues.
- Update verification results accurately.
- Identify the next logical development milestone.
- Remove outdated implementation notes.
- Keep the document concise and useful for future agent sessions, including by compacting now-unnecessary details of previously completed milestones.
- Preserve these unchanging guidelines.

Do not record planned or untested functionality as successfully implemented.
