using UnityEngine;
using System.Collections;

public class UIShake : MonoBehaviour
{
    public static UIShake instance;

    [Header("Shake Settings")]
    public float duration = 0.2f;
    public float magnitude = 10f;

    [Header("Light Shake (enemy bị đánh)")]
    public float lightDuration = 0.15f;
    public float lightMagnitude = 5f;
    [Tooltip("Rung ngang nhiều, dọc ít - giống Slay the Spire")]
    public Vector2 lightAxisWeight = new Vector2(1f, 0.3f);
    [Tooltip("Thời gian giữa 2 lần đổi vị trí. Nhỏ = mượt, lớn = giật gắt")]
    public float lightStepInterval = 0.03f;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        instance = this;
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
    }

    // ===== Shake gốc (player bị đánh) - giữ nguyên =====
    public void Shake()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        rectTransform.anchoredPosition = originalPosition;

        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            rectTransform.anchoredPosition =
                originalPosition + new Vector2(x, y);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
        shakeCoroutine = null;
    }

    // ===== Shake nhẹ (enemy bị đánh) - gọi: UIShake.instance.ShakeLight(); =====
    public void ShakeLight(float strengthMultiplier = 1f)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        rectTransform.anchoredPosition = originalPosition;

        shakeCoroutine = StartCoroutine(ShakeLightRoutine(strengthMultiplier));
    }

    private IEnumerator ShakeLightRoutine(float strength)
    {
        float elapsed = 0f;
        float stepTimer = 0f;
        Vector2 jitter = Vector2.zero;

        while (elapsed < lightDuration)
        {
            float fade = 1f - (elapsed / lightDuration); // giảm dần về 0

            stepTimer -= Time.unscaledDeltaTime;
            if (stepTimer <= 0f)
            {
                stepTimer = lightStepInterval;
                jitter = new Vector2(
                    Random.Range(-1f, 1f) * lightAxisWeight.x,
                    Random.Range(-1f, 1f) * lightAxisWeight.y
                );
            }

            rectTransform.anchoredPosition =
                originalPosition + jitter * lightMagnitude * strength * fade;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
        shakeCoroutine = null;
    }
}