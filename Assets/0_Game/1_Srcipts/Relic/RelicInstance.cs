using UnityEngine;

[System.Serializable]
public class RelicInstance
{
    public Relic relicData;
    public int level = 1;
    public bool isUsed;   // dùng cho relic SingleUse

    [System.NonSerialized]
    public bool isEquipped;

    public string GetDescription()
    {
        return level >= 2
            ? relicData.upgradeDescription
            : relicData.defaultDescription;
    }

    public bool CanUpgrade()
    {
        return relicData != null && level < relicData.maxLevel;
    }

    public void Equip(Character owner)
    {
        if (isEquipped || relicData == null) return;
        relicData.OnEquip(owner, level);
        isEquipped = true;
    }

    public void Unequip(Character owner)
    {
        if (!isEquipped || relicData == null) return;
        relicData.OnUnequip(owner, level);
        isEquipped = false;
    }

    public void Upgrade(Character owner)
    {
        if (!CanUpgrade()) return;
        if (isEquipped)
        {
            relicData.OnUnequip(owner, level);
        }
        level++;
        if (isEquipped)
        {
            relicData.OnEquip(owner, level);
        }
    }
}