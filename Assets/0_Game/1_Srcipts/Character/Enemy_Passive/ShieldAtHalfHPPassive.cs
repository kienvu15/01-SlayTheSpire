using UnityEngine;

[CreateAssetMenu(fileName = "ShieldAtHalfHP", menuName = "Data/Enemy Passive/Shield At Half HP")]
public class ShieldAtHalfHPPassive : _EnemyPassive
{
    public int shieldAmount = 7;
    [Range(0f, 1f)] public float hpThreshold = 0.5f;

    public override void OnTakeDamage(EnemyView owner, int amount)
    {
        if (owner.HasUsedPassive(this)) return;

        int hpAfter = owner.stats.currentHP;
        if (hpAfter <= 0) return;                       // chết rồi thì thôi

        int hpBefore = hpAfter + amount;
        float threshold = owner.stats.maxHP * hpThreshold;

        // Đòn này là đòn đưa HP từ trên ngưỡng xuống <= ngưỡng
        if (hpBefore > threshold && hpAfter <= threshold)
        {
            owner.MarkPassiveUsed(this);
            owner.AddShield(shieldAmount);             // thay bằng hàm shield thật của bạn
        }
    }
}