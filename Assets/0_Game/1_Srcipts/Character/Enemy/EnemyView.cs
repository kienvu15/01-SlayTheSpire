using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using NaughtyAttributes;

public class EnemyView : Character
{
    [Header("Enemy Data")]
    public EnemyData enemyData;

    [Header("Components")]
    public Animator animator;

    [Header("Intent_Helper")]
    public EnemyActionTypeIcon typeIcons;
    public EnemyIntentUI intentUI;
    public Animator enemyIntent_Helper;

    [Header("Helper")]
    public Transform avatarImage;
    public Image EavatarImage;
    public GameObject canvas;
    public RectTransform cardDrop_Helper;
    public CanvasGroup canvasGroup;
    
    public EnemySystem system;
    public Spot currentSlot;

    public ParticleSystem hit_Partical;

    [Header("Enemy Type")]
    public bool isBoss = false;
    private bool isActive = true;
    private int nextActionIndex = 0;

    [Header("Attack Timing")]
    [SerializeField] private float hitEventTimeout = 0.6f;
    [SerializeField] private float animEndTimeout = 1.5f;
    private bool hitFired;

    private List<EnemyActionInstance> actionPattern;
    private int currentActionIndex = 0;

    protected override void Start()
    {
        base.Start();
        system = GetComponentInParent<EnemySystem>();
    }

    private void OnDestroy()
    {
        if (currentSlot != null)
        {
            if (currentSlot.occupant == this)
            {
                currentSlot.isOccupied = false;
                currentSlot.occupant = null;
            }
            currentSlot = null;
        }
    }

    [NaughtyAttributes.Button]
    public void Initialize()
    {
        stats.maxHP = Random.Range(enemyData.maxHP.x, enemyData.maxHP.y + 1);
        stats.currentHP = stats.maxHP;
        // Enemy Type
        isBoss = enemyData.isBoss;
        // Visual
        transform.localScale = enemyData.local_Scale;
        EavatarImage.sprite = enemyData.enemySprite;
        avatarImage.localScale = enemyData.avatar_localScale;
        RectTransform rect = transform as RectTransform;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, enemyData.CanvasHieght);
        hpBar.GetComponent<RectTransform>().sizeDelta = new Vector2(enemyData.hpSlider_Hieght, 10);
        cardDrop_Helper.sizeDelta = enemyData.CardDrop;
        cardDrop_Helper.anchoredPosition = enemyData.CardDropPosition;
        // Action Pattern
        actionPattern = new List<EnemyActionInstance>();
        foreach (EnemyAction action in enemyData.actionPatternAssets)
        {
            if (action == null) continue;

            actionPattern.Add(
                new EnemyActionInstance(action)
            );
        }
        // Reset Action Index
        currentActionIndex = 0;
        nextActionIndex = 0;


        UpdateUI();
        ShowNextIntent();
    }

    public void Initialize(EnemyData data)
    {
        enemyData = data;
        stats.maxHP = Random.Range(enemyData.maxHP.x, enemyData.maxHP.y + 1);
        stats.currentHP = stats.maxHP;
        // Enemy Type
        isBoss = enemyData.isBoss;
        // Visual
        transform.localScale = enemyData.local_Scale;
        EavatarImage.sprite = enemyData.enemySprite;
        avatarImage.localScale = enemyData.avatar_localScale;
        avatarImage.localEulerAngles = enemyData.rotation;
        RectTransform rect = transform as RectTransform;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, enemyData.CanvasHieght);
        hpBar.GetComponent<RectTransform>().sizeDelta = new Vector2(enemyData.hpSlider_Hieght, 10);
        cardDrop_Helper.sizeDelta = enemyData.CardDrop;
        cardDrop_Helper.anchoredPosition = enemyData.CardDropPosition;
        // Action Pattern
        actionPattern = new List<EnemyActionInstance>();
        foreach (EnemyAction action in enemyData.actionPatternAssets)
        {
            if (action == null) continue;

            actionPattern.Add(
                new EnemyActionInstance(action)
            );
        }
        // Reset Action Index
        currentActionIndex = 0;
        nextActionIndex = 0;


        UpdateUI();
        ShowNextIntent();
    }

    private IEnumerator Die()
    {
        float duration = 0.8f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / duration);
            canvasGroup.alpha = alpha;
            yield return null;
        }
        canvasGroup.alpha = 0f;
        Destroy(gameObject);
    }

    public override void TakeDamage(int amount)
    {
        int hpBefore = stats.currentHP;

        base.TakeDamage(amount);

        hit_Partical?.Play();

        if (animator != null)
            animator.SetTrigger("Hit");

        if (stats.currentHP < hpBefore)
        {
            UIShake.instance.ShakeLight();
        }

        if (stats.currentHP <= 0 && isActive)
        {
            canvas.SetActive(false);

            if (system != null)
                system.OnEnemyDied(this);

            isActive = false;
            StartCoroutine(Die());
        }
    }

    private List<int> GetOverrides(int index)
    {
        if (enemyData == null ||
            enemyData.overrideValuesPattern == null ||
            index < 0 ||
            index >= enemyData.overrideValuesPattern.Count)
            return null;

        return enemyData.overrideValuesPattern[index].values;
    }

    public void SetIntentAction(bool value)
    {
        if (enemyIntent_Helper != null)
            enemyIntent_Helper.SetBool("action", value);
    }
    public void AnimEvent_Hit() => hitFired = true;
    public IEnumerator PerformActionRoutine(Character target)
    {
        if (actionPattern == null || actionPattern.Count == 0) yield break;
        // 1. Chọn action (chưa tác dụng gì)
        int index = SelectActionIndex();
        if (index < 0 || index >= actionPattern.Count)
        {
            ShowNextIntent();
            yield break;
        }
        EnemyActionInstance action = actionPattern[index];

        // 2. Phát anim
        hitFired = false;
        string trigger = null;
        enemyIntent_Helper.SetBool("action", true);
        if (action.Type == Type.Attack || action.Type == Type.BadBuff) trigger = "Attack";
        else if (action.Type == Type.Buff) trigger = "Up";

        if (animator != null && trigger != null)
        {
            animator.SetTrigger(trigger);

            // 3. Chờ khung hình đòn trúng (có timeout phòng khi quên gắn event)
            float t = 0f;
            while (!hitFired && t < hitEventTimeout)
            {
                t += Time.deltaTime;
                yield return null;
            }
        }

        // 4. Giờ mới gây damage / effect
        action.Apply(this, target, GetOverrides(index));

        // 5. Cooldown + index + intent
        for (int i = 0; i < actionPattern.Count; i++)
            if (i != index && actionPattern[i].currentCooldown > 0)
                actionPattern[i].currentCooldown--;

        if (isBoss) currentActionIndex = (index + 1) % actionPattern.Count;

        // 6. Chờ anim chạy hết
        if (animator != null && trigger != null)
            yield return WaitAnimEnd();
        ShowNextIntent();

    }
    private int SelectActionIndex()
    {
        if (isBoss)
        {
            int idx = PeekNextActionIndexBoss();
            // Peek trả về currentActionIndex nếu không có action nào sẵn sàng
            return actionPattern[idx].currentCooldown <= 0 ? idx : -1;
        }
        return nextActionIndex;   // đã random sẵn ở ShowNextIntent (intent hiển thị = action thực thi)
    }
    private IEnumerator WaitAnimEnd()
    {
        var info = animator.GetCurrentAnimatorStateInfo(0);
        int stateHash = info.shortNameHash;
        float t = 0f;
        while (t < animEndTimeout)
        {
            info = animator.GetCurrentAnimatorStateInfo(0);
            if (info.shortNameHash != stateHash || info.normalizedTime >= 1f) break;
            t += Time.deltaTime;
            yield return null;
        }
    }

    private void ShowNextIntent()
    {
        if (intentUI == null || actionPattern == null || actionPattern.Count == 0)
            return;

        if (isBoss)
        {
            nextActionIndex = PeekNextActionIndexBoss();
        }
        else
        {
            List<int> availableIndices = new List<int>();

            for (int i = 0; i < actionPattern.Count; i++)
            {
                if (actionPattern[i].currentCooldown == 0)
                    availableIndices.Add(i);
            }

            if (availableIndices.Count == 0)
            {
                nextActionIndex = -1;
            }
            else
            {
                nextActionIndex = availableIndices[
                    Random.Range(0, availableIndices.Count)
                ];
            }
        }
        if (nextActionIndex < 0 || nextActionIndex >= actionPattern.Count)
            return;
        EnemyActionInstance nextAction = actionPattern[nextActionIndex];

        List<int> overrides = GetOverrides(nextActionIndex);

        var ctx = new EffectContext { self = this, level = 1 };
        int displayValue = 0;

        for (int i = 0; i < nextAction.Effects.Count; i++)
        {
            var effect = nextAction.Effects[i];
            if (effect == null) continue;

            int ov = (overrides != null && i < overrides.Count) ? overrides[i] : -1;
            ctx.hasOverride = ov >= 0;
            ctx.overrideValue = ov;

            if (!effect.CountsAsIntend) continue;

            displayValue += effect.GetIntentValue(ctx);
        }

        Sprite icon = typeIcons != null
            ? typeIcons.GetIcon(nextAction.Type)
            : null;

        intentUI.SetIntent(icon, displayValue);
    }

    private int PeekNextActionIndexBoss()
    {
        int index = currentActionIndex;
        int start = index;
        do
        {
            EnemyActionInstance action = actionPattern[index];
            if (action.currentCooldown <= 0)
                return index;
            else
                index = (index + 1) % actionPattern.Count;
        } while (index != start);
        return currentActionIndex;
    }

    public bool CanBeMoved
    {
        get
        {
            if (enemyData == null) return true;
            if (isBoss) return false;
            return enemyData.canBeMoved;
        }
    }

    #region Movement
    private Coroutine moveVisualRoutine;
    public void PlayMoveVisual(Spot targetSlot)
    {
        if (targetSlot == null || !gameObject.activeInHierarchy) return;
        if (moveVisualRoutine != null) StopCoroutine(moveVisualRoutine);
        moveVisualRoutine = StartCoroutine(MoveVisualRoutine(targetSlot));
    }
    private IEnumerator MoveVisualRoutine(Spot targetSlot)
    {
        RectTransform enemyRect = (RectTransform)transform;
        RectTransform enemyCanvas = enemyRect.parent as RectTransform;

        Vector2 targetPos = WorldToLocalPos(targetSlot.transform.position, enemyCanvas);
        float speed = 1940f;

        while (Vector2.Distance(enemyRect.anchoredPosition, targetPos) > 1f)
        {
            enemyRect.anchoredPosition = Vector2.MoveTowards(
                enemyRect.anchoredPosition, targetPos, speed * Time.deltaTime);
            enemyRect.localPosition = new Vector3(
                enemyRect.localPosition.x, enemyRect.localPosition.y, 0f);
            yield return null;
        }

        enemyRect.anchoredPosition = targetPos;
        enemyRect.localPosition = new Vector3(
            enemyRect.localPosition.x, enemyRect.localPosition.y, 0f);
        moveVisualRoutine = null;
    }
    public void AssginToSlot(Spot slot)
    {
        if (slot == null) return;
        if (currentSlot != null && currentSlot.occupant == this)
        {
            currentSlot.isOccupied = false;
            currentSlot.occupant = null;
        }
        currentSlot = slot;
        currentSlot.isOccupied = true;
        currentSlot.occupant = this;
    }
    private Vector2 WorldToLocalPos(Vector3 worldPos, RectTransform canvas)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, worldPos);
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screenPoint, null, out localPoint);
        return localPoint;
    }
    #endregion

}
