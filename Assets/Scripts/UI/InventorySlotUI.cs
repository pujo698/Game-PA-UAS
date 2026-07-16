using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    public Image icon;
    public TMP_Text amountText;

    public GameObject highlight;

    public void Refresh(ItemStack stack)
    {
        if (stack == null || stack.item == null)
        {
            icon.enabled = false;
            amountText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = stack.item.icon;

        amountText.text = stack.amount > 1
            ? stack.amount.ToString()
            : "";
    }

    public void SetSelected(bool selected)
    {
        highlight.SetActive(selected);
    }
}