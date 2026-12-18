using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public MapEncounterDatabase encounterDatabase;
    public EnemySystem enemySystem;

    [Header("Base Prefab")]
    public GameObject baseEnemyPrefab;

    private EncounterData currentEncounter;
    public int currentWaveIndex;

    public EncounterData CurrentEncounter => currentEncounter;

    private void Start()
    {
        if (enemySystem != null)
            enemySystem.spawner = this;

        int battleCount = MapUIManager.Instance != null
            ? MapUIManager.Instance.battleRoomCount
            : 1;

        StartNewEncounter(battleCount);
    }
    public EnemyView SpawnEnemyAt(EnemyData data, Spot slot)
    {
        if (data == null || slot == null || slot.isOccupied) return null;
        GameObject enemyGO = Instantiate(baseEnemyPrefab, slot.transform);
        EnemyView enemy = enemyGO.GetComponent<EnemyView>();
        if (enemy == null)
        {
            Debug.LogError("[EnemySpawner] Missing EnemyView!");
            Destroy(enemyGO);
            return null;
        }

        enemy.Initialize(data);

        RectTransform enemyRect = enemyGO.GetComponent<RectTransform>();
        if (enemyRect != null)
        {
            enemyRect.localPosition = Vector3.zero;
            enemyRect.anchoredPosition = Vector2.zero;
        }

        EnemyDropZone dropZone = enemyGO.GetComponentInChildren<EnemyDropZone>();
        if (dropZone != null)
        {
            dropZone.deck = UIManager.Instance.deck;
            dropZone.discard = UIManager.Instance.discardScript;
        }

        slot.occupant = enemy;
        slot.isOccupied = true;
        enemy.currentSlot = slot;
        return enemy;
    }
    public void SpawnWave(int waveIndex)
    {
        if (currentEncounter == null ||
            currentEncounter.waves == null ||
            waveIndex < 0 ||
            waveIndex >= currentEncounter.waves.Length)
            return;

        WaveData wave = currentEncounter.waves[waveIndex];

        if (wave == null || wave.enemies == null)
            return;

        Spot[] slots = SlotManager.Instance.GetAllSlots();

        // 1. Chốt enemy + gom slot hợp lệ
        var datas = new List<EnemyData>();
        var slotIndices = new List<int>();

        foreach (EnemySpawnData spawnData in wave.enemies)
        {
            if (spawnData == null) continue;

            int index = spawnData.slotIndex;
            if (index < 0 || index >= slots.Length) continue;

            EnemyData data = spawnData.Resolve();
            if (data == null) continue;

            datas.Add(data);
            slotIndices.Add(index);
        }

        // 2. Đổi chỗ random (Fisher-Yates) nếu bật
        if (wave.shuffleSlots && slotIndices.Count > 1)
        {
            for (int i = slotIndices.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (slotIndices[i], slotIndices[j]) = (slotIndices[j], slotIndices[i]);
            }
        }

        // 3. Spawn
        for (int i = 0; i < datas.Count; i++)
            SpawnEnemyAt(datas[i], slots[slotIndices[i]]);

        enemySystem.RefreshEnemies();
    }

    public void NextWave()
    {
        Debug.Log("Chacek next wave");
        if (currentEncounter == null)
            return;
        currentWaveIndex++;
        if (currentWaveIndex >= currentEncounter.waves.Length)
        {
            EndBattle();
            Debug.Log("[EnemySpawner] All waves cleared!");
            return;
        }
        SpawnWave(currentWaveIndex);
    }

    private bool battleEnded;
    private void EndBattle()
    {
        if (battleEnded)
            return;
        battleEnded = true;

        if (RelicManager.Instance != null)
            RelicManager.Instance.ApplyOnBattleEnd();

        GameStage.Instance.SetStage(GamePhase.Victory);
        GameStage.Instance.ui_Phase = UIPhase.AfterBattle;
    }

    public void StartNewEncounter(int battleCount)
    {
        currentEncounter = encounterDatabase.GetEncounter(battleCount);
        currentWaveIndex = 0;
        battleEnded = false;

        if (currentEncounter == null)
            Debug.LogWarning($"[EnemySpawner] No encounter for battleCount {battleCount}");
    }

}
