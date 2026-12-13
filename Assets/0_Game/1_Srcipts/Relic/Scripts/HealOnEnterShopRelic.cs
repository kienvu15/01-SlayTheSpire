using UnityEngine;

[CreateAssetMenu(fileName = "HealOnEnterShopRelic", menuName = "Relics/Heal On Enter Shop")]
public class HealOnEnterShopRelic : Relic
{
    [Header("Heal On Enter Shop")]
    public int defaultHeal = 15;

    public override void OnEnterShop(Character self)
    {
        if (self == null) return;
        self.Heal(defaultHeal);
    }
}