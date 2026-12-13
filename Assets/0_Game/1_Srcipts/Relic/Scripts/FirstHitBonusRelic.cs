using UnityEngine;

[CreateAssetMenu(fileName = "FirstHitBonusRelic", menuName = "Relics/First Hit Bonus")]
public class FirstHitBonusRelic : Relic
{
    [Header("First Hit Bonus")]
    public int defaultBonus = 8;

    public override int OnBeforeDealDamage(Character attacker, Character target, int baseDamage)
    {
        if (baseDamage <= 0) return baseDamage;

        if (RelicManager.Instance == null ||
            !RelicManager.Instance.TryTriggerOncePerBattle(this))
            return baseDamage;

        return baseDamage + (defaultBonus);
    }
}