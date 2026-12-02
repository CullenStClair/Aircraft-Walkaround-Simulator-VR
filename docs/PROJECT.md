# Aircraft Walkaround Simulator — Project Overview

## 1. Project Vision

The **Aircraft Walkaround Simulator** is a virtual reality training application developed in Unity 6 to help new airline pilots familiarize themselves with aircraft exterior preflight inspections.

The simulator provides a cheaper, safer, more accessible, and repeatable supplement to training on a real airport apron.

The experience should be sufficiently realistic to build familiarity with the aircraft, its external components, the inspection checklist, and the physical walkaround sequence.

A central design goal is **progressive learning**: trainees should initially receive substantial guidance, then gradually become comfortable performing the inspection independently with minimal assistance.

The application should prioritize intuitive VR interactions, accurate aircraft representation, and educational usefulness over unnecessary gameplay complexity.

## 2. Core Experience

The trainee is placed on an airport apron beside a realistically scaled aircraft.

They navigate around the aircraft, visually inspect its components, and follow an aircraft-specific checklist displayed on a handheld clipboard.

### 2.1 Aircraft and environment

- A realistic, full-scale **Boeing 737-800** serves as the initial training aircraft.
- The aircraft has recognizable exterior components corresponding to its preflight inspection checklist.
- The aircraft remains stationary.
- The environment resembles an airport apron, with appropriate ground surfaces and surrounding airport scenery.
- Surrounding vehicles, structures, and scenery can remain stationary.
- Environmental detail should support immersion without compromising VR performance.

### 2.2 Clipboard and checklist

The primary gameplay interface is a clipboard held in the trainee's **left hand**.

The clipboard should:

- Display aircraft-specific inspection items in an appropriate sequence.
- Present readable item names and descriptions.
- Allow navigation through checklist items.
- Allow trainees to mark individual items complete.
- Clearly distinguish completed and incomplete items.
- Display overall checklist progress.
- Remain accessible throughout the walkaround.

**Checklist completion is based on trainee self-evaluation.**

After visually examining an aircraft component, the trainee confirms the corresponding item on the clipboard. The simulator trusts this confirmation rather than attempting to verify that the inspection was performed correctly.

The initial implementation does not require proximity checks, eye tracking, automatic correctness evaluation, or detailed performance assessment.

### 2.3 Flashlight

A flashlight is held in the trainee's **right hand**.

It should:

- Be visually represented as a handheld object.
- Provide realistic directional illumination.
- Support intuitive on/off control.
- Be useful or necessary during nighttime conditions.
- Work alongside the clipboard without interfering with normal VR interaction.

### 2.4 Inspection locations

Inspection checklist items are associated with locations on the aircraft.

These locations are represented internally by lightweight scene objects or spatial anchors.

They serve as references for:

- Optional component highlighting.
- Linking checklist entries to locations or components on the aircraft.

**Inspection locations are not physical buttons.**

The trainee should not need to touch floating spheres, markers, or other artificial objects to complete checklist items. Confirmation happens through the clipboard.

Temporary visual markers may be useful during development and debugging but should not appear during normal independent training.

### 2.5 Visual guidance

The simulator should support optional assistance features:

#### Aircraft highlighting

- Highlight or otherwise visually indicate the component associated with the active checklist item.
- Help trainees connect checklist descriptions to physical aircraft locations.
- Be configurable independently of checklist functionality.

#### Ground navigation arrows

- Ground navigation arrows are shelved indefinitely and are not part of the active product scope.

Aircraft highlighting is intended to help trainees learn without restricting movement or enforcing a particular interaction order.

### 2.6 Environmental conditions

The simulator should support configurable environmental realism.

#### Lighting

- Daytime and nighttime conditions.
- Appropriate environmental illumination.
- Flashlight illumination during darkness.

#### Sound

- Airport ramp ambience.
- Optional sounds such as ground vehicles and nearby aircraft.
- Adjustable distractions to provide a more realistic training environment.

Environmental conditions should be configurable without changing the underlying inspection workflow.

## 3. Training Modes and Progression

Training progression should be implemented through configurable assistance settings rather than separate gameplay systems.

Suggested presets:

| Feature | Guided | Independent | Custom |
| --- | --- | --- | --- |
| Checklist | Available | Available | Available |
| Aircraft highlighting | Enabled | Disabled | User-configurable |
| Lighting | Daytime | Daytime | User-configurable |
| Environmental audio | Minimal | Realistic | User-configurable |
| Completion confirmation | Clipboard | Clipboard | Clipboard |

### Guided mode

Introduces the aircraft and inspection sequence through visible checklist assistance, helping trainees learn what to inspect.

### Independent mode

Provides a realistic experience with minimal guidance. The trainee relies primarily on the checklist and their familiarity with the aircraft.

### Custom configuration

Allows trainees to change assistance and environmental settings directly. Custom is a runtime configuration state rather than a stored preset asset.

All modes use the same inspection data, progress tracking, and confirmation system.

The simulator should avoid unnecessary restrictions, grading mechanisms, or automated evaluation systems.

## 4. Technical Environment

### Engine and platform

- **Game engine:** Unity 6
- **Primary platform:** Windows PC VR
- **XR framework:** OpenXR
- **Interaction framework:** XR Interaction Toolkit
- **Hand support:** XR Hands
- **Development headset:** Unity XR Device Simulator
- **Editor integration:** Unity MCP server

### XR rig

The project uses the `XR Origin Hands (XR Rig)` prefab from Unity's XR Hands sample assets.

The existing configuration includes:

- Controller tracking and interaction.
- Object grabbing.
- Continuous movement.
- Turning.
- Teleportation.
- An XR Input Modality Manager supporting controller and hand-tracking configurations.

Initially, prioritize physical controller input with suitable virtual hand representations. Native hand tracking may be supported later.

Existing functional XR systems should be preserved rather than unnecessarily rebuilt.

### Aircraft assets

The project uses an externally sourced Boeing 737-800 model imported into Unity.

The model's:

- Scale and orientation.
- Visual geometry and materials.
- Component hierarchy.
- Collision geometry.

should be preserved wherever possible.

Inspection systems should remain separate from the model's visual hierarchy so that geometry and materials can be modified without disrupting checklist functionality.

## 5. Software Architecture

The project should use a modular, data-driven architecture.

The primary separation is between:

1. Inspection definitions.
2. Aircraft inspection locations.
3. Runtime session state.
4. User interfaces.
5. Training configuration and optional assistance.

### 5.1 Inspection item data

Each checklist item defines reusable information such as:

- A stable identifier.
- Display title.
- Description or instructions.
- Checklist ordering or grouping information, where appropriate.

Unity `ScriptableObject` assets are a suitable way to store this data.

Inspection data should not contain mutable per-session completion state.

### 5.2 Inspection locations

An inspection location is a scene component associated with an inspection item.

It may reference:

- A Transform identifying the relevant aircraft location.
- Related mesh renderers or visual highlighting targets.
- Other spatial information needed by active inspection presentation features.

Inspection locations should not depend on visible spherical markers, colliders, or XR selection interactions unless a particular future feature specifically requires them.

### 5.3 Inspection/session manager

A central manager coordinates the active checklist and its runtime state.

Responsibilities include:

- Initializing a training session.
- Tracking completed and incomplete items.
- Handling checklist confirmation.
- Exposing progress information.
- Notifying interfaces when the state changes.
- Resetting the checklist for another session.
- Detecting when all items have been confirmed.

Completion state should have a single authoritative source rather than being maintained independently by multiple components.

The manager should not depend on a particular clipboard implementation.

### 5.4 Clipboard user interface

The clipboard UI reads inspection definitions and completion state from the underlying systems.

It should:

- Generate checklist entries dynamically.
- Display the active checklist.
- Handle navigation and item selection.
- Send user confirmation actions to the session manager.
- React to progress changes.
- Avoid hardcoding individual inspection items.

The functional UI should initially be developed as a world-space Unity Canvas before being attached to a physical clipboard.

XR Interaction Toolkit UI functionality should be reused wherever appropriate.

### 5.5 Training configuration

Training settings determine which assistance and environmental features are active.

These settings should be separate from inspection completion logic.

For example, disabling highlighting should not change how checklist items are confirmed or tracked.

### 5.6 Aircraft highlighting

Aircraft highlighting should consume existing inspection item and location data.

Avoid maintaining separate, duplicated mappings between checklist entries and aircraft components.

Aircraft highlighting should be optional and should not control checklist completion. Ground route guidance and navigation arrows are shelved indefinitely; do not implement or revive them without an explicit product re-scoping decision.

## 6. Development Roadmap

Development should proceed through small, testable milestones.

### Phase 1 — VR and aircraft foundation

- Configure Unity, OpenXR, and XR Interaction Toolkit.
- Establish headset/controller interaction.
- Implement locomotion and teleportation.
- Import and scale the aircraft.
- Configure aircraft colliders and apron.

### Phase 2 — Core inspection system

- Define reusable inspection item data.
- Associate inspection items with aircraft locations.
- Implement session-level checklist progress tracking.
- Prototype item confirmation and completion events.

### Phase 3 — Functional checklist UI

- Implement a basic world-space checklist.
- Connect item confirmation to session progress.
- Support dynamically generated checklist entries.
- Implement item navigation and completion indicators.
- Support checklist reset and session completion.

### Phase 4 — Physical handheld clipboard

- Introduce a suitable clipboard model.
- Attach it to the trainee's left hand.
- Integrate the functional checklist UI.
- Refine positioning, readability, and interaction.
- Ensure usability while moving around the aircraft.

### Phase 5 — Visual guidance

- Implement optional aircraft component highlighting.
- Connect highlighting to the active checklist item.
- Support enabling and disabling highlighting.

Ground route guidance and navigation arrows are shelved indefinitely and have no planned implementation milestone.

### Phase 6 — Flashlight and environment

- Implement a handheld flashlight.
- Add configurable day/night conditions.
- Build realistic apron surroundings.
- Introduce optional airport ambience and distractions.
- Optimize lighting and rendering for VR.

### Phase 7 — Menus and training modes

- Implement a main menu and training configuration interface.
- Introduce guided and independent presets with a custom runtime configuration state.
- Allow customization of assistance and environmental conditions.
- Support starting, resetting, and ending training sessions.
- Provide a simple checklist completion summary.

### Phase 8 — Refinement

- Improve interactions, usability, and visual quality.
- Refine hand poses and equipment placement.
- Expand and validate aircraft-specific checklist content.
- Optimize VR performance.
- Conduct usability testing and incorporate feedback.

Phases may overlap when necessary, but development should prioritize complete, testable functionality rather than implementing many unfinished systems simultaneously.

## 7. Scope and Design Constraints

### Realism

The aircraft should have accurate physical proportions and recognizable exterior components.

Inspection checklist content should eventually correspond to authoritative procedures for the selected aircraft and relevant operating context.

Do not invent detailed aviation inspection instructions or present unverified prototype content as operationally authoritative.

The simulator is an educational supplement, not a substitute for approved aircraft procedures or qualified practical instruction.

### Interaction design

Prioritize interactions that feel natural and appropriate for VR.

Avoid artificial interactions that do not contribute meaningfully to training realism.

The clipboard is the primary interface for reviewing and confirming inspection items.

### Simplicity

The simulator should not require complex automated evaluation.

Trainees are responsible for assessing whether they have inspected an item before marking it complete.

Focus on familiarity, procedural flow, and repeatable practice rather than scoring or grading.

### Extensibility

Design systems so that additional checklist items, aircraft models, and approved assistance features can be introduced without major architectural changes.

However, avoid premature generalization. The initial implementation only needs to support the Boeing 737-800 effectively.

### Performance

Maintain comfortable PC VR performance.

Avoid unnecessary physics calculations, expensive rendering techniques, excessive geometry, and per-frame processing where simpler alternatives exist.

### Maintainability

- Prefer Unity-native systems and existing XR components.
- Keep data, presentation, and runtime state separate.
- Use clear naming conventions.
- Preserve serialized references and Prefab relationships.
- Avoid duplicated configuration and unnecessary boilerplate.
- Implement features incrementally and verify functionality before proceeding.

## 8. Documentation Responsibilities

This document describes the project's **long-term vision, architecture, and roadmap**.

It should change only when meaningful design decisions or requirements change.

Current implementation status, completed milestones, outstanding issues, and immediate next steps belong in `docs/STATUS.md`.

Development instructions for AI agents belong in `AGENTS.md`.

The actual Unity project files and scene configuration remain authoritative for implementation details.
