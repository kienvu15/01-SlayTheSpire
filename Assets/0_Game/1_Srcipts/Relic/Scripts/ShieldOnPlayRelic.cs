using UnityEngine;

[CreateAssetMenu(fileName = "ShieldOnPlayRelic", menuName = "Relics/Shield On Play")]
public class ShieldOnPlayRelic : Relic
{
    [Header("Shield On Play")]
    public int defaultShield = 1;

    public override void OnCardPlayed(Character self, CardInstance card)
    {
        if (self == null) return;
        int amount = defaultShield;
        self.AddShield(amount);
    }
}