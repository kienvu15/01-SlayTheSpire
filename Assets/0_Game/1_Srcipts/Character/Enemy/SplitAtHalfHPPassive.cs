using UnityEngine;

[CreateAssetMenu(fileName = "SplitAtHalfHP", menuName = "Data/Enemy Passive/Split At Half HP")]
public class SplitAtHalfHPPassive : _EnemyPassive
{
    [Range(0f, 1f)] public float hpThreshold = 0.5f;

    [Header("Split")]
    public EnemyData childData;
    public int childCount = 2;

    [Header("Intent hiển thị")]
    public Type intentType = Type.Buff;   // quyết định icon intent + trigger anim ("Up")

    public override void OnTakeDamage(EnemyView owner, int amount)
    {
        if (owner.HasUsedPassive(this)) return;
        if (owner.stats.currentHP <= 0) return;

        if (owner.stats.currentHP < owner.stats.maxHP * hpThreshold)
        {
            owner.MarkPassiveUsed(this);
            owner.QueueSplit(this);
        }
    }
}