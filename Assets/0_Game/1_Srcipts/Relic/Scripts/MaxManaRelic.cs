using UnityEngine;

[CreateAssetMenu(fileName = "MaxManaRelic", menuName = "Relics/Max Mana")]
public class MaxManaRelic : Relic
{
    [Header("Max Mana Bonus")]
    public int defaultBonusMana = 1;

    public override void OnEquip(Character self, int level)
    {
        if (ManaSystem.instance == null) return;
        ManaSystem.instance.AddMaxManaBonus(GetBonus(level));
    }

    public override void OnUnequip(Character self, int level)
    {
        if (ManaSystem.instance == null) return;
        ManaSystem.instance.AddMaxManaBonus(-GetBonus(level));
    }

    private int GetBonus(int level)
    {
        return level = defaultBonusMana;
    }
}