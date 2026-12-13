using System;
using TMPro;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class DamagePopup : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI textMesh;

    [Header("Impact (scale pop)")]
    public float impactScale = 1.6f;
    public float impactDuration = 0.12f;

    [Header("Burst (bắn ra random hướng)")]
    public float minBurstDistance = 60f;
    public float maxBurstDistance = 130f;
    [Range(0f, 360f)] public float minAngle = 20f;   // 0 = phải, 90 = lên, 180 = trái
    [Range(0f, 360f)] public float maxAngle = 160f;  // 20-160 = nghiêng về phía trên
    public float burstTime = 0.2f;

    [Header("Float (lơ lửng tại chỗ)")]
    public float floatDistance = 25f;   // trôi nhẹ lên trên
    public float floatTime = 0.7f;
    public float swayAmount = 6f;       // lắc ngang nhẹ, để 0 nếu không cần

    [Header("Fade")]
    public float fadeDelay = 0.15f;     // đợi sau khi burst xong rồi mới mờ dần
    // fade kéo dài đến hết floatTime

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Sequence sequence;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(Vector2 startPosition, int damageAmount, bool isMiss, Action<DamagePopup> onComplete)
    {
        sequence?.Kill();

        gameObject.SetActive(true);

        rect.anchoredPosition = startPosition;
        rect.localScale = Vector3.zero;
        canvasGroup.alpha = 1f;

        textMesh.text = isMiss ? "MISS" : damageAmount.ToString();
        textMesh.color = isMiss ? Color.gray : Color.white;

        // Hướng + khoảng cách random
        float angle = UnityEngine.Random.Range(minAngle, maxAngle) * Mathf.Deg2Rad;
        float distance = UnityEngine.Random.Range(minBurstDistance, maxBurstDistance);
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        Vector2 burstPos = startPosition + dir * distance;
        float sway = UnityEngine.Random.value < 0.5f ? -swayAmount : swayAmount;
        Vector2 floatPos = burstPos + new Vector2(sway, floatDistance);

        sequence = DOTween.Sequence();

        // 1. Impact: pop scale
        sequence.Append(rect.DOScale(impactScale, impactDuration).SetEase(Ease.OutBack));
        sequence.Append(rect.DOScale(1f, impactDuration).SetEase(Ease.OutQuad));

        // 2. Burst: bắn ra nhanh rồi giảm tốc dần (chạy song song từ t = 0)
        sequence.Insert(0f,
            rect.DOAnchorPos(burstPos, burstTime).SetEase(Ease.OutCubic));

        // 3. Float: trôi nhẹ, êm, giảm tốc dần
        sequence.Insert(burstTime,
            rect.DOAnchorPos(floatPos, floatTime).SetEase(Ease.OutSine));

        // 4. Fade dần cho đến hết thời gian float
        float fadeStart = burstTime + fadeDelay;
        float fadeDuration = Mathf.Max(0.01f, burstTime + floatTime - fadeStart);
        sequence.Insert(fadeStart,
            canvasGroup.DOFade(0f, fadeDuration).SetEase(Ease.InQuad));

        sequence.OnComplete(() => onComplete?.Invoke(this));
    }

    public void ResetPopup()
    {
        sequence?.Kill();
        sequence = null;

        canvasGroup.alpha = 1f;
        rect.localScale = Vector3.one;
    }

    private void OnDisable()
    {
        sequence?.Kill();
    }
}