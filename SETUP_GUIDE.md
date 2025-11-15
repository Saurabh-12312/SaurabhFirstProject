# 3D Car Dodging Game - Unity Setup Guide

## Table of Contents
1. Project Setup
2. Scene Creation
3. Creating Prefabs
4. Configuring GameManager
5. Testing & Build Settings
6. Mobile Deployment

---

## 1. Project Setup

### Create New Unity Project
- **Version**: Unity 2022 LTS or higher
- **Template**: 3D (URP recommended for better performance on mobile)
- **Create a new folder**: `CarDodgingGame`

### Install TextMeshPro
- Open the project
- If prompted, import TextMeshPro Essentials (this will appear automatically)
- If not, go to: **Window > TextMeshPro > Import TMP Essentials**

### Create Folder Structure
In the Assets folder, create:
```
Assets/
├── Scripts/
├── Prefabs/
├── Materials/
├── Scenes/
└── Sounds/
```

### Add Scripts to Project
1. Copy all C# scripts from the Scripts folder:
   - `PlayerController.cs`
   - `GameManager.cs`
   - `ObstacleSpawner.cs`
   - `UIManager.cs`
   - `CollisionHandler.cs`
2. Place them in `Assets/Scripts/`

### Create Tags
1. Open **Project Settings > Tags and Layers**
2. Add new tag: `Player`
3. (Optional) Add tags: `Obstacle`, `Coin`, `PowerUp`

---

## 2. Scene Creation

### Create Main Scene
1. **File > New Scene > 3D (Built-in Render Pipeline)** or **3D (URP)**
2. **File > Save As** > Name: `GameScene` > Location: `Assets/Scenes/`
3. Delete the default Cube (if any)

### Set Up Lighting
1. Keep the **Directional Light**
   - **Transform > Rotation**: X=60, Y=-30, Z=0
   - **Intensity**: 1.2
   - **Color**: White

2. (Optional) Add a skybox:
   - Create a material with a skybox shader
   - Assign to **Lighting Settings > Skybox Material**

### Create the Road
1. **GameObject > 3D Object > Plane** (name it "Road")
2. **Transform Settings**:
   - **Position**: X=0, Y=0, Z=0
   - **Scale**: X=4, Y=1, Z=100
   - **Rotation**: X=0, Y=0, Z=0

3. **Add Material**:
   - Create new material: **Assets/Materials/RoadMaterial**
   - Set color to dark gray (0.2, 0.2, 0.2)
   - Drag material onto Road

4. **Add Mesh Collider**:
   - **Add Component > Mesh Collider**
   - Make sure it's NOT set to "Is Trigger"

### Set Up Camera
1. Select **Main Camera** in hierarchy
2. **Transform Settings**:
   - **Position**: X=0, Y=8, Z=-15
   - **Rotation**: X=25, Y=0, Z=0
3. **Camera Settings**:
   - **Field of View**: 60
   - **Far Clip Plane**: 1000

---

## 3. Creating Prefabs & GameObjects

### 3.1 Create Player Car

#### Step 1: Create the Car GameObject
1. **GameObject > 3D Object > Capsule** (name it "PlayerCar")
2. **Transform Settings**:
   - **Position**: X=0, Y=0.5, Z=0
   - **Scale**: X=1, Y=0.8, Z=2
   - **Rotation**: X=0, Y=0, Z=0

#### Step 2: Add Components
1. **Add Component > Rigidbody**
   - Mass: 2
   - Drag: 0.5
   - Angular Drag: 0.5
   - Use Gravity: ✓ (checked)
   - Freeze Rotation: ✓ (all axes)
   - Is Kinematic: ☐ (unchecked)

2. **Add Component > Capsule Collider**
   - Is Trigger: ☐ (unchecked)
   - This is for physical collisions with road

3. **Add Component > PlayerController**
   - Move Speed: 10
   - Lane Width: 2.5
   - Forward Speed: 15
   - Mobile Swipe Threshold: 50

#### Step 3: Assign Tag & Material
1. Select the car, set **Tag** to "Player"
2. Create material (red): **Assets/Materials/PlayerCarMaterial**
3. Drag material onto PlayerCar

#### Step 4: Create Prefab
1. Drag **PlayerCar** from hierarchy to **Assets/Prefabs/**
2. Delete PlayerCar from scene (we'll spawn it later in GameManager)

### 3.2 Create Obstacle Prefabs

#### Obstacle Car
1. **GameObject > 3D Object > Cube** (name it "ObstacleCar")
2. **Transform**:
   - Position: X=0, Y=0.5, Z=80
   - Scale: X=0.9, Y=0.7, Z=1.8

3. **Add Components**:
   - **Rigidbody**:
     - Use Gravity: ☐ (unchecked)
     - Is Kinematic: ☐ (unchecked)
     - Freeze Rotation: ✓ (all axes)
     - Freeze Position: X, Y (check both)
   - **Box Collider**: Is Trigger: ✓ (checked)
   - **CollisionHandler**:
     - Is Obstacle: ✓
     - Is Coin: ☐
     - Is PowerUp: ☐

4. **Material**: Red (0.8, 0.2, 0.2)
5. **Prefab**: Drag to Assets/Prefabs/

#### Obstacle Cone
1. **GameObject > 3D Object > Cylinder** (name it "ObstacleCone")
2. **Transform**:
   - Position: X=0, Y=0.4, Z=80
   - Scale: X=0.4, Y=0.8, Z=0.4

3. **Add Components**:
   - Rigidbody (same settings as car)
   - **Capsule Collider**: 
     - Radius: 0.3
     - Is Trigger: ✓
   - CollisionHandler (same settings as car)

4. **Material**: Orange (1, 0.5, 0, 1)
5. **Prefab**: Drag to Assets/Prefabs/

#### Obstacle Barrier
1. **GameObject > 3D Object > Cube** (name it "ObstacleBarrier")
2. **Transform**:
   - Position: X=0, Y=0.25, Z=80
   - Scale: X=3, Y=0.5, Z=0.3

3. **Components**: Same as Obstacle Car
4. **Material**: Dark Gray (0.3, 0.3, 0.3)
5. **Prefab**: Drag to Assets/Prefabs/

### 3.3 Create Coin Prefab
1. **GameObject > 3D Object > Sphere** (name it "Coin")
2. **Transform**:
   - Position: X=0, Y=1, Z=80
   - Scale: X=0.5, Y=0.5, Z=0.5

3. **Add Components**:
   - **Rigidbody**:
     - Use Gravity: ☐
     - Freeze Position: X, Y
   - **Sphere Collider**:
     - Radius: 0.25
     - Is Trigger: ✓
   - **CollisionHandler**:
     - Is Obstacle: ☐
     - Is Coin: ✓
     - Coin Value: 10

4. **Material**: Gold (1, 0.85, 0, 1)
5. **Prefab**: Drag to Assets/Prefabs/

---

## 4. Create GameManager System

### 4.1 Setup GameManager GameObject
1. **GameObject > Create Empty** (name it "GameManager")
2. **Add Component > GameManager**
3. **Configure Settings**:
   - Initial Game Speed: 15
   - Max Game Speed: 50
   - Speed Increase Rate: 0.5
   - Speed Increase Interval: 10
   - Score Multiplier: 10

### 4.2 Setup ObstacleSpawner
1. **GameObject > Create Empty** (name it "ObstacleSpawner")
2. **Add Component > ObstacleSpawner**
3. **Configure Settings**:
   - Spawn Rate: 1
   - Lane Width: 2.5
   - Number of Lanes: 3
   - Lane Start Z: 80
   - Destroy Distance Z: -10

4. **Assign Obstacle Prefabs**:
   - **Obstacle Prefabs > Size**: 3
   - **Element 0**: ObstacleCar prefab
   - **Element 1**: ObstacleCone prefab
   - **Element 2**: ObstacleBarrier prefab

### 4.3 Create UI Canvas

#### Canvas Setup
1. **GameObject > UI > Canvas** (in 3D scene)
2. Set **Canvas Scaler > UI Scale Mode** to "Scale With Screen Size"
3. Reference Resolution: 1920x1080

#### In-Game UI Panel
1. Create UI **Text (TextMeshPro)** objects as children of Canvas:
   - **ScoreText**: Top-left
   - **SpeedText**: Top-center
   - **CoinsText**: Top-right

2. **Text Settings** (for each):
   - Font Size: 36
   - Color: White
   - Anchor: Top-Left/Center/Right
   - Position: (20, -20), (0, -20), (-20, -20)

#### Game Over Panel
1. **GameObject > UI > Panel** (add to Canvas, name: "GameOverPanel")
2. **Add Image component, set color to semi-transparent black**
3. Add children:
   - **Text**: "GAME OVER" (size: 60, centered)
   - **Text**: "Final Score: 0"
   - **Text**: "Coins: 0"
   - **Button**: "RESTART"
   - **Button**: "QUIT"

#### Pause Panel
1. Create similar panel named "PausePanel"
2. Add children:
   - **Text**: "PAUSED"
   - **Button**: "RESUME"
   - **Button**: "QUIT"

### 4.4 Configure UIManager
1. Select **UIManager** (or create empty GameObject and add UIManager component)
2. **Assign UI References**:
   - Score Text: ScoreText
   - Speed Text: SpeedText
   - Coins Text: CoinsText
   - Game Over Panel: GameOverPanel
   - Pause Panel: PausePanel
   - Restart Button: (Button under GameOverPanel)
   - Quit Button: (Button under GameOverPanel)
   - Resume Button: (Button under PausePanel)
   - Pause Quit Button: (Button under PausePanel)

---

## 5. Scene Hierarchy (Final)

```
Scene (GameScene)
├── Main Camera
├── Directional Light
├── Road (Plane with Mesh Collider)
├── PlayerCar (or spawned by GameManager)
├── GameManager (with GameManager script)
├── ObstacleSpawner (empty, spawns obstacles as children)
├── Canvas (UI)
│   ├── ScoreText
│   ├── SpeedText
│   ├── CoinsText
│   ├── GameOverPanel
│   │   ├── Text (Game Over)
│   │   ├── Text (Final Score)
│   │   ├── Text (Coins)
│   │   ├── RestartButton
│   │   └── QuitButton
│   └── PausePanel
│       ├── Text (Paused)
│       ├── ResumeButton
│       └── PauseQuitButton
└── (Obstacles spawn here as children of ObstacleSpawner)
```

---

## 6. Testing in Editor

1. **Play Mode**:
   - Press the Play button
   - Use **A/D** or **Left/Right Arrow** keys to move car left/right
   - Avoid obstacles
   - Press **Space** to pause/resume
   - Crash into an obstacle to trigger Game Over

2. **Check Console** for any errors

3. **Adjust Settings**:
   - If game is too hard, decrease Speed Increase Rate
   - If obstacles spawn too frequently, increase Spawn Rate
   - If car feels unresponsive, increase Move Speed

---

## 7. Mobile Deployment Setup

### Input Settings
- The game uses Input.GetKeyDown() for keyboard and Input.touchCount for mobile
- No additional setup needed—it auto-detects the input type

### Build Settings
1. **File > Build Settings**
2. **Platform**: Android or iOS (select appropriate)
3. **Scene In Build**: Add "GameScene"
4. **Player Settings**:
   - **Company Name**: Your Company
   - **Product Name**: Car Dodging Game
   - **Default Orientation**: Portrait
   - **Screen Width/Height**: 1080x1920 (recommended for mobile)

### Quality Settings
1. **Edit > Project Settings > Quality**
2. For mobile, reduce:
   - Shadow Distance
   - Shadow Resolution
   - Anti-aliasing: 2x or disabled
   - Texture Quality: Half or Quarter

---

## 8. Troubleshooting

| Issue | Solution |
|-------|----------|
| Car doesn't move | Check PlayerController is attached, Check Input.GetKeyDown() working |
| No obstacles spawn | Check ObstacleSpawner has prefabs assigned, Check Instantiate() is working |
| Collisions not detected | Verify CollisionHandler script is on obstacles, Check Box/Sphere Colliders are set to "Is Trigger: true" |
| UI text not showing | Check TextMeshPro assets are imported, Verify text color isn't black on black background |
| Game runs slow on mobile | Reduce obstacle count, Disable shadows, Reduce texture quality |
| Game doesn't compile | Check all scripts have proper namespaces, Check no syntax errors |

---

## 9. Next Steps (Optional Features)

See `OPTIONAL_FEATURES.md` for:
- Power-ups
- Enhanced coin system
- High-score leaderboard
- Sound effects
- Particle effects
- Different game modes
