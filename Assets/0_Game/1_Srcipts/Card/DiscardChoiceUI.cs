using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Đặt script này trên 1 object LUÔN ACTIVE trong scene (vd: UIManager).
/// "panel" phải là object CON (nền tối + chữ + nút Confirm), không phải chính object chứa script.
public class DiscardChoiceUI : MonoBehaviour
{
    public static DiscardChoiceUI Instance { get; private set; }

    [Header("UI")]
    public GameObject panel;                 // "Choose a card to discard"
    public TMP_Text titleText;
    public Button confirmButton;
    public RectTransform centerPoint;        // giữa màn hình (nếu để trống dùng panel)

    [Header("Picked cards")]
    public float pickedSpacing = 220f;       // đơn vị local của centerPoint
    public float pickedScale = 1.15f;
    public float moveDuration = 0.3f;
    public int pickedSortingOrder = 1500;

    private readonly List<GameObject> selected = new List<GameObject>();
    private readonly Dictionary<GameObject, Vector3> baseScales = new Dictionary<GameObject, Vector3>();
    private bool confirmed;

    public static DiscardChoiceUI Get()
    {
        if (Instance == null)
            Instance = FindAnyObjectByType<DiscardChoiceUI>(FindObjectsInactive.Include);
        return Instance;
    }

    private void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);
        confirmButton.onClick.AddListener(() => confirmed = true);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        CardDisplay.PickOverride = null;
    }

    // ================= CHỌN RỒI DISCARD =================
    public IEnumerator ChooseAndDiscard(int count, List<GameObject> candidates, System.Action<List<CardInstance>> onDiscarded = null)
    {
        candidates.RemoveAll(c => c == null);
        int need = Mathf.Min(count, candidates.Count);
        if (need <= 0 || panel == null)
        {
            onDiscarded?.Invoke(new List<CardInstance>());   // luôn gọi callback, kể cả khi không có gì để chọn
            yield break;
        } 
        

        Deck deck = Deck.instance;
        if (deck.handLayout != null) deck.handLayout.ClearSelection();

        selected.Clear();
        baseScales.Clear();
        confirmed = false;

        // Khóa kéo thả trong lúc chọn
        var disabledDrags = new List<DraggableCard>();
        foreach (GameObject go in candidates)
        {
            baseScales[go] = go.transform.localScale;
            DraggableCard drag = go.GetComponent<DraggableCard>();
            if (drag != null && drag.enabled)
            {
                drag.enabled = false;
                disabledDrags.Add(drag);
            }
        }

        CardDisplay.PickOverride = display => OnPick(display.gameObject, candidates, need);
        panel.SetActive(true);
        confirmButton.gameObject.SetActive(true);
        RefreshUI(need);

        try
        {
            while (!confirmed) yield return null;
        }
        finally
        {
            CardDisplay.PickOverride = null;
            panel.SetActive(false);
            foreach (DraggableCard d in disabledDrags)
                if (d != null && !selected.Contains(d.gameObject))
                    d.enabled = true;
        }

        var chosenObjects = new List<GameObject>(selected);
        var chosenCards = new List<CardInstance>();
        foreach (var go in chosenObjects)
        {
            var d = go != null ? go.GetComponent<CardDisplay>() : null;
            if (d != null && d.cardInstance != null) chosenCards.Add(d.cardInstance);
        }

        yield return DiscardCards(new List<GameObject>(selected));
        selected.Clear();
        confirmButton.gameObject.SetActive(false);
    }

    private void OnPick(GameObject go, List<GameObject> candidates, int need)
    {
        if (go == null || !candidates.Contains(go)) return;

        if (selected.Contains(go))
        {
            selected.Remove(go);
            SetGlow(go, false);
        }
        else
        {
            if (selected.Count >= need)
            {
                if (need != 1) return;           // chọn 1 lá: bấm lá khác = đổi lá
                SetGlow(selected[0], false);
                selected.Clear();
            }
            selected.Add(go);
        }

        // Lá bỏ chọn bay về chỗ cũ, lá đã chọn nằm giữa màn hình
        Deck.instance.handLayout?.RefreshLayout(true);
        PlaceSelected();
        RefreshUI(need);
    }

    private void PlaceSelected()
    {
        Transform center = centerPoint != null ? (Transform)centerPoint : panel.transform;
        int n = selected.Count;

        for (int i = 0; i < n; i++)
        {
            GameObject go = selected[i];
            if (go == null) continue;

            RectTransform rect = (RectTransform)go.transform;
            float x = (i - (n - 1) * 0.5f) * pickedSpacing;
            Vector3 world = center.TransformPoint(new Vector3(x, 0f, 0f));

            rect.DOKill();
            rect.DOMove(world, moveDuration).SetEase(Ease.OutCubic);
            rect.DOLocalRotateQuaternion(Quaternion.identity, moveDuration).SetEase(Ease.OutCubic);
            rect.DOScale(baseScales[go] * pickedScale, moveDuration).SetEase(Ease.OutCubic);

            Canvas cv = go.GetComponent<Canvas>();
            if (cv != null)
            {
                cv.overrideSorting = true;
                cv.sortingOrder = pickedSortingOrder + i;
            }
            SetGlow(go, true);
        }
    }

    private void RefreshUI(int need)
    {
        if (titleText != null)
            titleText.text = need == 1
                ? "Choose a Card to Discard"
                : $"Choose {need} Cards to Discard ({selected.Count}/{need})";

        if (confirmButton != null)
            confirmButton.interactable = selected.Count == need;
    }

    private static void SetGlow(GameObject go, bool on)
    {
        if (go == null) return;
        CardDisplay d = go.GetComponent<CardDisplay>();
        if (d != null && d.outline_Glow != null) d.outline_Glow.SetActive(on);
    }

    // ================= DISCARD (dùng chung cho auto) =================
    public IEnumerator DiscardCards(List<GameObject> cards)
    {
        Deck deck = Deck.instance;
        Discard discard = deck.discard != null ? deck.discard : Discard.Instance;
        if (discard == null) yield break;

        var toFly = new List<GameObject>();

        foreach (GameObject go in cards)
        {
            if (go == null) continue;
            CardDisplay display = go.GetComponent<CardDisplay>();
            if (display == null || display.cardInstance == null) continue;

            deck.RemoveCardFromHand(go, null);          // bỏ khỏi tay + xếp lại tay
            discard.AddDirect(display.cardInstance);    // vào pile; số đếm cập nhật khi Punch

            CanvasGroup cg = go.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = false;
            DraggableCard drag = go.GetComponent<DraggableCard>();
            if (drag != null) drag.enabled = false;

            go.transform.DOKill();
            toFly.Add(go);
        }

        // Bay vào discard + Destroy + Punch icon
        yield return discard.AnimateDiscardHand(toFly);
    }

}
