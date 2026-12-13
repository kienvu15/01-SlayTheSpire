using UnityEngine;

[CreateAssetMenu(fileName = "ManaOnHitChanceRelic", menuName = "Relics/Mana On Hit Chance")]
public class ManaOnHitChanceRelic : Relic
{
    [Header("Mana On Hit")]
    [Range(0f, 1f)] public float defaultChance = 0.25f;
    public int manaAmount = 1;

    public override void OnAfterDealDamage(Character attacker, Character target, int damageDealt)
    {
        if (ManaSystem.instance == null) return;

        float chance = defaultChance;
        if (Random.value >= chance) return;

        ManaSystem.instance.GainMana(manaAmount);
    }
}