using UnityEngine;

[CreateAssetMenu(fileName = "RageOnBattleStartRelic", menuName = "Relics/Buff On Battle Start")]
public class RageOnBattleStartRelic : Relic
{
    [Header("Buff On Battle Start")]
    public ConditionType conditionType = ConditionType.Rage;
    public int defaultDuration = 1;
    public int upgradeDuration = 2;

    public override void OnBattleStart(Character self, int level)
    {
        if (self == null) return;

        Condition buff = new Condition
        {
            type = conditionType,
            duration = level >= 2 ? upgradeDuration : defaultDuration,
            level = 1
        };

        // isFromPlayer = true và target là player => owner = PlayerOnSelf
        self.AddCondition(buff, true);
    }
}