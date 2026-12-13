
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using System.Collections;

[RequireComponent(typeof(Button))]
public class ButtonPunchEffect : MonoBehaviour, IPointerClickHandler
{
    [Header("Punch Settings")]
    public float delay = 0.1f;
    public float punchDuration = 0.25f;
    public float punchScale = 0.15f;
    public int vibrato = 8;
    public float elasticity = 0.8f;

    private Button button;
    private Vector3 originalScale;
    private bool isPlaying;

    private void Awake()
    {
        button = GetComponent<Button>();
        originalScale = transform.localScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Không cho click khi đang animation
        if (isPlaying || !button.interactable)
            return;

        // Ngăn Button xử lý click ngay lập tức
        StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        isPlaying = true;
        button.interactable = false;

        yield return new WaitForSeconds(delay);

        yield return transform.DOPunchScale(
            Vector3.one * punchScale,
            punchDuration,
            vibrato,
            elasticity
        ).WaitForCompletion();

        transform.localScale = originalScale;

        // Cho phép Button hoạt động lại
        button.interactable = true;
        isPlaying = false;

        // Lưu ý: OnClick gốc cần được gọi sau animation.
        button.onClick.Invoke();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        transform.DOKill();
        isPlaying = false;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
