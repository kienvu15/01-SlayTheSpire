using UnityEngine;

[CreateAssetMenu(fileName = "ManaOnTurnStartRelic", menuName = "Relics/Mana On Turn Start")]
public class ManaOnTurnStartRelic : Relic
{
    [Header("Mana On Turn Start")]
    public int defaultMana = 1;

    public override void OnPlayerTurnStart(Character self)
    {
        if (ManaSystem.instance == null) return;
        ManaSystem.instance.GainMana(defaultMana);
    }
}