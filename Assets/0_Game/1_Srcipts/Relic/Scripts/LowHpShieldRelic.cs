using UnityEngine;

[CreateAssetMenu(fileName = "LowHpShieldRelic", menuName = "Relics/Low HP Shield")]
public class LowHpShieldRelic : Relic
{
    [Header("Low HP Shield")]
    [Range(0f, 1f)] public float hpThreshold = 0.5f;
    public int defaultShield = 10;
    public int upgradeShield = 15;

    public override void OnBattleStart(Character self, int level)
    {
        if (self == null || self.stats.maxHP <= 0) return;

        // HP < 50% (nhỏ hơn hẳn, đúng 50% thì không kích hoạt)
        float hpRatio = (float)self.stats.currentHP / self.stats.maxHP;
        if (hpRatio >= hpThreshold) return;

        self.AddShield(level >= 2 ? upgradeShield : defaultShield);
    }
}