using UnityEngine;

[CreateAssetMenu(fileName = "BonusDamageVsConditionRelic", menuName = "Relics/Bonus Damage Vs Condition")]
public class BonusDamageVsConditionRelic : Relic
{
    [Header("Bonus Damage")]
    public int defaultBonus = 3;
    public int upgradeBonus = 5;

    public override int OnBeforeDealDamage(Character attacker, Character target, int baseDamage, int level)
    {
        if (target == null || !target.HasAnyCondition)
            return baseDamage;

        return baseDamage + (level >= 2 ? upgradeBonus : defaultBonus);
    }
}