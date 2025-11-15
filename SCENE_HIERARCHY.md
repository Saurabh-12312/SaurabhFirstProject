# Scene Hierarchy & Component Configuration Guide

## Complete Scene Structure (GameScene)

```
GameScene
├── Main Camera
│   ├── Camera (Main)
│   ├── Position: (0, 8, -15)
│   ├── Rotation: (25, 0, 0)
│   └── Field of View: 60
│
├── Directional Light
│   ├── Position: (0, 10, 0)
│   ├── Rotation: (60, -30, 0)
│   ├── Intensity: 1.2
│   └── Shadow Settings: Hard Shadows
│
├── Road
│   ├── Mesh: Plane
│   ├── Position: (0, 0, 0)
│   ├── Scale: (4, 1, 100)
│   ├── Components:
│   │   ├── Mesh Filter (Plane)
│   │   ├── Mesh Renderer (RoadMaterial)
│   │   └── Mesh Collider (NOT Trigger)
│   └── Material: Dark Gray (0.2, 0.2, 0.2, 1)
│
├── PlayerCar
│   ├── Mesh: Capsule
│   ├── Position: (0, 0.5, 0)
│   ├── Scale: (1, 0.8, 2)
│   ├── Tag: "Player"
│   ├── Components:
│   │   ├── Capsule Collider
│   │   │   ├── Is Trigger: FALSE
│   │   │   └── Center: (0, 0, 0)
│   │   ├── Rigidbody
│   │   │   ├── Mass: 2
│   │   │   ├── Drag: 0.5
│   │   │   ├── Angular Drag: 0.5
│   │   │   ├── Use Gravity: TRUE
│   │   │   ├── Is Kinematic: FALSE
│   │   │   ├── Collision Detection: Continuous
│   │   │   └── Freeze Rotation: X, Y, Z
│   │   └── PlayerController Script
│   │       ├── Move Speed: 10
│   │       ├── Lane Width: 2.5
│   │       ├── Forward Speed: 15
│   │       └── Mobile Swipe Threshold: 50
│   └── Material: Blue (0, 0.5, 1, 1)
│
├── GameManager
│   ├── Position: (0, 0, 0)
│   ├── Scale: (1, 1, 1)
│   └── Components:
│       └── GameManager Script
│           ├── Initial Game Speed: 15
│           ├── Max Game Speed: 50
│           ├── Speed Increase Rate: 0.5
│           ├── Speed Increase Interval: 10
│           └── Score Multiplier: 10
│
├── ObstacleSpawner
│   ├── Position: (0, 0, 0)
│   ├── Scale: (1, 1, 1)
│   └── Components:
│       └── ObstacleSpawner Script
│           ├── Spawn Rate: 1
│           ├── Spawn Distance: 50
│           ├── Max Obstacles: 20
│           ├── Lane Width: 2.5
│           ├── Number of Lanes: 3
│           ├── Lane Start Z: 80
│           ├── Destroy Distance Z: -10
│           └── Obstacle Prefabs (Array Size: 3)
│               ├── [0] ObstacleCar.prefab
│               ├── [1] ObstacleCone.prefab
│               └── [2] ObstacleBarrier.prefab
│   │
│   └── [Spawned Objects] (Children created at runtime)
│       ├── ObstacleCar (Clone)
│       ├── ObstacleCone (Clone)
│       └── ObstacleBarrier (Clone)
│       └── ... (more as game progresses)
│
├── UIManager
│   ├── Position: (0, 0, 0)
│   └── Components:
│       └── UIManager Script
│           ├── Score Text: ScoreText UI
│           ├── Speed Text: SpeedText UI
│           ├── Coins Text: CoinsText UI
│           ├── Game Over Panel: GameOverPanel
│           ├── Final Score Text: FinalScoreText
│           ├── Final Coins Text: FinalCoinsText
│           ├── Restart Button: RestartButton
│           ├── Quit Button: QuitButton
│           ├── Pause Panel: PausePanel
│           ├── Resume Button: ResumeButton
│           └── Pause Quit Button: PauseQuitButton
│
└── Canvas
    ├── Position: (0, 0, 0)
    ├── Canvas Scaler
    │   ├── UI Scale Mode: Scale With Screen Size
    │   ├── Reference Resolution: (1920, 1080)
    │   └── Screen Match Mode: Match Width Or Height
    │
    ├── ScoreText (TextMeshProUGUI)
    │   ├── Text: "Score: 0"
    │   ├── Font Size: 36
    │   ├── Color: White
    │   ├── Alignment: Top-Left
    │   ├── Rect Transform
    │   │   ├── Position: (20, -20, 0)
    │   │   ├── Anchor Preset: Top-Left
    │   │   └── Size: (300, 100)
    │   └── Layout Group: None
    │
    ├── SpeedText (TextMeshProUGUI)
    │   ├── Text: "Speed: 0 km/h"
    │   ├── Font Size: 36
    │   ├── Color: White
    │   ├── Alignment: Top-Center
    │   ├── Rect Transform
    │   │   ├── Position: (0, -20, 0)
    │   │   ├── Anchor Preset: Top-Center
    │   │   └── Size: (300, 100)
    │   └── Layout Group: None
    │
    ├── CoinsText (TextMeshProUGUI)
    │   ├── Text: "Coins: 0"
    │   ├── Font Size: 36
    │   ├── Color: White
    │   ├── Alignment: Top-Right
    │   ├── Rect Transform
    │   │   ├── Position: (-20, -20, 0)
    │   │   ├── Anchor Preset: Top-Right
    │   │   └── Size: (300, 100)
    │   └── Layout Group: None
    │
    ├── GameOverPanel (Image + LayoutGroup)
    │   ├── Color: Black (0, 0, 0, 0.8) - Semi-transparent
    │   ├── Image Component: Color set to semi-transparent black
    │   ├── Rect Transform
    │   │   ├── Anchor Preset: Stretch
    │   │   ├── Size: (0, 0) - Stretch to fill
    │   │   └── Position: (0, 0, 0)
    │   ├── Raycast Target: TRUE
    │   ├── Layout Group: Vertical Layout Group (optional)
    │   │   ├── Alignment: Middle Center
    │   │   ├── Child Force Expand: Width & Height
    │   │   └── Spacing: 20
    │   │
    │   ├── GameOverText (TextMeshProUGUI - Child)
    │   │   ├── Text: "GAME OVER"
    │   │   ├── Font Size: 60
    │   │   ├── Color: Red (1, 0, 0, 1)
    │   │   ├── Alignment: Center
    │   │   ├── Rect Transform
    │   │   │   ├── Preferred Height: 100
    │   │   │   └── Layout Element: Height 100 (preferred)
    │   │   └── Effect: Outline (optional)
    │   │
    │   ├── FinalScoreText (TextMeshProUGUI - Child)
    │   │   ├── Text: "Final Score: 0"
    │   │   ├── Font Size: 40
    │   │   ├── Color: White
    │   │   ├── Alignment: Center
    │   │   ├── Rect Transform
    │   │   │   └── Preferred Height: 60
    │   │   └── Layout Element: Height 60 (preferred)
    │   │
    │   ├── FinalCoinsText (TextMeshProUGUI - Child)
    │   │   ├── Text: "Coins Collected: 0"
    │   │   ├── Font Size: 40
    │   │   ├── Color: Gold (1, 0.85, 0, 1)
    │   │   ├── Alignment: Center
    │   │   ├── Rect Transform
    │   │   │   └── Preferred Height: 60
    │   │   └── Layout Element: Height 60 (preferred)
    │   │
    │   ├── RestartButton (Button - Child)
    │   │   ├── Text: "RESTART"
    │   │   ├── Colors: Normal (0.8, 0.8, 0.8), Highlighted (1, 1, 1)
    │   │   ├── Rect Transform
    │   │   │   ├── Size: (200, 80)
    │   │   │   └── Preferred Height: 80
    │   │   ├── Button Component
    │   │   │   └── On Click: GameManager.RestartGame()
    │   │   ├── Image Component
    │   │   │   └── Color: Green (0, 0.8, 0, 1)
    │   │   └── Layout Element: Height 80 (preferred)
    │   │
    │   └── QuitButton (Button - Child)
    │       ├── Text: "QUIT"
    │       ├── Colors: Normal (0.8, 0.8, 0.8), Highlighted (1, 1, 1)
    │       ├── Rect Transform
    │       │   ├── Size: (200, 80)
    │       │   └── Preferred Height: 80
    │       ├── Button Component
    │       │   └── On Click: GameManager.QuitGame()
    │       ├── Image Component
    │       │   └── Color: Red (0.8, 0, 0, 1)
    │       └── Layout Element: Height 80 (preferred)
    │
    └── PausePanel (Image + LayoutGroup)
        ├── Color: Black (0, 0, 0, 0.8) - Semi-transparent
        ├── Active: FALSE (Hidden until pause)
        ├── Rect Transform
        │   ├── Anchor Preset: Stretch
        │   └── Size: (0, 0) - Stretch to fill
        ├── Layout Group: Vertical Layout Group
        │   ├── Alignment: Middle Center
        │   └── Spacing: 20
        │
        ├── PauseText (TextMeshProUGUI - Child)
        │   ├── Text: "PAUSED"
        │   ├── Font Size: 60
        │   ├── Color: White
        │   ├── Alignment: Center
        │   └── Layout Element: Height 100 (preferred)
        │
        ├── ResumeButton (Button - Child)
        │   ├── Text: "RESUME (Space)"
        │   ├── Colors: Normal (0.8, 0.8, 0.8), Highlighted (1, 1, 1)
        │   ├── Rect Transform
        │   │   └── Size: (200, 80)
        │   ├── Button Component
        │   │   └── On Click: GameManager.TogglePause()
        │   ├── Image Component
        │   │   └── Color: Green (0, 0.8, 0, 1)
        │   └── Layout Element: Height 80 (preferred)
        │
        └── PauseQuitButton (Button - Child)
            ├── Text: "QUIT"
            ├── Colors: Normal (0.8, 0.8, 0.8), Highlighted (1, 1, 1)
            ├── Rect Transform
            │   └── Size: (200, 80)
            ├── Button Component
            │   └── On Click: GameManager.QuitGame()
            ├── Image Component
            │   └── Color: Red (0.8, 0, 0, 1)
            └── Layout Element: Height 80 (preferred)
```

---

## Prefab Configuration Details

### ObstacleCar.prefab
**Hierarchy:**
```
ObstacleCar
├── Mesh: Cube
├── Position: Variable (spawned by ObstacleSpawner)
├── Scale: (0.9, 0.7, 1.8)
├── Rotation: (0, 0, 0)
│
├── Mesh Filter (Cube)
├── Mesh Renderer (ObstacleCarMaterial - Red)
│
├── Rigidbody
│   ├── Mass: 1
│   ├── Drag: 0
│   ├── Angular Drag: 0.05
│   ├── Use Gravity: FALSE
│   ├── Is Kinematic: FALSE
│   ├── Collision Detection: Discrete
│   ├── Freeze Rotation: X, Y, Z
│   └── Freeze Position: X, Y
│
├── Box Collider
│   ├── Center: (0, 0, 0)
│   ├── Size: (1, 1, 1)
│   └── Is Trigger: TRUE
│
└── CollisionHandler
    ├── Is Obstacle: TRUE
    ├── Is Coin: FALSE
    ├── Is PowerUp: FALSE
    └── Coin Value: 0
```

### ObstacleCone.prefab
```
ObstacleCone
├── Mesh: Cylinder (scaled to cone shape)
├── Position: Variable
├── Scale: (0.4, 0.8, 0.4)
│
├── Mesh Filter (Cylinder)
├── Mesh Renderer (ConeMaterial - Orange)
│
├── Rigidbody (same as car)
├── Capsule Collider
│   ├── Radius: 0.3
│   ├── Height: 2
│   ├── Center: (0, 0, 0)
│   └── Is Trigger: TRUE
│
└── CollisionHandler (same as car)
```

### Coin.prefab
```
Coin
├── Mesh: Sphere
├── Position: Variable
├── Scale: (0.5, 0.5, 0.5)
│
├── Mesh Filter (Sphere)
├── Mesh Renderer (CoinMaterial - Gold)
│
├── Rigidbody
│   ├── Use Gravity: FALSE
│   ├── Is Kinematic: FALSE
│   └── Freeze Position: X, Y
│
├── Sphere Collider
│   ├── Radius: 0.25
│   ├── Center: (0, 0, 0)
│   └── Is Trigger: TRUE
│
└── CollisionHandler
    ├── Is Obstacle: FALSE
    ├── Is Coin: TRUE
    ├── Is PowerUp: FALSE
    └── Coin Value: 10
```

---

## Key Components Summary

### Essential for Gameplay:
1. **PlayerCar** - Must have PlayerController script and Rigidbody
2. **GameManager** - Must have GameManager script (singleton)
3. **ObstacleSpawner** - Must have ObstacleSpawner script and prefabs assigned
4. **Obstacles** - Must have CollisionHandler script and Is Trigger enabled
5. **Camera** - Must be positioned to see the road and player car

### Essential for UI:
1. **Canvas** - Must have CanvasScaler component
2. **TextMeshPro** - For score, speed, coins display
3. **Panels** - For game over and pause screens
4. **Buttons** - Must have Button component and event listeners

---

## Debugging Checklist

- [ ] All scripts assigned to correct GameObjects
- [ ] All prefabs have colliders set correctly (Trigger for obstacles)
- [ ] Player tag is set on PlayerCar
- [ ] Camera positioned to see gameplay
- [ ] Light is not too dark or bright
- [ ] Road collider is NOT set as trigger
- [ ] Rigidbodies configured correctly (mass, drag, constraints)
- [ ] UI is visible and readable
- [ ] Game Over panel hidden by default (Active: FALSE)
- [ ] Pause panel hidden by default (Active: FALSE)

---

## Performance Optimization Tips

1. **Object Pooling**: Instead of destroying obstacles, disable them
2. **LOD**: Use lower poly models for distant objects
3. **Batching**: Combine static meshes where possible
4. **Frustum Culling**: Disable renderers outside camera view
5. **Physics Optimization**: Use Is Kinematic where possible

---

## Mobile-Specific Configuration

For Android/iOS builds:
- **Screen orientation**: Portrait (1080x1920 or 720x1280)
- **Quality settings**: Lower shadow distance, reduce texture quality
- **Input**: Touch detection enabled (automatic via Input.touchCount)
- **Performance**: Cap frame rate at 60 FPS for battery life

