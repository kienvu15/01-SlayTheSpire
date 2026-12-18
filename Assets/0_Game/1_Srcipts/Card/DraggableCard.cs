using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Collections;
using DG.Tweening;

public class DraggableCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public DraggableCard originalCard;

    [Header("References")]
    public CardDisplay cardDisplay;
    public CanvasGroup PlaySelfCast;
    public PlayerSelfCast playSelfCast;
    private HandLayout handLayout;

    [Header("Targeting (Slay the Spire style)")]
    [Range(0f, 1f)] public float targetingStartY = 0.3f; // tỉ lệ chiều cao màn hình
    public float snapDuration = 0.15f;
    private TargetingArrow targetingArrow;
    private bool useTargeting;   // lá này cần chọn mục tiêu
    private bool isTargeting;    // đang snap + hiện mũi tên
    private bool hoverEnemy;

    [Header("Routine")]
    private Coroutine manaCheckCoroutine;
    private float manaRevertDelay = 0.2f;

    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalBox;
    private bool validDrop = false;

    private void Awake()
    {
        cardDisplay = GetComponent<CardDisplay>();
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

        playSelfCast = GameObject.Find("PlayerSelfCast")?.GetComponent<PlayerSelfCast>();
        PlaySelfCast = playSelfCast != null ? playSelfCast.GetComponent<CanvasGroup>() : null;

        targetingArrow = FindAnyObjectByType<TargetingArrow>();
    }

    void Start()
    {
        if (PlaySelfCast != null)
            PlaySelfCast.blocksRaycasts = false;
    }

    // EnemyDropZone gọi hàm này để đổi màu mũi tên khi trỏ vào enemy
    public void SetTargetHover(bool value) => hoverEnemy = value;

    private void EnterTargeting()
    {
        isTargeting = true;

        DOTween.Kill(this);
        rectTransform.DOMove(targetingArrow.snapPoint.position, snapDuration)
            .SetEase(Ease.OutCubic).SetTarget(this);
        rectTransform.DOLocalRotateQuaternion(Quaternion.identity, snapDuration)
            .SetEase(Ease.OutCubic).SetTarget(this);

        targetingArrow.Show(targetingArrow.snapPoint.position);
    }

    private void ExitTargeting(PointerEventData eventData)
    {
        isTargeting = false;
        hoverEnemy = false;
        targetingArrow.Hide();

        // Bay lại về chỗ con trỏ rồi tiếp tục kéo bình thường
        DOTween.Kill(this);
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvas.transform as RectTransform, eventData.position,
            eventData.pressEventCamera, out Vector3 world);
        rectTransform.DOMove(world, snapDuration * 0.7f)
            .SetEase(Ease.OutCubic).SetTarget(this);
    }

    private void CleanupTargeting()
    {
        if (targetingArrow != null) targetingArrow.Hide();
        DOTween.Kill(this);
        isTargeting = false;
        hoverEnemy = false;
    }

    private void UpdateSelfCastHover(PointerEventData eventData)
    {
        if (playSelfCast == null || playSelfCast.cardDropHelper == null)
            return;

        bool isSelfCast = false;

        if (cardDisplay != null && cardDisplay.cardInstance != null)
        {
            CardData data = cardDisplay.cardInstance.data;
            isSelfCast = data.IsSelfCast();
        }

        RectTransform targetRect = playSelfCast.GetComponent<RectTransform>();

        bool isHovering = false;

        if (isSelfCast && targetRect != null)
        {
            isHovering = RectTransformUtility.RectangleContainsScreenPoint(
                targetRect,
                eventData.position,
                eventData.pressEventCamera
            );
        }

        playSelfCast.cardDropHelper.enabled = isHovering;
    }

    private IEnumerator CheckManaWhileDragging()
    {
        yield return new WaitForSeconds(manaRevertDelay);

        if (!this.enabled || !gameObject.activeInHierarchy)
            yield break;
        if (cardDisplay == null || cardDisplay.cardInstance == null)
            yield break;

        if (!ManaSystem.instance.CanPlayCard(cardDisplay.cardInstance))
        {
            validDrop = false;

            RevertToHand();
            canvasGroup.blocksRaycasts = true;

            if (PlaySelfCast != null)
            {
                PlaySelfCast.blocksRaycasts = false;
                PlaySelfCast.alpha = 0;
            }

            playSelfCast.cardDropHelper.enabled = false;
        }

        manaCheckCoroutine = null;
    }

    public bool CanPlayCard(Character caster)
    {
        if (cardDisplay == null ||
            cardDisplay.cardInstance == null)
            return false;

        CardInstance currentCard = cardDisplay.cardInstance;
        if (caster != null && caster.IsCardTypeBlocked(currentCard.data.cardType))
        {
            Debug.Log($"[Card Requirement] {caster.name} bị Entangled, không thể chơi {currentCard.data.cardName}");
            return false;
        }
        List<CardInstance> remainingCards =
            Deck.instance.GetRemainingHandInstances(currentCard);

        RequirementContext ctx = new RequirementContext(
            caster,
            currentCard,
            remainingCards
        );

        bool canPlay = currentCard.data.CheckRequirements(
            ctx,
            out string failureMessage
        );

        if (!canPlay)
        {
            Debug.Log($"[Card Requirement] {failureMessage}");
            return false;
        }

        return true;
    }

    public void MarkAsValidDrop()
    {
        validDrop = true;
        if (PlaySelfCast != null)
            PlaySelfCast.blocksRaycasts = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Chặn kéo nếu bị Entangled
        Character player = FindAnyObjectByType<Player>(); // hoặc dùng reference có sẵn của bạn
        if (player != null && cardDisplay != null && cardDisplay.cardInstance != null
            && player.IsCardTypeBlocked(cardDisplay.cardInstance.data.cardType))
        {
            eventData.pointerDrag = null; // hủy drag
            return;
        }

        validDrop = false;
        useTargeting = false;
        isTargeting = false;
        hoverEnemy = false;

        originalBox = transform.parent;
        handLayout = originalBox.GetComponent<HandLayout>();

        if (handLayout != null)
            handLayout.PreviewDragCard(gameObject);

        transform.SetParent(canvas.transform, true);
        canvasGroup.blocksRaycasts = false;

        if (cardDisplay != null && cardDisplay.cardInstance != null)
        {
            CardData data = cardDisplay.cardInstance.data;
            if (PlaySelfCast != null)
            {
                PlaySelfCast.blocksRaycasts = data.IsSelfCast() || data.IsAllCast();
            }
            // Chỉ lá nhắm vào enemy mới dùng mũi tên (chỉnh điều kiện nếu cần)
            useTargeting = targetingArrow != null && !data.isUnplayable && data.IsOpponentCast() && !data.IsSelfCast() && !data.IsAllCast();
        }

        if (manaCheckCoroutine != null)
            StopCoroutine(manaCheckCoroutine);

        if (!ManaSystem.instance.CanPlayCard(cardDisplay.cardInstance))
        {
            manaCheckCoroutine = StartCoroutine(CheckManaWhileDragging());
        }

        if (playSelfCast != null && playSelfCast.cardDropHelper != null)
            playSelfCast.cardDropHelper.enabled = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (useTargeting)
        {
            bool above = eventData.position.y > Screen.height * targetingStartY;

            if (above && !isTargeting) EnterTargeting();
            else if (!above && isTargeting) ExitTargeting(eventData);

            if (isTargeting)
            {
                // Bài đứng yên, chỉ mũi tên chạy theo con trỏ
                targetingArrow.UpdateArrow(
                    eventData.position, eventData.pressEventCamera, hoverEnemy);
                return;
            }
        }

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

        UpdateSelfCastHover(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        CleanupTargeting();

        if (manaCheckCoroutine != null)
        {
            StopCoroutine(manaCheckCoroutine);
            manaCheckCoroutine = null;
        }

        if (!validDrop)
            RevertToHand();

        validDrop = false;

        canvasGroup.blocksRaycasts = true;

        if (PlaySelfCast != null)
        {
            PlaySelfCast.blocksRaycasts = false;
            PlaySelfCast.alpha = 0;
        }

        if (playSelfCast != null && playSelfCast.cardDropHelper != null)
            playSelfCast.cardDropHelper.enabled = false;
    }

    public void RevertToHand()
    {
        CleanupTargeting();
        useTargeting = false; // tránh vào lại targeting nếu đang bị revert giữa lúc kéo

        transform.SetParent(originalBox, true);

        canvasGroup.blocksRaycasts = true;

        PlaySelfCast.blocksRaycasts = false;
        PlaySelfCast.alpha = 0;

        if (handLayout != null)
        {
            handLayout.ResetSortingOrder(gameObject);

            handLayout.SelectCardForce(gameObject);
            handLayout.RefreshLayout(true);
        }
        else
        {
            rectTransform.localPosition = Vector3.zero;
            rectTransform.localRotation = Quaternion.identity;
            rectTransform.localScale = Vector3.one;
        }
    }

}