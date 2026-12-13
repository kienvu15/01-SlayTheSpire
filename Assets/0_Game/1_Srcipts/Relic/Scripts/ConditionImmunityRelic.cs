using UnityEngine;

[CreateAssetMenu(fileName = "ConditionImmunityRelic", menuName = "Relics/Condition Immunity")]
public class ConditionImmunityRelic : Relic
{
    [Header("Immune To")]
    public ConditionType[] immuneTo = { ConditionType.Weakened };

    public override bool BlocksCondition(Character self, ConditionType type)
    {
        foreach (var t in immuneTo)
            if (t == type) return true;
        return false;
    }
}