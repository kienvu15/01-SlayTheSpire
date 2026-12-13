using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShieldIfNoneOnEndTurnRelic", menuName = "Relics/Shield If None On End Turn")]
public class ShieldIfNoneOnEndTurnRelic : Relic
{
    [Header("Shield If None")]
    public int defaultShield = 6;

    public override void OnPlayerTurnEnd(Character self, List<EnemyView> enemies)
    {
        if (self == null) return;
        if (self.stats.shield > 0) return;   // đã có shield thì không kích hoạt

        self.AddShield(defaultShield);
    }
}