using UnityEngine;

[CreateAssetMenu(fileName = "StealCoins", menuName = "Data/Enemy Passive/Steal Coins")]
public class StealCoinsPassive : _EnemyPassive
{
    public int amount = 15;
    public bool returnOnDeath = true; // chết thì trả lại xu đã cướp

    public override void OnAttack(EnemyView owner, Character target, EnemyActionInstance action)
    {
        // Chỉ tính đòn đánh thường
        if (action.Type != Type.Attack) return;

        // Thay bằng hệ thống xu của bạn
        int stolen = Mathf.Min(amount, CoinManager.Instance.currentCoins);
        if (stolen <= 0) return;

        CoinManager.Instance.SpendCoins(stolen);
        owner.stolenCoins += stolen;
        // TODO: hiện floating text "-15" hoặc icon xu bay về phía enemy
    }

    public override void OnDeath(EnemyView owner)
    {
        if (!returnOnDeath || owner.stolenCoins <= 0) return;
        CoinManager.Instance.AddCoins(owner.stolenCoins);
        owner.stolenCoins = 0;
    }
}