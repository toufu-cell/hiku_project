# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

### language
 必ず日本語で応対すること。 

## Project Overview

This is a Unity 6000.0.31f1 project named "hiku_project" with Universal Render Pipeline (URP) setup.

### Game Overview - "惹く" (Hiku)

**Theme**: "惹く" (to attract, draw attention)  
**Genre**: Puzzle Exploration (2D Top-down / Grid Movement)  
**Engine**: Unity (2D Template)  
**Development Period**: 1 week (MVP)

### Core Concept

In a labyrinth map patrolled by security robots, players place "audio decoy gadgets" to attract robot attention while navigating to the goal.

- Players place gadgets that robots move toward
- Limited number of gadgets requires strategic multi-robot management
- Robots have two states: "Patrol" and "Decoy Pursuit"

## Unity Project Structure

- **Assets/**: Main Unity assets directory
  - **Scenes/**: Contains Unity scene files (currently has SampleScene)
  - **Settings/**: Project-specific settings and configurations
- **ProjectSettings/**: Unity project settings and configuration files
- **Packages/**: Package manifest and dependencies
- **Library/**: Unity's generated files and cached data (auto-generated, do not modify)
- **UserSettings/**: User-specific settings (not version controlled)
- **Logs/**: Unity editor logs
- **Temp/**: Temporary files

## Key Dependencies

The project uses the following major Unity packages:
- Universal Render Pipeline (URP) 17.0.3
- Input System 1.11.2
- 2D Feature Set 2.0.1
- Visual Scripting 1.9.5
- Timeline 1.8.7
- Test Framework 1.4.5

## Common Unity Development Commands

Since Unity development is primarily done through the Unity Editor, there are no traditional build/test commands. However:

### Opening the Project
- Open Unity Hub and add this project directory
- Ensure Unity version 6000.0.31f1 is installed
- Open the project through Unity Hub

### Script Development
- C# scripts should be placed in `Assets/Scripts/` (create if needed)
- Unity will automatically compile scripts when saved
- Use Unity's Console window to view compilation errors

### Testing
- Tests can be written using Unity Test Framework
- Access via Window > General > Test Runner in Unity Editor
- Place test scripts in `Assets/Tests/` directory

### Build Settings
- Access via File > Build Settings in Unity Editor
- Platform-specific builds are configured through the Unity Editor UI

## Code Architecture Notes

Currently, this is a fresh Unity project with no custom scripts implemented. When adding code:

1. **MonoBehaviour Scripts**: Place gameplay scripts that attach to GameObjects in `Assets/Scripts/`
2. **ScriptableObjects**: Use for data containers and configuration assets
3. **Assembly Definitions**: Consider creating .asmdef files for larger codebases to manage compilation units
4. **Input System**: The project uses the new Input System package - use InputActions for input handling

## Development Workflow

1. All scene editing and GameObject manipulation should be done through Unity Editor
2. Script files can be edited in any IDE (Visual Studio, Rider, VS Code)
3. Unity automatically detects script changes and recompiles
4. Use Unity's Play Mode to test gameplay features
5. Prefabs should be stored in `Assets/Prefabs/` directory
6. Materials and shaders go in `Assets/Materials/` and `Assets/Shaders/`

## Important Notes

- Never modify files in the Library/ directory - these are auto-generated
- The project uses URP, so shader compatibility must be considered
- Input handling should use the new Input System, not the legacy Input Manager
- Version control should ignore Library/, Temp/, Logs/, and UserSettings/ directories

## Game Development Plan

### MVP Plan (1 Week)

#### Core Features
- Gadget placement & cooldown control
- Robot NavMesh or Waypoint-based movement AI
- Goal reach detection & clear UI

#### Level Structure
- **Level 1**: 1 Robot / 2 Decoys
- **Level 2**: 2 Robots / 2 Decoys  
- **Level 3**: 3 Robots / 3 Decoys

#### Visual & Controls
- 2D Top-down view / Placeholder sprites
- Fixed camera view
- Turn-based style: Move 1 tile per key press

### Implementation Steps

#### Step 1: Project & Map Setup
- Create new Unity 2D template project
- Import Tilemap package
- Create grid-based maps (floor/wall tiles with placeholder sprites)
- Prepare grid movement implementation using Tilemap cell coordinates

#### Step 2: Grid Movement & Collision Detection
- **Movement**: Move to adjacent cell per key press
- **Collision Detection**: Using Tilemap API
  - Wall tiles on separate layer or reference list
  - Check traversability with `tilemap.HasTile(targetPosition)`
- **Why Tilemap API**: 
  - High compatibility with 2D Tilemap
  - Fast detection without Collider2D
  - Direct tile data reference from scripts
  - Flexible for future map changes

#### Step 3: Gadget Placement & Cooldown
- Create gadget object Prefab
- Implement cooldown management script
- Display remaining cooldown in UI

#### Step 4: Robot AI
- Implement state machine (Patrol ↔ Decoy)
- Handle re-patrol transition after reaching decoy

#### Step 5: UI & UX Adjustments
- Minimap / Remaining gadget count display
- Level selection screen

#### Step 6: Visual Enhancement & Sound
- Replace tile sprites
- Add sound effects for gadget placement and robot movement