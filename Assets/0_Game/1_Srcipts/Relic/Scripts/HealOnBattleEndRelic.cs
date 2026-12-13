using UnityEngine;

[CreateAssetMenu(fileName = "HealOnBattleEndRelic", menuName = "Relics/Heal On Battle End")]
public class HealOnBattleEndRelic : Relic
{
    [Header("Heal On Battle End")]
    public int defaultHeal = 6;
    public int upgradeHeal = 12;

    public override void OnBattleEnd(Character self, int level)
    {
        if (self == null) return;
        self.Heal(level >= 2 ? upgradeHeal : defaultHeal);
    }
}