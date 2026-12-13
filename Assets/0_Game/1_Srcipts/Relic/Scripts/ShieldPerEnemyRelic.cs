using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShieldPerEnemyRelic", menuName = "Relics/Shield Per Enemy")]
public class ShieldPerEnemyRelic : Relic
{
    [Header("Shield Per Enemy")]
    public int defaultShieldPerEnemy = 2;
    public int upgradeShieldPerEnemy = 3;

    public override void OnPlayerTurnEnd(Character self, List<EnemyView> enemies, int level)
    {
        if (self == null || enemies == null) return;

        int count = 0;
        foreach (var e in enemies)
            if (e != null && e.stats.currentHP > 0)
                count++;

        if (count <= 0) return;

        int perEnemy = level >= 2 ? upgradeShieldPerEnemy : defaultShieldPerEnemy;

        self.AddShield(count * perEnemy);
    }
}