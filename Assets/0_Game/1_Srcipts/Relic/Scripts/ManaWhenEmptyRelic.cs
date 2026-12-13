using UnityEngine;

[CreateAssetMenu(fileName = "ManaWhenEmptyRelic", menuName = "Relics/Mana When Empty")]
public class ManaWhenEmptyRelic : Relic
{
    [Header("Mana When Empty")]
    public int defaultMana = 1;

    [Tooltip("Bật: tối đa 1 lần mỗi lượt. Tắt: mỗi lần mana về 0 đều kích hoạt (có thể đánh bài vô hạn)")]
    public bool oncePerTurn = true;

    public override void OnManaDepleted(Character self)
    {
        if (ManaSystem.instance == null) return;

        if (oncePerTurn &&
            (RelicManager.Instance == null ||
             !RelicManager.Instance.TryTriggerOncePerTurn(this)))
            return;

        ManaSystem.instance.GainMana(defaultMana);
    }
}