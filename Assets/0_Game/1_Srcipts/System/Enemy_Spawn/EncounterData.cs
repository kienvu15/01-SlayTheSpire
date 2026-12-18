using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum EncounterType
{
    Normal,
    Elite,
    Boss
}

public enum SpawnPickMode
{
    Fixed,          // chỉ định 1 enemy
    RandomFromPool  // random trong list
}

[Serializable]
public class EnemySpawnData
{
    public SpawnPickMode pickMode = SpawnPickMode.Fixed;

    [Tooltip("Dùng khi pickMode = Fixed")]
    public EnemyData enemyData;

    [Tooltip("Dùng khi pickMode = RandomFromPool")]
    public List<EnemyData> pool = new();

    [Min(0)]
    public int slotIndex;

    /// <summary>Gọi 1 lần khi bắt đầu wave/encounter để chốt enemy cho slot này.</summary>
    public EnemyData Resolve()
    {
        if (pickMode == SpawnPickMode.Fixed)
            return enemyData;

        if (pool == null || pool.Count == 0)
        {
            Debug.LogWarning("EnemySpawnData: pool rỗng, fallback sang enemyData.");
            return enemyData;
        }

        return pool[Random.Range(0, pool.Count)];
    }
}

[Serializable]
public class WaveData
{
    public bool shuffleSlots;
    public List<EnemySpawnData> enemies = new();
}

[CreateAssetMenu(fileName = "Encounter", menuName = "Enemy/Encounter")]
public class EncounterData : ScriptableObject
{
    [Header("Information")]
    public string encounterName;

    [Header("Encounter Type")]
    public EncounterType encounterType;

    [Header("Spawn Chance")]
    [Min(0)] public float chance = 25f;

    [Header("Waves")]
    public WaveData[] waves;
}