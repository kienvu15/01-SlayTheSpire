using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardCollection_OnRun : MonoBehaviour
{
    [Header("References")]
    public Deck deck;
    public GameObject cardDisplayPrefab;
    public GameObject conditionPrefab;

    public Transform contentParent;

    public Transform conditionParent;
    public ConditionIconDatabase conditionDb;

    [Header("UI")]
    public Button removeButton;
    private CardDisplay currentSelectedCard;

    public static bool firstTimeOpen = false;
    private List<GameObject> spawnedCards = new List<GameObject>();
    private List<GameObject> spawnedConditions = new List<GameObject>();
    
    private void OnEnable()
    {
        RefreshPanel();
    }
    private void OnDisable()
    {
        ClearConditions();

        if (currentSelectedCard != null)
        {
            currentSelectedCard.transform.DOKill();
            currentSelectedCard.transform.localScale = Vector3.one;
            currentSelectedCard.outline_Glow.SetActive(false);
            currentSelectedCard = null;
        }
    }

    public void RefreshPanel()
    {
        foreach (var obj in spawnedCards)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedCards.Clear();

        if (deck == null) return;

        List<CardInstance> allCards = deck.GetAllCards();

        foreach (CardInstance instance in allCards)
        {
            GameObject newCard = Instantiate(cardDisplayPrefab, contentParent);
            CardDisplay display = newCard.GetComponent<CardDisplay>();
            if (display == null) continue;

            Canvas canvas = newCard.GetComponent<Canvas>();
            if (canvas != null)
                canvas.overrideSorting = false;

            display.LoadCard(instance);   // truyền instance để giữ level

            Button btn = newCard.GetComponentInChildren<Button>();
            if (btn != null)
                btn.onClick.AddListener(() => OnCard_Clicked(display));

            spawnedCards.Add(newCard);
        }
    }

    public void RefreshPanel(Transform parent, System.Action<CardDisplay> onCardClickedCallback)
    {
        foreach (var obj in spawnedCards)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedCards.Clear();

        if (deck == null) return;

        List<CardInstance> allCards = deck.GetAllCards();

        foreach (CardInstance instance in allCards)
        {
            GameObject newCard = Instantiate(cardDisplayPrefab, parent);
            CardDisplay display = newCard.GetComponent<CardDisplay>();
            if (display == null) continue;

            Canvas canvas = newCard.GetComponent<Canvas>();
            if (canvas != null)
                canvas.overrideSorting = false;

            display.LoadCard(instance);   // truyền instance để giữ level

            Button btn = newCard.GetComponentInChildren<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() =>
                {
                    OnCard_Clicked(display); // Vẫn gọi hiển thị thông tin nếu muốn
                    onCardClickedCallback?.Invoke(display); // Gọi logic riêng (ví dụ: chọn để xóa)
                });
            }

            spawnedCards.Add(newCard);
        }
    }

    public void OnCard_Clicked(CardDisplay pickedCard)
    {
        if (pickedCard == null) return;

        // Reset card trước đó
        if (currentSelectedCard != null && currentSelectedCard != pickedCard)
        {
            currentSelectedCard.outline_Glow.SetActive(false);

            currentSelectedCard.transform
                .DOScale(1f, 0.15f)
                .SetEase(Ease.OutQuad);
        }

        currentSelectedCard = pickedCard;

        // Highlight card hiện tại
        pickedCard.outline_Glow.SetActive(true);

        pickedCard.transform
            .DOScale(1.08f, 0.15f)
            .SetEase(Ease.OutBack);

        UIManager.Instance.CardInfo_Help(true);
        firstTimeOpen = true;

        ShowConditions(pickedCard.cardInstance);
        UIManager.Instance.Init_CardInfor(pickedCard);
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

}
