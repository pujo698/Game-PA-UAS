using UnityEngine;

public class PlayerToolAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void UseCurrentTool()
    {
        ItemStack stack =
            InventoryManager.Instance.hotbar[
                InventoryManager.Instance.selectedHotbarIndex
            ];

        if (stack == null || stack.item == null)
            return;

        switch (stack.item.toolType)
        {
            case ToolType.Shovel:
                animator.Play("Player_Dig");
                break;

            case ToolType.Axe:
                animator.Play("Player_Axe");
                break;

            case ToolType.Pickaxe:
                animator.Play("Player_Mining");
                break;

            case ToolType.Hammer:
                animator.Play("Player_Hammer");
                break;

            case ToolType.WateringCan:
                animator.Play("Player_Water");
                break;

            case ToolType.FishingRod:
                animator.Play("Player_Reeling");
                break;

            case ToolType.Sword:
                animator.Play("Player_Attack");
                break;
        }
    }
}