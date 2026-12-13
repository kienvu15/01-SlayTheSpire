using UnityEngine;

[CreateAssetMenu(fileName = "KillRewardRelic", menuName = "Relics/Kill Reward")]
public class KillRewardRelic : Relic
{
    [Header("Kill Reward")]
    public int defaultMana = 1;
    public int defaultDraw = 1;

    [Tooltip("Bỏ qua việc rút bài khi enemy bị diệt là enemy cuối của wave")]
    public bool skipDrawOnLastEnemy = true;

    public override void OnEnemyKilled(Character self, EnemyView enemy, bool isLastEnemy)
    {
        int mana = defaultMana;
        int draw = defaultDraw;

        // Mana
        if (ManaSystem.instance != null && mana > 0)
            ManaSystem.instance.GainMana(mana);

        // Draw
        if (draw > 0 && Deck.instance != null && !(skipDrawOnLastEnemy && isLastEnemy))
            Deck.instance.StartCoroutine(Deck.instance.DrawCards(draw));
    }
}