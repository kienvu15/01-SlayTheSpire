using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Values/Target Has Condition")]
public class TargetHasConditionValue : ValueSourceData
{
    public bool anyCondition = true;        // true: condition nào cũng được
    public ConditionType specificType;      // dùng khi anyCondition = false
    public bool countEach = false;          // true: trả số condition, false: chỉ 1 hoặc 0

    public override int GetValue(EffectContext ctx)
    {
        Character t = ctx.target;
        if (t == null) return 0;

        if (anyCondition)
        {
            int n = t.ConditionCount;
            return countEach ? n : (n > 0 ? 1 : 0);
        }
        return t.HasCondition(specificType) ? 1 : 0;
    }
}