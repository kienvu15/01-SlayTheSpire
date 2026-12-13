
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(RectTransform))]
public class UIAnimHelper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Default Settings")]
    public float duration = 0.3f;
    public float moveDistance = 500f;
    public float smallScale = 0.7f;

    private RectTransform rect;
    private Vector2 originalPosition;
    private Vector3 originalScale;

    private Tween currentTween;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();

        originalPosition = rect.anchoredPosition;
        originalScale = rect.localScale;

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
    }

    private void StopCurrent()
    {
        currentTween?.Kill();
        currentTween = null;
    }

    private void Finish(bool deactivate)
    {
        if (deactivate)
            gameObject.SetActive(false);
    }

    // =====================================
    // APPEAR
    // =====================================
    public void AppearMoveUp(float distance = -1f,float time = -1f)
    {
        StopCurrent();

        gameObject.SetActive(true);

        float d = distance > 0 ? distance : moveDistance;
        float t = time > 0 ? time : duration;

        // Bắt đầu từ phía dưới
        rect.anchoredPosition =
            originalPosition + Vector2.down * d;

        rect.localScale = originalScale;

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        Sequence seq = DOTween.Sequence();

        // Di chuyển từ dưới lên vị trí gốc
        seq.Join(rect.DOAnchorPos(originalPosition, t)
            .SetEase(Ease.OutCubic));

        // Fade in
        if (canvasGroup != null)
            seq.Join(canvasGroup.DOFade(1f, t));

        currentTween = seq;
    }
    public void AppearScale(float time = -1f)
    {
        StopCurrent();

        gameObject.SetActive(true);

        rect.anchoredPosition = originalPosition;
        rect.localScale = originalScale * smallScale;

        if (canvasGroup != null)
            canvasGroup.alpha = 0;

        float t = time > 0 ? time : duration;

        Sequence seq = DOTween.Sequence();

        seq.Join(rect.DOScale(originalScale, t)
            .SetEase(Ease.OutBack));

        if (canvasGroup != null)
            seq.Join(canvasGroup.DOFade(1f, t));

        currentTween = seq;
    }

    public void AppearFromLeft(float time = -1f)
    {
        AppearFromDirection(Vector2.left, time);
    }

    public void AppearFromRight(float time = -1f)
    {
        AppearFromDirection(Vector2.right, time);
    }

    private void AppearFromDirection(Vector2 direction, float time)
    {
        StopCurrent();

        gameObject.SetActive(true);

        rect.anchoredPosition =
            originalPosition + direction * moveDistance;

        rect.localScale = originalScale;

        if (canvasGroup != null)
            canvasGroup.alpha = 0;

        float t = time > 0 ? time : duration;

        Sequence seq = DOTween.Sequence();

        seq.Join(rect.DOAnchorPos(originalPosition, t)
            .SetEase(Ease.OutCubic));

        if (canvasGroup != null)
            seq.Join(canvasGroup.DOFade(1f, t));

        currentTween = seq;
    }

    public void Popup(float time = -1f)
    {
        AppearScale(time);
    }

    public void AppearFade(float time = -1f)
    {
        StopCurrent();

        gameObject.SetActive(true);

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogWarning("UIAnimHelper: Missing CanvasGroup!", this);
            return;
        }

        canvasGroup.alpha = 0f;

        float t = time > 0 ? time : duration;

        currentTween = canvasGroup.DOFade(1f, t)
            .SetEase(Ease.OutCubic);
    }

    // =====================================
    // DISAPPEAR
    // =====================================

    public void DisappearToLeft(float time = -1f, bool deactivate = true)
    {
        DisappearToDirection(Vector2.left, time, deactivate);
    }

    public void DisappearToRight(float time = -1f, bool deactivate = true)
    {
        DisappearToDirection(Vector2.right, time, deactivate);
    }

    private void DisappearToDirection(Vector2 direction, float time, bool deactivate)
    {
        StopCurrent();

        float t = time > 0 ? time : duration;

        Vector2 target =
            rect.anchoredPosition + direction * moveDistance;

        Sequence seq = DOTween.Sequence();

        seq.Join(rect.DOAnchorPos(target, t)
            .SetEase(Ease.InCubic));

        if (canvasGroup != null)
            seq.Join(canvasGroup.DOFade(0f, t));

        seq.OnComplete(() => Finish(deactivate));

        currentTween = seq;
    }

    public void DisappearScale(float time = -1f, bool deactivate = true)
    {
        StopCurrent();

        float t = time > 0 ? time : duration;

        Sequence seq = DOTween.Sequence();

        seq.Join(rect.DOScale(Vector3.zero, t)
            .SetEase(Ease.InBack));

        if (canvasGroup != null)
            seq.Join(canvasGroup.DOFade(0f, t));

        seq.OnComplete(() => Finish(deactivate));

        currentTween = seq;
    }

    public void DisappearFade(float time = -1f, bool deactivate = true)
    {
        StopCurrent();

        if (canvasGroup == null)
        {
            Finish(deactivate);
            return;
        }

        float t = time > 0 ? time : duration;

        currentTween = canvasGroup.DOFade(0f, t)
            .SetEase(Ease.InCubic)
            .OnComplete(() => Finish(deactivate));
    }

    public void DisappearMoveDown(float distance = -1f, float time = -1f, bool deactivate = true)
    {
        StopCurrent();

        float d = distance > 0 ? distance : moveDistance;
        float t = time > 0 ? time : duration;

        Vector2 target =
            rect.anchoredPosition + Vector2.down * d;

        Sequence seq = DOTween.Sequence();

        seq.Join(rect.DOAnchorPos(target, t)
            .SetEase(Ease.InCubic));

        if (canvasGroup != null)
            seq.Join(canvasGroup.DOFade(0f, t));

        seq.OnComplete(() => Finish(deactivate));

        currentTween = seq;
    }

    // =====================================
    // MOVE
    // =====================================

    public void MoveLeft(float distance = -1f, float time = -1f)
    {
        MoveBy(Vector2.left, distance, time);
    }

    public void MoveRight(float distance = -1f, float time = -1f)
    {
        MoveBy(Vector2.right, distance, time);
    }

    private void MoveBy(Vector2 direction, float distance, float time)
    {
        StopCurrent();

        float d = distance > 0 ? distance : moveDistance;
        float t = time > 0 ? time : duration;

        Vector2 target =
            rect.anchoredPosition + direction * d;

        currentTween = rect.DOAnchorPos(target, t)
            .SetEase(Ease.OutCubic);
    }

    // =====================================
    // SCALE
    // =====================================

    public void ScaleUp(float multiplier = 1.2f, float time = -1f)
    {
        StopCurrent();

        float t = time > 0 ? time : duration;

        currentTween = rect.DOScale(
            originalScale * multiplier, t)
            .SetEase(Ease.OutBack);
    }

    public void ScaleDown(float time = -1f)
    {
        StopCurrent();

        float t = time > 0 ? time : duration;

        currentTween = rect.DOScale(
            originalScale * smallScale, t)
            .SetEase(Ease.InBack);
    }

    // =====================================
    // SHAKE
    // =====================================

    public void Shake(float strength = 10f, float time = 0.2f)
    {
        StopCurrent();

        rect.anchoredPosition = originalPosition;

        currentTween = rect.DOShakeAnchorPos(
            time,
            strength,
            20,
            90,
            false,
            true
        ).OnComplete(() =>
        {
            rect.anchoredPosition = originalPosition;
        });
    }

    // =====================================
    // RESET
    // =====================================

    public void ResetTransform()
    {
        StopCurrent();

        rect.anchoredPosition = originalPosition;
        rect.localScale = originalScale;

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }

    private void OnDestroy()
    {
        StopCurrent();
    }
}
