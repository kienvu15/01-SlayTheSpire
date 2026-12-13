using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Values/Is First Card This Turn")]
public class IsFirstCardThisTurnValue : ValueSourceData
{
    public override int GetValue(EffectContext ctx)
    {
        var q = ActionQueue.Instance;
        return (q != null && q.CardsPlayedThisTurn == 0) ? 1 : 0;
    }
}