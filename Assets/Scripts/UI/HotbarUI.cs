using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [Header("References")]
    public InventoryManager inventoryManager;
    public InventorySlotUI slotPrefab;

    [Header("Settings")]
    public int slotCount = 9;

    private InventorySlotUI[] slots;

    private void Start()
    {
        GenerateSlots();
        Refresh();
        UpdateSelection();
    }

    private void OnEnable()
    {
        if (inventoryManager != null)
            inventoryManager.OnInventoryChanged += Refresh;
    }

    private void OnDisable()
    {
        if (inventoryManager != null)
            inventoryManager.OnInventoryChanged -= Refresh;
    }

    void GenerateSlots()
    {
        slots = new InventorySlotUI[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            slots[i] = Instantiate(slotPrefab, transform);
        }
    }

    public void Refresh()
    {
        if (inventoryManager == null)
            return;

        for (int i = 0; i < slotCount; i++)
        {
            slots[i].Refresh(inventoryManager.hotbar[i]);
        }
    }

    public void UpdateSelection()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetSelected(i == inventoryManager.selectedHotbarIndex);
        }
    }

}