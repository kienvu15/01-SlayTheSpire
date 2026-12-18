using UnityEngine;

[CreateAssetMenu(fileName = "PoisonOnDeath", menuName = "Data/Enemy Passive/Poison On Death")]
public class PoisonOnDeathPassive : _EnemyPassive
{
    public int poisonDuration = 2;

    public override void OnDeath(EnemyView owner)
    {
        var player = Player.Instance;
        if (player == null || player.stats.currentHP <= 0) return;

        var poison = new Condition
        {
            type = ConditionType.Poisoned,
            duration = poisonDuration
        };

        // isFromPlayer = false: condition do enemy gây ra
        player.AddCondition(poison, false);
    }
}