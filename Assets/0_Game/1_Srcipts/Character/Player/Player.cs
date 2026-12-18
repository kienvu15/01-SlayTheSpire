using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Player : Character
{
    public static Player Instance;

    [Header("Player")]
    public Image avatarImage;
    public RectTransform avatarImageTR;    
    public Animator animator;
    public GameObject canvas;
    public ParticleSystem hit_Blood;

    [Header("Damage Vignette")]
    [SerializeField] public Volume globalVolume;

    private Vignette damageVignette;
    private Sequence vignetteSequence;

    private float originalVignetteIntensity;
    private Color originalVignetteColor;

    private void Awake() 
    { 
        Instance = this;
    }

    protected override void Start()
    {
        if (globalVolume != null && globalVolume.profile.TryGet(out damageVignette))
        {
            originalVignetteIntensity = damageVignette.intensity.value;
            originalVignetteColor = damageVignette.color.value;
        }
    }

    public override void TakeDamage(int amount)
    {
        int hpBefore = stats.currentHP;

        base.TakeDamage(amount);

        // Chỉ kích hoạt khi thực sự mất HP
        if (stats.currentHP < hpBefore)
        {
            UIShake.instance.Shake();
            hit_Blood.Play();

            PlayDamageVignette();
        }

        float hpPercent = (float)stats.currentHP / stats.maxHP;

        if (hpPercent <= 0.3f && stats.currentHP > 0)
        {
            UIManager.Instance.HP_Info.Play("Critical");
        }
        else
        {
            UIManager.Instance.HP_Info.Play("Idle");
        }

        UpdateCriticalUI();

        if (animator != null)
            animator.Play("Hit");

        Character_Info_UI.Instance.Update_InfoUI();
    }

    public override void AddShield(int amount, CardType vfxType = CardType.Special)
    {
        base.AddShield(amount);

        if (animator != null)
        {
            animator.SetTrigger("Up");
        }

        UIManager.Instance.block_info.DOKill();
        UIManager.Instance.block_info.localScale = Vector3.one;
        UIManager.Instance.block_info.DOScale(1.2f, 0.15f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                UIManager.Instance.block_info.DOScale(1f, 0.15f).SetEase(Ease.InQuad);
            });
    }

    private void UpdateCriticalUI()
    {
        bool isCritical = stats.currentHP > 0 &&
            (float)stats.currentHP / stats.maxHP <= 0.3f;

        if (UIManager.Instance.hpCriticalImage != null)
            UIManager.Instance.hpCriticalImage.color = Color.red;

        if (UIManager.Instance.hpCriticalCanvasGroup != null)
            UIManager.Instance.hpCriticalCanvasGroup.alpha = isCritical ? 1f : 0f;
    }

    private void PlayDamageVignette()
    {
        if (damageVignette == null) return;

        vignetteSequence?.Kill();

        damageVignette.color.overrideState = true;
        damageVignette.intensity.overrideState = true;

        vignetteSequence = DOTween.Sequence();

        // Chuyển sang đỏ và tăng cường độ
        vignetteSequence.Append(
            DOTween.To(() => damageVignette.color.value, x => damageVignette.color.value = x, Color.red, 0.06f
            )
        );

        vignetteSequence.Join(
            DOTween.To(() => damageVignette.intensity.value, x => damageVignette.intensity.value = x, 0.4f, 0.06f
            )
        );

        // Giữ hiệu ứng một chút
        vignetteSequence.AppendInterval(0.12f);

        // Trở về trạng thái ban đầu
        vignetteSequence.Append(
            DOTween.To(
                () => damageVignette.intensity.value,
                x => damageVignette.intensity.value = x,
                originalVignetteIntensity,
                0.4f
            ).SetEase(Ease.OutQuad)
        );

        vignetteSequence.Join(
            DOTween.To(
                () => damageVignette.color.value,
                x => damageVignette.color.value = x,
                originalVignetteColor,
                0.4f
            )
        );
    }

}

