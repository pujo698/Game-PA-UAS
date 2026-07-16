using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;

    [Header("Item Type")]
    public ItemType itemType;

    [Header("Tool")]
    public ToolType toolType = ToolType.None;

    [Header("Seed")]
    public CropData cropData;

    [Header("Stack")]
    public bool stackable = true;

    public int maxStack = 99;
}