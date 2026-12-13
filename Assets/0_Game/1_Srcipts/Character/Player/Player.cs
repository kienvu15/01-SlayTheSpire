using UnityEngine;
using UnityEngine.UI;

public class Player : Character
{
    public static Player Instance;

    [Header("Player")]
    public Image avatarImage;
    public RectTransform avatarImageTR;
    
    public Animator animator;
    public GameObject canvas;
    public ParticleSystem hit_Blood;

    private void Awake() 
    { 
        Instance = this;
    }

    protected override void Start()
    {
    }

    public override void TakeDamage(int amount)
    {
        int hpBefore = stats.currentHP;

        base.TakeDamage(amount);

        if (stats.currentHP < hpBefore)
        {
            UIShake.instance.Shake();
            hit_Blood.Play();
        }

        if (animator != null)
        {
            animator.Play("Hit");
        }

        Character_Info_UI.Instance.Update_InfoUI();
    }

    public override void AddShield(int amount, CardType vfxType = CardType.Special)
    {
        base.AddShield(amount);

        if (animator != null)
        {
            animator.SetTrigger("Up");
        }
    }

}

