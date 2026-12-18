using System.Collections.Generic;
using UnityEngine;

public enum Type
{
    Attack,
    Buff,
    AddShield,
    Heal,
    BadBuff,
    Charge,
    Unknown
}

public enum BuffTargetMode
{
    None,
    SelfOnly,       
    SelfOrAlly,     
    AllyOnly  
}

[CreateAssetMenu(fileName = "NewEnemyAction", menuName = "Enemy/Action")]
public class EnemyAction : ScriptableObject
{
    [Header("Action Info")]
    public Type type;
    public BuffTargetMode buffTargetMode; 
    public string actionName;
    public int cooldown; 

    [HideInInspector]
    public int currentCooldown;
    public List<EffectData> effects;

    public void Apply(Character self, Character target = null, List<int> overrideValues = null)
    {
        Debug.Log($"[Action] {name} type={type} mode={buffTargetMode} target={target?.name} targetFaction={target?.faction}");
        switch (type)
        {
            case Type.Buff:
                if (target == null || target.faction == Faction.Player)
                {
                    switch (buffTargetMode)
                    {
                        case BuffTargetMode.SelfOnly:
                            target = self;
                            break;

                        case BuffTargetMode.SelfOrAlly:
                            if (Random.value < 0.5f || BattleManager.Instance.enemies.Count <= 1)
                            {
                                target = self;
                            }
                            else
                            {
                                target = BattleManager.Instance.GetRandomAlly(self, false);
                            }
                            break;

                        case BuffTargetMode.AllyOnly:
                            target = BattleManager.Instance.GetRandomAlly(self, false);
                            break;
                    }
                }
                break;
            case Type.Heal:
                if (target == null || target.faction == Faction.Player)
                {
                    switch (buffTargetMode)
                    {
                        case BuffTargetMode.SelfOnly:
                            target = self;
                            break;

                        case BuffTargetMode.SelfOrAlly:
                            if (Random.value < 0.3f || BattleManager.Instance.enemies.Count <= 1)
                            {
                                target = self;
                            }
                            else
                            {
                                target = BattleManager.Instance.GetRandomAlly(self, false);
                            }
                            break;

                        case BuffTargetMode.AllyOnly:
                            target = BattleManager.Instance.GetRandomAlly(self, false);
                            break;
                    }
                }
                break;
            case Type.AddShield:
                if (target == null || target.faction == Faction.Player)
                {
                    switch (buffTargetMode)
                    {
                        case BuffTargetMode.SelfOnly:
                            target = self;
                            break;

                        case BuffTargetMode.SelfOrAlly:
                            if (Random.value < 0.5f || BattleManager.Instance.enemies.Count <= 1)
                            {
                                target = self;
                            }
                            else
                            {
                                target = BattleManager.Instance.GetRandomAlly(self, false);
                            }
                            break;

                        case BuffTargetMode.AllyOnly:
                            target = BattleManager.Instance.GetRandomAlly(self, false);
                            break;
                    }
                }
                break;
            case Type.Attack:

            case Type.BadBuff:
            case Type.Charge:
                if (target == null)
                {
                    target = BattleManager.Instance.player;
                }
                break;

            default:
                if (target == null)
                {
                    Debug.LogWarning($"[EnemyAction] {actionName} không có target!");
                }
                break;
        }

        var ctx = new EffectContext
        {
            self = self,
            target = target,
            level = 1,
            player = BattleManager.Instance.player,
            enemies = BattleManager.Instance.enemies,   
            deck = Deck.instance                      
        };

        for (int i = 0; i < effects.Count; i++)
        {
            var effect = effects[i];
            if (effect == null) continue;

            int ov = (overrideValues != null && i < overrideValues.Count) ? overrideValues[i] : -1;
            ctx.hasOverride = ov >= 0;
            ctx.overrideValue = ov;
            ctx.target = effect.targetMode == EffectTarget.Self ? self : target;
            effect.Apply(ctx);
        }

    }

}