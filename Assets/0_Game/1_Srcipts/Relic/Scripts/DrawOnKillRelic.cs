using UnityEngine;

[CreateAssetMenu(fileName = "DrawOnKillRelic", menuName = "Relics/Draw On Kill")]
public class DrawOnKillRelic : Relic
{
    [Header("Draw On Kill")]
    public int defaultDrawCount = 1;
    public int upgradeDrawCount = 2;

    public override void OnEnemyKilled(Character self, EnemyView enemy, bool isLastEnemy, int level)
    {
        if (isLastEnemy) return;
        if (Deck.instance == null) return;

        int count = level >= 2 ? upgradeDrawCount : defaultDrawCount;
        Deck.instance.StartCoroutine(Deck.instance.DrawCards(count));
    }
}