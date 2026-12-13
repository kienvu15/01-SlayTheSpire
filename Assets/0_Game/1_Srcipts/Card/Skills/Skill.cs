using UnityEngine;

public enum SkillType
{
    LifeSteal,
    HeadShot,
    Stun,
    Strength,
    Thornmail,
    Resist,
    StoneSkin,
    ThousandCut,
    Lacerate,
    ToxicDodge
}

[System.Serializable]
public class Skill
{
    public SkillType type;
    public int stacks = 1;
    public const int StrengthPerStack = 2;
    public int value = 100;   // LifeSteal: % sát thương hồi lại. Skill khác bỏ qua

    public Skill Clone() => (Skill)MemberwiseClone(); public bool IsExpired => stacks <= 0;

    /// Đòn kế tiếp có chắc chắn crit không
    public bool ForceCritical() => type == SkillType.HeadShot && stacks > 0;
    public int GetDamageBonus() => type == SkillType.Strength ? stacks * StrengthPerStack : 0;
    public int GetEndTurnShield() => (type == SkillType.StoneSkin && stacks > 0) ? stacks : 0;
    public int GetCardPlayedDamage() => (type == SkillType.ThousandCut && stacks > 0) ? stacks : 0;
    public int MaxStacks => type == SkillType.Lacerate ? 1 : int.MaxValue;
    public void OnDirectHpHit(Character self, Character target)
    {
        if (stacks <= 0 || target == null) return;

        switch (type)
        {
            case SkillType.Lacerate:
                target.AddCondition(new Condition { type = ConditionType.Injury, duration = 1 },self is Player);
                break;
        }
    }

    /// Gọi sau khi đòn đã trúng. forcedCrit = đòn này crit là do skill ép
    public void OnHit(Character self, Character target, int damageDealt, bool forcedCrit)
    {
        if (stacks <= 0) return;

        switch (type)
        {
            case SkillType.HeadShot:
                if (forcedCrit)
                {
                    stacks--;
                    Debug.Log($"[Skill] {self.name} used HeadShot");
                }
                break;

            case SkillType.LifeSteal:
                int heal = Mathf.RoundToInt(damageDealt * value / 100f);
                if (heal > 0) self.Heal(heal);
                stacks--;
                Debug.Log($"[Skill] {self.name} healed {heal} HP from LifeSteal");
                break;

            case SkillType.Stun:
                if (target != null)
                {
                    target.ApplyStun(1);
                    stacks--;
                    Debug.Log($"[Skill] {self.name} stunned {target.name}");
                }
                break;

            case SkillType.Strength:
                // Passive: không trừ stack khi đánh
                break;
            case SkillType.Thornmail:
                break;
            case SkillType.Resist:
                break;
            case SkillType.StoneSkin:
                break;
            case SkillType.ThousandCut:
                break;
            case SkillType.Lacerate:
                break;
            case SkillType.ToxicDodge:
                break;
        }
    }

    public void OnTakeHit(Character self, Character attacker, int damageTaken)
    {
        if (stacks <= 0 || attacker == null || attacker == self) return;

        switch (type)
        {
            case SkillType.Thornmail:
                // Passive: phản damage = số stack, không trừ stack
                self.DealRawDamage(attacker, stacks);
                DamagePopupManager.Instance.ShowPopup(attacker.GetDamagePopupPosition(), stacks, false);
                Debug.Log($"[Skill] {self.name} Thornmail reflected {stacks} to {attacker.name}");
                break;
        }
    }

    public bool TryBlockCondition()
    {
        if (type != SkillType.Resist || stacks <= 0) return false;
        stacks--;
        return true;
    }

    public bool OnHpLostFromHit()
    {
        if (type != SkillType.StoneSkin || stacks <= 0) return false;
        stacks--;
        return true;
    }

    /// Gọi phía NGƯỜI NÉ khi né thành công. attacker = kẻ vừa bị né đòn
    public void OnDodge(Character self, Character attacker)
    {
        if (stacks <= 0 || attacker == null || attacker == self) return;

        switch (type)
        {
            case SkillType.ToxicDodge:
                attacker.AddCondition(
                    new Condition { type = ConditionType.Poisoned, duration = stacks },
                    self is Player);
                Debug.Log($"[Skill] {self.name} ToxicDodge poisoned {attacker.name} ({stacks})");
                break;
        }
    }

    /// Gọi mỗi khi đến lượt mới của chủ skill. true = stack đã bị trừ
    public bool OnNewTurn()
    {
        if (type != SkillType.ToxicDodge || stacks <= 0) return false;
        stacks--;
        return true;
    }

}