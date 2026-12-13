using UnityEngine;

[CreateAssetMenu(fileName = "ThornsRelic", menuName = "Relics/Thorns")]
public class ThornsRelic : Relic
{
    [Header("Thorns")]
    public int defaultDamage = 3;
    public int upgradeDamage = 5;

    public override void OnAfterTakeDamage(Character self, Character attacker, int damageTaken, int level)
    {
        if (self == null || attacker == null || attacker == self) return;
        if (attacker.stats.currentHP <= 0) return;

        int amount = level >= 2 ? upgradeDamage : defaultDamage;

        self.DealRawDamage(attacker, amount);
    }
}