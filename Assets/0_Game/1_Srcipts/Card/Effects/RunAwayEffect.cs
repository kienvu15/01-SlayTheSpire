using UnityEngine;

[CreateAssetMenu(fileName = "RunAwayEffect", menuName = "Effects/Run Away")]
public class RunAwayEffect : EffectData
{
    [Tooltip("true = chính enemy đang dùng action sẽ chạy (dùng cho EnemyAction). false = chạy ctx.target")]
    public bool fleeSelf = false;

    public override bool RequiresTarget => !fleeSelf;

    public override bool Apply(EffectContext ctx)
    {
        Character c = fleeSelf ? ctx.self : ctx.target;
        var enemy = c as EnemyView;
        if (enemy == null) return false;

        enemy.Flee();   // boss tự bỏ qua bên trong Flee()
        return true;
    }
}