using UnityEngine;

[CreateAssetMenu(fileName = "BigHitShieldRelic", menuName = "Relics/Big Hit Shield")]
public class BigHitShieldRelic : Relic
{
    [Header("Big Hit Shield")]
    public int damageThreshold = 10;
    public int defaultShield = 7;
    public int upgradeShield = 10;

    public override void OnAfterTakeDamage(Character self, Character attacker, int damageTaken, int level)
    {
        if (self == null) return;
        if (damageTaken <= damageThreshold) return;   // phải lớn hơn hẳn 10

        self.AddShield(level >= 2 ? upgradeShield : defaultShield);
    }
}