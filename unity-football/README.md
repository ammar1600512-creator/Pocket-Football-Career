# Touchline Football — Unity source prototype

This is the Unity/C# version of the project. It builds a playable, offline 11-a-side match at runtime: create a new Unity 3D project, copy `Assets/Scripts` into it, and press Play. The scripts create the pitch, simplified stadium, teams, ball, camera, score HUD, and touchscreen controls without requiring a hand-authored scene.

## Requirements

- Unity 2022.3 LTS or later
- A 3D project using the built-in `UnityEngine.UI` package
- Landscape orientation for Android and iOS

## First run

1. Create a new 3D Unity project.
2. Copy this folder's `Assets/Scripts` directory into the project.
3. Open an empty scene and press Play. The game starts automatically.
4. In **Project Settings → Player → Resolution and Presentation**, set the default orientation to **Landscape** for Android and iOS.
5. Use the left stick to move. Use pass, through, shoot, sprint, tackle, and switch controls on screen. In the editor, WASD/arrow keys move, Space sprints, and J/K/L/U/I trigger the match actions.

If the editor reports that the legacy `Input` API is disabled, set **Active Input Handling** to **Both** in **Project Settings → Player → Other Settings**. Touchscreen controls use Unity UI pointer events.

## What this prototype includes

- One local, single-player match against CPU-controlled players
- Twenty-two players, simple formations, AI positioning and pressure
- Ball possession, passing, through balls, shooting, goalkeeper saves, tackles, goals, score, stamina, clock, pause, and replay
- Runtime-generated 3D pitch, goal areas, floodlights, tiered stands, canopy roof, crowd seating, LED boards, and stadium scoreboards
- Stylized player faces with varied skin and hair colors, brows, eyes, noses, mouths, shirt numbers, kit trim, and simple running motion

This is a playable foundation, not a finished commercial football game. Faces, player models, and stadium details are stylized and procedural rather than photorealistic; a production game needs authored rigged models, motion-captured animation, audio, device profiling, and a Unity editor/device QA pass. Career mode, transfers, leagues, club customization, substitutions, and cinematic replays are not part of this match build.

## Project status

The Unity Editor is not available in this workspace, so these scripts have not been compiled or run in Unity here. The earlier Expo experiment is separate and remains in the workspace; this folder is the Unity/C# direction.
