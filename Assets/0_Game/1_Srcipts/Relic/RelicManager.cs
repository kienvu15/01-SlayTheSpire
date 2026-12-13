using System;
using System.Collections.Generic;
using UnityEngine;

public class RelicManager : MonoBehaviour
{
    public static RelicManager Instance;

    [Header("Relic Inventory")]
    public List<RelicInstance> equippedRelics = new List<RelicInstance>();

    // UI Events
    public Action<RelicInstance> onRelicAdded;
    public Action<RelicInstance> onRelicRemoved;

    // Owner Character
    public Character owner;

    private void Awake() => Instance = this;

    // EQUIP / UNEQUIP
    public void EquipRelic(Relic relic)
    {
        if (relic == null) return;

        // Kiểm tra Relic đã sở hữu chưa
        foreach (var instance in equippedRelics)
        {
            if (instance.relicData == relic)
                return;
        }

        RelicInstance newInstance = new RelicInstance
        {
            relicData = relic,
            level = 1
        };

        equippedRelics.Add(newInstance);

        // Áp dụng hiệu ứng
        newInstance.Equip(owner);

        // Thông báo UI
        onRelicAdded?.Invoke(newInstance);
    }

    public void UnequipRelic(RelicInstance instance)
    {
        if (instance == null) return;
        if (equippedRelics.Contains(instance))
        {
            // Gỡ hiệu ứng trước
            instance.Unequip(owner);
            equippedRelics.Remove(instance);
            onRelicRemoved?.Invoke(instance);
        }
    }

    public void AddRelic(Relic relic)
    {
        EquipRelic(relic);
    }

    // UPGRADE
    public void UpgradeRelic(RelicInstance instance)
    {
        if (instance == null) return;
        if (!equippedRelics.Contains(instance)) return;
        if (!instance.CanUpgrade()) return;
        instance.Upgrade(owner);
        Debug.Log(
            $"Upgraded {instance.relicData.relicName} to Level {instance.level}"
        );
    }

    // BRIDGE HOOKS
    public int ApplyOnBeforeDealDamage(Character attacker,Character target,int baseDamage)
    {
        int modified = baseDamage;

        foreach (var instance in equippedRelics)
        {
            modified = instance.relicData.OnBeforeDealDamage(
                attacker,
                target,
                modified,
                instance.level
            );
        }

        return modified;
    }
    public void ApplyOnAfterDealDamage(Character attacker,Character target,int damageDealt)
    {
        foreach (var instance in equippedRelics)
        {
            instance.relicData.OnAfterDealDamage(
                attacker,
                target,
                damageDealt,
                instance.level
            );
        }
    }
    public void ApplyOnHeal(Character self, ref int amount)
    {
        foreach (var instance in equippedRelics)
        {
            instance.relicData.OnHeal(
                self,
                ref amount,
                instance.level
            );
        }
    }
    public void ApplyOnAddShield(Character self, ref int amount)
    {
        foreach (var instance in equippedRelics)
        {
            instance.relicData.OnAddShield(
                self,
                ref amount,
                instance.level
            );
        }
    }
    public void ApplyOnGoldReward(ref int amount)
    {
        foreach (var instance in equippedRelics)
        {
            instance.relicData.OnGoldReward(
                owner,
                ref amount,
                instance.level
            );
        }
    }
    public void ApplyOnEnemyKilled(EnemyView enemy, bool isLastEnemy)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnEnemyKilled(owner,enemy,isLastEnemy,instance.level);
        }
    }
    public void ApplyOnCardPlayed(CardInstance card)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnCardPlayed(owner,card,instance.level);
        }
    }
    public void ApplyOnPlayerTurnStart()
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnPlayerTurnStart(owner,instance.level);
        }
    }
    public bool IsConditionBlocked(Character self, ConditionType type)
    {
        foreach (var instance in equippedRelics)
        {
            if (instance.relicData.BlocksCondition(self, type, instance.level))
                return true;
        }
        return false;
    }
    public void ApplyOnBattleEnd()
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnBattleEnd(owner,instance.level);
        }
    }
    public void ApplyOnAfterTakeDamage(Character self, Character attacker, int damageTaken)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnAfterTakeDamage(self,attacker,damageTaken,instance.level);
        }
    }
    public void ApplyOnBattleStart()
    {
        triggeredThisBattle.Clear();
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnBattleStart(owner,instance.level);
        }
    }
    public void ApplyOnPlayerTurnEnd(List<EnemyView> enemies)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnPlayerTurnEnd(owner,enemies,instance.level
            );
        }
    }
    public void ApplyOnCriticalHit(Character attacker, Character target, int damage)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnCriticalHit(attacker,target,damage,instance.level);
        }
    }
    public void ApplyOnBeforeAddCondition(Character self, Condition condition)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnBeforeAddCondition(self,condition,instance.level);
        }
    }
    public void ApplyOnEnterShop()
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnEnterShop(owner,instance.level);
        }
    }
    public bool TryPreventDeath(Character self)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            if (instance.relicData == null) continue;

            bool single = instance.relicData.SingleUse;
            if (single && instance.isUsed) continue;

            if (instance.relicData.OnPreventDeath(self, instance.level))
            {
                if (single) instance.isUsed = true;
                return true;
            }
        }
        return false;
    }
    public void ApplyOnBeforeTakeDamage(Character self, Character attacker, int incomingDamage)
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnBeforeTakeDamage(self,attacker,incomingDamage,instance.level);
        }
    }
    public float ApplyOnCalculateMissChance(Character self, ConditionType source, float chance)
    {
        foreach (var instance in equippedRelics)
        {
            chance = instance.relicData.OnCalculateMissChance(self,source,chance,instance.level);
        }
        return chance;
    }

    // Relic đã kích hoạt trong trận hiện tại (dùng cho relic "1 lần mỗi trận")
    private readonly HashSet<Relic> triggeredThisBattle = new HashSet<Relic>();
    // Trả về true nếu đây là lần đầu relic kích hoạt trong trận này
    public bool TryTriggerOncePerBattle(Relic relic)
    {
        return triggeredThisBattle.Add(relic);
    }

    // Relic đã kích hoạt trong lượt hiện tại (dùng cho relic "1 lần mỗi lượt")
    private readonly HashSet<Relic> triggeredThisTurn = new HashSet<Relic>();
    public bool TryTriggerOncePerTurn(Relic relic)
    {
        return triggeredThisTurn.Add(relic);
    }
    public void ApplyOnManaDepleted()
    {
        foreach (var instance in equippedRelics.ToArray())
        {
            instance.relicData.OnManaDepleted(owner,instance.level);
        }
    }

    // Bộ đếm theo relic (dùng cho relic kiểu "mỗi N lần")
    private readonly Dictionary<Relic, int> counters = new Dictionary<Relic, int>();
    public int IncrementCounter(Relic relic)
    {
        counters.TryGetValue(relic, out int value);
        value++;
        counters[relic] = value;
        return value;
    }
    public void ResetCounter(Relic relic)
    {
        counters[relic] = 0;
    }

}