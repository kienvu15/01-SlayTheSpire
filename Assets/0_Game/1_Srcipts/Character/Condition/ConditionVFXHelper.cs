using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class ConditionVFXHelper : MonoBehaviour
{
    public static ConditionVFXHelper Instance;

    [Header("References")]
    [SerializeField] private Canvas canvas;

    [Header("Condition VFX Configs")]
    [SerializeField] private List<ConditionVFXConfig> configs = new();

    [Header("Pool")]
    [SerializeField] private int initialPoolSize = 2;

    private Dictionary<ConditionType, ConditionVFXConfig> configLookup = new();     // Config lookup
    private Dictionary<GameObject, Queue<GameObject>> pools = new();     // Pool theo prefab
    private Dictionary<GameObject, Tween> activeTweens = new();     // Tween đang chạy
    private RectTransform canvasRect;

    private void Awake()
    {
        Instance = this;
        if (canvas != null)
            canvasRect = canvas.GetComponent<RectTransform>();

        InitializeConfigs();
        InitializePools();
    }

    private void InitializeConfigs()
    {
        configLookup.Clear();

        foreach (var config in configs)
        {
            if (config.prefab == null)
                continue;

            if (configLookup.ContainsKey(config.conditionType))
            {
                Debug.LogWarning(
                    $"Duplicate Condition VFX: {config.conditionType}"
                );
                continue;
            }

            configLookup.Add(config.conditionType, config);
        }
    }

    private void InitializePools()
    {
        foreach (var config in configs)
        {
            if (config.prefab == null)
                continue;

            if (pools.ContainsKey(config.prefab))
                continue;

            pools.Add(config.prefab, new Queue<GameObject>());

            for (int i = 0; i < initialPoolSize; i++)
            {
                GameObject obj = CreateInstance(config.prefab);
                ReturnToPool(config.prefab, obj);
            }
        }
    }

    private GameObject CreateInstance(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, canvasRect);
        obj.SetActive(false);
        return obj;
    }

    // ==============================
    // PLAY CONDITION VFX
    // ==============================

    public void Play(Character character,ConditionType type)
    {
        if (character == null) return;
        if (!configLookup.TryGetValue(type, out var config))
            return;

        if (canvasRect == null)
        {
            Debug.LogWarning("[ConditionVFX] Canvas is missing!");
            return;
        }

        if (config.prefab == null)
            return;

        GameObject obj = GetFromPool(config.prefab);

        if (obj == null)
            return;

        RectTransform rect = obj.GetComponent<RectTransform>();
        CanvasGroup group = obj.GetComponent<CanvasGroup>();
        Image image = obj.GetComponentInChildren<Image>(true);

        if (rect == null || group == null)
        {
            Debug.LogError(
                "[ConditionVFX] Prefab needs RectTransform and CanvasGroup!"
            );

            ReturnToPool(config.prefab, obj);
            return;
        }

        // Gán hình ảnh
        if (image != null && config.sprite != null)
            image.sprite = config.sprite;

        // Vị trí target
        Vector2 targetPosition = GetTargetPosition(character);

        rect.anchoredPosition = targetPosition;
        rect.localScale = Vector3.one;

        group.alpha = 0f;

        obj.SetActive(true);

        PlayAnimation(obj, config, rect, group, targetPosition);
    }

    private Vector2 GetTargetPosition(Character character)
    {
        Transform target = character.targetHelper;

        if (target == null)
            return Vector2.zero;

        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 screenPosition =
            RectTransformUtility.WorldToScreenPoint(cam, target.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            cam,
            out Vector2 localPosition
        );

        return localPosition;
    }

    // ==============================
    // ANIMATION
    // ==============================

    private void PlayAnimation(
        GameObject obj,
        ConditionVFXConfig config,
        RectTransform rect,
        CanvasGroup group,
        Vector2 targetPosition)
    {
        Sequence sequence = DOTween.Sequence();

        float duration = config.appearDuration;

        switch (config.appearAnimation)
        {
            case ConditionVFXAnimation.DropDown:

                rect.anchoredPosition =
                    targetPosition + Vector2.up * config.moveDistance;

                sequence.Join(
                    rect.DOAnchorPos(targetPosition, duration)
                        .SetEase(Ease.OutCubic)
                );

                sequence.Join(
                    group.DOFade(1f, duration)
                );

                break;

            case ConditionVFXAnimation.ScaleUp:

                rect.localScale =
                    Vector3.one * config.startScale;

                sequence.Join(
                    rect.DOScale(Vector3.one, duration)
                        .SetEase(Ease.OutBack)
                );

                sequence.Join(
                    group.DOFade(1f, duration)
                );

                break;

            case ConditionVFXAnimation.ShakeFade:

                sequence.Join(
                    group.DOFade(1f, duration)
                );

                sequence.Join(
                    rect.DOShakeAnchorPos(
                        duration,
                        config.shakeStrength,
                        15,
                        90,
                        false,
                        true
                    )
                );

                break;

            case ConditionVFXAnimation.ScaleAndFade:

                rect.localScale =
                    Vector3.one * config.startScale;

                sequence.Join(
                    rect.DOScale(Vector3.one, duration)
                        .SetEase(Ease.OutBack)
                );

                sequence.Join(
                    group.DOFade(1f, duration)
                );

                break;

            default:

                sequence.Join(
                    group.DOFade(1f, duration)
                );

                break;
        }

        // Giữ hình ảnh
        sequence.AppendInterval(config.holdDuration);

        // Disappear: dùng chung cho tất cả Condition
        sequence.Append(
            group.DOFade(0f, config.disappearDuration)
        );

        sequence.OnComplete(() =>
        {
            ReturnToPool(config.prefab, obj);
        });

        activeTweens[obj] = sequence;
    }

    // ==============================
    // OBJECT POOL
    // ==============================

    private GameObject GetFromPool(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new Queue<GameObject>();
            pools.Add(prefab, pool);
        }

        if (pool.Count > 0)
            return pool.Dequeue();

        return CreateInstance(prefab);
    }

    private void ReturnToPool(GameObject prefab, GameObject obj)
    {
        if (obj == null)
            return;

        if (activeTweens.TryGetValue(obj, out var tween))
        {
            tween.Kill();
            activeTweens.Remove(obj);
        }

        obj.transform.localScale = Vector3.one;

        CanvasGroup group = obj.GetComponent<CanvasGroup>();

        if (group != null)
            group.alpha = 0f;

        obj.SetActive(false);

        if (!pools.ContainsKey(prefab))
            pools.Add(prefab, new Queue<GameObject>());

        pools[prefab].Enqueue(obj);
    }

    private void OnDestroy()
    {
        foreach (var tween in activeTweens.Values)
        {
            if (tween != null && tween.IsActive())
                tween.Kill();
        }

        activeTweens.Clear();
    }
}
