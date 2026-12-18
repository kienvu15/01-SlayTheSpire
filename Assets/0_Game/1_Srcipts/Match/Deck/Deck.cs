using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum DrawAnimationType { Straight, Arc }
public enum DrawPileInsert { Top, Bottom, Random }

public class Deck : MonoBehaviour
{
    public static Deck instance;

    [Header("References")]
    public CardPileViewer pileViewer;
    public Discard discard;
    public GameObject cardPrefab;
    public Transform handParent;
    public Transform pileDeckTransform;
    public MidMatch_Manager match;

    [Header("UI Debug")]
    public bool hasDrawFisrtRow = false;
    public TextMeshProUGUI[] deckCountText;
    public TextMeshProUGUI allCardCount;

    [Header("Animation Settings")]
    public float drawDuration = 0.6f;
    public float drawDelay = 0.15f;
    public float refillDelay = 3f;

    [Header("Draw Fly Animation")]
    public int spinTurns = 1;
    public float arcHeightRatio = 0.25f;
    public float startScale = 0.5f;
    public float peakScale = 1.2f;

    [Header("Animation")]
    public Transform playerInfo;
    public float cardFlyDuration = 0.35f;
    public float cardCollectDuration = 0.4f;
    public float startOffsetX = 300f;

    // Draw pile / toàn bộ bài / bài tạm: đều là CardInstance (giữ level)
    private List<CardInstance> deck = new List<CardInstance>();
    private List<CardInstance> allCards = new List<CardInstance>();
    private List<GameObject> currentHand = new List<GameObject>();
    private List<CardInstance> temporaryCards = new List<CardInstance>();
    private List<CardInstance> temporarilyRemovedCards = new List<CardInstance>();
    private readonly List<CardInstance> exhaustPile = new();
    public int ExhaustCount => exhaustPile.Count;
    public List<CardInstance> GetExhaustPileCards() => new List<CardInstance>(exhaustPile);

    [Header("NewSystem")]
    public HandLayout handLayout;

    private void Awake() => instance = this;

    // Trả về cùng instance (không clone) để màn nâng cấp sửa trực tiếp được
    public List<CardInstance> GetAllCards()
    {
        return new List<CardInstance>(allCards);
    }

    public void RemoveCardFromHand(GameObject cardGO, MidMatch_Manager matchRef)
    {
        if (cardGO == null) return;

        if (currentHand.Contains(cardGO))
            currentHand.Remove(cardGO);

        handLayout.ArrangeCards(currentHand, true);
        UpdateUI();
    }

    #region Build
    // Dùng cái này: bộ bài lưu xuyên suốt run (giữ level đã nâng cấp)
    public void BuildDeck(List<CardInstance> startingCards)
    {
        exhaustPile.Clear();
        deck.Clear();
        allCards.Clear();

        if (startingCards == null || startingCards.Count == 0)
        {
            UpdateUI();
            return;
        }

        deck.AddRange(startingCards);
        allCards.AddRange(startingCards);
        Shuffle(deck);
        UpdateUI();
        UpdateAllCardCount();
    }
    // Overload cũ: bài mới hoàn toàn, level 1
    public void BuildDeck(List<CardData> startingCards)
    {
        if (startingCards == null)
        {
            BuildDeck((List<CardInstance>)null);
            return;
        }

        var instances = new List<CardInstance>();
        foreach (var data in startingCards)
            if (data != null) instances.Add(new CardInstance(data));

        BuildDeck(instances);
    }
    #endregion
    #region Draw
    // ================= DRAW =================
    public IEnumerator DrawHand(int count)
    {
        yield return StartCoroutine(DrawCards(count));
    }
    public IEnumerator DrawCards(int count)
    {
        if (handParent == null || handLayout == null) yield break;

        int drawCount = Mathf.Min(count, deck.Count);
        for (int i = 0; i < drawCount; i++)
        {
            yield return StartCoroutine(DrawOneCard(currentHand.Count));
            UpdateUI();
        }
        ManaSystem.instance.EndTurn_Noti();
    }
    private IEnumerator DrawOneCard(int handIndex)
    {
        yield return DrawOneCard(handIndex, DrawAnimationType.Straight);
    }
    private IEnumerator DrawOneCard(int handIndex, DrawAnimationType animationType, CardInstance forced = null)
    {
        CardInstance drawnCard;

        if (forced != null)
        {
            drawnCard = forced;
        }
        else
        {
            if (deck.Count == 0) yield break;
            drawnCard = deck[0];
            deck.RemoveAt(0);
        }

        if (handParent == null || pileDeckTransform == null || handLayout == null)
        {
            Debug.LogError("[DrawOneCard] Deck empty");
            yield break;
        }

        GameObject cardGO = Instantiate(cardPrefab, handParent, false);
        currentHand.Add(cardGO);

        CardDisplay display = cardGO.GetComponent<CardDisplay>();
        if (display != null)
        {
            display.LoadCard(drawnCard);   // truyền INSTANCE để giữ level
            display.card_Button.onClick.AddListener(() => display.OnCardClick());
        }

        RectTransform rect = cardGO.GetComponent<RectTransform>();
        if (rect == null)
        {
            currentHand.Remove(cardGO);
            Destroy(cardGO);
            yield break;
        }

        DraggableCard draggable = cardGO.GetComponent<DraggableCard>();
        if (draggable != null)
            draggable.enabled = false;

        int cardIndex = currentHand.IndexOf(cardGO);

        if (!handLayout.TryGetCardTarget(currentHand, cardIndex,
            out Vector2 targetPosition, out Quaternion targetRotation))
        {
            currentHand.Remove(cardGO);
            Destroy(cardGO);
            yield break;
        }

        handLayout.ArrangeCards(currentHand, true);

        Vector3 startPosition = pileDeckTransform.position;
        Vector3 targetWorld = handParent.TransformPoint(targetPosition);

        float targetZ = targetRotation.eulerAngles.z;
        if (targetZ > 180f) targetZ -= 360f;

        rect.DOKill();
        rect.position = startPosition;
        rect.localScale = Vector3.zero;
        rect.localRotation = Quaternion.identity;

        float duration = Mathf.Max(0.1f, drawDuration);

        Sequence sequence = DOTween.Sequence().SetLink(cardGO);

        #region animations
        if (animationType == DrawAnimationType.Straight)
        {
            sequence.Append(
                rect.DOMove(targetWorld, duration).SetEase(Ease.InOutQuad)
            );
        }
        else
        {
            Vector3 midpoint = Vector3.Lerp(startPosition, targetWorld, 0.5f);
            midpoint.y += Vector3.Distance(startPosition, targetWorld) * arcHeightRatio;

            sequence.Append(
                rect.DOPath(
                    new[] { startPosition, midpoint, targetWorld },
                    duration,
                    PathType.CatmullRom,
                    PathMode.Full3D
                ).SetEase(Ease.OutCubic)
            );
        }
        sequence.Join(
            rect.DOScale(Vector3.one, duration).SetEase(Ease.OutBack)
        );

        yield return sequence.WaitForCompletion();
        #endregion

        if (cardGO == null) yield break;
        handLayout.ArrangeCards(currentHand, false);
        if (draggable != null)
            draggable.enabled = true;
    }
    #endregion
    // Thêm các lá mới thẳng vào tay (không qua draw pile)
    public IEnumerator AddCardsToHand(List<CardInstance> cards, bool temporary, bool exhaustAtEndOfTurn)
    {
        if (cards == null || handParent == null || handLayout == null) yield break;

        foreach (var card in cards)
        {
            if (card == null) continue;

            card.exhaustAtEndOfTurn = exhaustAtEndOfTurn;
            allCards.Add(card);
            if (temporary) temporaryCards.Add(card);

            yield return StartCoroutine(DrawOneCard(currentHand.Count, DrawAnimationType.Straight, card));
            UpdateUI();
        }
    }
    // Thêm vào draw pile tại vị trí chỉ định
    public void AddCardToDrawPile(CardInstance card, DrawPileInsert insert, bool temporary)
    {
        if (card == null || IsTemporarilyRemoved(card)) return;

        switch (insert)
        {
            case DrawPileInsert.Top: deck.Insert(0, card); break;
            case DrawPileInsert.Random: deck.Insert(Random.Range(0, deck.Count + 1), card); break;
            default: deck.Add(card); break;
        }

        allCards.Add(card);
        if (temporary) temporaryCards.Add(card);
        UpdateUI();
    }

    // Thêm vào discard pile (Card help, không phải anim chính)
    public void AddCardToDiscardPile(CardInstance card, bool temporary)
    {
        if (card == null || discard == null || IsTemporarilyRemoved(card))
            return;

        GameObject cardTemplate = Instantiate(
            cardPrefab,
            UIManager.Instance.Instaniate_Helper_Transform
        );

        CardDisplay display = cardTemplate.GetComponent<CardDisplay>();
        display.LoadCard(card);

        // Add card data
        allCards.Add(card);

        if (temporary)
            temporaryCards.Add(card);

        // Animation
        PlayCardCollectAnimation(cardTemplate.transform, card);
    }

    private void PlayCardCollectAnimation(Transform cardTransform, CardInstance card)
    {
        if (cardTransform == null) return;

        if (playerInfo == null)
        {
            Destroy(cardTransform.gameObject);
            return;
        }
        RectTransform cardRect = cardTransform as RectTransform;
        RectTransform helperRect =
            UIManager.Instance.Instaniate_Helper_Transform as RectTransform;
        if (cardRect == null || helperRect == null)
        {
            Destroy(cardTransform.gameObject);
            return;
        }
        cardRect.localScale = Vector3.zero;
        cardRect.anchoredPosition = new Vector2(startOffsetX, 0f);
        Sequence sequence = DOTween.Sequence();

        // Phase 1: Bay vào giữa + phóng to
        sequence.Append(
            cardRect.DOAnchorPos(Vector2.zero, cardFlyDuration)
                .SetEase(Ease.OutCubic)
        );
        sequence.Join(
            cardRect.DOScale(Vector3.one, cardFlyDuration)
                .SetEase(Ease.OutBack)
        );

        // Chờ tại vị trí trung tâm
        sequence.AppendInterval(0.5f);

        // Phase 2: Bay về PlayerInfo + thu nhỏ
        sequence.Append(
            cardRect.DOMove(playerInfo.position, cardCollectDuration)
                .SetEase(Ease.InCubic)
        );
        sequence.Join(
            cardRect.DOScale(Vector3.one * 0.4f, cardCollectDuration)
                .SetEase(Ease.InCubic)
        );

        sequence.OnComplete(() =>
        {
            discard.AddToDiscard(card);
            UpdateUI();
            Destroy(cardTransform.gameObject);
        });
    }

    // ================= TEMPORARY CARDS =================
    public void ExhaustCard(CardInstance card)
    {
        if (card == null) return;
        exhaustPile.Add(card);
        UpdateUI();
    }

    public void ClearExhaustPile() => exhaustPile.Clear();

    public void ClearTemporaryCards()
    {
        foreach (CardInstance card in temporaryCards)
        {
            if (card == null) continue;
            deck.Remove(card);
            allCards.Remove(card);
            if (discard != null) discard.discardPile.Remove(card);
        }

        temporaryCards.Clear();
        if (discard != null) discard.UpdateDiscardCount();
        UpdateUI();
        UpdateAllCardCount();
    }

    public bool IsTemporaryCard(CardInstance card)
    {
        return temporaryCards.Contains(card);
    }

    // Gọi khi kết thúc trận
    public void EndBattleCleanup()
    {
        var deck = Deck.instance;

        //deck.DestroyAndClearHand();          // tay: ClearTemporaryCards KHÔNG đụng tới GameObject trên tay
        deck.ClearTemporaryCards();          // xóa lá tạm khỏi deck / allCards / discard
        deck.ClearExhaustPile();             // exhaust pile chỉ sống trong 1 trận
        deck.ResetTemporaryUpgrades();       // nâng cấp tạm (UpgradeTemp)
        deck.ResetTemporarilyRemovedCards(); // lá bị "loại tạm thời" (RemoveTemporaryCard) quay lại
    }

    public void ResetTemporaryUpgrades()
    {
        foreach (var card in allCards)
            if (card != null) card.ClearTempUpgrade();
    }

    public bool RemoveTemporaryCard(CardInstance card)
    {
        if (card == null || temporarilyRemovedCards.Contains(card))
            return false;

        temporarilyRemovedCards.Add(card);

        // Xóa khỏi Draw Pile
        deck.Remove(card);

        // Xóa khỏi Discard Pile
        if (discard != null)
        {
            discard.discardPile.Remove(card);
            discard.UpdateDiscardCount();
        }

        // Xóa khỏi Hand nếu đang có trên tay
        GameObject handCard = null;

        foreach (var go in currentHand)
        {
            if (go == null) continue;

            CardDisplay display = go.GetComponent<CardDisplay>();

            if (display != null && display.cardInstance == card)
            {
                handCard = go;
                break;
            }
        }

        if (handCard != null)
        {
            currentHand.Remove(handCard);
            Destroy(handCard);

            if (handLayout != null)
                handLayout.ArrangeCards(currentHand, true);
        }

        UpdateUI();

        return true;
    }

    // Overload 2: Loại ngẫu nhiên một lá bài trên tay
    public CardInstance RemoveTemporaryCard()
    {
        List<CardInstance> candidates = GetHandCards();

        // Không chọn những lá đã bị loại
        candidates.RemoveAll(card =>
            card == null || temporarilyRemovedCards.Contains(card));

        if (candidates.Count == 0)
            return null;

        CardInstance selected = candidates[Random.Range(0, candidates.Count)];

        RemoveTemporaryCard(selected);

        return selected;
    }

    // Kiểm tra lá bài đã bị loại tạm thời chưa
    public bool IsTemporarilyRemoved(CardInstance card)
    {
        return card != null && temporarilyRemovedCards.Contains(card);
    }

    // Reset khi bắt đầu trận mới
    public void ResetTemporarilyRemovedCards()
    {
        temporarilyRemovedCards.Clear();
    }

    // ================= Upgrade CARDS =================

    // Nâng cấp ngẫu nhiên n lá trên tay (bỏ qua lá đang đánh). Trả về số lá đã nâng cấp.
    public int UpgradeRandomInHand(int count, CardInstance exclude = null)
    {
        var candidates = new List<CardDisplay>();

        foreach (var go in currentHand)
        {
            if (go == null) continue;
            CardDisplay d = go.GetComponent<CardDisplay>();
            if (d == null || d.cardInstance == null) continue;
            if (d.cardInstance == exclude) continue;
            if (!d.cardInstance.CanUpgrade) continue;
            candidates.Add(d);
        }

        Shuffle(candidates);
        int n = Mathf.Min(count, candidates.Count);

        for (int i = 0; i < n; i++)
        {
            if (candidates[i].cardInstance.UpgradeTemp())
                candidates[i].Refresh();   // cập nhật tên, mana, mô tả, artwork
        }
        return n;
    }

    // Nâng cấp ngẫu nhiên n lá trong draw pile
    public int UpgradeRandomInDrawPile(int count)
    {
        var candidates = deck.FindAll(c => c != null && c.CanUpgrade);

        Shuffle(candidates);
        int n = Mathf.Min(count, candidates.Count);

        for (int i = 0; i < n; i++)
            candidates[i].UpgradeTemp();

        UpdateUI();
        return n;
    }

    // ================= Helper =================
    public List<CardInstance> GetRemainingHandInstances(CardInstance excludeCard)
    {
        List<CardInstance> result = new List<CardInstance>();
        foreach (var cardGO in GetCurrentHandObjects())
        {
            if (cardGO == null) continue;
            CardDisplay display = cardGO.GetComponent<CardDisplay>();
            if (display == null || display.cardInstance == null) continue;
            if (display.cardInstance == excludeCard) continue;
            result.Add(display.cardInstance);
        }
        return result;
    }

    // Lấy danh sách bài trong Draw Pile
    public List<CardInstance> GetDrawPileCards()
    {
        return new List<CardInstance>(deck);
    }

    // Lấy danh sách bài trong Discard Pile
    public List<CardInstance> GetDiscardPileCards()
    {
        if (discard == null)
            return new List<CardInstance>();

        return new List<CardInstance>(discard.discardPile);
    }

    public List<CardInstance> GetHandCards(CardInstance exclude = null)
    {
        var list = new List<CardInstance>();
        foreach (var go in currentHand)
        {
            if (go == null) continue;
            var d = go.GetComponent<CardDisplay>();
            if (d == null || d.cardInstance == null || d.cardInstance == exclude) continue;
            list.Add(d.cardInstance);
        }
        return list;
    }

    //==================================================
    // Overload cũ
    public bool IsTemporaryCard(CardData data)
    {
        return temporaryCards.Exists(c => c.data == data);
    }

    public void AddTemporaryCard(CardInstance card)
    {
        if (card == null) return;

        deck.Add(card);
        allCards.Add(card);
        temporaryCards.Add(card);

        UpdateUI();
    }

    public void AddTemporaryCard(CardData cardData)
    {
        if (cardData == null) return;
        AddTemporaryCard(new CardInstance(cardData));
    }

    // ================= ADD / REMOVE =================
    public void AddCardToDrawPile(CardInstance card)
    {
        if (card == null) return;
        deck.Add(card);
        allCards.Add(card);
        UpdateUI();
        UpdateAllCardCount();
    }

    public void AddCardToDrawPile(CardData cardData)
    {
        if (cardData == null) return;
        AddCardToDrawPile(new CardInstance(cardData));
    }

    public void AddCard(CardInstance card)
    {
        if (card == null || IsTemporarilyRemoved(card)) return;
        deck.Add(card);
        UpdateUI();
    }

    public void AddCard(CardData cardData)
    {
        if (cardData == null) return;
        AddCard(new CardInstance(cardData));
    }

    // Nhận bài vào đáy deck (đang dùng cho xáo discard về?)
    public void ReceiveCards(List<CardInstance> cards)
    {
        if (cards == null || cards.Count == 0) return;
        deck.AddRange(cards);
        UpdateUI();
    }

    public void RemoveFromDeck(CardInstance card)
    {
        if (card != null) deck.Remove(card);
        UpdateUI();
    }

    // Overload cũ: xóa lá đầu tiên có data tương ứng
    public void RemoveFromDeck(CardData data)
    {
        int i = deck.FindIndex(c => c.data == data);
        if (i >= 0) deck.RemoveAt(i);
        UpdateUI();
    }

    public void RemoveCardFromCollection(CardInstance card)
    {
        if (card == null) return;
        allCards.Remove(card);
        deck.Remove(card);
        UpdateUI();
    }

    // ================= HAND =================
    public void DestroyAndClearHand()
    {
        foreach (GameObject card in currentHand)
        {
            if (card != null) Destroy(card);
        }
        currentHand.Clear();
    }

    public IEnumerator AnimateClearHand()
    {
        currentHand.RemoveAll(card => card == null);
        yield return StartCoroutine(discard.AnimateDiscardHand(currentHand));
        currentHand.Clear();
        UpdateUI();
    }

    public void ClearHandReferencesOnly()
    {
        currentHand.Clear();
    }

    public List<GameObject> GetCurrentHandObjects()
    {
        currentHand.RemoveAll(card => card == null);
        return new List<GameObject>(currentHand);
    }

    public int GetDeckCount()
    {
        return deck.Count;
    }

    public void ShuffleDeck()
    {
        Shuffle(deck);
        UpdateUI();
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count);
            T tmp = list[i];
            list[i] = list[r];
            list[r] = tmp;
        }
    }

    // ================= UI =================
    public void UpdateAllCardCount() { }

    public void UpdateUI()
    {
        if (deckCountText != null)
        {
            foreach (var text in deckCountText)
            {
                if (text != null)
                    text.text = "" + deck.Count;
            }
        }
    }

    // Trả lá về tay khi effect thất bại
    public void ReturnCardToHand(GameObject go)
    {
        if (go == null) return;

        go.transform.SetParent(handParent, false);
        currentHand.Add(go);

        var cg = go.GetComponent<CanvasGroup>();
        if (cg != null) cg.blocksRaycasts = true;
        var drag = go.GetComponent<DraggableCard>();
        if (drag != null) drag.enabled = true;
        var disp = go.GetComponent<CardDisplay>();
        if (disp != null && disp.card_Button != null) disp.card_Button.interactable = true;

        handLayout.ArrangeCards(currentHand, true);
        UpdateUI();
    }

    public IEnumerator MoveDiscardToHand(List<CardInstance> cards)
    {
        if (cards == null || cards.Count == 0 || discard == null) yield break;

        int moved = 0;
        foreach (var card in cards)
        {
            if (card == null || !discard.discardPile.Remove(card)) continue;
            deck.Insert(0, card);
            moved++;
        }
        discard.UpdateDiscardCount();
        UpdateUI();

        if (moved > 0) yield return DrawCards(moved);
    }

}