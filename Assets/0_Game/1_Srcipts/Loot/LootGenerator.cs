using UnityEngine;
using System.Collections.Generic;

public class LootGenerator : MonoBehaviour
{
    public static LootGenerator Instance;

    [Header("References")]
    public AllCardData allCardData;
    public AllRelicDatabase allRelicDatabase;
    public LootPanel lootPanel;
    public EnemySpawner enemySpawner;

    [Header("Icons")]
    public Sprite goldIcon;
    public Sprite cardIcon;

    [Header("Gold Rewards")]
    public Vector2Int normalGold = new Vector2Int(10, 20);
    public Vector2Int eliteGold = new Vector2Int(25, 35);
    public Vector2Int bossGold = new Vector2Int(95, 105);

    private void Awake() => Instance = this;

    public List<LootData> GenerateLoot()
    {
        List<LootData> results = new List<LootData>();

        // GOLD
        Vector2Int goldRange = GetGoldRange();
        int goldAmount = Random.Range(goldRange.x, goldRange.y + 1);

        if (RelicManager.Instance != null)
            RelicManager.Instance.ApplyOnGoldReward(ref goldAmount);

        LootData gold = new LootData();
        gold.lootType = LootType.Gold;
        gold.amount = goldAmount;
        gold.icon = goldIcon;
        gold.name = gold.amount + " Gold";
        results.Add(gold);

        // CARD
        LootData cardLoot = new LootData();
        cardLoot.lootType = LootType.Card;
        cardLoot.icon = cardIcon;
        cardLoot.name = "Choose a card";
        results.Add(cardLoot);

        // RELIC
        //Relic r = allRelicDatabase.GetRandomRelic();
        //if (r != null)
        //{
          //  LootData relicLoot = new LootData();
        //    relicLoot.lootType = LootType.Relic;
        //    relicLoot.relic = r;
        //    relicLoot.icon = r.icon;
        //    relicLoot.name = r.relicName;

        //    results.Add(relicLoot);
        //}

        return results;
    }

    private Vector2Int GetGoldRange()
    {
        if (enemySpawner == null ||
            enemySpawner.CurrentEncounter == null)
            return normalGold;

        switch (enemySpawner.CurrentEncounter.encounterType)
        {
            case EncounterType.Normal:
                return normalGold;

            case EncounterType.Elite:
                return eliteGold;

            case EncounterType.Boss:
                return bossGold;

            default:
                return normalGold;
        }
    }

}