# Carnival Target Shooting Game - Design Patterns Overview

## Implemented Patterns

### 1. Object Pooling (for Bullets)
- **Script:** `BulletPool.cs`
- **Purpose:** Efficiently reuses bullet GameObjects to avoid the overhead of instantiating and destroying them repeatedly.
- **How it works:**  
  - On game start, a pool of inactive bullet objects is created.
  - When the player fires, a bullet is taken from the pool, activated, and positioned.
  - When a bullet goes off-screen or hits a target, it is deactivated and returned to the pool for reuse.

### 2. Builder Pattern (for Targets)
- **Scripts:** `ITargetBuilder.cs`, `TargetBuilder.cs`, `TargetProduct.cs`, `TargetDirector.cs`, `TargetSpawner.cs`
- **Purpose:** Allows flexible and readable construction of different target types with varying attributes (speed, size, color, point value, prefab).
- **How it works:**  
  - `TargetBuilder` implements the builder interface to set up target attributes.
  - `TargetDirector` defines methods for constructing specific target types (e.g., fast, large).
  - `TargetSpawner` uses the director and builder to create and spawn targets at the correct location, applying all attributes to the instantiated prefab.

### 3. Observer Pattern (for Scoring)
- **Scripts:** `Target.cs`, `ScoreManager.cs`
- **Purpose:** Decouples the scoring system from the target logic, so the score updates automatically when a target is hit.
- **How it works:**  
  - `Target` raises a static event (`OnTargetHit`) when it is destroyed by a bullet.
  - `ScoreManager` subscribes to this event and updates the score UI whenever a target is hit.
  
# Lab 10 - Save & Load

## Overview

This lab implements a robust save and load system for the Carnival Target Shooting Game. The system allows the player to save and restore the game state (score, player position, and all targets' positions and properties) using the `S` (save) and `L` (load) keys. The system is designed to be extensible and maintainable, using interfaces and a dedicated save manager.

---

## Key Features

### 1. ISaveable Interface
- **Script:** `ISaveable.cs`
- **Purpose:**  
  Provides a contract for any object that wants to participate in the save/load system.
- **Usage:**  
  Implemented by `PlayerController` and `Target` so both can save and restore their state.

### 2. TransformSaver
- **Script:** `TransformSaver.cs`
- **Purpose:**  
  Central manager for saving and loading the state of all registered `ISaveable` objects.
- **How it works:**  
  - On save, calls `CaptureState()` on all registered objects and writes the results to JSON.
  - On load, restores state for all existing objects and instantiates any missing targets using the correct prefab and properties.

### 3. Newtonsoft.Json
- **Purpose:**  
  Used for robust JSON serialization/deserialization of game state.
- **Note:**  
  Newtonsoft.Json is not included by default in Unity. It must be installed via NuGet and the DLL placed in the `Assets/Plugins` folder.
- **Why not Unity’s JsonUtility?**  
  Newtonsoft.Json supports more complex data structures and is more flexible for this use case.

### 4. Saving and Loading Score
- **Script:** `PlayerController.cs`, `ScoreManager.cs`
- **How it works:**  
  - The score is saved as a binary file (`score.dat`) using a `BinaryWriter`.
  - On load, the score is restored and the UI is updated using a dedicated `SetScore()` method in `ScoreManager`.

### 5. Saving and Restoring Targets
- **Scripts:** `Target.cs`, `TransformSaver.cs`
- **What is saved:**  
  Each target’s unique ID, position, movement direction, prefab type, point value, speed, size, and color (as RGBA floats).
- **Restoring destroyed targets:**  
  On load, any targets that were present at the time of saving but have since been destroyed are re-instantiated using the correct prefab and all saved properties. Targets not present in the save are destroyed.
- **Prefab restoration:**  
  The correct prefab is chosen based on a saved `prefabType` field, ensuring that targets are restored as the correct shape (e.g., square or circle) and color (e.g., red or blue).
- **Movement direction:**  
  The direction each target was moving is saved and restored, so targets continue moving in the correct direction after loading.

### 6. Handling Complex Properties
- **Color serialization:**  
  Unity’s `Color` struct is not directly serializable by Newtonsoft.Json, so color is saved as four separate floats (`colorR`, `colorG`, `colorB`, `colorA`).
- **Collider and renderer setup:**  
  After loading, size, color, and collider settings are reapplied to ensure targets look and behave as expected.

---

## Known Unity Editor Issues

### Editor Errors

After implementing the advanced save/load system, the following Unity Editor errors began appearing when entering or exiting Play Mode:
UnityException: GetName can only be called from the main thread. Constructors and field initializers will be executed from the loading thread when loading a scene. ... UnityEngine.TextCore.Text.FontAsset.ReadFontAssetDefinition () ... UnityEngine.UIElements.UITKTextJobSystem+PrepareTextJobData.Execute (System.Int32 index) ... UnityException: ProgressBarPushScope can only be called from the main thread. ... MeshGenerationContext is assigned to a VisualElement after calling 'UnityEngine.UIElements.UIR.MeshGenerationCallback'. Did you forget to call 'End'?

### Observed Behavior

- These errors only appear in the Unity Editor, not in builds.
- The game may not start running until you pause and unpause the Editor.
- All gameplay features, including save/load, work as expected despite these errors.

### Troubleshooting Steps Taken

- Updated all available packages in the Package Manager.
- Verified that no custom Editor or UI Toolkit scripts are present in the project.
- Cleared and rebuilt the Unity `Library` folder.
- Confirmed that Unity UI is up to date and using the latest Unity 6 version.
- Searched for and found no direct usage of UI Toolkit or TextMeshPro in the codebase.

### Workaround

- To test the game, enter Play Mode, then pause and unpause the Editor to allow the game to run.
- These errors do not affect the save/load system or gameplay logic.

### Notes

- The errors appear to be related to Unity’s internal UI systems (UI Toolkit, TextMeshPro, or Editor internals) and are not caused by the gameplay code.
- If a future Unity update or package update resolves these errors, this section can be updated or removed.

#### Additional Editor Note

- These errors only occur if the Player or GameManager GameObject is selected in the Hierarchy when entering Play Mode.
- The errors are triggered by the Unity Editor’s Inspector attempting to display or serialize the selected GameObject’s components as the scene loads.
- To avoid these errors, simply select a different GameObject (or none) before entering Play Mode.
- This is a Unity Editor issue and does not affect gameplay or builds.

---

## Summary

- The save/load system is robust, extensible, and supports all gameplay objects and properties.
- All targets are restored with correct appearance, behavior, and movement after loading.
- The system is resilient to destroyed or missing targets and handles all edge cases.
- Known Unity Editor errors are documented, with a workaround provided for testing.