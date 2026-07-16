using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarSelector : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public HotbarUI hotbarUI;

    void Update()
    {
        if (Keyboard.current == null)
            return;

        for (int i = 0; i < 9; i++)
        {
            if (Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame)
            {
                inventoryManager.selectedHotbarIndex = i;

                hotbarUI.UpdateSelection();

                Debug.Log("Slot aktif : " + (i + 1));

                break;
            }
        }
    }
}