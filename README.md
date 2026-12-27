# Shape-Shifter 3D

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Shape-Transformer/)**

A 3D shape-shifting runner/racing game built in Unity. Your character transforms between forms — car, bike, boat, glider, helicopter and more — to match the terrain ahead and beat AI rivals to the finish.

## Gameplay / Features

- Transforming player with dedicated controllers for car, bike/moto, boat, glider, helicopter, snowmobile, driller, spike car, train and stickman forms
- Terrain-based transformation: pond/pool water sections, snow fields, sloppy roads and balloons
- AI opponents with distance tracking and on-screen distance sliders
- 24 levels loaded through a level loader, with win cube, win panel and finished-player ranking
- Obstacle destruction and typed obstacles that punish the wrong form
- Effects manager, sound manager and UI manager with frame-rate display

## Tech Stack

- Unity 2022.3.11f1
- C#
- Universal Render Pipeline (URP), Cinemachine, TextMesh Pro, Unity UI (uGUI)
- Toony Colors Pro and Cartoon FX for visuals

## Project Structure

- `Assets/Scripts/` — player/AI controllers, vehicle forms, level and game managers
- `Assets/Scenes/` — LevelLoader plus Level 1–24 scenes
- `Assets/Prefabs/`, `Assets/Models/`, `Assets/Materials/`, `Assets/Effects/` — game content
- `Assets/PolygonFarm/`, `Assets/JMO Assets/` — environment and shader assets
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2022.3.11f1 (or a compatible 2022.3 LTS version).
2. Open `Assets/Scenes/LevelLoader.unity`, the first scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- No ad SDK IDs were found in this project; add your own monetisation setup if you publish it.
