using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/Add Random Cards To Hand")]
public class AddRandomCardsToHandEffect : EffectData
{
    [Header("Danh sách bài có thể xuất hiện")]
    public List<CardData> pool = new List<CardData>();
    public int startLevel = 1;

    [Header("Số lá (override value của wrapper)")]
    public int amount = 1;

    [Header("Options")]
    public bool isTemporary = true;
    public bool exhaustAtEndOfTurn = true;   // không dùng thì bị xóa cuối lượt

    public override bool RequiresTarget => false;

    public override bool Apply(EffectContext ctx)
    {
        if (ctx.deck == null) return false;
        ctx.deck.StartCoroutine(ApplyRoutine(ctx, _ => { }));
        return true;
    }

    public override IEnumerator ApplyRoutine(EffectContext ctx, System.Action<bool> done)
    {
        Deck deck = ctx.deck;
        if (deck == null || pool == null || pool.Count == 0) { done(false); yield break; }

        int count = Mathf.Max(1, ctx.GetValue(amount));

        var picked = new List<CardInstance>();
        for (int i = 0; i < count; i++)
        {
            CardData data = pool[Random.Range(0, pool.Count)];   // cho phép trùng
            if (data == null) continue;
            picked.Add(new CardInstance(data, startLevel));       // mỗi lá một instance riêng
        }

        yield return deck.AddCardsToHand(picked, isTemporary, exhaustAtEndOfTurn);
        done(true);
    }
}