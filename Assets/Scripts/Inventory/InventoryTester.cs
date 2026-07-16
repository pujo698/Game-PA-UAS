using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    public ItemData shovel;

    public ItemData wheatSeed;

    void Start()
    {
        InventoryManager.Instance.AddItem(shovel, 1);

        InventoryManager.Instance.AddItem(wheatSeed, 25);
    }
}