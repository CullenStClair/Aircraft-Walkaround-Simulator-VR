# Aircraft Walkaround Simulator - Development Status

## 1. Current milestone

**Build the ordered 737-800 inspection set and associate it with the labelled aircraft model.**

The VR foundation, aircraft scene, dynamic checklist, and physical clipboard are working. The next milestone turns the single `NoseGear` prototype into a data-driven walkaround flow with logical sections, model-component references, and a section heading above the active clipboard item.

Inspection wording and order must be checked against an approved 737-800 walkaround source supplied or selected by the project owner. Generated or inferred content must remain clearly provisional and must not be presented as an operational procedure.

## 2. Confirmed implementation baseline

- OpenXR, XR Interaction Toolkit, XR Hands, locomotion, teleportation, aircraft colliders, and the existing XR rig are working. Preserve them.
- [`InspectionItem`](../Assets/Scripts/Inspection/InspectionItem.cs) currently contains an ID, title, and description.
- [`InspectionPoint`](../Assets/Scripts/Inspection/InspectionPoint.cs) currently links one item to a scene location. The prototype point is non-visible and has no required marker interaction.
- [`InspectionManager`](../Assets/Scripts/Inspection/InspectionManager.cs) currently owns the scene point list and reports completion progress.
- [`ChecklistUI`](../Assets/Scripts/Inspection/ChecklistUI.cs) currently displays the next incomplete item and confirms it through the manager.
- [`GameScene.unity`](../Assets/Scenes/GameScene.unity) contains the only prototype point, `NoseGear_Point`, and the manager currently references it.
- [`737-800 Labelled.prefab`](<../Assets/Art/Aircraft/Boeing-737-800/737-800 Labelled.prefab>) contains the named visual hierarchy used for component association. Do not rename, restructure, or replace that hierarchy.

## 3. Milestone design

### Data ownership

- Keep `InspectionItem` as immutable checklist content: stable `itemId`, title, description, section reference, and item order within that section. It must not contain mutable session completion state or scene references.
- Add a small `InspectionSection` data asset or equivalent serialized definition with a stable ID, display name, and flow order. Sections are the UI grouping and route sub-flows.
- Keep `InspectionPoint` as the scene-side association: the item, its spatial anchor, and direct serialized references to the relevant aircraft `Renderer` or `Transform` targets. A point may reference several renderers when one inspection item covers an assembly.
- Keep the inspection manager as the runtime source for ordered points, active item, completion state, progress, reset, and active-item change notifications. The point should not become an XR interactable or a second completion authority.
- Keep highlighting separate from completion and UI. A future highlight controller can consume the active point's target references, clear the previous targets, and restore them without changing aircraft materials or checklist state.

### Flow and content

Create a content matrix before authoring assets. Each row must contain the stable item ID, approved wording, section, section/item order, inspection anchor, and labelled model targets. Use direct Unity object references selected from the existing hierarchy; do not rely on fragile name searches or duplicate mappings in the UI/highlighting code.

The initial section skeleton should follow the selected 737-800 walkaround source, with a clockwise route represented by sub-flows such as:

1. Nose and cockpit area
2. Left nose gear / left forward fuselage
3. Left wing and engine
4. Left main landing gear
5. Left aft fuselage and empennage
6. APU / tail closure
7. Right aft fuselage and empennage
8. Right main landing gear
9. Right wing and engine
10. Right forward fuselage / nose return

This is a planning scaffold, not an authoritative procedure. The final section names, item order, and item descriptions must be reconciled with the approved source before the milestone is called complete. The labelled hierarchy already exposes candidate targets including `Pitot_Captain`, `Pitot_FO`, `AOA_Captain`, `AOA_FO`, `TAT_Probe`, nose-gear doors/strut/wheel well/tires, left/right slats and wing control surfaces, left/right cowling/pylon/exhaust, gear doors/wheel wells/tires/axles, cargo and cabin doors, rudder/elevators, stabilizer, winglets, lights, and APU components.

### Clipboard behavior

- Extend the generated clipboard UI with a section heading positioned above the active item title.
- Derive the heading from the active item's section; do not hardcode section names in `ChecklistUI`.
- When the active item advances within a section, retain the heading and refresh the item title/description. When it crosses a boundary, update the heading with the new section.
- Preserve the existing self-confirmation interaction, progress display, reset behavior, and completion screen.

### Prototype removal

After replacement data is wired and references are checked:

- Remove `NoseGear_Point` from [`GameScene.unity`](../Assets/Scenes/GameScene.unity) and from the manager's serialized list.
- Remove the obsolete [`NoseGear_Test_Item.asset`](../Assets/InspectionData/NoseGear_Test_Item.asset) and its `.meta` through the Unity asset workflow once no references remain.
- Confirm that no event wiring, UI path, or serialized object still refers to the prototype item or point.

## 4. Implementation sequence

1. Select and record the approved 737-800 walkaround source and turn its route into the section/item content matrix. Keep any unresolved content explicitly provisional.
2. Add section and ordering data while preserving existing asset compatibility and serialized references.
3. Refine the inspection manager/point boundary so runtime completion and active-item ordering remain centralized.
4. Create the ordered item assets and scene associations. Assign direct references to the named aircraft components and validate every target in the Unity Inspector.
5. Add the clipboard section heading and active-item change event path.
6. Remove the `NoseGear` prototype and obsolete test asset after reference cleanup.
7. Compile, inspect the Unity Console, and test the checklist in Play mode, including section transitions, reset, completion, and a target-reference smoke test for the future highlighter.

## 5. Acceptance criteria

- Every checklist item has a unique stable ID, approved/provisional content status, section, and deterministic order.
- The manager presents the same ordered flow as the approved source, and each item resolves to exactly one scene association.
- Each association points directly to the intended labelled aircraft component(s) without modifying the aircraft hierarchy.
- The clipboard shows the current section above the current sub-item and updates correctly at section boundaries.
- Existing confirmation, progress, reset, and physical clipboard behavior remains functional.
- `NoseGear_Point`, `NoseGear_Test_Item`, and all references to them are removed.
- The project compiles without new errors; Play mode testing confirms the UI flow. Headset-specific verification remains the developer's responsibility where required.
- The milestone is not marked authoritative until the item text and route have been reviewed against the selected source.

## 6. Later milestones

1. Implement the optional aircraft highlight controller using the inspection target references.
2. Add optional ground route arrows using the same ordered inspection locations.
3. Add the right-hand flashlight and day/night environment configuration.
4. Add guided, practice, and independent training presets plus menus and completion summary.
5. Expand and validate the aircraft-specific content with appropriate subject-matter review, then polish VR ergonomics and performance.

## 7. Known limitations

- The current inspection content is only the `NoseGear` prototype and is not authoritative.
- Aircraft highlighting and route arrows are not implemented.
- No automatic proximity, gaze, correctness, grading, or procedure-enforcement checks are planned for this milestone.
- Existing XR, aircraft, collider, and clipboard systems should remain unchanged except where the new inspection data requires a direct integration.

## 8. Verification status

| System | Status |
| --- | --- |
| PC VR / OpenXR | Tested |
| Headset and controller tracking | Tested |
| Locomotion and teleportation | Tested |
| Aircraft model and colliders | Tested |
| Basic inspection completion | Tested with prototype item |
| Dynamic checklist UI | Working and tested in Play mode |
| Handheld clipboard | Working and tested in Play mode |
| Ordered sectional inspection set | Planned |
| Aircraft component association | Planned |
| Aircraft highlighting | Not implemented |
| Ground route guidance | Not implemented |
| Flashlight / environment | Not implemented |
| Training modes and menus | Not implemented |

## 9. Handoff Instructions

For the next development session:

1. Read [`AGENTS.md`](../AGENTS.md) and [`PROJECT.md`](PROJECT.md).
2. Inspect existing Unity scenes, scripts, assets, and XR UI components.
3. Preserve all established working functionality.
4. Focus on the next incomplete milestone: **the ordered inspection set and aircraft component associations**.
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
