using UnityEngine;

[CreateAssetMenu(fileName = "HandSizeRelic", menuName = "Relics/Hand Size")]
public class HandSizeRelic : Relic
{
    [Header("Hand Size Bonus")]
    public int defaultBonus = 1;

    public override void OnEquip(Character self, int level)
    {
        self.stats.handSize += GetBonus(level);
    }

    public override void OnUnequip(Character self, int level)
    {
        self.stats.handSize -= GetBonus(level);
    }

    private int GetBonus(int level)
    {
        return level = defaultBonus;
    }
}