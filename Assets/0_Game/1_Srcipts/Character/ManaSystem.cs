using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ManaSystem : MonoBehaviour
{
    public static ManaSystem instance;

    [Header("Mana Settings")]
    public int maxMana = 10;            // mana tối đa gốc từ CharacterData
    public int bonusMaxMana = 0;        // bonus từ relic
    public int currentMana = 0;
    public int manaPerTurn = 1;

    public TextMeshProUGUI ManaText;
    public Image Mana_Icon;
    public Animator mana_Anim;
    public GameObject glow_Object;

    [Header("Anim Helper")]
    [SerializeField] private GameObject Glow;
    [SerializeField] private GameObject GlowAnim;

    [SerializeField] private float fadeDuration = 0.25f;

    public int TotalMaxMana => maxMana + bonusMaxMana;
    private CanvasGroup glowCanvas;
    private CanvasGroup glowAnimCanvas;

    private Tween glowTween;
    private Tween glowAnimTween;

    private void Awake()
    {
        instance = this;

        glowCanvas = Glow.GetComponent<CanvasGroup>();
        glowAnimCanvas = GlowAnim.GetComponent<CanvasGroup>();

        glowCanvas.alpha = 0;
        glowAnimCanvas.alpha = 0;

        Glow.SetActive(false);
        GlowAnim.SetActive(false);
    }

    public void InitMana(CharacterData playerData)
    {
        maxMana = playerData.maxMana;
        currentMana = playerData.startMana;
        manaPerTurn = playerData.manaPerTurn;
        UpdateManaUI();
    }
    public void AddMaxManaBonus(int delta)
    {
        bonusMaxMana += delta;
        currentMana = Mathf.Min(currentMana, TotalMaxMana);
        UpdateManaUI();
        EndTurn_Noti();
    }

    /// Reset mana mỗi lượt (gọi khi End Turn)
    public void StartTurn()
    {
        currentMana += manaPerTurn;
        currentMana = Mathf.Clamp(currentMana, 0, TotalMaxMana);
        mana_Anim.SetTrigger("ReFill");
        UpdateManaUI();
        EndTurn_Noti();
    }
    public int GainMana(int amount)
    {
        if (amount <= 0) return 0;

        int old = currentMana;
        currentMana = Mathf.Min(currentMana + amount, TotalMaxMana);
        AnimHelper.Instance.PlayManaScale();
        UpdateManaUI();
        EndTurn_Noti();
        mana_Anim.SetTrigger("ReFill");
        return currentMana - old;
    }

    /// Kiểm tra đủ mana để chơi card (theo level của lá bài)
    public bool CanPlayCard(CardInstance card)
    {
        return card != null && currentMana >= card.ManaCost;
    }

    /// Trừ mana khi chơi card
    public void SpendMana(int amount)
    {
        currentMana -= amount;
        if (currentMana < 0)
        { 
            currentMana = 0; 

        }
        if (amount > 0 && currentMana <= 0 && RelicManager.Instance != null)
            RelicManager.Instance.ApplyOnManaDepleted();

        AnimHelper.Instance.PlayManaScale();
        UpdateManaUI();
        EndTurn_Noti();
    }

    // reset mana to max when player enters a battle
    public void ResetManaToMax()
    {
        currentMana = TotalMaxMana;
        UpdateManaUI();
    }

    /// Cập nhật UI Mana bằng icon
    public void UpdateAllCardManaColors()
    {
        CardDisplay[] cards = FindObjectsByType<CardDisplay>();

        foreach (CardDisplay card in cards)
        {
            card.UpdateManaColor();
        }
    }
    public void UpdateManaUI()
    {
        ManaText.text = $"{currentMana} / {TotalMaxMana}";
        if (currentMana <= 0)
        {
            ManaText.color = Color.red;
            Mana_Icon.color = new Color32(198, 198, 198, 255);
            glow_Object.SetActive(false);
        }
        else
        {
            ManaText.color = Color.white;
            Mana_Icon.color = Color.white;
            glow_Object.SetActive(true);
        }
        UpdateAllCardManaColors();
    }

    // Endturn Noti
    public bool HasPlayableCard()
    {
        if (Deck.instance == null)
            return false;
        if(GameStage.Instance.ui_Phase != UIPhase.OnBattle)
            return false;
        List<CardInstance> handCards = Deck.instance.GetHandCards();
        // Không có bài trên tay
        if (handCards.Count == 0)
            return false;
        foreach (CardInstance card in handCards)
        {
            if (card == null) continue;
            if (CanPlayCard(card))
                return true;
        }

        return false;
    }
    public bool ShouldSuggestEndTurn()
    {
        return !HasPlayableCard();
    }
    public void EndTurn_Noti()
    {
        bool shouldShow = ShouldSuggestEndTurn();

        FadeObject(Glow, glowCanvas, ref glowTween, shouldShow);
        FadeObject(GlowAnim, glowAnimCanvas, ref glowAnimTween, shouldShow);

        if (shouldShow)
            GameStage.Instance.SetStage(GamePhase.SuggestEndTurn);
    }
    public void HideEndTurnNoti()
    {
        FadeObject(Glow, glowCanvas, ref glowTween, false);
        FadeObject(GlowAnim, glowAnimCanvas, ref glowAnimTween, false);
    }
    public void ReActiveEnturnNoti()
    {
        Glow.SetActive(true);
        Glow.GetComponent<CanvasGroup>().alpha = 0f;
        GlowAnim.SetActive(true);
        GlowAnim.GetComponent<CanvasGroup>().alpha = 0f;
    }
    private void FadeObject(GameObject obj, CanvasGroup canvasGroup, ref Tween tween, bool show)
    {
        if (obj == null || canvasGroup == null) return;

        tween?.Kill();

        if (show)
        {
            obj.SetActive(true);

            tween = canvasGroup.DOFade(1f, fadeDuration)
                .SetEase(Ease.OutQuad);
        }
        else
        {
            if (!obj.activeSelf) return;

            tween = canvasGroup.DOFade(0f, 0.6f)
            .SetEase(Ease.InSine)
            .OnComplete(() =>
            {
                obj.SetActive(false);
            });
        }
    }

}
