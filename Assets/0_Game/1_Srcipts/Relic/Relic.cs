using UnityEngine;
using System.Collections.Generic;
public enum RelicRarity
{
    Common,
    Uncommon,
    Rare,
    Legendary,
    Event
}

public abstract class Relic : ScriptableObject
{
    [Header("Basic Info")]
    public string relicName;
    public Sprite icon;
    public RelicRarity rarity;

    [Header("Description")]
    [TextArea(3, 5)]
    public string defaultDescription;

    [TextArea(3, 5)]
    public string upgradeDescription;

    [TextArea(3, 5)]
    public string loreDescription;

    [Header("Bool")]
    public bool canSell = true;
    public bool canUpgrade = true;

    [Header("Shop")]
    public int gold_Buy = 10;
    public int gold_Sell = 10;

    [Header("Upgrade")]
    public int maxLevel = 2;
    public int upgradeCost = 50;

    // Damage
    public virtual int OnBeforeDealDamage(Character attacker, Character target, int baseDamage) => baseDamage;
    public virtual int OnBeforeDealDamage(Character attacker, Character target, int baseDamage, int level) => OnBeforeDealDamage(attacker, target, baseDamage);
    public virtual void OnAfterDealDamage(Character attacker, Character target, int damageDealt) { }
    public virtual void OnAfterDealDamage(Character attacker, Character target, int damageDealt, int level) => OnAfterDealDamage(attacker, target, damageDealt);

    // Heal
    public virtual void OnHeal(Character self, ref int amount) { }
    public virtual void OnHeal(Character self, ref int amount, int level)=> OnHeal(self, ref amount);

    // Shield
    public virtual void OnAddShield(Character self, ref int amount) { }
    public virtual void OnAddShield(Character self, ref int amount, int level)=> OnAddShield(self, ref amount);

    // Gold reward
    public virtual void OnGoldReward(Character self, ref int amount) { }
    public virtual void OnGoldReward(Character self, ref int amount, int level) => OnGoldReward(self, ref amount);

    // Enemy killed
    public virtual void OnEnemyKilled(Character self, EnemyView enemy, bool isLastEnemy) { }
    public virtual void OnEnemyKilled(Character self, EnemyView enemy, bool isLastEnemy, int level) => OnEnemyKilled(self, enemy, isLastEnemy);

    // Card played
    public virtual void OnCardPlayed(Character self, CardInstance card) { }
    public virtual void OnCardPlayed(Character self, CardInstance card, int level) => OnCardPlayed(self, card);

    // Player turn start
    public virtual void OnPlayerTurnStart(Character self) { }
    public virtual void OnPlayerTurnStart(Character self, int level) => OnPlayerTurnStart(self);

    // Player turn end
    public virtual void OnPlayerTurnEnd(Character self, List<EnemyView> enemies) { }
    public virtual void OnPlayerTurnEnd(Character self, List<EnemyView> enemies, int level) => OnPlayerTurnEnd(self, enemies);

    // Condition immunity
    public virtual bool BlocksCondition(Character self, ConditionType type) => false;
    public virtual bool BlocksCondition(Character self, ConditionType type, int level) => BlocksCondition(self, type);

    // Battle end
    public virtual void OnBattleEnd(Character self) { }
    public virtual void OnBattleEnd(Character self, int level) => OnBattleEnd(self);

    // Take damage (self = người bị đánh)
    public virtual void OnAfterTakeDamage(Character self, Character attacker, int damageTaken) { }
    public virtual void OnAfterTakeDamage(Character self, Character attacker, int damageTaken, int level) => OnAfterTakeDamage(self, attacker, damageTaken);

    // Battle start
    public virtual void OnBattleStart(Character self) { }
    public virtual void OnBattleStart(Character self, int level) => OnBattleStart(self);

    // Critical hit
    public virtual void OnCriticalHit(Character attacker, Character target, int damage) { }
    public virtual void OnCriticalHit(Character attacker, Character target, int damage, int level) => OnCriticalHit(attacker, target, damage);

    // Before add condition (self = người nhận condition)
    public virtual void OnBeforeAddCondition(Character self, Condition condition) { }
    public virtual void OnBeforeAddCondition(Character self, Condition condition, int level) => OnBeforeAddCondition(self, condition);

    // Enter shop
    public virtual void OnEnterShop(Character self) { }
    public virtual void OnEnterShop(Character self, int level) => OnEnterShop(self);

    public virtual bool SingleUse => false;

    // Chặn cái chết: trả về true nếu relic đã cứu được nhân vật
    public virtual bool OnPreventDeath(Character self) => false;
    public virtual bool OnPreventDeath(Character self, int level) => OnPreventDeath(self);

    // Mana depleted (mana vừa về 0 sau khi tiêu)
    public virtual void OnManaDepleted(Character self) { }
    public virtual void OnManaDepleted(Character self, int level) => OnManaDepleted(self);

    // Before take damage (self = người bị đánh, shield còn nguyên)
    public virtual void OnBeforeTakeDamage(Character self, Character attacker, int incomingDamage) { }
    public virtual void OnBeforeTakeDamage(Character self, Character attacker, int incomingDamage, int level) => OnBeforeTakeDamage(self, attacker, incomingDamage);

    // Calculate miss chance (source = condition đang gây miss)
    public virtual float OnCalculateMissChance(Character self, ConditionType source, float chance) => chance;
    public virtual float OnCalculateMissChance(Character self, ConditionType source, float chance, int level) => OnCalculateMissChance(self, source, chance);

    // Equip
    public virtual void OnEquip(Character self) { }
    public virtual void OnEquip(Character self, int level)=> OnEquip(self);
    public virtual void OnUnequip(Character self) { }
    public virtual void OnUnequip(Character self, int level)=> OnUnequip(self);

}