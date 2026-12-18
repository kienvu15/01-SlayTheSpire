using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("PlayerHand_Content")]
    [SerializeField] public Button bag_Button;
    public GameObject endTurn_Parent;
    [SerializeField] public Button endTurn_Button;
    public GameObject endTurn_Button_Glow;
    public GameObject endTurn_Outline_Glow;
    [SerializeField] public GameObject drawPile_Button;
    [SerializeField] public GameObject discardPile_Button;
    [SerializeField] private GameObject enterRoom_Parent;
    public Button enterRoomButton;
    public TextMeshProUGUI enterRoom_Text;
    public Button backMap_Button;
    public GameObject mana_Parent;
    public GameObject Skip_Parent;
    public Button skip_Button;
    public GameObject manaParent;

    [Header("CardInfo_Help")]
    [SerializeField] private GameObject card_NameT;
    [SerializeField] private GameObject manaObject;
    [SerializeField] private GameObject manaTextT;
    [SerializeField] public GameObject default_Disciption;
    [SerializeField] private GameObject upgrade_Disciption;
    [SerializeField] private TextMeshProUGUI goldTxt;

    [Header("Bag Content Panels")]
    public GameObject[] contentPanels;
    public GameObject[] buttonGlows;
    public GameObject[] buttonParent;
    public Button Inventory_Button;
    public Button Map_Button;
    public Button Deck_Button;
    public Button Bagback_Button;

    [Header("Context Visual")]
    [SerializeField] private GameObject Map_Visual_GameObject;
    [SerializeField] public GameObject Bag_Content_Object;
    [SerializeField] private GameObject Player_Hand;
    [SerializeField] private GameObject Relic_Game_Run;

    [Header("Helper")]
    public GameObject Embrace;
    public GameObject dungeon_Master;
    public GameObject noti_Text;

    [Header("Ref")]
    public MidMatch_Manager midMatch_Manager;
    public Transform Instaniate_Helper_Transform;
    public Animator PlayerTurn_Noti;
    public GameObject slotManager;
    public GameObject RelicDisplay_Panel;
    public CanvasGroup hand_CanvasGroup;
    public TextMeshProUGUI[] textAplha_Busy_Help;

    [Header("Enter Room Effects")]
    public GameObject enterRoom_ButtonGlow;
    public GameObject enterRoom_ButtonOutline;
    public CanvasGroup glowCanvas;
    public CanvasGroup outlineCanvas;

    private Tween glowTween;
    private Tween outlineTween;

    [Header("Loot")]
    public GameObject lootContentHolder;

    [Header("Scale Icon")]
    [SerializeField] private Transform goldIcon;

    [Header("Loot")]
    public GameObject lootParent;
    public GameObject lootHolder;
    public GameObject lootPanel;
    [SerializeField] private GameObject pickMeCardPanel;

    [Header("UI Anim Helper")]
    public UIAnimHelper EndTurnAnim_Helper;
    public UIAnimHelper discardAnim_Helper;
    public UIAnimHelper pileDeckAnim_Helper;
    public UIAnimHelper manaAnim_Helper;
    public UIAnimHelper playerHand_Anim_Helper;
    public UIAnimHelper lootAnim_Helper;
    public UIAnimHelper bagContainer;

    [Header("Visual Helper")]
    public Animator HP_Info;
    public Image hpCriticalImage;
    public CanvasGroup hpCriticalCanvasGroup;
    public Transform block_info;

    [Header("Transition")]
    public Animator Transition_Animator;
    public Animator Transition_Animator_OnGame;

    /// <summary>
    /// ///
    /// </summary>

    [Header("Floor")]
    private int floor;
    public TextMeshProUGUI floorCount;
    public GameObject BG;
    public GameObject BattlleUIHolder;

    [Header("PileDeck")]
    public GameObject pileDeck;
    public Deck deck;
    public ParticleSystem pileDeckParticle;

    [Header("Discard")]
    public GameObject discard;
    public Discard discardScript;
    public ParticleSystem discardParticle;



    [Header("Shop")]
    public GameObject Shop;
    public GameObject ShopDialogue;
    public RectTransform serviceButton;
    public GameObject leaveShopButton;
    public GameObject removeService;
    public NewShopSystem newShopSystem;
    public GameObject PlaySelftCast;

    [Header("Button")]
    public GameObject HandPlayerBottom;
    public RectTransform endButton;
    public RectTransform manaHolder;
    public RectTransform hand;




    [Header("Animation Settings")]
    public GameObject flyingCardPrefab;
    public Transform animationLayer;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        backMap_Button.onClick.AddListener(BackButton);
        //bag_Button.onClick.AddListener(BagButton_CallBack);
        endTurn_Button.onClick.AddListener(()=>FirstTime_Embrace());
        Bagback_Button.onClick.AddListener(() => MapBackButton());

        //
        //Inventory_Button.onClick.AddListener(() => ShowContent(0));
        Map_Button.onClick.AddListener(() => ShowContent(1));
        //Deck_Button.onClick.AddListener(() => ShowContent(2));

    }

    #region BusyStage
    public void GameBusyStage()
    {
        hand_CanvasGroup.interactable = false;
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "EnemyTurn";
        foreach (var obj in textAplha_Busy_Help)
        {
            obj.alpha = 0.5f;
        }
    }
    public void UnBusyStage()
    {
        hand_CanvasGroup.interactable = true;
        foreach (var obj in textAplha_Busy_Help)
        {
            obj.alpha = 1f;
        }
    }
    #endregion
    #region LeftHand_Content
    public void LeftHand_Content(bool group1, bool group2)
    {
        endTurn_Button.gameObject.SetActive(group1);
        drawPile_Button.SetActive(group1);
        discardPile_Button.SetActive(group1);

        enterRoom_Parent.SetActive(group2);
        backMap_Button.gameObject.SetActive(group2);
    }
    public void EnturnButton_Helper()
    {
        endTurn_Button.onClick.RemoveAllListeners();
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "End Turn";
    }
    public void Enter_Room_Button_Helper(bool interact)
    {
        //enterRoomButton.interactable = interact;
        if (enterRoom_Text != null)
            enterRoom_Text.alpha = interact ? 1f : 0.5f;
        bool showEffect = interact &&
            GameStage.Instance.ui_Phase != UIPhase.OnBattle;
        FadeObject(enterRoom_ButtonGlow, glowCanvas, ref glowTween, showEffect);
        FadeObject(enterRoom_ButtonOutline, outlineCanvas, ref outlineTween, showEffect);
    }
    private void FadeObject(GameObject obj, CanvasGroup canvasGroup, ref Tween tween, bool show)
    {
        if (obj == null || canvasGroup == null) return;
        tween?.Kill();
        if (show)
        {
            obj.SetActive(true);
            tween = canvasGroup.DOFade(1f, 1.3f).SetEase(Ease.OutQuad);
        }
        else
        {
            if (!obj.activeSelf) return;
            tween = canvasGroup.DOFade(0f, 0.6f).SetEase(Ease.InSine)
            .OnComplete(() =>
            {
                obj.SetActive(false);
            });
        }
    }
    public void PlayerHand(bool stage)
    {
        Player_Hand.SetActive(stage);
    }
    #endregion
    #region CardInfo_Help
    public void CardInfo_Help(bool stage)
    {
        card_NameT.SetActive(stage);
        //manaParent.SetActive(stage);
        default_Disciption.SetActive(stage);
        upgrade_Disciption.SetActive(stage);
    }
    public void Init_CardInfor(CardDisplay cardDisplay)
    {
        card_NameT.GetComponent<TextMeshProUGUI>().text = cardDisplay.card_Name.text;
        manaTextT.GetComponent<TextMeshProUGUI>().text = cardDisplay.mana_ConsumeText.text;
        default_Disciption.GetComponent<TextMeshProUGUI>().text = "Default: " + cardDisplay.descriptionText.text;
        upgrade_Disciption.GetComponent<TextMeshProUGUI>().text = "Upgrade: " + cardDisplay.descriptionText.text;
    }
    public void Init_CardInfor(CardDisplay cardDisplay, CardData data)
    {
        card_NameT.GetComponent<TextMeshProUGUI>().text = cardDisplay.card_Name.text;
        manaTextT.GetComponent<TextMeshProUGUI>().text = cardDisplay.mana_ConsumeText.text;
        default_Disciption.GetComponent<TextMeshProUGUI>().text = "Default: " + cardDisplay.descriptionText.text;
        upgrade_Disciption.GetComponent<TextMeshProUGUI>().text = "Upgrade: " + cardDisplay.descriptionText.text;
        goldTxt.text = data.goldCost.ToString();
    }
    public void Clear_Init_CardInfor()
    {
        card_NameT.GetComponent<TextMeshProUGUI>().text = "";
        manaTextT.GetComponent<TextMeshProUGUI>().text = "";
        default_Disciption.GetComponent<TextMeshProUGUI>().text = "";
        upgrade_Disciption.GetComponent<TextMeshProUGUI>().text = "";
        //manaParent.SetActive(false);
    }
    #endregion
    #region RelicInfo_Help
    public void RelicInfo_Help(bool stage)
    {
        card_NameT.SetActive(stage);
        manaObject.SetActive(false);
        //manaTextT.SetActive(stage);
        default_Disciption.SetActive(stage);
        upgrade_Disciption.SetActive(stage);
    }
    public void Init_RelicInfor(RelicInstance instance)
    {
        if (instance == null || instance.relicData == null) return;

        Relic relic = instance.relicData;
        card_NameT.GetComponent<TextMeshProUGUI>().text = relic.relicName;
        default_Disciption.GetComponent<TextMeshProUGUI>().text =
            relic.defaultDescription;
        upgrade_Disciption.GetComponent<TextMeshProUGUI>().text =
            relic.upgradeDescription;
    }
    public void Init_RelicInforShop(RelicInstance instance)
    {
        if (instance == null || instance.relicData == null) return;

        Relic relic = instance.relicData;
        card_NameT.GetComponent<TextMeshProUGUI>().text = relic.relicName;
        goldTxt.text = relic.gold_Buy.ToString();
        default_Disciption.GetComponent<TextMeshProUGUI>().text =
            relic.defaultDescription;
        upgrade_Disciption.GetComponent<TextMeshProUGUI>().text =
            relic.upgradeDescription;
    }
    #endregion
    #region Bag
    // BattleStage
    public void BagButton_CallBack_BattleStage()
    {
        Bag_Content_Object.SetActive(true);
        bagContainer.AppearMoveUp();

        EndTurnAnim_Helper.DisappearToRight();
        pileDeckAnim_Helper.DisappearToRight();
        discardAnim_Helper.DisappearToRight();
        manaAnim_Helper.DisappearMoveDown();
        playerHand_Anim_Helper.DisappearMoveDown();

        slotManager.SetActive(false);
        RelicDisplay_Panel.SetActive(false);

        Bagback_Button.onClick.RemoveAllListeners();
        Bagback_Button.onClick.AddListener(() => Close_BagButton_CallBack_BattleStage());

        bag_Button.onClick.RemoveAllListeners();
        bag_Button.onClick.AddListener(() => Close_BagButton_CallBack_BattleStage());
    }
    public void Close_BagButton_CallBack_BattleStage()
    {
        bagContainer.DisappearMoveDown();

        EndTurnAnim_Helper.AppearFromRight();
        pileDeckAnim_Helper.AppearFromRight();
        discardAnim_Helper.AppearFromRight();
        manaAnim_Helper.AppearMoveUp();
        playerHand_Anim_Helper.AppearMoveUp();

        slotManager.SetActive(true);
        RelicDisplay_Panel.SetActive(true);
       
        CardInfo_Help(false);
        RelicDisplay.DeselectCurrent();

        bag_Button.onClick.RemoveAllListeners();
        bag_Button.onClick.AddListener(() => BagButton_CallBack_BattleStage());
    }

    // PickMeCard
    public void BagButton_CallBack_PickMeCard()
    {
        Bag_Content_Object.SetActive(!Bag_Content_Object.activeSelf);

        endTurn_Parent.SetActive(!Bag_Content_Object.activeSelf);
        skip_Button.gameObject.SetActive(!Bag_Content_Object.activeSelf);
        CardInfo_Help(!Bag_Content_Object.activeSelf);
        RandomCardSystem.Instance.DeselectCard();

        if (Bag_Content_Object.activeSelf == false)
        {
            CardInfo_Help(false);
            RelicDisplay.DeselectCurrent();
        }
    }
    public void MapBackButton_PickMeCard() 
    {
        Bag_Content_Object.SetActive(false);
        endTurn_Parent.SetActive(true);
        endTurn_Button.gameObject.SetActive(true);
        skip_Button.gameObject.SetActive(true);

        CardInfo_Help(false);
        RelicDisplay.DeselectCurrent();

        endTurn_Button_Glow.SetActive(true);
        endTurn_Outline_Glow.SetActive(true);

        //slotManager.SetActive(true);
    }
    public void ShowContent_BattleStage(int index)
    {
        for (int i = 0; i < contentPanels.Length; i++)
        {
            contentPanels[i].SetActive(i == index);
        }
        for (int i = 0; i < buttonGlows.Length; i++)
        {
            buttonGlows[i].SetActive(i == index);
        }
        if (index == 1 || index ==0)
        {
            CardInfo_Help(false);
        }
    }
    public void ShowContent(int index)
    {
        for (int i = 0; i < contentPanels.Length; i++)
        {
            contentPanels[i].SetActive(i == index);
        }
        for (int i = 0; i < buttonGlows.Length; i++)
        {
            buttonGlows[i].SetActive(i == index);
        }

        if (index == 1)
        {
            LeftHand_Content(false, true);
        }

        if (index == 1)
        {
            CardInfo_Help(false);
        }
    }
    public void ShowBagParent()
    {
        foreach(var ob in buttonParent)
        {
            ob.SetActive(true);
        }
        ShowContent(0);
    }
    #endregion
    #region Pile_Helper_Scroll View
    public void LeftHand_Content_Help(bool group1, bool group2)
    {
        endTurn_Button.gameObject.SetActive(group1);
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "Take".ToString();

        drawPile_Button.SetActive(group2);
        discardPile_Button.SetActive(group2);
        enterRoom_Parent.gameObject.SetActive(group2);
        backMap_Button.gameObject.SetActive(group2);
    }
    public void Context(bool stage, bool stage2)
    {
        card_NameT.SetActive(stage2);
        manaObject.SetActive(stage2);
        manaTextT.SetActive(stage2);

        default_Disciption.SetActive(stage);
        default_Disciption.GetComponent<TextMeshProUGUI>().text = "Choose your path".ToString();

        upgrade_Disciption.SetActive(stage2);
    }
    #endregion
    #region Button Helper
    public void EndTurn_OnClick()
    {
        endTurn_Button.onClick.AddListener(() => midMatch_Manager.EndTurn());
    }
    #endregion
    #region Map_Controller
    public void FirstTime_Embrace()
    {
        Bag_Content_Object.SetActive(true);
        bagContainer.AppearFromLeft();
        endTurn_Button_Glow.SetActive(false);
        endTurn_Outline_Glow.SetActive(false);
        LeftHand_Content(false, true);
        Relic_Game_Run.SetActive(false);
        for (int i = 0; i < buttonGlows.Length; i++)
        {
            buttonGlows[i].SetActive(i == 1);
        }
        bag_Button.onClick.RemoveAllListeners();
        bag_Button.onClick.AddListener(() => MapBackButton());  
    }
    public void MapBackButton() 
    {
        Debug.Log("The Box");
        bagContainer.DisappearToLeft();
        endTurn_Parent.SetActive(true);
        endTurn_Button.gameObject.SetActive(true);

        enterRoom_Parent.gameObject.SetActive(false);
        backMap_Button.gameObject.SetActive(false);

        CardInfo_Help(false);
        RelicDisplay.DeselectCurrent();

        Relic_Game_Run.SetActive(true);
        endTurn_Button_Glow.SetActive(true);
        endTurn_Outline_Glow.SetActive(true);

        slotManager.SetActive(true);
        bag_Button.onClick.RemoveAllListeners();
        bag_Button.onClick.AddListener(() => FirstTime_Embrace());
    }

    public void MapBackButton_Battle()
    {
        bagContainer.DisappearMoveDown();
        //Bag_Content_Object.SetActive(false);
        endTurn_Parent.gameObject.SetActive(true);
        manaParent.SetActive(true);
        LeftHand_Content(true, false);
        CardInfo_Help(false);
        RelicDisplay.DeselectCurrent();
        slotManager.SetActive(true);
        Relic_Game_Run.SetActive(true);
        Player_Hand.SetActive(true);
    }
    public void BackButton()
    {
        Bag_Content_Object.SetActive(false);
        endTurn_Button.gameObject.SetActive(true);
        enterRoom_Parent.gameObject.SetActive(false);
        backMap_Button.gameObject.SetActive(false);
        //LeftHand_Content(true, false);
        Relic_Game_Run.SetActive(true);
        endTurn_Button_Glow.SetActive(true);
        endTurn_Outline_Glow.SetActive(true);
    }
    #endregion
    #region Helper
    public void PlayerTurnNoti()
    {
        PlayerTurn_Noti.SetTrigger("TurnNoti");
    }
    #endregion
    #region aniamtion gold collect
    public void AnimationGold()
    {
        goldIcon.DOKill();
        goldIcon.localScale = Vector3.one;
        goldIcon.DOScale(1.2f, 0.15f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                goldIcon.DOScale(1f, 0.15f).SetEase(Ease.InQuad);
            });
    }
    #endregion
    #region aniamtion pick me card
    public void ActivePickMeCardPanel()
    {
        endTurn_Button.onClick.RemoveAllListeners();
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "Select";
        endTurn_Button.interactable = false;
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().alpha = 0.5f;

        pickMeCardPanel.SetActive(true);
        Skip_Parent.SetActive(true);

        endTurn_Parent.SetActive(true);
        endTurn_Button.gameObject.SetActive(true);
    }

    public void SelectButton_Helper()
    {
        endTurn_Button.interactable = true;
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().alpha = 1f;
    }

    public void AnimateCardFly(RectTransform startCard,RectTransform targetRect,System.Action onComplete = null)
    {
        if (startCard == null || targetRect == null) return;
        RectTransform cardRect = startCard;
        Vector3 startWorldPos = cardRect.position;
        Vector3 targetWorldPos = targetRect.position;
        // Đưa card lên Canvas animation
        cardRect.SetParent(animationLayer, true);
        cardRect.SetAsLastSibling();
        cardRect.position = startWorldPos;
        cardRect.DOKill();
        Sequence seq = DOTween.Sequence();
        // Bay đến Deck
        seq.Join(
            cardRect.DOMove(targetWorldPos, 0.8f)
                .SetEase(Ease.InBack)
        );
        // Thu nhỏ dần
        seq.Join(
            cardRect.DOScale(Vector3.zero, 0.8f)
                .SetEase(Ease.InBack)
        );
        seq.OnComplete(() =>
        {
            Destroy(cardRect.gameObject);
            onComplete?.Invoke();
        });
    }
    public void DeActivePickMeCard()
    {
        Skip_Parent.SetActive(false);
        pickMeCardPanel.SetActive(false);
        CardInfo_Help(false);
    }
    #endregion
    #region loot
    public IEnumerator DeactiveLootPanel()
    {
        if (lootPanel != null)
        {
            lootPanel.SetActive(false);
            lootParent.SetActive(false);
        }
        endTurn_Button.onClick.RemoveAllListeners();
        endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "Embrace";


        endTurn_Button_Glow.SetActive(true);
        endTurn_Outline_Glow.SetActive(true);

        endTurn_Button_Glow.GetComponent<CanvasGroup>().alpha = 1f;
        endTurn_Outline_Glow.GetComponent<CanvasGroup>().alpha = 1f;

        GameStage.Instance.ui_Phase = UIPhase.None;
        yield return new WaitForSeconds(1f);
        endTurn_Button.onClick.AddListener(() => ContinueMap());
    }

    public void ContinueMap()
    {
        endTurn_Button_Glow.SetActive(false);
        endTurn_Outline_Glow.SetActive(false);

        Bag_Content_Object.SetActive(true);
        ShowContent(1);
    }

    public void CheckAndCloseLootPanel(Transform holder)
    {
        StartCoroutine(CheckAndCloseLootPanelCoroutine(holder));
    }
    private IEnumerator CheckAndCloseLootPanelCoroutine(Transform holder)
    {
        yield return null;

        if (holder != null && holder.childCount <= 0)
        {
            Debug.Log("Card loot finished. Loot panel closed.");
            StartCoroutine(DeactiveLootPanel());
        }
    }
    #endregion

    

    #region Floor
    public void CrawlerFloor()
    {
        floor++;
        floorCount.text = floor + "th Floor";
    }
    #endregion
}
