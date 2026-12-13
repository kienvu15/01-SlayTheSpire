using System.Collections.Generic;
using UnityEngine;

public class ConditionPanelUI : MonoBehaviour
{
    [Header("References")]
    public GameObject conditionIconPrefab;
    public Transform container;            

    [Header("Database")]
    public ConditionIconDatabase iconDatabase;

    private readonly List<ConditionIconUI> activeIcons = new();

    public void UpdateConditions(List<Condition> conditions)
    {
        // Clear cũ
        foreach (var icon in activeIcons)
        {
            Destroy(icon.gameObject);
        }
        activeIcons.Clear();

        // Add mới
        foreach (var cond in conditions)
        {
            var obj = Instantiate(conditionIconPrefab, container);
            var ui = obj.GetComponent<ConditionIconUI>();
            if (ui != null)
            {
                ui.Setup(cond.type, cond.duration, iconDatabase);
                activeIcons.Add(ui);
            }
        }
    }
}
