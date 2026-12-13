using UnityEngine;

[CreateAssetMenu(fileName = "VulnerableOnBattleStartRelic", menuName = "Relics/Debuff On Battle Start")]
public class VulnerableOnBattleStartRelic : Relic
{
    [Header("Debuff On Battle Start")]
    public ConditionType conditionType = ConditionType.Vulnerable;
    public int defaultDuration = 1;
    public int upgradeDuration = 2;

    public override void OnBattleStart(Character self, int level)
    {
        if (MidMatch_Manager.instance == null) return;

        EnemySystem system = MidMatch_Manager.instance.enemySystem;
        if (system == null) return;

        int duration = level >= 2 ? upgradeDuration : defaultDuration;

        foreach (EnemyView enemy in system.enemies.ToArray())
        {
            if (enemy == null || enemy.stats.currentHP <= 0) continue;

            Condition debuff = new Condition
            {
                type = conditionType,
                duration = duration,
                level = 1
            };

            // isFromPlayer = true: condition thuộc owner Player, giảm duration cuối lượt người chơi
            enemy.AddCondition(debuff, true);
        }
    }
}