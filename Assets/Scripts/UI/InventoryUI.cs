// using UnityEngine;

// public class InventoryUI : MonoBehaviour
// {
//     [Header("References")]
//     public InventoryManager inventoryManager;

//     public InventorySlotUI slotPrefab;

//     public Transform gridParent;

//     private InventorySlotUI[] slots;

//     private void Start()
//     {
//         GenerateSlots();

//         Refresh();

//         gameObject.SetActive(false);
//     }

//     void GenerateSlots()
//     {
//         slots = new InventorySlotUI[inventoryManager.inventory.Length];

//         for (int i = 0; i < slots.Length; i++)
//         {
//             slots[i] = Instantiate(slotPrefab, gridParent);
//         }
//     }

//     public void Refresh()
//     {
//         for (int i = 0; i < slots.Length; i++)
//         {
//             slots[i].Refresh(inventoryManager.inventory[i]);
//         }
//     }

//     private void OnEnable()
//     {
//         inventoryManager.OnInventoryChanged += Refresh;
//     }

//     private void OnDisable()
//     {
//         inventoryManager.OnInventoryChanged -= Refresh;
//     }
// }
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public InventorySlotUI slotPrefab;
    public Transform gridParent;

    private InventorySlotUI[] slots;

    private void Awake()
    {
        GenerateSlots();
    }

    private void Start()
    {
        Refresh();
        gameObject.SetActive(false);
    }

    void GenerateSlots()
    {
        if (inventoryManager == null)
        {
            Debug.LogError("Inventory Manager belum diisi!");
            return;
        }

        slots = new InventorySlotUI[inventoryManager.inventory.Length];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = Instantiate(slotPrefab, gridParent);
        }
    }

    public void Refresh()
    {
        if (slots == null || inventoryManager == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
                slots[i].Refresh(inventoryManager.inventory[i]);
        }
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
}