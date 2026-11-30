
# Aircraft Walkaround Simulator — Agent Instructions

This repository contains a Unity 6 (URP) PC VR training simulator
for Boeing 737-800 exterior walkaround inspections.

## Read before working

- Read `docs/PROJECT.md` for project vision, architecture,
  design decisions, and roadmap.
- Read `docs/STATUS.md` for current progress, known issues,
  and the next development milestone.
- Inspect the actual Unity project before assuming how
  components are implemented.

## Development principles

- Preserve existing XR Origin, OpenXR setup, locomotion,
  interaction configuration, aircraft assets, and colliders.
- Prefer existing Unity and XR Interaction Toolkit features.
- Keep inspection data, spatial anchors, session state,
  and user interfaces separate.
- Implement small, independently testable features.
- Avoid unnecessary abstractions and speculative features.
- Never invent authoritative aircraft inspection procedures.
- Preserve Unity serialized references, prefabs, and .meta files.

## Working with Unity

- Use the available Unity MCP tools for Editor interaction when appropriate, but not for tasks easily and safely completed by reading and manipulating project files directly.
- Check compilation and Unity Console errors after changes.
- Use Play mode for agentic testing as needed.
- Validate in Unity Editor/Play mode where feasible, and clearly identify untested behavior.
- Do not claim unverified functionality works.

## Session workflow

1. Read PROJECT.md and STATUS.md.
2. Inspect relevant code and Unity scene objects.
3. Plan the requested feature briefly.
4. Implement and validate that feature.
5. Summarize changes and verification results.
6. Update STATUS.md before finishing a milestone.

Keep STATUS.md concise and accurate.
Only update PROJECT.md when lasting architectural or design decisions change.
