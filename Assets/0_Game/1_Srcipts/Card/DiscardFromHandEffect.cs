using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Effects/Discard From Hand")]
public class DiscardFromHandEffect : EffectData
{
    [Min(1)] public int count = 1;

    [Tooltip("Số lá trên tay <= số cần bỏ thì bỏ hết luôn, không hiện UI chọn")]
    public bool autoDiscardIfNotEnough = true;

    [Header("Điều kiện thưởng (cho IfDiscardMatched)")]
    public bool useTypeFilter = true;            // tắt = lá nào bỏ cũng tính là "trúng"
    public CardType matchType = CardType.Magic;

    public override bool Apply(EffectContext ctx)
    {
        Debug.LogWarning("[DiscardFromHandEffect] Chỉ hỗ trợ ApplyRoutine.");
        return false;
    }

    public override IEnumerator ApplyRoutine(EffectContext ctx, System.Action<bool> done)
    {
        Deck deck = ctx.deck != null ? ctx.deck : Deck.instance;
        DiscardChoiceUI ui = DiscardChoiceUI.Get();

        if (deck == null || ui == null)
        {
            Debug.LogWarning("[DiscardFromHandEffect] Thiếu Deck hoặc DiscardChoiceUI trong scene.");
            done(false);
            yield break;
        }

        // Reset kết quả của lần chạy trước
        ctx.discardMatchCount = 0;
        ctx.discardedCards.Clear();

        int need = Mathf.Max(1, ctx.GetValue(count));

        var candidates = new List<GameObject>();
        foreach (GameObject go in deck.GetCurrentHandObjects())
        {
            CardDisplay d = go.GetComponent<CardDisplay>();
            if (d == null || d.cardInstance == null) continue;
            if (d.cardInstance == ctx.sourceCard) continue;
            candidates.Add(go);
        }

        if (candidates.Count == 0)
        {
            done(true);
            yield break;
        }

        List<CardInstance> discarded = new List<CardInstance>();

        if (autoDiscardIfNotEnough && candidates.Count <= need)
        {
            // Lấy instance TRƯỚC khi bỏ (GameObject sẽ bị Destroy)
            foreach (var go in candidates)
                discarded.Add(go.GetComponent<CardDisplay>().cardInstance);

            yield return ui.DiscardCards(candidates);
        }
        else
        {
            yield return ui.ChooseAndDiscard(need, candidates, r => discarded = r);
        }

        // Ghi kết quả cho các effect phía sau
        if (discarded != null)
        {
            foreach (var card in discarded)
            {
                ctx.discardedCards.Add(card);
                if (!useTypeFilter || card.data.cardType == matchType)
                    ctx.discardMatchCount++;
            }
        }

        done(true);
    }
}