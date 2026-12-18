using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class Discard : MonoBehaviour
{
    public static Discard Instance;

    [Header("References")]
    public Transform discardTransform;
    public TextMeshProUGUI discardCountText;
    public CanvasGroup PlayerSelfCast;
    public GameObject Glow_H;

    [Header("Animation")]
    public float moveDuration = 0.5f;
    public float scaleDuration = 0.5f;
    public float delayBetweenCards = 0.1f;

    [Header("Discard Arc Animation")]
    public float dipDistance = 80f;          // đoạn tụt xuống -y (pixel, theo world/canvas)
    public float dipDuration = 0.15f;        // thời gian tụt xuống
    public float dipScale = 0.8f;            // scale nhỏ lại khi tụt xuống
    public float arcDuration = 0.45f;        // thời gian bay vòng cung
    public float arcHeight = 150f;           // độ cong của vòng cung
    public float endScale = 0.2f;

    public float dipRotation = 12f;      // góc nghiêng sang trái ở pha 1 (Z dương = xoay ngược chiều kim đồng hồ = nghiêng trái)
    public float flyExtraRotation = 10f; // nghiêng thêm trong lúc bay

    [HideInInspector]
    public List<CardInstance> discardPile = new List<CardInstance>();
    public int Count => discardPile.Count;

    void Awake() => Instance = this;

    // Đưa vào discard (giữ nguyên level)
    public void AddToDiscard(CardInstance card)
    {
        if (card == null) return;

        discardPile.Add(card);
        Debug.Log($"[Discard] Added {card.Name} (level {card.level}), total now {discardPile.Count}");

        if (PlayerSelfCast != null)
            PlayerSelfCast.blocksRaycasts = true;

        UpdateDiscardCount();
    }
    public void AddDirect(CardInstance card)
    {
        if (card == null) return;

        discardPile.Add(card);
    }

    /// Lấy toàn bộ bài trong discard và xóa sạch discard
    public List<CardInstance> TakeAllCards()
    {
        List<CardInstance> taken = new List<CardInstance>(discardPile);
        discardPile.Clear();
        UpdateDiscardCount();
        return taken;
    }

    /// Xóa sạch discard
    public void Clear()
    {
        discardPile.Clear();
        UpdateDiscardCount();
    }

    public void PunchDiscardIcon()
    {
        if (discardTransform == null) return;
        Glow_H.SetActive(true);
        UpdateDiscardCount();
        discardTransform.DOKill();
        discardTransform.localScale = Vector3.one;
        discardTransform.DOScale(1.2f, 0.15f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                Glow_H.SetActive(false);
                discardTransform.DOScale(1f, 0.15f).SetEase(Ease.InQuad);
            });
    }

    /// Animate hand bay về discard và Destroy card GO
    public IEnumerator AnimateDiscardHand(List<GameObject> handObjects)
    {
        // ===== Chuẩn bị: tách toàn bộ card khỏi Player_Hand, lưu vị trí dip =====
        var cards = new List<(GameObject go, RectTransform rect, Vector3 dipPos, Vector3 control, Vector3 endPos)>();
        Glow_H.SetActive(true);
        foreach (GameObject cardGO in handObjects)
        {
            if (cardGO == null) continue;

            RectTransform rect = cardGO.GetComponent<RectTransform>();
            Canvas canvas = cardGO.GetComponentInParent<Canvas>().rootCanvas;
            float s = canvas.transform.lossyScale.y;

            // Tách khỏi Player_Hand, giữ nguyên vị trí world
            rect.SetParent(canvas.transform, true);
            rect.SetAsLastSibling();

            var cg = cardGO.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = false;

            rect.DOKill();

            Vector3 startPos = rect.position;
            Vector3 endPos = discardTransform.position;
            Vector3 dipPos = startPos + Vector3.down * dipDistance * s;
            Vector3 control = (dipPos + endPos) * 0.5f + Vector3.up * arcHeight * s;

            // Giữ z cố định
            dipPos.z = control.z = endPos.z = startPos.z;

            cards.Add((cardGO, rect, dipPos, control, endPos));
        }

        // ===== Pha 1: TẤT CẢ card thu nhỏ + tụt xuống cùng lúc =====
        foreach (var c in cards)
        {
            c.rect.DOMove(c.dipPos, dipDuration).SetEase(Ease.OutQuad);
            c.rect.DOScale(dipScale, dipDuration).SetEase(Ease.OutQuad);
        }

        yield return new WaitForSeconds(dipDuration);

        // ===== Pha 2: bay vòng cung về discard, lần lượt từng lá =====
        foreach (var c in cards)
        {
            if (c.go == null) continue;

            var display = c.go.GetComponent<CardDisplay>();
            if (display != null && display.fly_Partical != null)
            {
                display.fly_Partical.gameObject.SetActive(true);
                display.fly_Partical.Play();
            }

            RectTransform rect = c.rect;
            Vector3 dipPos = c.dipPos, control = c.control, endPos = c.endPos;
            GameObject go = c.go;

            float t = 0f;
            Sequence seq = DOTween.Sequence();

            // 1) Append tween vị trí TRƯỚC (vòng cung)
            seq.Append(DOTween.To(() => t, x =>
            {
                if (rect == null) return;
                t = x;
                float u = 1f - t;
                rect.position = u * u * dipPos + 2f * u * t * control + t * t * endPos;
            }, 1f, arcDuration).SetEase(Ease.InSine));

            // 2) Join: tiếp tục thu nhỏ đều trong lúc bay
            seq.Join(rect.DOScale(endScale, arcDuration).SetEase(Ease.Linear));

            // 3) Join: xoay sang trái ngay lúc bắt đầu bay (ease Out để xoay nhanh ở đầu)
            seq.Join(rect.DORotate(new Vector3(0, 0, dipRotation + flyExtraRotation), arcDuration * 0.5f)
                .SetEase(Ease.OutQuad));

            seq.SetTarget(rect);
            seq.OnComplete(() =>
            {
                Destroy(go);
                PunchDiscardIcon();
            });

            yield return new WaitForSeconds(delayBetweenCards);
        }

        yield return new WaitForSeconds(1f);
        Glow_H.SetActive(false);
    }

    /// Update số lá trong discard lên UI
    private int currentDisplayCount = 0;

    public void UpdateDiscardCount()
    {
        if (discardCountText == null) return;
        int targetCount = discardPile.Count;
        DOTween.Kill(discardCountText);
        DOTween.To(() => currentDisplayCount, x =>
        {
            currentDisplayCount = x;
            discardCountText.text = "" + currentDisplayCount.ToString();
        },
        targetCount, 0.5f)
        .SetEase(Ease.OutQuad)
        .SetId(discardCountText);
    }

}