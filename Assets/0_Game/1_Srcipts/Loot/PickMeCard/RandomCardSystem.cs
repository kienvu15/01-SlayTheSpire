using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using TMPro;

public class RandomCardSystem : MonoBehaviour
{
    public static RandomCardSystem Instance;

    [Header("Card")]
    public AllCardData allCardDatabase;
    public Transform card_Reward_SlotsParent;
    public GameObject cardDisplayPrefab;
    public CardHolder cardHolder;
    public Deck deck;
    public CanvasGroup canvasGroup;
    public Transform animationLayer;

    [Header("Cnditon")]
    public GameObject conditionPrefab;
    public Transform conditionParent;
    public ConditionIconDatabase conditionDb;
    public Transform player_Info;

    [Header("VFX")]
    public GameObject disappearVFXPrefab;

    [Header("Highlight")]
    public float selectedScale = 1.08f;
    public float highlightDuration = 0.2f;
    public static bool firstTimeOpen = false;
    private CardDisplay selectedCard;
    private CardData selectedCardData;

    [Header("Buttons")]
    public Button confirmButton;
    public Button skipButton;

    public CardData SelectedCardData => selectedCardData;
    private List<CardData> pickMe_Card = new List<CardData>();
    private LootItemUI callingLootButton;
    private List<GameObject> spawnedConditions = new List<GameObject>();
    private bool hasGeneratedCards = false;
    private bool isProcessing = false;

    private void Awake() => Instance = this;

    void OnEnable()
    {
        skipButton.onClick.AddListener(SkipButon_Helper);

        confirmButton.interactable = false;
        confirmButton.GetComponentInChildren<TextMeshProUGUI>().alpha = 0.5f;
        confirmButton.onClick.AddListener( ()=> ConfirmSelectedCard());
    }

    public void GeneratePickMeCard(LootItemUI callingButton)
    {
        callingLootButton = callingButton;
        // Đã generate rồi thì giữ nguyên các lá cũ
        if (hasGeneratedCards)
        {
            return;
        }
        hasGeneratedCards = true;
        foreach (Transform child in card_Reward_SlotsParent)
            Destroy(child.gameObject);

        pickMe_Card.Clear();
        selectedCard = null;
        selectedCardData = null;
        if (confirmButton != null)
            confirmButton.interactable = true;
        for (int i = 0; i < 3; i++)
        {
            CardData randomCard = allCardDatabase.GetRandomCard();
            if (randomCard == null) continue;
            pickMe_Card.Add(randomCard);
            GameObject slot = Instantiate(cardDisplayPrefab,card_Reward_SlotsParent);
            CardDisplay display = slot.GetComponent<CardDisplay>();
            display.LoadCard(randomCard);
            display.Init(randomCard, cardHolder);
            display.canvas.sortingOrder = 505;
            Button button = slot.GetComponentInChildren<Button>(true);
            if (button != null)
            {
                CardDisplay capturedDisplay = display;
                button.interactable = true;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>SelectCard(capturedDisplay));
            }
        }
    }

    public void ConfirmSelectedCard()
    {
        if (selectedCard == null)
        {
            return;
        }
        if (isProcessing)
        {
            return;
        }
        isProcessing = true;
        if (confirmButton != null)
            confirmButton.interactable = false;
        StartCoroutine(OnCardSelected(selectedCard));


    }

    public void SkipButon_Helper()
    {
        DeselectCard();
        ClearConditions();

        if (confirmButton != null)
            confirmButton.interactable = true;

        UIManager.Instance.DeActivePickMeCard();
        UIManager.Instance.CardInfo_Help(false);
    }

    // ================= SELECT CARD =================
    public void SelectCard(CardDisplay display)
    {
        if (display == null) return;
        // Click lại lá đang được chọn -> bỏ chọn
        if (selectedCard == display)
        {
            DeselectCard();
            UIManager.Instance.CardInfo_Help(false);
            ClearConditions();
            return;
        }
        UIManager.Instance.CardInfo_Help(true);
        firstTimeOpen = true;

        confirmButton.interactable = true;
        confirmButton.GetComponentInChildren<TextMeshProUGUI>().alpha = 1f;

        // Tắt highlight và Glow của lá cũ
        if (selectedCard != null)
        {
            selectedCard.outline_Glow.SetActive(false);

            selectedCard.transform.DOKill();
            selectedCard.transform.DOScale(1f, highlightDuration);
        }
        // Cập nhật lá mới
        selectedCard = display;
        selectedCardData = display.cardData;
        ShowConditions(display.cardInstance);
        UIManager.Instance.Init_CardInfor(display);
        // Bật Glow lá mới
        display.outline_Glow.SetActive(true);

        display.transform.DOKill();
        display.transform.DOScale(selectedScale,highlightDuration).SetEase(Ease.OutBack);
    }

    public void ShowConditions(CardInstance card)
    {
        ClearConditions();
        if (card == null || conditionPrefab == null || conditionParent == null || conditionDb == null)
            return;
        foreach (ConditionType type in card.data.GetKeywords(card.level))
        {
            if (!conditionDb.TryGet(type, out var entry)) continue;
            GameObject go = Instantiate(conditionPrefab, conditionParent);
            go.GetComponent<ConditionInfoItem>().Setup(
                conditionDb.GetDisplayName(type),
                entry.description,
                DescriptionFormatter.GetColor(type),
                entry.icon);
            spawnedConditions.Add(go);
        }
    }

    public void ClearConditions()
    {
        foreach (var go in spawnedConditions)
            if (go != null) Destroy(go);
        spawnedConditions.Clear();
    }

    public void DeselectCard()
    {
        if (selectedCard != null)
        {
            selectedCard.outline_Glow.SetActive(false);
            selectedCard.transform.DOKill();
            selectedCard.transform.DOScale(1f, highlightDuration);
        }
        selectedCard = null;
        selectedCardData = null;

        confirmButton.interactable = false;
        confirmButton.GetComponentInChildren<TextMeshProUGUI>().alpha = 0.5f;
    }

    public IEnumerator OnCardSelected(CardDisplay pickedCard)
    {
        if (pickedCard == null)
        {
            isProcessing = false;
            yield break;
        }
        RectTransform rect = pickedCard.GetComponent<RectTransform>();

        if (rect == null || player_Info == null || animationLayer == null)
        {
            isProcessing = false;
            yield break;
        }
        GameObject go = pickedCard.gameObject;
        // Giữ nguyên vị trí và scale trên màn hình
        Vector3 worldPosition = rect.position;
        Vector3 startScale = rect.lossyScale;
        // 2. Tách card khỏi Layout Group
        rect.SetParent(animationLayer, true);
        rect.position = worldPosition;
        // Đưa card lên trên cùng
        rect.SetAsLastSibling();
        // 3. Ẩn toàn bộ Reward UI
        DeselectCard();
        ClearConditions();
        UIManager.Instance.CardInfo_Help(false);
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        confirmButton.onClick.RemoveAllListeners();
        confirmButton.interactable = true;
        confirmButton.GetComponentInChildren<TextMeshProUGUI>().alpha = 1f;
        UIManager.Instance.endTurn_Button.GetComponentInChildren<TextMeshProUGUI>().text = "Skip Loot";
        UIManager.Instance.endTurn_Button.onClick.AddListener(() => UIManager.Instance.StartCoroutine(UIManager.Instance.DeactiveLootPanel()));

        skipButton.onClick.RemoveAllListeners();
        skipButton.gameObject.SetActive(false);

        if (callingLootButton != null)
            callingLootButton.FinalizeLooting();
        // 4. Chuẩn bị animation
        RectTransform target = player_Info.GetComponent<RectTransform>();
        Vector3 start = rect.localPosition;
        Vector3 end = animationLayer.InverseTransformPoint(target.position);
        Vector3 impact = end + new Vector3(
            -Random.Range(90f, 100f),
             Random.Range(200f, 500f),
             0f
        );
        const float arcHeight = 150f;
        const float sideSwing = -50f;
        Vector3 control1 = (start + impact) * 0.5f + new Vector3(sideSwing, arcHeight, 0f);
        Vector3 tangent = impact - control1;
        Vector3 control2 = impact + tangent * 0.35f;
        const float duration = 0.8f;
        const float arcPortion = 0.7f;
        const float popScale = 1.15f;
        // Chuyển scale từ world scale sang local scale của animationLayer
        Vector3 initialScale = rect.localScale;
        // 5. Animation
        Tween tween = DOVirtual.Float(0f, 1f, duration, p =>
        {
            if (rect == null) return;
            Vector3 position;
            if (p <= arcPortion)
            {
                float t = p / arcPortion;
                float u = 1f - t;
                position = u * u * start + 2f * u * t * control1 + t * t * impact;
            }
            else
            {
                float t = (p - arcPortion) / (1f - arcPortion);
                float u = 1f - t;
                position = u * u * u * impact + 3f * u * u * t * control2 + 3f * u * t * t * end + t * t * t * end;
            }
            rect.localPosition = position;
            float scale;
            if (p < 0.05f)
            {
                scale = Mathf.Lerp(1f, popScale, p / 0.05f);
            }
            else
            {
                scale = Mathf.Lerp(popScale,0f,(p - 0.05f) / 0.95f);
            }
            rect.localScale = initialScale * scale;

        })
        .SetEase(Ease.Linear)
        .SetLink(go);
        // 6. Chờ animation hoàn tất
        yield return tween.WaitForCompletion();
        if (go == null) yield break;
        // 7. Nhận bài
        cardHolder.AddCard(pickedCard.cardInstance); hasGeneratedCards = false;
        deck.UpdateAllCardCount();
        // 8. Hoàn tất Loot
        Destroy(go);
        selectedCard = null;
        selectedCardData = null;
        gameObject.SetActive(false);
        isProcessing = false;
    }

}