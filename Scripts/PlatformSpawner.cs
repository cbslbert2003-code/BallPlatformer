using UnityEngine;
using System.Collections.Generic;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Platform Settings")]
    public GameObject platformPrefab;
    public int platformPoolSize = 15;
    public float platformLength = 5f;
    public float minGap = 0.8f;
    public float maxGap = 2.0f;
    public float horizontalRange = 2f;

    [Header("Dynamic Difficulty - Smooth")]
    public float difficultyIncreaseRate = 0.002f;
    public float maxGapMultiplier = 2.0f;
    public float minGapIncreaseRate = 0.001f;

    [Header("Power-Up Settings")]
    public GameObject powerUpPrefab;
    [Range(0f, 1f)] public float powerUpSpawnChance = 0.2f;

    [Header("Score Settings")]
    public GameObject scoreObjectPrefab;
    [Range(0f, 1f)] public float scoreSpawnChance = 0.4f;

    private List<GameObject> platformPool;
    private float spawnZ = 0f;
    private Transform player;
    private int nextPlatformIndex = 0;
    private float currentDifficulty = 1f;
    private float currentMinGap;
    private float debugTimer = 0f;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        platformPool = new List<GameObject>();
        
        currentMinGap = minGap;
        
        for (int i = 0; i < platformPoolSize; i++)
        {
            GameObject obj = Instantiate(platformPrefab, Vector3.zero, Quaternion.identity);
            obj.SetActive(false);
            platformPool.Add(obj);
        }

        SpawnFirstPlatform();
        
        for (int i = 0; i < 4; i++)
        {
            SpawnPlatform();
        }
        
        Debug.Log($"🏗️ PlatformSpawner initialized | Difficulty: {currentDifficulty:F2}");
    }

    private void SpawnFirstPlatform()
    {
        GameObject platform = platformPool[0];
        platform.transform.position = new Vector3(0f, 0f, 0f);
        platform.SetActive(true);
        spawnZ = platformLength;
        nextPlatformIndex = 1;
    }

    private void Update()
    {
        // CREȘTE DIFICULTATEA COMPLETĂ - FOARTE LENT ȘI GRADUAL
        currentDifficulty += difficultyIncreaseRate * Time.deltaTime;
        currentDifficulty = Mathf.Min(currentDifficulty, maxGapMultiplier);
        
        // CREȘTE ȘI GAP-UL MINIM - FOARTE LENT
        currentMinGap = minGap + (currentDifficulty * 0.2f);

        if (player.position.z > spawnZ - (platformPoolSize * platformLength * 0.5f))
        {
            SpawnPlatform();
        }
        
        // Debug dificultate (la fiecare 5 secunde)
        debugTimer += Time.deltaTime;
        if (debugTimer >= 5f)
        {
            BallController ball = FindFirstObjectByType<BallController>();
            if (ball != null)
            {
                // FOLOSEȘTE PROPRIETĂȚILE PUBLICE
                Debug.Log($"🎯 Dificultate: {currentDifficulty:F2} | Viteza: {ball.CurrentSpeed:F1} | Jump: {ball.CurrentJumpForce:F1} | Gap: {currentMinGap:F1}-{maxGap * currentDifficulty:F1}");
            }
            debugTimer = 0f;
        }
    }

    private void SpawnPlatform()
    {
        GameObject platform = platformPool[nextPlatformIndex];
        nextPlatformIndex = (nextPlatformIndex + 1) % platformPoolSize;

        float currentMaxGap = maxGap * currentDifficulty;
        float gap = Random.Range(currentMinGap, currentMaxGap);
        float xOffset = Random.Range(-horizontalRange, horizontalRange);

        Vector3 spawnPosition = new Vector3(xOffset, 0f, spawnZ);
        platform.transform.position = spawnPosition;
        platform.SetActive(true);

        spawnZ += platformLength + gap;

        TrySpawnPowerUp(platform);
        TrySpawnScoreObject(platform);
    }

    private void TrySpawnPowerUp(GameObject platform)
    {
        if (powerUpPrefab == null) return;

        if (Random.value < powerUpSpawnChance)
        {
            Vector3 powerUpPosition = platform.transform.position + Vector3.up * 1.5f;
            
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.SpawnFromPool("PowerUp", powerUpPosition, Quaternion.identity);
            }
            else
            {
                Instantiate(powerUpPrefab, powerUpPosition, Quaternion.identity);
            }
        }
    }

    private void TrySpawnScoreObject(GameObject platform)
    {
        if (scoreObjectPrefab == null) return;

        if (Random.value < scoreSpawnChance)
        {
            Vector3 scorePosition = platform.transform.position + new Vector3(
                Random.Range(-1.5f, 1.5f), 
                1f, 
                Random.Range(-1f, 1f)
            );
            
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.SpawnFromPool("Score", scorePosition, Quaternion.identity);
            }
            else
            {
                Instantiate(scoreObjectPrefab, scorePosition, Quaternion.identity);
            }
        }
    }
    
    // Funcție pentru a obține dificultatea curentă
    public float GetCurrentDifficulty()
    {
        return currentDifficulty;
    }
}