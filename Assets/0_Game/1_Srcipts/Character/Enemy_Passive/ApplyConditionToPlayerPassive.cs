using UnityEngine;

public enum PassiveTrigger
{
    OnDeath,
    OnAttack,
    OnTakeDamage
}

[CreateAssetMenu(fileName = "ApplyConditionToPlayer", menuName = "Data/Enemy Passive/Apply Condition To Player")]
public class ApplyConditionToPlayerPassive : _EnemyPassive
{
    public ConditionType conditionType = ConditionType.Weakened;
    public int duration = 2;
    public PassiveTrigger trigger = PassiveTrigger.OnDeath;

    public override void OnDeath(EnemyView owner)
    {
        if (trigger == PassiveTrigger.OnDeath) Apply();
    }

    public override void OnAttack(EnemyView owner, Character target, EnemyActionInstance action)
    {
        if (trigger == PassiveTrigger.OnAttack && action.Type == Type.Attack) Apply();
    }

    public override void OnTakeDamage(EnemyView owner, int amount)
    {
        if (trigger == PassiveTrigger.OnTakeDamage) Apply();
    }

    private void Apply()
    {
        var player = Player.Instance;
        if (player == null || player.stats.currentHP <= 0) return;

        var cond = new Condition
        {
            type = conditionType,
            duration = duration
        };

        player.AddCondition(cond, false); // false = condition do enemy gây ra
    }
}