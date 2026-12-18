using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectContext
{
    public Character self;
    public Character target;
    public ManaSystem manaSystem;
    public Deck deck;

    public Discard discard;
    public CardPileViewer cardPileViewer;
    public ImpactProfile impactProfile;

    public CardInstance sourceCard;

    public int level = 1;           
    public bool hasOverride;        
    public int overrideValue;

    public bool lastHit = true;

    public Character player;                
    public List<EnemyView> enemies;         
    public HashSet<Character> hitTargets = new HashSet<Character>();

    // EffectContext
    public int discardMatchCount;                                  // số lá bỏ đúng type
    public List<CardInstance> discardedCards = new List<CardInstance>();

    public int GetValue(int baseValue) => hasOverride ? overrideValue : baseValue;

}

public enum EffectTarget { Default, Self, Target }
public abstract class EffectData : ScriptableObject
{
    [Header("Enemy Action")]
    [Tooltip("Dùng khi effect nằm trong EnemyAction. Default = theo target của action.")]
    public EffectTarget targetMode = EffectTarget.Default;

    public virtual bool RequiresTarget => false;
    public virtual bool CountsAsIntend => false;

    // true = lá bài chơi hợp lệ
    public abstract bool Apply(EffectContext ctx);

    // Cho UI intent/tooltip
    public virtual int GetIntentValue(EffectContext ctx) => 0;

    public virtual IEnumerator ApplyRoutine(EffectContext ctx, System.Action<bool> done)
    {
        done(Apply(ctx));
        yield break;
    }
}