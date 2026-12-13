using UnityEngine;

[CreateAssetMenu(fileName = "ReduceMissChanceRelic", menuName = "Relics/Reduce Miss Chance")]
public class ReduceMissChanceRelic : Relic
{
    [Header("Affected Conditions")]
    public ConditionType[] affectedConditions = { ConditionType.Drunk, ConditionType.Blind };

    [Header("Miss Chance Cap")]
    [Range(0f, 1f)] public float defaultMissChance = 0.25f;
    [Range(0f, 1f)] public float upgradeMissChance = 0.1f;

    public override float OnCalculateMissChance(Character self, ConditionType source, float chance, int level)
    {
        foreach (var t in affectedConditions)
        {
            if (t == source)
                return Mathf.Min(chance, level >= 2 ? upgradeMissChance : defaultMissChance);
        }
        return chance;
    }
}