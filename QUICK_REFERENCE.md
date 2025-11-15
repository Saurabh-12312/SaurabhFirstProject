# Quick Reference Card - 3D Car Dodging Game

## 🎮 In-Game Controls

| Action | Keyboard | Mobile |
|--------|----------|--------|
| Move Left | A / ← Arrow | Swipe Left |
| Move Right | D / → Arrow | Swipe Right |
| Pause/Resume | Space | Pause Button |
| Restart | (Game Over Screen) | (Game Over Screen) |

---

## 🔑 Key Classes & Methods

### PlayerController
```csharp
GetPosition()           // → Vector3 (current position)
GetCurrentLane()        // → int (0, 1, 2)
DisableMovement()       // void (stop input on game over)
MoveLane(int dir)       // void (internal, move -1 or +1)
```

### GameManager
```csharp
Instance                // static GameManager (singleton)
GetGameSpeed()          // → float (current speed)
GetScore()              // → int (current score)
GetCoinsCollected()     // → int (coin count)
IsGameOver()            // → bool
OnPlayerCollision()     // void (trigger game over)
AddCoins(int amount)    // void (add coins)
TogglePause()           // void (pause/resume)
RestartGame()           // void (reload scene)
QuitGame()              // void (exit app)
```

### ObstacleSpawner
```csharp
SetGameSpeed(float)     // void (update speed/spawn rate)
SpawnObstacle()         // void (create obstacle)
```

### UIManager
```csharp
UpdateScore(int)        // void
UpdateSpeed(int)        // void
UpdateCoins(int)        // void
ShowGameOverScreen(int) // void
SetPauseUI(bool)        // void
GetHighScore()          // → int
```

### CollisionHandler
```csharp
OnTriggerEnter(Collider) // void (collision detected)
```

---

## ⚙️ Default Settings

### PlayerController
```
Move Speed:             10
Lane Width:             2.5
Forward Speed:          15
Mobile Swipe Threshold: 50
```

### GameManager
```
Initial Game Speed:     15
Max Game Speed:         50
Speed Increase Rate:    0.5
Speed Increase Interval: 10 seconds
Score Multiplier:       10
```

### ObstacleSpawner
```
Spawn Rate:             1 second
Lane Width:             2.5
Number of Lanes:        3
Lane Start Z:           80
Destroy Distance Z:     -10
Max Obstacles:          20
```

---

## 📍 Scene Objects Checklist

### Essential GameObjects
- [ ] Main Camera (position: 0, 8, -15)
- [ ] Directional Light (rotation: 60, -30, 0)
- [ ] Road (Plane, scale: 4, 1, 100)
- [ ] PlayerCar (Capsule, with PlayerController)
- [ ] GameManager (with GameManager script)
- [ ] ObstacleSpawner (with ObstacleSpawner script)
- [ ] Canvas (with UIManager)

### Required Tags
- [ ] "Player" - assigned to PlayerCar

### Required Prefabs (in ObstacleSpawner)
- [ ] ObstacleCar.prefab
- [ ] ObstacleCone.prefab
- [ ] ObstacleBarrier.prefab

### UI Elements (in Canvas)
- [ ] ScoreText (TextMeshPro)
- [ ] SpeedText (TextMeshPro)
- [ ] CoinsText (TextMeshPro)
- [ ] GameOverPanel (with buttons)
- [ ] PausePanel (with buttons)

---

## 🎨 Material Colors (RGBA)

| Component | Color | RGB |
|-----------|-------|-----|
| Road | Dark Gray | 0.2, 0.2, 0.2, 1 |
| Player Car | Blue | 0, 0.5, 1, 1 |
| Obstacle Cars | Red | 0.8, 0.2, 0.2, 1 |
| Cones | Orange | 1, 0.5, 0, 1 |
| Barriers | Gray | 0.3, 0.3, 0.3, 1 |
| Coins | Gold | 1, 0.85, 0, 1 |

---

## 🔧 Rigidbody Configuration

### PlayerCar
```
Mass:                   2
Drag:                   0.5
Angular Drag:           0.5
Use Gravity:            ✓ True
Is Kinematic:           ✗ False
Collision Detection:    Continuous
Freeze Rotation:        X, Y, Z
```

### Obstacles
```
Mass:                   1
Drag:                   0
Angular Drag:           0.05
Use Gravity:            ✗ False
Is Kinematic:           ✗ False
Freeze Position:        X, Y
Freeze Rotation:        X, Y, Z
```

### Coins
```
Use Gravity:            ✗ False
Is Kinematic:           ✗ False
Freeze Position:        X, Y
```

---

## 🎯 Collider Configuration

### PlayerCar Collider
```
Type:                   Capsule
Is Trigger:             ✗ False
```

### Obstacle Colliders
```
Type:                   Box/Capsule/Sphere
Is Trigger:             ✓ True
```

### Coin Collider
```
Type:                   Sphere
Is Trigger:             ✓ True
Radius:                 0.25
```

---

## 🚀 Physics Calculations

### Spawn Rate Calculation
```
currentSpawnRate = max(0.3, spawnRate - (speed - 15) * 0.02)
Example: At speed 30, spawn rate = 1 - (30-15)*0.02 = 0.7 seconds
```

### Score Calculation
```
score = floor(distance * scoreMultiplier)
Example: At distance 500 with multiplier 10 = 5000 points
```

### Speed Increase
```
Every 10 seconds (or speedIncreaseInterval):
  newSpeed = min(currentSpeed + 0.5, maxSpeed)
  Example: 15 → 15.5 → 16 → 16.5... up to 50
```

---

## 📊 Game Progression Timeline

| Time | Speed | Spawn Rate | Difficulty |
|------|-------|------------|------------|
| 0s | 15 | 1.0s | Easy |
| 10s | 15.5 | 0.98s | Easy |
| 30s | 16.5 | 0.93s | Medium |
| 60s | 18 | 0.84s | Medium |
| 120s | 21 | 0.68s | Hard |
| 180s | 24 | 0.52s | Very Hard |
| 300s+ | 50 | 0.3s | Extreme |

---

## 🔍 Debug Commands (Optional)

Add to Update() in GameManager:
```csharp
if (Input.GetKeyDown(KeyCode.F1)) IncreaseSpeed();
if (Input.GetKeyDown(KeyCode.F2)) AddCoins(50);
if (Input.GetKeyDown(KeyCode.F3)) Debug.Log($"Score: {score}");
if (Input.GetKeyDown(KeyCode.F4)) OnPlayerCollision();
```

---

## 📱 Mobile Build Settings

### Android
```
Min API:                21 (Android 5.0)
Target API:             33+
Orientation:            Portrait
Screen Resolution:      1080 x 1920
Frame Rate:             60 FPS
```

### iOS
```
Min iOS Version:        12.0
Orientation:            Portrait
Screen Resolution:      1080 x 1920
Frame Rate:             60 FPS
```

---

## 💾 PlayerPrefs Keys

```
"HighScore"             // int - Best score achieved
"Leaderboard"           // string - JSON leaderboard data (optional)
```

---

## 🎬 Scene Load/Save

### Load Scene
```csharp
SceneManager.LoadScene("GameScene");
SceneManager.LoadScene(SceneManager.GetActiveScene().name);  // Reload
```

### Check Scene
```csharp
string sceneName = SceneManager.GetActiveScene().name;
```

---

## ⏱️ Frame Rate Reference

```
Target FPS:             60
Frame Time:             16.67ms
Fixed Timestep:         0.02s (50 FPS)
```

---

## 🆘 Common Error Messages

| Error | Cause | Fix |
|-------|-------|-----|
| `NullReferenceException` | Script not found | Attach script to GameObject |
| `Collider not detecting` | Is Trigger not set | Check "Is Trigger" checkbox |
| `Player not moving` | PlayerController missing | Attach to PlayerCar |
| `No obstacles spawn` | Prefabs not assigned | Assign in ObstacleSpawner array |
| `UI not showing` | TextMeshPro not imported | Window → TextMeshPro → Import |

---

## 📋 Development Workflow

1. **Setup** (15 min)
   - Create project
   - Import scripts
   - Create basic scene

2. **Create Prefabs** (30 min)
   - Player car
   - 3 obstacle types
   - Coin prefab

3. **Configure** (15 min)
   - Assign scripts
   - Set materials
   - Configure UI

4. **Test** (10 min)
   - Play mode
   - Check collisions
   - Test controls

5. **Deploy** (varies)
   - Build settings
   - Create APK/IPA
   - Test on device

---

## 📚 File References

| File | Purpose |
|------|---------|
| README.md | Main overview |
| SETUP_GUIDE.md | Detailed setup steps |
| SCENE_HIERARCHY.md | Complete scene structure |
| PREFAB_CONFIG.json | Prefab specifications |
| PROJECT_OVERVIEW.md | Game mechanics reference |
| OPTIONAL_FEATURES.md | Advanced features |

---

## 🎓 Quick Tips

1. **Use Prefabs**: Save GameObjects as prefabs to reuse
2. **Test Early**: Play frequently to catch issues
3. **Use Tags**: Organize GameObjects with tags
4. **Debug.Log**: Add logging to understand flow
5. **Optimize**: Profile before optimizing
6. **Version Control**: Commit regularly with Git
7. **Mobile First**: Test on mobile early

---

## ✅ Pre-Launch Checklist

- [ ] All scripts compile without errors
- [ ] GameManager in scene
- [ ] PlayerCar spawns correctly
- [ ] Obstacles spawn and move
- [ ] Collisions work
- [ ] UI displays score/speed/coins
- [ ] Pause works (Space key)
- [ ] Game over screen displays
- [ ] Restart button works
- [ ] No console errors
- [ ] Target frame rate achieved
- [ ] Mobile controls tested

---

**Quick Start**: See README.md for 5-minute setup!

Last Updated: November 2025
