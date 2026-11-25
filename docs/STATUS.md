# Aircraft Walkaround Simulator — Development Status

## 1. Current Milestone

**Develop the physical handheld clipboard.**

The VR environment, aircraft, locomotion, and basic inspection completion prototype are working.

The functional dynamic checklist milestone is complete and confirmed working. The next stage is integrating the world-space checklist onto a handheld clipboard.

The completed world-space canvas provides the functional foundation for the handheld clipboard stage.

Refer to `docs/PROJECT.md` for the full project vision and architecture.

## 2. Completed Functionality

### VR foundation

- Unity 6 project configured for PC VR using OpenXR.
- Meta Quest 3 successfully used for testing through PC VR.
- XR Interaction Toolkit and XR Hands configured.
- Existing `XR Origin Hands (XR Rig)` prefab functional.
- Controller tracking and object grabbing working.
- Continuous movement and turning working.
- Teleportation working using a Teleportation Area.
- XR Input Modality Manager available for controller/hand-tracking configurations.

**Status: Working and tested.**

Avoid modifying or replacing these systems unnecessarily.

### Aircraft and environment

- Realistic Boeing 737-800 model imported into Unity.
- Aircraft positioned and scaled appropriately in the scene.
- Materials and rendering issues addressed sufficiently to proceed.
- Aircraft colliders configured.
- Ground/apron configured for locomotion and teleportation.
- Player can navigate around the aircraft in VR.

**Status: Working and tested.**

Preserve the aircraft's existing geometry, materials, hierarchy, scale, and collision configuration.

### Inspection system and checklist UI

A minimal inspection system was implemented to validate completion tracking.

The prototype includes:

- An `InspectionItem` ScriptableObject defining an inspection item.
- An `InspectionPoint` MonoBehaviour linking a scene location to an inspection item.
- An `InspectionManager` MonoBehaviour tracking completion.
- A non-visible spatial anchor near the nose landing gear.
- Checklist UI confirmation triggering item completion.
- Completion state and progress reporting through Unity's Console.
- A dynamically generated world-space checklist UI using TextMeshPro.
- XR controller UI support through the existing world-space canvas and XR UI input setup.

The implemented system demonstrates that checklist confirmation updates inspection progress.

**Status: Working and tested in Play mode.**

The current scripts, serialized references, and event wiring are authoritative.

## 3. Current Implementation

The following scripts were introduced during the prototype:

### InspectionItem.cs

A ScriptableObject containing:

- `itemId`
- `title`
- `description`

Uses `CreateAssetMenu` to support creating checklist items through the Unity Editor.

### InspectionPoint.cs

A MonoBehaviour associated with an inspection item and a location on the aircraft.

The prototype implementation includes:

- A reference to an `InspectionItem`.
- Runtime completion state.
- `ConfirmInspection()` and `ResetInspection()` methods.
- A completion event.
- No visible marker or XR selection behavior; the object is retained as a lightweight spatial anchor.

### InspectionManager.cs

A MonoBehaviour responsible for:

- Maintaining references to inspection points.
- Initializing/resetting inspection completion.
- Subscribing to completion events.
- Counting completed items.
- Reporting progress and overall completion.
- Exposing progress events and checklist confirmation to the UI.

The actual source files and scene configuration are authoritative.

### ChecklistUI.cs

A runtime UI presenter that:

- Generates the checklist panel and controls dynamically from inspection data.
- Uses `TextMeshProUGUI` with the project's configured `LiberationSans SDF` font.
- Displays the active item, description, completion status, and overall progress.
- Sends confirmation actions to `InspectionManager`.

### Scene objects and assets

Expected existing objects include:

- Boeing 737-800 aircraft hierarchy.
- XR Origin Hands rig.
- Ground/apron.
- Inspection manager.
- At least one inspection point near the nose landing gear.
- At least one InspectionItem asset.

Verify actual names, hierarchy, assets, and references through Unity before modifying them.

## 4. Current Design Decisions

### Inspection confirmation

The finished simulator will not require users to interact with floating spheres or markers.

Instead:

1. The trainee reads an inspection item on the clipboard.
2. They visually examine the relevant aircraft component.
3. They confirm completion through the checklist UI.
4. The inspection manager records the confirmation.

Completion relies on trainee self-evaluation.

Do not implement proximity validation, automated correctness checks, or inspection grading.

### Inspection points

Inspection points should become lightweight spatial anchors associated with checklist items.

They may eventually support highlighting and route guidance.

Visible spheres, colliders, and XR Simple Interactables are not inherently required for these anchors.

The temporary sphere interaction has been removed from the active scene. Inspection points remain as non-visible spatial anchors for future highlighting and route guidance.

### Checklist architecture

- Inspection definitions should remain independent of UI presentation.
- Runtime completion state should have one authoritative source.
- Checklist UI should be generated dynamically from inspection data.
- Avoid manually configuring individual UI buttons for each inspection item.
- Future clipboard and guidance systems should reuse the same inspection data.

See `docs/PROJECT.md` for further architectural details.

## 5. Next Development Tasks

### Milestone A — Functional dynamic checklist UI

**Status: Complete.**

Implement a world-space checklist interface that displays inspection items and tracks completion.

**Implementation goals:**

1. Inspect the existing inspection scripts and scene configuration.
2. Identify existing XR UI infrastructure and input configuration.
3. Create a world-space Canvas compatible with XR controller interaction.
4. Display inspection item titles and descriptions.
5. Generate checklist entries dynamically from the active inspection data.
6. Allow the user to select or navigate checklist entries.
7. Provide an intuitive way to confirm individual items.
8. Update completion indicators and overall progress automatically.
9. Support resetting checklist progress.
10. Ensure the UI works without requiring physical interaction with inspection markers.

Implement the smallest maintainable version first. Do not overengineer the interface or introduce elaborate visual styling yet.

**Acceptance criteria:**

- Multiple inspection items can be displayed without creating separate UI objects manually.
- Confirming an item updates the manager's completion state.
- Completed items are visibly distinguished from incomplete items.
- Overall checklist progress updates correctly.
- The UI can be operated through the existing XR interaction system.
- The application compiles without new errors.
- Functional testing is performed in Play mode, with headset interaction verified by the developer where needed.

If additional temporary inspection items are needed for testing, use clearly labeled placeholder data rather than unverified operational procedures.

### Milestone B — Remove temporary sphere interactions

**Status: Complete.**

The checklist replacement is working, so the temporary sphere interaction was removed:

- Removed unnecessary sphere rendering and XR selection behavior.
- Retained inspection locations as lightweight anchors.
- Refactored `InspectionPoint` to separate spatial information from completion state.
- Confirmed that the inspection manager and checklist remain functional.
- Preserved useful location references for future highlighting and navigation.

### Milestone C — Physical handheld clipboard

**Status: Implemented and verified in Unity Play mode.**

After the dynamic checklist UI works:

- Introduce an appropriately scaled clipboard model.
- Attach it to the player's left hand.
- Place the checklist canvas on the clipboard surface.
- Ensure text remains readable at realistic viewing distances.
- Implement comfortable navigation and confirmation controls.
- Ensure the clipboard works alongside locomotion and other XR interactions.
- Preserve right-hand availability for the future flashlight.

The current implementation adds `HandheldClipboard` to the existing checklist
canvas. At runtime it follows the XR rig's active left-palm pose in hand mode,
instantiates `Assets/Art/Clipboard/ClipBoard.fbx`, fits the model to a
0.24 m x 0.34 m physical clipboard envelope, and places the dynamic checklist
surface on the clipboard face. The existing inspection manager and checklist
UI remain the source of checklist state and interaction.

The imported FBX root reference uses its actual local file ID and is rotated
onto the world-space canvas plane before fitting. The canvas remains at its
own physical UI scale while the model uses an inverse-scale visual root, so
the clipboard is approximately 0.24 m x 0.34 m rather than inheriting the
canvas scale. The model is flipped so the page and metal clip face the player,
and its imported origin is offset so the page is centered beneath the UI
instead of placing the UI over the clip. The scene-root anchor follows the
active left palm joint in hand mode and falls back to the left-controller pose
in controller mode, with short position and rotation smoothing to reduce
tracking jitter. The model depth offset keeps the world-space canvas close to
the clipboard page, and the left controller visual is faded to 15% opacity so
it does not obscure the clipboard.

Unity Play mode verification confirmed the model is instantiated, the canvas
and model remain active in both controller and hand pose tests, the canvas
stays close to the page, the clipboard follows a moved palm pose, and no
clipboard errors or InvalidCastException are emitted.

## 6. Later Milestones

Once the handheld clipboard is functional:

1. **Inspection highlighting:** Associate checklist items with relevant aircraft components and optional visual highlights.
2. **Navigation guidance:** Implement optional ground arrows indicating the walkaround route.
3. **Flashlight:** Add a functional right-hand flashlight.
4. **Environment:** Implement day/night lighting and optional airport sounds.
5. **Training configuration:** Introduce guided, practice, and independent presets.
6. **Menus:** Add session setup, restart, and simple completion summary interfaces.
7. **Polish:** Improve VR ergonomics, hand representations, scenery, and performance.
8. **Checklist content:** Expand and validate aircraft-specific inspection data against authoritative sources.

Refer to `docs/PROJECT.md` for detailed long-term requirements.

## 7. Known Limitations and Outstanding Work

- Physical clipboard runtime integration is verified in Play mode.
- The nose-gear inspection point is retained as a non-visible spatial anchor without active sphere interaction.
- Current inspection data is only prototype content.
- Authoritative Boeing 737-800 inspection checklist content has not yet been fully incorporated or validated.
- Highlighting, navigation arrows, flashlight, configurable environments, and training menus remain future work.

The existing XR foundation and aircraft setup should remain unchanged unless a specific issue requires modification.

## 8. Verification Status

| System | Status |
| --- | --- |
| PC VR / OpenXR | Tested |
| Headset and controller tracking | Tested |
| Object interaction | Tested |
| Locomotion and teleportation | Tested |
| Aircraft model and colliders | Tested |
| Basic inspection completion | Tested |
| Dynamic checklist UI | Working and tested in Play mode |
| Handheld clipboard | Working and tested in Play mode |
| Aircraft highlighting | Not implemented |
| Ground route guidance | Not implemented |
| Flashlight | Not implemented |
| Training modes and menus | Not implemented |

These statuses describe the last confirmed project state. Agents should verify them against the current Unity project and update this document accordingly.

## 9. Handoff Instructions

For the next development session:

1. Read `AGENTS.md` and `docs/PROJECT.md`.
2. Inspect existing Unity scenes, scripts, assets, and XR UI components.
3. Preserve all established working functionality.
4. Focus on the next incomplete milestone: **Inspection highlighting**.
5. Make incremental changes and verify compilation and runtime behavior.
6. Avoid implementing unrelated features prematurely.
7. Update this document after completing and validating the next milestone.

When updating this file after completing and validating a milestone:

- Move completed work into the appropriate completed section.
- Record new limitations or known issues.
- Update verification results accurately.
- Identify the next logical development milestone.
- Remove outdated implementation notes.
- Keep the document concise and useful for future agent sessions, including by compacting now-unnecessary details of previously-completed milestones.

Do not record planned or untested functionality as successfully implemented.
