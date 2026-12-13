using UnityEngine;

[CreateAssetMenu(fileName = "EveryNthHitRelic", menuName = "Relics/Every Nth Hit")]
public class EveryNthHitRelic : Relic
{
    [Header("Every Nth Hit")]
    public int hitsRequired = 10;
    public float defaultMultiplier = 2f;

    public override int OnBeforeDealDamage(Character attacker, Character target, int baseDamage)
    {
        if (baseDamage <= 0 || RelicManager.Instance == null)
            return baseDamage;

        int count = RelicManager.Instance.IncrementCounter(this);
        if (count < hitsRequired)
            return baseDamage;

        // Đòn thứ N: nhân damage và đếm lại từ đầu
        RelicManager.Instance.ResetCounter(this);
        float multiplier = defaultMultiplier;
        return Mathf.RoundToInt(baseDamage * multiplier);
    }
}