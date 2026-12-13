using UnityEngine;

public enum SkillReceiver { Self, Target }

[CreateAssetMenu(fileName = "AddSkillEffect", menuName = "Cards/Effects/Add Skill")]
public class AddSkillEffect : EffectData
{
    [Header("Skill")]
    public SkillType skillType;
    public int stacks = 1;

    [Tooltip("Chỉ dùng cho LifeSteal: % sát thương hồi lại")]
    public int value = 100;

    [Header("Receiver")]
    [Tooltip("Self = người đánh bài. Target = đi qua EffectWrapper.targetMode")]
    public SkillReceiver receiver = SkillReceiver.Self;

    // Self: chạy 1 lần, không cần target. Target: runner sẽ gọi ResolveTargets
    public override bool RequiresTarget => receiver == SkillReceiver.Target;
    public override bool CountsAsIntend => false;

    public override bool Apply(EffectContext ctx)
    {
        Character who = receiver == SkillReceiver.Self ? ctx.self : ctx.target;
        if (who == null) return false;

        int finalStacks = ctx.GetValue(stacks);
        if (finalStacks <= 0) return false;

        who.AddSkill(new Skill
        {
            type = skillType,
            stacks = finalStacks,
            value = value
        });

        return true;
    }
}