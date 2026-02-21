# Carpet Cleaning Module

## Overview

The Carpet Cleaning module is an interactive training scenario that guides a user through cleaning a spill on a carpet. It's designed as a modular task for the TrainingBase project and intended to be opened as a standalone scene in Unity for VR/XR or desktop testing.

## Contents

- Scene
  - `Scenes/SpillCleanupScene.unity` — the main training scene where the task runs.

- Audio
  - `Audio/SFX_Game_Success.ogg` — success feedback audio.

- Scripts (Assets/Modules/CarpetCleaning/Scripts)
  - `T0_GrabCorrectTools.cs` — task step for picking up the correct tools.
  - `T1_AssessSpill.cs` — step to assess the spill severity and required actions.
  - `T2_PlaceCautionSign.cs` — places a caution sign near the spill area.
  - `T2_2_PlaceBucket.cs` — places the bucket in the correct location.
  - `T3_MopSpill.cs` — handles mopping interactions and progress tracking.
  - `T4_DisposeWater.cs` — disposes of dirty water into a disposal zone.
  - `SpillCleaner.cs` — core logic for managing the spill object and cleanup state.
  - `MopCleaner.cs` — mop-specific behavior and interaction handling.
  - `DisposeZone.cs` — defines the disposal area where water is emptied.
  - `ShowMessageFromList.cs` — displays instructional or hint messages to the user.
  - `MaterialRuntimeDebug.cs` — helper for debugging material/runtime visuals.
  - `TaskHintSmokeTest.cs` — small helper for smoke-testing hint flows.

## Task Flow (User-facing)

1. Pick up the correct tools (mop, bucket, caution sign).
2. Assess the spill and select appropriate response.
3. Place caution sign near spill (`T2_PlaceCautionSign`).
4. Place bucket in the correct location (`T2_2_PlaceBucket`).
5. Mop the spill until cleaned (`T3_MopSpill`).
6. Dispose of dirty water in the disposal zone (`T4_DisposeWater`).
7. Receive success feedback (audio/visual) when task completes.

## How to Use

1. Open the scene: `Assets/Modules/CarpetCleaning/Scenes/SpillCleanupScene.unity`.
2. Enter Play mode in the Unity Editor or build the project for your target (VR/desktop).
3. Follow on-screen prompts and messages. The module uses `ShowMessageFromList` to present instructions and hints.

Recommended: test with your project's XR input (if available) or use keyboard/mouse interaction if your TrainingBase setup supports it.

## Integration Notes

- This module assumes common TrainingBase systems are available (e.g., UI/message display, interaction handlers). If you see missing references, ensure the core TrainingBase assemblies are present in the project.
- Prefabs: the module references scene objects and prefabs under `Prefabs/` (check the scene hierarchy if something is missing).
- Audio: success SFX is included under `Audio/`.

## Customization

- To change instructional text, edit the `ShowMessageFromList` data or message list used by the scene.
- To adjust difficulty or mop/wipe thresholds, inspect `SpillCleaner` and `MopCleaner` for exposed parameters.

## Testing

- Use `TaskHintSmokeTest` to run quick checks of hint display flows.
- Play the scene and step through each `T*` step to validate expected behaviour.

## Troubleshooting

- If the caution sign, bucket or mop do not appear or cannot be grabbed, verify prefab links in the scene and that colliders/grabbable components are enabled.
- For visual/material issues, `MaterialRuntimeDebug` may help to diagnose runtime material assignments.

## Credits

Module maintained by the TrainingBase team.

--
Generated README for Git display: place this file at the module root so it shows on GitHub/Git.
