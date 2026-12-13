using UnityEngine;

[CreateAssetMenu(fileName = "ScorechingShell", menuName = "Relics/ScoreChing")]
public class ScorechingShell : Relic
{
    [Header("Default - Level 1")]
    public int defaultHPPenalty = 10;
    public int defaultBonusMana = 2;

    [Header("Upgrade - Level 2")]
    public int upgradeHPPenalty = 15;
    public int upgradeBonusMana = 4;

    public override void OnEquip(Character self, int level)
    {
        // HP: giảm max HP, current HP chỉ bị clamp (tối thiểu 1)
        int hp = level >= 2 ? upgradeHPPenalty : defaultHPPenalty;
        self.stats.maxHP = Mathf.Max(1, self.stats.maxHP - hp);
        self.stats.currentHP = Mathf.Clamp(self.stats.currentHP, 1, self.stats.maxHP);
        self.UpdateUI();

        // Mana
        if (ManaSystem.instance != null)
            ManaSystem.instance.AddMaxManaBonus(level >= 2 ? upgradeBonusMana : defaultBonusMana);
    }

    public override void OnUnequip(Character self, int level)
    {
        // HP: trả lại max HP (không hồi current HP)
        int hp = level >= 2 ? upgradeHPPenalty : defaultHPPenalty;
        self.stats.maxHP += hp;
        self.UpdateUI();

        // Mana
        if (ManaSystem.instance != null)
            ManaSystem.instance.AddMaxManaBonus(-(level >= 2 ? upgradeBonusMana : defaultBonusMana));
    }
}