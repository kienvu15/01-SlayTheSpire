using UnityEngine;

public enum ConditionVFXAnimation
{
    Fade,
    DropDown,
    ScaleUp,
    ShakeFade,
    ScaleAndFade
}

[System.Serializable]
public class ConditionVFXConfig
{
    [Header("Condition")]
    public ConditionType conditionType;

    [Header("Visual")]
    public GameObject prefab;
    public Sprite sprite;

    [Header("Animation")]
    public ConditionVFXAnimation appearAnimation;

    public float appearDuration = 0.3f;
    public float holdDuration = 0.6f;
    public float disappearDuration = 0.3f;

    [Header("Animation Settings")]
    public float moveDistance = 80f;
    public float startScale = 0.3f;
    public float shakeStrength = 8f;
}
