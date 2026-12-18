using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MidMatch_Manager : MonoBehaviour
{
    public static MidMatch_Manager instance;

    [Header("References")]
    public Deck deck;
    public Discard discard;
    public ManaSystem manaSystem;
    public PlayerSelfCast playerSelfCast;

    [Header("Ref Later in game")]
    public EnemySystem enemySystem;
    public Player player;

    [HideInInspector] public int handSize;

    [Header("Animation/Timing")]
    public float waitAfterDiscardAnimations = 0.5f;
    public float waitBeforeRefill = 3f;

    private void Awake() => instance = this;

    // Button END TURN được gọi từ UI
    public void EndTurn()
    {
        if (GameStage.Instance.isBusy) return;
        if (player != null)
        {
            player.DecreaseEnemyConditions();
        }

        StartCoroutine(EndTurnRoutine());
        ManaSystem.instance.HideEndTurnNoti();
    }

    private IEnumerator EndTurnRoutine()
    {
        GameStage.Instance.SetBusy(true);
        UIManager.Instance.GameBusyStage();
        // 1. Chờ Action Queue
        yield return ActionQueue.Instance.WaitUntilIdle();
        // 2. Discard các lá bài còn trên tay
        var handObjects = new List<GameObject>(deck.GetCurrentHandObjects());
        foreach (GameObject cardGO in handObjects)
        {
            if (cardGO == null) continue;
            CardDisplay cd = cardGO.GetComponent<CardDisplay>();
            if (cd == null || cd.cardInstance == null) continue;

            if (cd.cardInstance.exhaustAtEndOfTurn)
                deck.RemoveCardFromCollection(cd.cardInstance);   // xóa hẳn khỏi allCards, không vào discard
            else
                discard.AddDirect(cd.cardInstance);
        }
        if (handObjects.Count > 0)
        {
            yield return StartCoroutine(discard.AnimateDiscardHand(handObjects));
            deck.ClearHandReferencesOnly();
        }
        yield return new WaitForSeconds(waitAfterDiscardAnimations);

        // Relic: hiệu ứng cuối lượt người chơi
        if (RelicManager.Instance != null && enemySystem != null)
            RelicManager.Instance.ApplyOnPlayerTurnEnd(enemySystem.enemies);
        // Skill cuối lượt: StoneSkin gain shield
        if (player != null)
            player.TriggerEndTurnSkills();

        // 3. Enemy Turn
        GameStage.Instance.StartEnemyTurn();
        if (player != null)
            player.DecreaseEnemyConditions();
        ActionQueue.Instance.Enqueue(new EnemyTurnAction());
        yield return ActionQueue.Instance.WaitUntilIdle();

        ActionQueue.Instance.ResetTurnCounters();
        // 4. Player Start Turn
        if (player != null)
        {
            player.TickTurnSkills();
            player.TriggerConditionEffects();
        }
        yield return new WaitForSeconds(0.5f);
        UIManager.Instance.endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "EndTurn";
        yield return StartCoroutine(TryDrawNextHand());
        enemySystem.SetAllEnemyIntentAction(false);
        deck.UpdateUI();
        if (discard != null)
            discard.UpdateDiscardCount();
        // 5. Hoàn thành lượt, chuyển về Player
        UIManager.Instance.UnBusyStage();
        GameStage.Instance.StartPlayerTurn();
    }

    private IEnumerator TryDrawNextHand()
    {
        if (manaSystem != null)
            manaSystem.StartTurn();
        if (RelicManager.Instance != null)
            RelicManager.Instance.ApplyOnPlayerTurnStart();
        int need = handSize;
        while (need > 0)
        {
            int available = deck.GetDeckCount();
            if (available > 0)
            {
                int drawNow = Mathf.Min(available, need);
                yield return StartCoroutine(deck.DrawCards(drawNow));
                need -= drawNow;
            }
            else
            {
                // Deck hết -> chờ trước khi refill
                yield return new WaitForSeconds(waitBeforeRefill);
                // Refill từ discard
                List<CardInstance> taken = discard.TakeAllCards();
                if (taken.Count > 0)
                {
                    deck.ReceiveCards(taken);
                    deck.ShuffleDeck();
                }
                else
                {
                    break;
                }
            }
        }
    }

}
