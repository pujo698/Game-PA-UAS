using UnityEngine;
using UnityEngine.InputSystem; // WAJIB Ditambahkan untuk Input System baru
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    public List<string> toolsList = new List<string>();
    private int currentToolIndex = 0;

    void Start()
    {
        // Tetap memberikan "Sekop" dan "Penyiram" sebagai modal awal
        toolsList.Add("Sekop");
        toolsList.Add("Penyiram");
        
        Debug.Log("Alat aktif saat ini: " + GetCurrentTool());
    }

    void Update()
    {
        // Menggunakan Keyboard.current bawaan Input System baru
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SwitchTool(0);
            }
            else if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SwitchTool(1);
            }
        }
    }

    public string GetCurrentTool()
    {
        if (toolsList.Count > 0 && currentToolIndex < toolsList.Count)
        {
            return toolsList[currentToolIndex];
        }
        return "Tangan Kosong";
    }

    void SwitchTool(int index)
    {
        if (index >= 0 && index < toolsList.Count)
        {
            currentToolIndex = index;
            Debug.Log("Kamu mengganti alat ke: " + GetCurrentTool());
        }
    }
}