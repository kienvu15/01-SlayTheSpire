using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySystem : MonoBehaviour
{
    public List<EnemyView> enemies = new List<EnemyView>();
    public EnemySpawner spawner;

    private void Start()
    {
        RefreshEnemies();
    }

    public void SetAllEnemyIntentAction(bool value)
    {
        RefreshEnemies();

        foreach (var enemy in enemies)
        {
            if (enemy != null)
                enemy.SetIntentAction(value);
        }
    }

    public void RefreshEnemies()
    {
        enemies.Clear();
        foreach (var slot in SlotManager.Instance.GetAllSlots())
        {
            if (slot.isOccupied && slot.occupant != null)
            {
                enemies.Add(slot.occupant);
            }
        }
    }

    public void OnEnemyDied(EnemyView enemy)
    {
        if (enemy.currentSlot != null)
        {
            enemy.currentSlot.isOccupied = false;
            enemy.currentSlot.occupant = null;
        }

        enemies.Remove(enemy);
        bool isLastEnemy = enemies.TrueForAll(e => e == null || e.stats.currentHP <= 0);
        if (RelicManager.Instance != null)
            RelicManager.Instance.ApplyOnEnemyKilled(enemy, isLastEnemy);

        StartCoroutine(CheckWaveClear());
    }

    private IEnumerator CheckWaveClear()
    {
        yield return new WaitForSeconds(0.3f);

        RefreshEnemies();
        if (enemies.Count == 0)
        {
            Debug.Log("[EnemySystem] Wave cleared!");
            spawner.NextWave();
        }
    }

    public void OnEnemyEscaped(EnemyView enemy)
    {
        if (enemy.currentSlot != null)
        {
            if (enemy.currentSlot.occupant == enemy)
            {
                enemy.currentSlot.isOccupied = false;
                enemy.currentSlot.occupant = null;
            }
            enemy.currentSlot = null;
        }

        enemies.Remove(enemy);
        StartCoroutine(CheckWaveClear());   // con cuối chạy mất thì vẫn sang wave mới
    }

}
