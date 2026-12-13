using UnityEngine;

[CreateAssetMenu(fileName = "ConditionBonusRelic", menuName = "Relics/Condition Bonus")]
public class ConditionBonusRelic : Relic
{
    [Header("Condition Bonus")]
    public ConditionType conditionType = ConditionType.Rage;
    public int defaultBonus = 1;
    public int upgradeBonus = 2;

    public override void OnBeforeAddCondition(Character self, Condition condition, int level)
    {
        if (condition == null || condition.type != conditionType) return;
        condition.duration += level >= 2 ? upgradeBonus : defaultBonus;
    }
}