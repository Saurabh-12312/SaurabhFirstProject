# Optional Features - Implementation Guide

## Table of Contents
1. Coin Pickup System
2. Power-Ups System
3. High-Score Leaderboard
4. Sound Effects Manager
5. Particle Effects
6. Different Game Modes

---

## 1. Coin Pickup System (Already Partially Implemented)

### CollisionHandler.cs - Coin Logic
The basic coin system is already in place. To enhance it:

### CoinSpawner.cs
```csharp
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float spawnDistance = 50f;
    [SerializeField] private int numberOfLanes = 3;
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private float laneStartZ = 80f;
    
    private float timeSinceLastSpawn = 0f;
    
    private void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;
        
        if (timeSinceLastSpawn >= spawnRate)
        {
            SpawnCoin();
            timeSinceLastSpawn = 0f;
        }
    }
    
    private void SpawnCoin()
    {
        if (coinPrefab == null) return;
        
        int randomLane = Random.Range(0, numberOfLanes);
        float laneX = (randomLane - 1) * laneWidth;
        
        Vector3 spawnPosition = new Vector3(laneX, 1f, laneStartZ);
        GameObject coin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        coin.transform.parent = transform;
    }
}
```

### Implementation Steps:
1. Create `CoinSpawner.cs` and add to a new GameObject called "CoinSpawner"
2. Assign Coin prefab to the spawner
3. Adjust spawn rate to balance coin frequency

---

## 2. Power-Ups System

### PowerUpBase.cs
```csharp
using UnityEngine;

public abstract class PowerUpBase : MonoBehaviour
{
    [SerializeField] protected float duration = 5f;
    
    public abstract void Apply(PlayerController player);
    public abstract void Remove(PlayerController player);
}
```

### ShieldPowerUp.cs (Example)
```csharp
using UnityEngine;

public class ShieldPowerUp : PowerUpBase
{
    private PlayerController player;
    private float timeRemaining;
    private bool isActive = false;
    
    private void Update()
    {
        if (!isActive) return;
        
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            Remove(player);
        }
    }
    
    public override void Apply(PlayerController player)
    {
        this.player = player;
        isActive = true;
        timeRemaining = duration;
        
        // Visual feedback: change car color or add shield effect
        Debug.Log("Shield activated for " + duration + " seconds");
    }
    
    public override void Remove(PlayerController player)
    {
        isActive = false;
        Debug.Log("Shield deactivated");
    }
}
```

### SpeedBoostPowerUp.cs
```csharp
using UnityEngine;

public class SpeedBoostPowerUp : PowerUpBase
{
    [SerializeField] private float speedMultiplier = 1.5f;
    
    public override void Apply(PlayerController player)
    {
        // Temporarily increase game speed
        GameManager.Instance.TemporarySpeedBoost(speedMultiplier, duration);
    }
    
    public override void Remove(PlayerController player)
    {
        GameManager.Instance.ResetSpeed();
    }
}
```

### Add to CollisionHandler.cs
```csharp
private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        if (isObstacle && !hasCollided)
        {
            hasCollided = true;
            GameManager.Instance.OnPlayerCollision();
        }
        else if (isCoin)
        {
            GameManager.Instance.AddCoins(coinValue);
            Destroy(gameObject);
        }
        else if (isPowerUp)
        {
            PowerUpBase powerUp = GetComponent<PowerUpBase>();
            if (powerUp != null)
            {
                powerUp.Apply(other.GetComponent<PlayerController>());
                Destroy(gameObject);
            }
        }
    }
}
```

---

## 3. High-Score Leaderboard

### LeaderboardManager.cs
```csharp
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public System.DateTime timestamp;
}

public class LeaderboardManager : MonoBehaviour
{
    private const string LEADERBOARD_KEY = "Leaderboard";
    private const int MAX_ENTRIES = 10;
    
    private List<ScoreEntry> leaderboard = new List<ScoreEntry>();
    
    private void Start()
    {
        LoadLeaderboard();
    }
    
    public void AddScore(string playerName, int score)
    {
        ScoreEntry entry = new ScoreEntry
        {
            playerName = playerName,
            score = score,
            timestamp = System.DateTime.Now
        };
        
        leaderboard.Add(entry);
        leaderboard.Sort((a, b) => b.score.CompareTo(a.score));
        
        if (leaderboard.Count > MAX_ENTRIES)
        {
            leaderboard.RemoveAt(leaderboard.Count - 1);
        }
        
        SaveLeaderboard();
    }
    
    private void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(new LeaderboardData { entries = leaderboard });
        PlayerPrefs.SetString(LEADERBOARD_KEY, json);
        PlayerPrefs.Save();
    }
    
    private void LoadLeaderboard()
    {
        if (PlayerPrefs.HasKey(LEADERBOARD_KEY))
        {
            string json = PlayerPrefs.GetString(LEADERBOARD_KEY);
            LeaderboardData data = JsonUtility.FromJson<LeaderboardData>(json);
            leaderboard = data.entries;
        }
    }
    
    public List<ScoreEntry> GetLeaderboard()
    {
        return leaderboard;
    }
    
    [System.Serializable]
    private class LeaderboardData
    {
        public List<ScoreEntry> entries = new List<ScoreEntry>();
    }
}
```

### Update UIManager.cs
```csharp
public void ShowLeaderboard()
{
    LeaderboardManager leaderboard = FindObjectOfType<LeaderboardManager>();
    List<ScoreEntry> entries = leaderboard.GetLeaderboard();
    
    string leaderboardText = "HIGH SCORES\n";
    for (int i = 0; i < entries.Count; i++)
    {
        leaderboardText += (i + 1) + ". " + entries[i].playerName + 
                          " - " + entries[i].score + "\n";
    }
    
    // Display in UI
}
```

---

## 4. Sound Effects Manager

### AudioManager.cs
```csharp
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip crashSound;
    [SerializeField] private AudioClip powerUpSound;
    [SerializeField] private AudioClip backgroundMusic;
    
    private AudioSource musicSource;
    private AudioSource sfxSource;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Start()
    {
        // Create audio sources
        musicSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        
        // Configure music source
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.volume = 0.5f;
        musicSource.Play();
    }
    
    public void PlayCoinSound()
    {
        sfxSource.PlayOneShot(coinSound, 0.7f);
    }
    
    public void PlayCrashSound()
    {
        sfxSource.PlayOneShot(crashSound, 1f);
    }
    
    public void PlayPowerUpSound()
    {
        sfxSource.PlayOneShot(powerUpSound, 0.8f);
    }
}
```

### Update CollisionHandler.cs
```csharp
private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        if (isObstacle && !hasCollided)
        {
            hasCollided = true;
            AudioManager.Instance.PlayCrashSound();
            GameManager.Instance.OnPlayerCollision();
        }
        else if (isCoin)
        {
            AudioManager.Instance.PlayCoinSound();
            GameManager.Instance.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }
}
```

---

## 5. Particle Effects

### Create Collision Particle Effect
```csharp
using UnityEngine;

public class ParticleEffectManager : MonoBehaviour
{
    [SerializeField] private GameObject collisionParticlePrefab;
    [SerializeField] private GameObject coinParticlePrefab;
    
    public void PlayCollisionEffect(Vector3 position)
    {
        if (collisionParticlePrefab != null)
        {
            Instantiate(collisionParticlePrefab, position, Quaternion.identity);
        }
    }
    
    public void PlayCoinEffect(Vector3 position)
    {
        if (coinParticlePrefab != null)
        {
            Instantiate(coinParticlePrefab, position, Quaternion.identity);
        }
    }
}
```

### Creating Particle Systems in Unity Editor:
1. **GameObject > Effects > Particle System**
2. Adjust:
   - Duration: 1-2 seconds
   - Start Speed: 5-10
   - Start Size: 0.5-1
   - Start Color: Yellow (coins) or Red (collision)
   - Emission Rate: 50-100
3. Save as prefab

---

## 6. Different Game Modes

### GameMode.cs
```csharp
using UnityEngine;

public enum GameModeType
{
    Endless,        // Current mode - no end
    TimedMode,      // Survive for X seconds
    TargetScore,    // Reach target score
    LimitedLives    // 3 strikes and game over
}

public class GameModeManager : MonoBehaviour
{
    [SerializeField] private GameModeType currentMode = GameModeType.Endless;
    [SerializeField] private float timedModeSeconds = 60f;
    [SerializeField] private int targetScore = 5000;
    [SerializeField] private int limitedLives = 3;
    
    private float timeRemaining;
    private int livesRemaining;
    
    private void Start()
    {
        switch (currentMode)
        {
            case GameModeType.TimedMode:
                timeRemaining = timedModeSeconds;
                break;
            case GameModeType.LimitedLives:
                livesRemaining = limitedLives;
                break;
        }
    }
    
    private void Update()
    {
        if (currentMode == GameModeType.TimedMode)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0)
            {
                GameManager.Instance.OnModeComplete();
            }
        }
    }
    
    public void OnCollisionInLimitedLivesMode()
    {
        livesRemaining--;
        if (livesRemaining <= 0)
        {
            GameManager.Instance.OnPlayerCollision();
        }
    }
    
    public float GetTimeRemaining()
    {
        return timeRemaining;
    }
    
    public int GetLivesRemaining()
    {
        return livesRemaining;
    }
}
```

---

## Implementation Checklist

- [ ] Coin Spawner Setup
- [ ] Power-Up System Created
- [ ] Audio Manager Setup
- [ ] Particle Effects Added
- [ ] Leaderboard System Implemented
- [ ] Game Modes Configured
- [ ] UI Updated for New Features
- [ ] Mobile Testing Complete
- [ ] Performance Optimized

---

## Performance Tips

1. **Object Pooling**: Reuse coin/obstacle objects instead of destroying them
2. **LOD (Level of Detail)**: Use simpler models for distant objects
3. **Batching**: Combine static meshes to reduce draw calls
4. **Occlusion Culling**: Hide objects outside camera view
5. **Async Loading**: Load scenes asynchronously

---

## Monetization Options (Optional)

1. **Rewarded Ads**: Show ads for free coins
2. **In-App Purchases**: Cosmetic items (car skins, trails)
3. **Premium Mode**: Remove ads subscription
4. **Battle Pass**: Seasonal rewards system

**Note**: Integrate with Unity Ads or AdMob for monetization.
