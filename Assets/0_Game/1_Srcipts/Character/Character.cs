using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public enum Faction
{
    Player,
    Enemy
}

public class Character : MonoBehaviour
{
    [Header("Basic Info")]
    public Faction faction;
    public bool isAlive = true;

    [Header("Stats")]
    public CharacterStats stats = new CharacterStats();

    [Header("UI References")]
    public Slider hpBar;
    public Slider shieldBar;
    public Slider hpChipBar;
    public Image cardDropHelper;
    public Transform targetHelper;

    [Header("HP Chip Effect")]
    [SerializeField] private float chipDelay = 0.5f;
    [SerializeField] private float chipSpeed = 0.5f;     

    [Header("Conditions")]
    //public ConditionVFXHelper VFX;
    public int maxConditions;
    public ConditionPanelUI conditionPanelUI;
    private List<Condition> activeConditions = new List<Condition>();

    [Header("Skills")]
    public List<Skill> activeSkills = new List<Skill>();
    public SkillPanelUI skillPanelUI;

    [Header("Conditions")]
    public bool forceCritNextAttack = false;
    public bool isStunned = false;
    public int stunDuration = 0;
    
    [Header("Relics")]
    public RelicManager relicManager;

    //Helper
    private Coroutine chipCoroutine;
    public bool HasAnyCondition => activeConditions.Count > 0;
    public bool HasCondition(ConditionType type) => activeConditions.Exists(c => c.type == type);
    public int ConditionCount => activeConditions.Count;
    protected virtual void OnConditionApplied(Condition cond, bool isFromPlayer) { }

    protected virtual void Start() {}
    public void Init_HP_UI()
    {
        if (hpBar != null)
        {
            float hpValue = (float)stats.currentHP / stats.maxHP;
            hpBar.value = hpValue;
        }
        if (hpChipBar != null)
        {
            hpChipBar.maxValue = 1f;
            hpChipBar.value = 1f;
        }
    }

    public void UpdateUI()
    {
        if (hpBar == null) return;

        float newValue = (float)stats.currentHP / stats.maxHP;
        hpBar.value = newValue;

        

        if (hpChipBar != null)
        {
            if (hpChipBar.value <= 0)
            {
                hpChipBar.value = newValue;
                return;
            }
            if (hpChipBar.value > newValue)
            {
                if (chipCoroutine != null)
                    StopCoroutine(chipCoroutine);
                chipCoroutine = StartCoroutine(AnimateChip());
            }
            else
            {
                if (chipCoroutine != null)
                {
                    StopCoroutine(chipCoroutine);
                    chipCoroutine = null;
                }
                hpChipBar.value = newValue;
            }
        }
    }

    public void UpdateShieldUI()
    {
        if (shieldBar == null) return;

        shieldBar.minValue = 0f;
        shieldBar.maxValue = 1f;

        float shieldValue = (float)stats.shield / stats.maxHP;

        shieldBar.value = Mathf.Clamp01(shieldValue);
    }

    private IEnumerator AnimateChip()
    {
        yield return new WaitForSeconds(chipDelay);

        while (hpChipBar.value > hpBar.value)
        {
            hpChipBar.value = Mathf.MoveTowards(
                hpChipBar.value,
                hpBar.value,
                Time.deltaTime * chipSpeed
            );

            yield return null;
        }

        hpChipBar.value = hpBar.value;
        chipCoroutine = null;
    }

    // Clear all conditions and skills
    public void ClearAllConditionsAndSkills()
    {
        activeConditions.Clear();
        activeSkills.Clear();
        conditionPanelUI?.UpdateConditions(activeConditions);
        skillPanelUI?.ClearAll();
        stats.shield = 0;
    }

    // ================== Damage & Heal ==================
    public virtual void TakeDamage(int amount)
    {
        // ===== Check Dodge / Miss từ Conditions =====
        foreach (var cond in activeConditions)
        {
            float dodge = cond.GetDodgeChance();
            if (dodge > 0f && Random.value < dodge)
            {
                Debug.Log($"[TakeDamage] {name} dodged the attack ({cond.type})!");
                return; // hoàn toàn né tránh
            }
        }

        int remaining = amount;

        // ===== Absorb by Shield =====
        if (stats.shield > 0)
        {
            int absorbed = Mathf.Min(stats.shield, remaining);
            stats.shield -= absorbed;
            remaining -= absorbed;            
        }
        shieldBar.gameObject.SetActive(stats.shield > 0);
        if (remaining > 0)
        {
            // ===== Multiplier từ Conditions =====
            float multiplier = 1f;
            foreach (var cond in activeConditions)
                multiplier *= cond.GetDamageTakenMultiplier();

            // ===== Armor (Fragile xử lý trong multiplier) =====
            int raw = Mathf.Max(remaining - stats.defense, 0);
            int dmg = Mathf.RoundToInt(raw * multiplier);

            dmg = Mathf.Max(dmg, 0);

            stats.currentHP -= dmg;
            stats.currentHP = Mathf.Max(stats.currentHP, 0);

            // Relic: cứu khỏi cái chết
            if (stats.currentHP <= 0 && relicManager != null)
                relicManager.TryPreventDeath(this);
        }
        UpdateUI();
    }

    public virtual void Heal(int amount, CardType vfxType = CardType.Mellee)
    {
        // Chỉ heal nếu máu chưa đầy hoặc muốn hiển thị effect
        if (amount <= 0) return;

        stats.currentHP = Mathf.Min(stats.currentHP + amount, stats.maxHP);
        UpdateUI();

        // ▶ PLAY VFX HEAL
        // Target là chính mình (this), EffectKind là Heal
        //PlayImpact(this, vfxType, ImpactEffectKind.Heal);

        Debug.Log($"[Heal] {name} healed {amount} HP");

        // (Optional) Nếu bạn có popup cho máu, gọi ở đây:
        // DamagePopupManager.Instance.ShowPopup(transform.position, -amount, false); // Ví dụ số âm là màu xanh
    }

    // Cập nhật Method AddShield
    public virtual void AddShield(int amount, CardType vfxType = CardType.Special)
    {
        Debug.Log("Gain Shiled");
        SoundManager.Instance.Play("ShieldActivate");
        if (relicManager != null)
            relicManager.ApplyOnAddShield(this, ref amount);
        // ===== Multiplier từ Conditions =====
        float multiplier = 1f;
        foreach (var cond in activeConditions)
            multiplier *= cond.GetShieldGainMultiplier();

        int finalShield = Mathf.RoundToInt(amount * multiplier);
        if (finalShield > 0)
        {
            stats.shield += finalShield;
            UpdateUI();
            //UpdateShieldUI();
            shieldBar.gameObject.SetActive(true);
        }
    }

    #region raw damage
    // Deal raw damage, bypass all checks and effects
    public bool DealRawDamage(Character target, int dmg)
    {
        if (target == null) return false;
        target.TakeDamage(dmg);
        return true;
    }
    #endregion 
    private ImpactEffectKind GetImpactForHit(bool isMiss, bool isDodge, bool isCrit, bool hitArmor)
    {
        if (isMiss) return ImpactEffectKind.Miss;
        if (isDodge) return ImpactEffectKind.Dodge;
        if (isCrit) return ImpactEffectKind.Crit;
        if (hitArmor) return ImpactEffectKind.HitArmor;

        return ImpactEffectKind.Damage;
    }

    // Deal damage with all checks (miss, dodge, crit, conditions, skills...)
    public bool DealDamage(Character target, int baseDamage, ImpactProfile impactProfile = null)
    {
        // ===== Check attacker miss =====
        float selfMissChance = 0f;
        foreach (var cond in activeConditions)
        {
            float chance = cond.GetAttackerMissChance();

            // Relic: chỉnh tỷ lệ miss của từng condition
            if (relicManager != null)
                chance = relicManager.ApplyOnCalculateMissChance(this, cond.type, chance);

            selfMissChance = Mathf.Max(selfMissChance, chance);
        }

        if (selfMissChance > 0f && Random.value < selfMissChance)
        {
            //Debug.Log($"[DealDamage] {name} missed due to self condition!");
            DamagePopupManager.Instance.ShowPopup(target.GetDamagePopupPosition(), 0, true);
            // Impact VFX cho Miss
            PlayImpact(target, impactProfile, ImpactEffectKind.Miss);
            return false;
        }

        // ===== Check target dodge =====
        foreach (var cond in target.activeConditions)
        {
            float dodge = cond.GetDodgeChance();
            if (dodge > 0f && Random.value < dodge)
            {
                Debug.Log($"[DealDamage] {target.name} dodged!");
                DamagePopupManager.Instance.ShowPopup(target.transform.position, 0, true);

                // Impact VFX cho Dodge
                PlayImpact(target, impactProfile, ImpactEffectKind.Dodge);
                target.NotifyDodged(this);
                return false;
            }
        }

        // ===== Damage multiplier =====
        float multiplier = 1f;
        foreach (var cond in activeConditions)
            multiplier *= cond.Get_Damage_Deal_Multiplier();

        // ===== Flat bonus từ Skills (Strength) =====
        int flatBonus = 0;
        foreach (var skill in activeSkills)
            flatBonus += skill.GetDamageBonus();

        int dmg = Mathf.RoundToInt((baseDamage + flatBonus) * multiplier);

        // Relic BEFORE
        if (relicManager != null)
            dmg = relicManager.ApplyOnBeforeDealDamage(this, target, dmg);

        // ===== Crit =====
        bool isCrit = false;
        bool forcedBySkill = false;
        foreach (var cond in activeConditions)
            if (cond.ForceCritical()) { isCrit = true; break; }
        if (!isCrit)
        {
            foreach (var skill in activeSkills)
                if (skill.ForceCritical()) { isCrit = true; forcedBySkill = true; break; }
        }
        if (!isCrit && Random.value < stats.critChance)
            isCrit = true;
        if (isCrit)
            dmg = Mathf.RoundToInt(dmg * stats.critDamage);

        if (target.relicManager != null)
            target.relicManager.ApplyOnBeforeTakeDamage(target, this, dmg);
        if (stats.currentHP <= 0)
            return false;

        // ===== Apply damage =====
        int shieldBefore = target.stats.shield;
        int beforeHP = target.stats.currentHP;
        target.TakeDamage(dmg);
        int afterHP = target.stats.currentHP;

        bool isDead = target.stats.currentHP <= 0;
        bool hitArmor = !isDead && ((afterHP - beforeHP) != -dmg);

        // Relic AFTER
        if (relicManager != null)
            relicManager.ApplyOnAfterDealDamage(this, target, dmg);
        if (isCrit && relicManager != null)
            relicManager.ApplyOnCriticalHit(this, target, dmg);
        // Relic của NGƯỜI BỊ ĐÁNH (target)
        if (target.relicManager != null)
            target.relicManager.ApplyOnAfterTakeDamage(target, this, dmg);
        foreach (var skill in target.activeSkills.ToArray())
            skill.OnTakeHit(target, this, dmg);
        if (afterHP < beforeHP)
            target.ConsumeStoneSkinOnHpLoss();

        ImpactEffectKind finalImpact =GetImpactForHit(isMiss: false,isDodge: false,isCrit: isCrit,hitArmor: hitArmor );
        PlayImpact(target, impactProfile, finalImpact);

        // ===== Damage popup =====
        DamagePopupManager.Instance.ShowPopup(target.GetDamagePopupPosition(), dmg, isCrit);

        // Skill đánh trúng thẳng HP (Lacerate...)
        if (!isDead && shieldBefore <= 0 && afterHP < beforeHP)
        {
            foreach (var skill in activeSkills.ToArray())
                skill.OnDirectHpHit(this, target);
        }

        // ===== Skills hook =====
        foreach (var skill in activeSkills.ToArray())
        {
            skill.OnHit(this, target, dmg, forcedBySkill && skill.ForceCritical());
            skillPanelUI?.UpdateStacks(skill.type, skill.stacks);
        }

        // Cleanup skills
        for (int i = activeSkills.Count - 1; i >= 0; i--)
        {
            if (activeSkills[i].stacks <= 0)
            {
                skillPanelUI?.RemoveSkill(activeSkills[i].type);
                activeSkills.RemoveAt(i);
            }
        }

        return true;
    }
    public void AddCondition(Condition newCondition, bool isFromPlayer, CardType vfxType = CardType.Special)
    {
        if (relicManager != null && relicManager.IsConditionBlocked(this, newCondition.type))
        {
            return;
        }
        bool isSelfApplied = isFromPlayer == (this is Player);
        if (!isSelfApplied)
        {
            foreach (var skill in activeSkills)
            {
                if (skill.TryBlockCondition())
                {
                    Debug.Log($"[Condition] {name} resisted {newCondition.type} ({skill.stacks} stacks left)");
                    if (skill.stacks <= 0)
                    {
                        skillPanelUI?.RemoveSkill(skill.type);
                        activeSkills.Remove(skill);
                    }
                    else{skillPanelUI?.UpdateStacks(skill.type, skill.stacks);} return;
                }
            }
        }
        newCondition = newCondition.Clone();

        if (relicManager != null)
            relicManager.ApplyOnBeforeAddCondition(this, newCondition);
        // Không thể replace nếu có Immunity
        foreach (var cond in activeConditions)
        {
            if (cond.IsImmune())
            {
                Debug.Log($"[Condition] {name} is immune, cannot add {newCondition.type}");
                return;
            }
        }
        Condition existing = activeConditions.Find(c => c.type == newCondition.type);
        if (existing != null)
        {
            existing.duration += newCondition.duration;
            Debug.Log($"[Condition] {newCondition.type} refreshed, new duration = {existing.duration}");
        }
        else
        {
            if (activeConditions.Count >= maxConditions)
            {
                Condition removed = activeConditions[0];
                removed.OnExpire(this);
                activeConditions.RemoveAt(0);
                Debug.Log($"[Condition] Removed {removed.type}");
            }
            Condition clone = newCondition.Clone();
            // 🟢 Gán owner chi tiết
            if (isFromPlayer)
                clone.owner = (this is Player) ? ConditionOwner.PlayerOnSelf : ConditionOwner.Player;
            else
                clone.owner = (this is EnemyView) ? ConditionOwner.EnemyOnSelf : ConditionOwner.Enemy;

            clone.justApplied = true;
            activeConditions.Add(clone);           // Debug.Log($"[Condition] Added {clone.type} ({clone.duration} turns) from {clone.owner}");
        }
        OnConditionApplied(newCondition, isFromPlayer);
        ConditionVFXHelper.Instance.Play(this, newCondition.type);
        if (conditionPanelUI != null)
            conditionPanelUI.UpdateConditions(activeConditions);
    }

    // Gọi ở START TURN
    public void TriggerConditionEffects()
    {
        foreach (var cond in activeConditions.ToArray())
        {
            cond.OnTurn(this); // chỉ chạy effect, KHÔNG trừ duration
        }
    }

    // Player tự buff chính mình
    public void DecreasePlayerSelfConditions()
    {
        for (int i = activeConditions.Count - 1; i >= 0; i--)
        {
            var cond = activeConditions[i];
            if (cond.owner == ConditionOwner.PlayerOnSelf)
            {
                cond.duration--;
                if (cond.duration <= 0)
                {
                    cond.OnExpire(this);
                    activeConditions.RemoveAt(i);
                }
            }
        }
        conditionPanelUI?.UpdateConditions(activeConditions);
    }

    // Enemy tự buff chính mình
    public void DecreaseEnemySelfConditions()
    {
        for (int i = activeConditions.Count - 1; i >= 0; i--)
        {
            var cond = activeConditions[i];
            if (cond.owner == ConditionOwner.EnemyOnSelf)
            {
                if (cond.justApplied) { cond.justApplied = false; continue; }
                cond.duration--;
                if (cond.duration <= 0)
                {
                    cond.OnExpire(this);
                    activeConditions.RemoveAt(i);
                }
            }
        }
        conditionPanelUI?.UpdateConditions(activeConditions);
    }

    // Gọi ở END TURN của Player
    public void DecreasePlayerConditions()
    {
        for (int i = activeConditions.Count - 1; i >= 0; i--)
        {
            var cond = activeConditions[i];
            if (cond.owner == ConditionOwner.Player) // chỉ giảm condition do Player cast
            {
                cond.duration--;
                if (cond.duration <= 0)
                {
                    cond.OnExpire(this);
                    activeConditions.RemoveAt(i);
                }
            }
        }
        conditionPanelUI?.UpdateConditions(activeConditions);
    }

    // Gọi ở END TURN của Enemy
    public void DecreaseEnemyConditions()
    {
        for (int i = activeConditions.Count - 1; i >= 0; i--)
        {
            var cond = activeConditions[i];
            if (cond.owner == ConditionOwner.Enemy) // chỉ giảm condition do Enemy cast
            {
                cond.duration--;
                if (cond.duration <= 0)
                {
                    cond.OnExpire(this);
                    activeConditions.RemoveAt(i);
                }
            }
        }
        conditionPanelUI?.UpdateConditions(activeConditions);
    }

    // ================== Skill ==================
    public void AddSkill(Skill newSkill)
    {
        Skill existing = activeSkills.Find(s => s.type == newSkill.type);

        if (existing != null)
        {
            existing.stacks = Mathf.Min(existing.stacks + newSkill.stacks, existing.MaxStacks);
            existing.value = Mathf.Max(existing.value, newSkill.value);
        }
        else
        {
            Skill clone = newSkill.Clone();
            clone.stacks = Mathf.Min(clone.stacks, clone.MaxStacks);
            activeSkills.Add(clone);
            Debug.Log($"[Skill] Added {newSkill.type} ({clone.stacks} stacks)");
        }

        if (skillPanelUI != null)
        {
            var currentStacks = activeSkills.Find(s => s.type == newSkill.type).stacks;
            skillPanelUI.UpdateStacks(newSkill.type, currentStacks);
        }
    }
    public void ApplyStun(int turns)
    {
        isStunned = true;
        stunDuration = Mathf.Max(stunDuration, turns);
        Debug.Log($"{name} is stunned for {stunDuration} turns!");
    }
    public void TickStun()
    {
        if (isStunned)
        {
            stunDuration--;
            if (stunDuration <= 0)
            {
                isStunned = false;
                Debug.Log($"{name} recovered from stun!");
            }
        }
    }
    // gain shield = số stack StoneSkin
    public void TriggerEndTurnSkills()
    {
        int shield = 0;
        foreach (var skill in activeSkills)
            shield += skill.GetEndTurnShield();

        if (shield > 0)
            AddShield(shield);
    }
    // Gọi khi chủ skill né thành công 1 đòn
    public void NotifyDodged(Character attacker)
    {
        foreach (var skill in activeSkills.ToArray())
            skill.OnDodge(this, attacker);
    }

    // Gọi ở đầu lượt mới của chủ skill: trừ 1 stack các skill theo lượt
    public void TickTurnSkills()
    {
        for (int i = activeSkills.Count - 1; i >= 0; i--)
        {
            var skill = activeSkills[i];
            if (!skill.OnNewTurn()) continue;

            if (skill.stacks <= 0)
            {
                skillPanelUI?.RemoveSkill(skill.type);
                activeSkills.RemoveAt(i);
            }
            else
            {
                skillPanelUI?.UpdateStacks(skill.type, skill.stacks);
            }
        }
    }
    // Gọi sau khi chủ skill chơi xong 1 lá bài: gây damage cho toàn bộ enemy còn sống
    public void TriggerOnCardPlayedSkills(List<EnemyView> enemies)
    {
        if (enemies == null) return;

        int dmg = 0;
        foreach (var skill in activeSkills)
            dmg += skill.GetCardPlayedDamage();

        if (dmg <= 0) return;

        foreach (var e in enemies.ToArray())
        {
            if (e == null || e.stats.currentHP <= 0) continue;

            DealRawDamage(e, dmg);
            DamagePopupManager.Instance.ShowPopup(e.GetDamagePopupPosition(), dmg, false);
        }
    }
    // Gọi khi bị đánh trúng và mất HP: trừ 1 stack StoneSkin
    private void ConsumeStoneSkinOnHpLoss()
    {
        for (int i = activeSkills.Count - 1; i >= 0; i--)
        {
            var skill = activeSkills[i];
            if (!skill.OnHpLostFromHit()) continue;

            if (skill.stacks <= 0)
            {
                skillPanelUI?.RemoveSkill(skill.type);
                activeSkills.RemoveAt(i);
            }
            else
            {
                skillPanelUI?.UpdateStacks(skill.type, skill.stacks);
            }
        }
    }

    // IMPACT CALL
    private void PlayImpact(Character target, ImpactProfile profile,ImpactEffectKind effect)
    {
        if (NewAttackImpactManager.Instance == null)
            return;

        NewAttackImpactManager.Instance.PlayImpact(profile, effect,
            transform,
            target != null ? target.targetHelper : null,
            target != null ? target.targetHelper.position : transform.position
        );
    }

    // Helper
    public Vector3 GetDamagePopupPosition()
    {
        return targetHelper != null
            ? targetHelper.position
            : transform.position;
    }
    public bool IsCardTypeBlocked(CardType cardType)
    {
        foreach (var cond in activeConditions)
            if (cond.BlocksCardType(cardType))
                return true;
        return false;
    }

    // RANDOM MINI SYSTEM
    private bool RollMiss() => Random.value < 0.05f;
    private bool RollDodge() => Random.value < 0.05f;
    private bool RollCrit(ref int dmg)
    {
        if (Random.value < 0.1f)
        {
            dmg = Mathf.RoundToInt(dmg * 1.5f);
            return true;
        }
        return false;
    }

}
