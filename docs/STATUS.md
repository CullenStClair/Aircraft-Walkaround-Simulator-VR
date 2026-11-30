# Aircraft Walkaround Simulator - Development Status

## 1. Current milestone

The next implementation milestone is **game option menus and training presets**.

- Add a small in-game options/configuration UI using existing Unity/XR UI conventions.
- Expose independent settings for aircraft highlighting, flashlight, and night environment mode.
- Add Guided, Practice, and Independent presets based on the design table in [`PROJECT.md`](PROJECT.md), while keeping checklist data and completion state unchanged.
- Make presets apply through public settings APIs rather than duplicating or directly owning inspection/session state.
- Support starting, resetting, and ending a training session without changing the authoritative checklist flow in [`InspectionManager`](../Assets/Scripts/Inspection/InspectionManager.cs).
- Do not add scenery changes, audio changes, aircraft material workarounds, or automatic inspection correctness checks in this milestone.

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
- Unity script validation passed, and Play mode testing confirmed scene loading, active-target discovery, proxy creation, replay behavior, button visibility, non-overflowing button labels, and a narrow yellow silhouette outline from a front-facing Game view.

## 4. Constraints and design decisions

- Use direct serialized target references already stored on inspection points; do not add runtime name searches or duplicate item-to-component mappings.
- Do not make inspection points XR interactables or completion controls.
- Preserve the aircraft prefab hierarchy, serialized references, existing colliders, and XR configuration.
- Do not invent or revise aircraft inspection procedures. The approved item list and wording remains the content authority.
- Keep new systems small, optional (if specified), and independently testable.

## 5. Completed milestone: flashlight and environment

### Handheld flashlight

- [`HandheldFlashlight`](../Assets/Scripts/Environment/HandheldFlashlight.cs) follows the active right-hand pose and falls back to the right controller pose.
- The controller instantiates the model from [`Flashlight.fbx`](../Assets/Art/Flashlight/Flashlight.fbx) and creates a child spot light aligned through serialized beam offsets.
- The imported model receives a `(-90, 0, 0)` local correction so its physical flashlight axis matches the beam direction while the beam remains pose-driven.
- Beam shadows are disabled again at user request; the hard-shadow and near-plane changes were reverted. No aircraft component or material is conditionally modified at runtime.
- The flashlight starts off, remains visible when off, and supports a dedicated right-controller secondary-button toggle with `F` as an editor/simulator fallback.
- Public `SetFlashlightEnabled` and `ToggleFlashlight` methods are available for a future training configuration UI; no menu was added.

### Environment lighting

- [`EnvironmentLightingController`](../Assets/Scripts/Environment/EnvironmentLightingController.cs) captures the original scene lighting and applies an optional serialized moonlit preset to the existing directional light and `RenderSettings`.
- Night mode switches to cool moonlight, dark ambient colors, a dark procedural skybox variant, reduced reflections, and tri-light ambient mode; day mode restores the original directional light values, ambient colors, intensity, skybox, and reflection settings.
- Inspector changes are applied on the next `LateUpdate`, after initialization. The earlier `OnValidate` fallback could clear the skybox before `Awake` captured it, producing a solid background in daytime; that fallback and its unused day-preset fields were removed.
- Night mode is an inspector setting with public runtime enable/toggle methods for future configuration UI; no scenery or audio changes were added.

### Play mode validation

- Unity compilation passed after the new scripts were imported.
- Scene loading created the flashlight model root and spot light without new component errors.
- Flashlight state toggling enabled the spot light while preserving the handheld prop.
- Night/day transitions produced `Trilight:0.22` and `Skybox:1.00` ambient states respectively; a Unity Game view capture confirmed the night sky and aircraft environment visibly darken.
- Runtime transform inspection confirmed the corrected model axis and beam forward vector align exactly while the beam remains pose-driven.
- Regression checks passed on two fresh Play starts, three day/night cycles, Inspector toggles, and exiting Play while night was active. Positioned renders visibly confirmed the original blue sky gradient and sun at startup and after returning to day; the beam reported `None` shadows. Compilation passed; the latest Play Console showed only the simulator haptic warning.

### Aircraft lighting diagnosis (asset changes not implemented)

- Read-only inspection of [`737-800.fbx`](../Assets/Art/Aircraft/Boeing-737-800/737-800.fbx) found open boundaries in both blade meshes (352 welded boundary edges each), both main-gear door 1 meshes (4 each), and both door 2 meshes (12 each). Right doors 1, 4, and 5 each have six triangles whose averaged vertex normals oppose their winding.
- Blades use [`_6.001.mat`](../Assets/Art/Aircraft/Boeing-737-800/_6.001.mat) with URP Lit and culling off already. This shader does not flip backface lighting normals, so merely enabling both faces cannot fix their rear illumination. Several door surfaces use the shared [`fuselaje.001.mat`](../Assets/Art/Aircraft/Boeing-737-800/fuselaje.001.mat), which culls backfaces.
- Preferred asset repair: author missing inner/back surfaces or thickness where appropriate, correct winding and outward normals, and verify mirrored transforms. For intentionally thin sheets, an alternative is a dedicated, permanently assigned two-sided lit material with correctly flipped backface normals (not a runtime override or a global edit to the shared fuselage material).
- Surface illumination and light occlusion are separate: these repairs address missing/dark backfaces, but a shadow-free light still illuminates geometry behind obstructions. Actual occlusion requires a separately tuned shadow solution; hard shadows have not been retained.

## 6. Verification status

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
| Training modes and menus | Next milestone |

The Unity XR Device Simulator may report a haptic capability warning; this can be ignored.

## 7. Handoff instructions

1. Read [`AGENTS.md`](../AGENTS.md) and [`PROJECT.md`](PROJECT.md).
2. Inspect the active scene, inspection scripts, point target references, and labelled aircraft hierarchy before implementation.
3. Implement the next scoped milestone above: game option menus and Guided/Practice/Independent presets.
4. Inspect existing UI and session APIs before adding menu state; keep settings separate from checklist completion and inner workings of the simulator systems.
5. Make incremental changes and validate compilation, Unity Console output, each preset, relevant flashlight/night/highlighting transitions, reset, and completion in Play mode.
6. Avoid implementing unrelated features prematurely.
7. Update this document after the next milestone is implemented and validated; do not record planned or untested functionality as complete.

## 8. STATUS.md Update Instructions (not to be changed)

When updating this file after completing and validating a milestone:

- Move completed work into the appropriate completed section.
- Record new limitations or known issues.
- Update verification results accurately.
- Identify the next logical development milestone.
- Remove outdated implementation notes.
- Keep the document concise and useful for future agent sessions, including by compacting now-unnecessary details of previously completed milestones.
- Preserve these unchanging guidelines.

Do not record planned or untested functionality as successfully implemented.
