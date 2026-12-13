using UnityEngine;

[CreateAssetMenu(fileName = "DoubleShieldWhenEmptyRelic", menuName = "Relics/Double Shield When Empty")]
public class DoubleShieldWhenEmptyRelic : Relic
{
    [Header("Shield Multiplier (khi chưa có shield)")]
    public int defaultMultiplier = 2;

    public override void OnAddShield(Character self, ref int amount)
    {
        if (self == null || amount <= 0) return;
        if (self.stats.shield > 0) return;   // đã có shield thì không nhân

        amount *= defaultMultiplier;
    }
}