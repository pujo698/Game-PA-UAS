using System;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Starting Tools")]
    // [SerializeField] private ItemData[] startingTools;
    [SerializeField] private ItemData[] startingHotbarItems;
    public static InventoryManager Instance;

    public ItemStack[] hotbar = new ItemStack[9];

    public int selectedHotbarIndex = 0;
    public ItemStack[] inventory = new ItemStack[27];

    public event Action OnInventoryChanged;

    private void Start()
    {
        // AddStartingTools();
        AddStartingHotbarItems();
    }

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < hotbar.Length; i++)
            hotbar[i] = new ItemStack();

        for (int i = 0; i < inventory.Length; i++)
            inventory[i] = new ItemStack();
    }

    // public bool AddItem(ItemData item, int amount)
    // {
    //     for (int i = 0; i < hotbar.Length; i++)
    //     {
    //         if (hotbar[i].IsEmpty())
    //         {
    //             hotbar[i].item = item;
    //             hotbar[i].amount = amount;

    //             OnInventoryChanged?.Invoke();

    //             Debug.Log(item.itemName + " berhasil ditambahkan");

    //             return true;
    //         }
    //     }

    //     for (int i = 0; i < inventory.Length; i++)
    //     {
    //         if (inventory[i].IsEmpty())
    //         {
    //             inventory[i].item = item;
    //             inventory[i].amount = amount;

    //             OnInventoryChanged?.Invoke();

    //             Debug.Log(item.itemName + " berhasil ditambahkan");

    //             return true;
    //         }
    //     }

    //     return false;
    // }

    public bool AddItem(ItemData item, int amount)
    {
        // ======================================================
        // 1. Cari item yang sama di HOTBAR (untuk item stackable)
        // ======================================================
        if (item.stackable)
        {
            for (int i = 0; i < hotbar.Length; i++)
            {
                if (!hotbar[i].IsEmpty() &&
                    hotbar[i].item == item &&
                    hotbar[i].amount < item.maxStack)
                {
                    int space = item.maxStack - hotbar[i].amount;

                    int add = Mathf.Min(space, amount);

                    hotbar[i].amount += add;

                    amount -= add;

                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }

            // ======================================================
            // 2. Cari item yang sama di INVENTORY
            // ======================================================
            for (int i = 0; i < inventory.Length; i++)
            {
                if (!inventory[i].IsEmpty() &&
                    inventory[i].item == item &&
                    inventory[i].amount < item.maxStack)
                {
                    int space = item.maxStack - inventory[i].amount;

                    int add = Mathf.Min(space, amount);

                    inventory[i].amount += add;

                    amount -= add;

                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        // ======================================================
        // 3. Cari slot kosong di HOTBAR
        // ======================================================
        for (int i = 0; i < hotbar.Length; i++)
        {
            if (hotbar[i].IsEmpty())
            {
                hotbar[i].item = item;
                hotbar[i].amount = amount;

                OnInventoryChanged?.Invoke();

                return true;
            }
        }

        // ======================================================
        // 4. Cari slot kosong di INVENTORY
        // ======================================================
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i].IsEmpty())
            {
                inventory[i].item = item;
                inventory[i].amount = amount;

                OnInventoryChanged?.Invoke();

                return true;
            }
        }

        return false;
    }

    // private void AddStartingTools()
    // {
    //     for (int i = 0; i < startingTools.Length && i < hotbar.Length; i++)
    //     {
    //         hotbar[i].item = startingTools[i];
    //         hotbar[i].amount = 1;
    //     }

    //     OnInventoryChanged?.Invoke();
    // }
    private void AddStartingHotbarItems()
    {
        for (int i = 0; i < startingHotbarItems.Length && i < hotbar.Length; i++)
        {
            ItemData item = startingHotbarItems[i];

            if (item == null)
                continue;

            hotbar[i].item = item;

            if (item.itemType == ItemType.Tool)
                hotbar[i].amount = 1;
            else
                hotbar[i].amount = 10;
        }

        OnInventoryChanged?.Invoke();
    }

    public ItemData GetSelectedItem()
    {
        if (selectedHotbarIndex < 0 || selectedHotbarIndex >= hotbar.Length)
            return null;

        return hotbar[selectedHotbarIndex].item;
    }

    public ItemStack GetSelectedStack()
    {
        if (selectedHotbarIndex < 0 || selectedHotbarIndex >= hotbar.Length)
            return null;

        return hotbar[selectedHotbarIndex];
    }

    public bool IsHoldingTool(ToolType tool)
    {
        ItemData item = GetSelectedItem();

        if (item == null)
            return false;

        return item.toolType == tool;
    }

    public void RefreshInventory()
    {
        OnInventoryChanged?.Invoke();
    } 
}