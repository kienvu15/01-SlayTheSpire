using UnityEngine;

[CreateAssetMenu(fileName = "ShieldThornsRelic", menuName = "Relics/Shield Thorns")]
public class ShieldThornsRelic : Relic
{
    [Header("Shield Thorns")]
    public int defaultDamage = 5;
    public int upgradeDamage = 8;

    public override void OnBeforeTakeDamage(Character self, Character attacker, int incomingDamage, int level)
    {
        if (self == null || attacker == null || attacker == self) return;
        if (self.stats.shield <= 0) return;             // phải có shield lúc bị đánh
        if (attacker.stats.currentHP <= 0) return;

        // Raw damage: không miss/crit/relic, tránh vòng lặp phản damage
        self.DealRawDamage(attacker, level >= 2 ? upgradeDamage : defaultDamage);
    }
}