using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetingArrow : MonoBehaviour
{
    [Header("Snap")]
    public RectTransform snapPoint;          // vị trí lá bài snap về
    public Vector2 startOffset = new Vector2(0, 120f); // mũi tên bắt đầu từ đỉnh lá bài

    [Header("Visual")]
    public RectTransform segmentPrefab;      // 1 chấm/đoạn nhỏ (Image)
    public RectTransform headPrefab;         // đầu mũi tên (Image)
    public int segmentCount = 18;
    public float arcHeight = 220f;
    public float minScale = 0.5f;
    public float maxScale = 1f;
    public float spriteAngleOffset = -90f;   // sprite hướng lên trên thì để -90
    public Color normalColor = Color.white;
    public Color onTargetColor = new Color(1f, 0.25f, 0.2f);

    private RectTransform rect;
    private readonly List<RectTransform> segments = new List<RectTransform>();
    private readonly List<Graphic> graphics = new List<Graphic>();
    private RectTransform head;
    private Vector2 start;
    private bool visible;

    void Awake()
    {
        rect = GetComponent<RectTransform>();

        for (int i = 0; i < segmentCount; i++)
            segments.Add(Instantiate(segmentPrefab, transform));

        head = Instantiate(headPrefab, transform);

        // QUAN TRỌNG: tắt raycast để không chặn EnemyDropZone
        foreach (Graphic g in GetComponentsInChildren<Graphic>(true))
        {
            g.raycastTarget = false;
            graphics.Add(g);
        }

        Hide();
    }

    public void Show(Vector3 startWorldPos)
    {
        Vector3 local = rect.InverseTransformPoint(startWorldPos);
        start = new Vector2(local.x, local.y) + startOffset;
        visible = true;
        SetActiveAll(true);
    }

    public void Hide()
    {
        visible = false;
        SetActiveAll(false);
    }

    private void SetActiveAll(bool active)
    {
        foreach (var s in segments) s.gameObject.SetActive(active);
        if (head != null) head.gameObject.SetActive(active);
    }

    public void UpdateArrow(Vector2 screenPos, Camera cam, bool onTarget)
    {
        if (!visible) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, screenPos, cam, out Vector2 end);

        // Điểm điều khiển Bezier: cong lên trên giống Slay the Spire
        Vector2 ctrl = new Vector2(
            Mathf.Lerp(start.x, end.x, 0.15f),
            Mathf.Lerp(start.y, end.y, 0.5f) + arcHeight);

        for (int i = 0; i < segments.Count; i++)
        {
            float t = i / (float)segments.Count;
            PlaceOnCurve(segments[i], start, ctrl, end, t,
                Mathf.Lerp(minScale, maxScale, t));
        }

        PlaceOnCurve(head, start, ctrl, end, 1f, maxScale);

        Color c = onTarget ? onTargetColor : normalColor;
        foreach (var g in graphics) g.color = c;
    }

    private void PlaceOnCurve(RectTransform r, Vector2 p0, Vector2 p1, Vector2 p2,
                              float t, float scale)
    {
        float u = 1f - t;
        Vector2 pos = u * u * p0 + 2f * u * t * p1 + t * t * p2;
        Vector2 dir = 2f * u * (p1 - p0) + 2f * t * (p2 - p1);

        r.localPosition = new Vector3(pos.x, pos.y, 0f);
        r.localRotation = Quaternion.Euler(0, 0,
            Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + spriteAngleOffset);
        r.localScale = Vector3.one * scale;
    }
}