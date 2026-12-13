using UnityEngine;

[CreateAssetMenu(fileName = "ManaOnCritRelic", menuName = "Relics/Mana On Crit")]
public class ManaOnCritRelic : Relic
{
    [Header("Mana On Crit")]
    public int defaultMana = 1;

    public override void OnCriticalHit(Character attacker, Character target, int damage)
    {
        if (ManaSystem.instance == null) return;
        ManaSystem.instance.GainMana(defaultMana);
    }

}