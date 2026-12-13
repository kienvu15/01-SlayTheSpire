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

        foreach (EnemySpawnData spawnData in wave.enemies)
        {
            if (spawnData == null || spawnData.enemyData == null)
                continue;

            int index = spawnData.slotIndex;

            if (index < 0 || index >= slots.Length)
                continue;

            Spot slot = slots[index];

            if (slot == null || slot.isOccupied)
                continue;

            GameObject enemyGO = Instantiate(
                baseEnemyPrefab,
                slot.transform
            );

            EnemyView enemy = enemyGO.GetComponent<EnemyView>();

            if (enemy == null)
            {
                Debug.LogError("[EnemySpawner] Missing EnemyView!");
                Destroy(enemyGO);
                continue;
            }

            // Truyền dữ liệu enemy
            enemy.Initialize(spawnData.enemyData);

            RectTransform enemyRect =
                enemyGO.GetComponent<RectTransform>();

            if (enemyRect != null)
            {
                enemyRect.localPosition = Vector3.zero;
                enemyRect.anchoredPosition = Vector2.zero;
            }

            EnemyDropZone dropZone =
                enemyGO.GetComponentInChildren<EnemyDropZone>();

            if (dropZone != null)
            {
                dropZone.deck = UIManager.Instance.deck;
                dropZone.discard = UIManager.Instance.discardScript;
            }

            slot.occupant = enemy;
            slot.isOccupied = true;
            enemy.currentSlot = slot;
        }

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
