# Lab3 - Unity Game Project

A Unity 3D game project for Lab3.

## Project Structure

```
Assets/
├── Audio/          # Game audio files and sound effects
├── Materials/      # Material assets for rendering
├── Prefabs/        # Reusable game object prefabs
├── Scenes/         # Game scenes
│   ├── Mini_project.unity
│   └── SampleScene.unity
├── Scripts/        # C# game scripts
├── Sprites/        # 2D sprite assets
├── TextMesh Pro/   # TextMesh Pro assets
└── UI/             # UI canvas and components
```

## Getting Started

### Prerequisites
- Unity 2020 LTS or later
- Visual Studio or Visual Studio Code (for script editing)

### Opening the Project

1. Open Unity Hub
2. Click "Open" and select the `Lab3` folder
3. The project will load with the default scene

### Running the Game

1. Open the desired scene from `Assets/Scenes/`
2. Click the **Play** button in the Unity Editor toolbar
3. Interact with the game using the configured controls

## Scripts

Key game scripts located in `Assets/Scripts/`:
- `GameManager.cs` - Main game logic and state management
- `AudioManager.cs` - Audio and sound effect handling
- `HealthDisplay.cs` - Health UI display
- `AngleCalculator.cs` - Angle calculations for gameplay

## Building

To build the game:
1. Go to **File > Build Settings**
2. Add scenes to the build (Assets/Scenes/Mini_project.unity)
3. Select target platform (PC, Mac, Linux, etc.)
4. Click **Build** and choose an output folder

## Notes

- Ensure all audio files are imported correctly in the Audio folder
- Check that materials are assigned to all game objects
- Verify UI canvases are properly configured before building

## License

This is a course project for Lab3.
