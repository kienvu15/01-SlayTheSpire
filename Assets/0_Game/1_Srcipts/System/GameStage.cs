using UnityEngine;
using System.Collections;
using TMPro;

public enum GamePhase
{
    GameStart,
    PlayerTurn,
    SuggestEndTurn,
    EnemyTurn,
    Busy,
    Victory,
    Defeat,
    FirstTimeOpenBag,
    FirstTimeBattle,
    BattleTime,
    Shop,
    OnCardPickUp
}

public enum UIPhase
{
    None,
    OnBattle,
    PickMECard,
    AfterBattle,
    NotReady,
}

public class GameStage : MonoBehaviour
{
    public static GameStage Instance;

    public UIPhase ui_Phase;
    public GamePhase CurrentPhase { get; private set; }
    public bool isBusy;

    private void Awake() => Instance = this;
    public void SetBusy(bool value) => isBusy = value;

    public void SetStage(GamePhase newStage)
    {
        CurrentPhase = newStage;

        switch (newStage)
        {
            case GamePhase.GameStart:
                OnGameStart();
                break;

            case GamePhase.FirstTimeBattle:
                FirstTimeBattle();
                break;

            case GamePhase.BattleTime:
                BattleTime();
                break;

            case GamePhase.PlayerTurn:
                OnPlayerTurn();
                break;

            case GamePhase.SuggestEndTurn:
                OnSuggestEndTurn();
                break;

            case GamePhase.EnemyTurn:
                OnEnemyTurn();
                break;

            case GamePhase.Busy:
                BusyStage();
                break;

            case GamePhase.Victory:
                StartCoroutine(OnVictory());
                break;

            case GamePhase.OnCardPickUp:
                OnCardPickUp();
                break;

            case GamePhase.Defeat:
                OnDefeat();
                break;
        }

        if (newStage != GamePhase.Busy)
            isBusy = false;
    }
    // Bussy
    public void BusyStage()
    {
        UIManager.Instance.GameBusyStage();
    }
    public void FirstTimeBattle()
    {
        UIManager.Instance.dungeon_Master.SetActive(false);
        UIManager.Instance.noti_Text.SetActive(false);
        UIManager.Instance.RelicDisplay_Panel.SetActive(true);

        ManaSystem.instance.ReActiveEnturnNoti();
        UIManager.Instance.ShowBagParent();

        UIManager.Instance.LeftHand_Content(true, false);
        UIManager.Instance.Bag_Content_Object.SetActive(false);
        UIManager.Instance.mana_Parent.SetActive(true);

        UIManager.Instance.bag_Button.onClick.RemoveAllListeners();
        UIManager.Instance.bag_Button.onClick.AddListener(UIManager.Instance.BagButton_CallBack_BattleStage);

        UIManager.Instance.Inventory_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Map_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Deck_Button.onClick.RemoveAllListeners();

        UIManager.Instance.Inventory_Button.onClick.AddListener(() => UIManager.Instance.ShowContent_BattleStage(0));
        UIManager.Instance.Map_Button.onClick.AddListener(() => UIManager.Instance.ShowContent_BattleStage(1));
        UIManager.Instance.Deck_Button.onClick.AddListener(() => UIManager.Instance.ShowContent_BattleStage(2));

        UIManager.Instance.Bagback_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Bagback_Button.onClick.AddListener(() => UIManager.Instance.MapBackButton_Battle());

        UIManager.Instance.endTurn_Button.onClick.AddListener(() => MidMatch_Manager.instance.EndTurn());
    }
    void BattleTime()
    {
        //ManaSystem.instance.HideEndTurnNoti();

        UIManager.Instance.LeftHand_Content(true, false);
        UIManager.Instance.Bag_Content_Object.SetActive(false);

        UIManager.Instance.manaAnim_Helper.AppearScale();
        UIManager.Instance.pileDeckAnim_Helper.AppearFromRight();
        UIManager.Instance.discardAnim_Helper.AppearFromRight();
        UIManager.Instance.playerHand_Anim_Helper.AppearMoveUp();
        //UIManager.Instance.mana_Parent.SetActive(true);

        UIManager.Instance.bag_Button.onClick.RemoveAllListeners();
        UIManager.Instance.bag_Button.onClick.AddListener(UIManager.Instance.BagButton_CallBack_BattleStage);

        UIManager.Instance.Inventory_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Map_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Deck_Button.onClick.RemoveAllListeners();

        UIManager.Instance.Inventory_Button.onClick.AddListener(() => UIManager.Instance.ShowContent_BattleStage(0));
        UIManager.Instance.Map_Button.onClick.AddListener(() => UIManager.Instance.ShowContent_BattleStage(1));
        UIManager.Instance.Deck_Button.onClick.AddListener(() => UIManager.Instance.ShowContent_BattleStage(2));

        UIManager.Instance.Bagback_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Bagback_Button.onClick.AddListener(() => UIManager.Instance.MapBackButton_Battle());

        UIManager.Instance.endTurn_Button.onClick.AddListener(() => MidMatch_Manager.instance.EndTurn());
    }

    private void OnGameStart()
    {
        UIManager.Instance.dungeon_Master.SetActive(true);
        UIManager.Instance.noti_Text.SetActive(true);

        ManaSystem.instance.EndTurn_Noti();
        UIManager.Instance.Embrace.SetActive(true);

        UIManager.Instance.bag_Button.onClick.AddListener(() => UIManager.Instance.FirstTime_Embrace());
    }

    private void OnPlayerTurn()
    {
        ui_Phase = UIPhase.OnBattle;
    }

    private void OnSuggestEndTurn()
    {
       // ManaSystem.instance.EndTurn_Noti();
    }

    private void OnEnemyTurn()
    {
        ui_Phase = UIPhase.NotReady;
    }

    public void StartPlayerTurn()
    {
        isBusy = false;
        CurrentPhase = GamePhase.PlayerTurn;

        //ManaSystem.instance.EndTurn_Noti();
    }

    public void StartEnemyTurn()
    {
        isBusy = true;
        CurrentPhase = GamePhase.EnemyTurn;

        //ManaSystem.instance.HideEndTurnNoti();
    }

    private IEnumerator OnVictory() 
    {
        UIManager.Instance.Bagback_Button.onClick.RemoveAllListeners(); 
        UIManager.Instance.Bagback_Button.onClick.AddListener(() => UIManager.Instance.MapBackButton());

        UIManager.Instance.discardAnim_Helper.DisappearToRight(1.5f);
        UIManager.Instance.pileDeckAnim_Helper.DisappearToRight(1.5f);

        UIManager.Instance.endTurn_Button_Glow.SetActive(false);
        UIManager.Instance.endTurn_Outline_Glow.SetActive(false);

        UIManager.Instance.manaAnim_Helper.DisappearMoveDown();

        Player.Instance.hpBar.gameObject.SetActive(false);
        Player.Instance.shieldBar.gameObject.SetActive(false);
        Player.Instance.ClearAllConditionsAndSkills();

        UIManager.Instance.playerHand_Anim_Helper.DisappearMoveDown();
        yield return new WaitForSeconds(0.3f);
        Deck.instance.DestroyAndClearHand();
        Deck.instance.EndBattleCleanup();
        Discard.Instance.Clear();

        UIManager.Instance.lootAnim_Helper.gameObject.SetActive(true);
        UIManager.Instance.lootContentHolder.SetActive(true);
        UIManager.Instance.lootAnim_Helper.AppearFade(0.3f);

        UIManager.Instance.endTurn_Button.onClick.RemoveAllListeners();
        UIManager.Instance.endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "Skip Loot";
        UIManager.Instance.endTurn_Button.onClick.AddListener(() => UIManager.Instance.StartCoroutine(UIManager.Instance.DeactiveLootPanel()));

        var loots = LootGenerator.Instance.GenerateLoot();
        LootGenerator.Instance.lootPanel.Show(loots);
    }

    private void OnCardPickUp()
    {
        UIManager.Instance.RelicDisplay_Panel.SetActive(false);

        UIManager.Instance.bag_Button.onClick.RemoveAllListeners();
        UIManager.Instance.bag_Button.onClick.AddListener(() => UIManager.Instance.BagButton_CallBack_PickMeCard());

        UIManager.Instance.Bagback_Button.onClick.RemoveAllListeners();
        UIManager.Instance.Bagback_Button.onClick.AddListener(() => UIManager.Instance.MapBackButton_PickMeCard());
    }

    private void OnDefeat() { }
}