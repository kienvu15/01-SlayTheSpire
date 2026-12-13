using UnityEngine;

[CreateAssetMenu(fileName = "GoldBonusRelic", menuName = "Relics/Gold Bonus")]
public class GoldBonusRelic : Relic
{
    [Header("Gold Bonus (%)")]
    public int defaultBonusPercent = 20;

    public override void OnGoldReward(Character self, ref int amount)
    {
        int percent =  defaultBonusPercent;
        amount += Mathf.RoundToInt(amount * percent / 100f);
    }
}