using UnityEngine;

[CreateAssetMenu(fileName = "ReviveRelic", menuName = "Relics/Revive")]
public class ReviveRelic : Relic
{
    [Header("Revive")]
    [Range(0.01f, 1f)] public float defaultHpPercent = 0.25f;
    [Range(0.01f, 1f)] public float upgradeHpPercent = 0.5f;

    public override bool SingleUse => true;

    public override bool OnPreventDeath(Character self, int level)
    {
        if (self == null || self.stats.maxHP <= 0) return false;

        float percent = level >= 2 ? upgradeHpPercent : defaultHpPercent;
        int hp = Mathf.Max(1, Mathf.RoundToInt(self.stats.maxHP * percent));

        self.stats.currentHP = hp;
        self.UpdateUI();
        return true;
    }
}