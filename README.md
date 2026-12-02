# Aircraft Walkaround Simulator VR

The Aircraft Walkaround Simulator is a Unity 6 PC VR training application for practicing the flow of an exterior preflight walkaround on a Boeing 737-800. It is designed as a cheaper, safer, guided, repeatable and customizable supplement to familiarization on a real airport apron, with an emphasis on spatial awareness, checklist flow, and progressive learning.

> **CSI 4104 final project**
>
> This project was developed as the final project for the CSI 4104 Immersive Virtual Reality class.  
> **The project is an educational prototype.**  
> **Its checklist is intended to support familiarization and practice, not to replace approved aircraft documentation, operator procedures, or qualified instruction.**

## Features

- Full-scale Boeing 737-800 aircraft and airport-apron environment.
- 61 ordered, non-interactive inspection points associated with aircraft components.
- Dynamic, section-based checklist held in a left-hand clipboard.
- Optional yellow outline highlighting for the aircraft component associated with the active checklist item.
- Right-hand handheld flashlight with on/off control and configurable day/night lighting.
- Guided, Independent, and Custom training configurations.
- PC VR support through OpenXR, XR Interaction Toolkit, and XR Hands.
- Data-driven inspection definitions.

## Technology

- Unity `6000.6.8f1` with the Universal Render Pipeline
- OpenXR
- XR Interaction Toolkit `3.6.1`
- XR Hands `1.9.0`
- Windows PC VR

## Running the project

1. Open the project in Unity `6000.6.8f1`.
2. Open [`Assets/Scenes/GameScene.unity`](Assets/Scenes/GameScene.unity).
3. Run the scene with a compatible OpenXR headset or the XR Device Simulator.

## Project documentation [for Agents]

- [`AGENTS.md`](AGENTS.md) — primary instructions for AI agents.
- [`docs/PROJECT.md`](docs/PROJECT.md) — project vision, architecture, design decisions, and roadmap.
- [`docs/STATUS.md`](docs/STATUS.md) — current implementation status, verification notes, and handoff information.

## Asset attribution

The following third-party assets are used in this project.

| Asset | Attribution |
| --- | --- |
| [Pebbled Asphalt 1 PBR Material](https://freepbr.com/product/pebbled-asphalt1/) | “Pebbled Asphalt 1 PBR Material” by Brian / Free PBR Materials. |
| [American Airlines Boeing 737-800](https://www.cgtrader.com/free-3d-models/aircraft/commercial-aircraft/american-airlines-boeing-737-823) | “American Airlines Boeing 737-800” by `boy737`; adapted for this project. |
| [Clipboard](https://sketchfab.com/3d-models/clipboard-a37158f20ccf436483029e8295629738) | “Clipboard” by Cookie (`@cookiepop`). [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). |
| [Flashlight](https://sketchfab.com/3d-models/flashlight-fc5a0e9799de4eda932f2714f63f8d0c) | “Flashlight” by Brandon Baldwin (`@Hepatitis_Bee`). [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). |
| [A Minimalist Airport Diorama](https://sketchfab.com/3d-models/a-minimalist-airport-diorama-5aba9366cbf54255bb17b7fef10d1ab1) | “A Minimalist Airport Diorama” by AGUNG.IHACKSTUFF (`@agung.ihackstuff`); adapted for this project. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). |

These assets remain subject to their original license requirements (refer to original source).

## Use of AI agents

AI agents were used as an assistance tool during development, including for planning, implementation support, documentation, and debugging. Their use was permitted for this project. Working with AI agents also served as an opportunity to learn about agentic development workflows and the use of the Model Context Protocol (MCP).
