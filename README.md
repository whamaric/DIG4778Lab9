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