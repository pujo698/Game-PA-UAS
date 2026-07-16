using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 movement;
    private bool isUsingTool = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isUsingTool)
            return;

        HandleMovementInput();
        HandleToolInput();
        UpdateMovementAnimation();
    }

    void FixedUpdate()
    {
        if (isUsingTool)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    private void HandleMovementInput()
    {
        movement = Vector2.zero;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            movement.y = 1;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            movement.y = -1;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            movement.x = -1;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            movement.x = 1;

        if (movement.x < 0)
            spriteRenderer.flipX = true;
        else if (movement.x > 0)
            spriteRenderer.flipX = false;
    }

    private void UpdateMovementAnimation()
    {
        if (movement != Vector2.zero)
            animator.Play("Player_Walk");
        else
            animator.Play("Player_Idle");
    }

    private void HandleToolInput()
    {
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            return;

        ItemData item = GetCurrentTool();

        if (item == null)
            return;

        switch (item.itemType)
        {
            case ItemType.Tool:

                // Sword sementara dijadikan alat panen
                if (item.toolType == ToolType.Sword)
                {
                    StartCoroutine(UseToolRoutine("Player_Attack"));
                }
                else
                {
                    PlayToolAnimation(item);
                }

                break;

            case ItemType.Seed:
                PlantSeed(item);
                break;
        }
    }

    private ItemData GetCurrentTool()
    {
        return InventoryManager.Instance.GetSelectedItem();
    }

    private void PlayToolAnimation(ItemData tool)
    {
        switch (tool.toolType)
        {
            case ToolType.Shovel:
                StartCoroutine(UseToolRoutine("Player_Dig"));
                break;

            case ToolType.Axe:
                StartCoroutine(UseToolRoutine("Player_Axe"));
                break;

            case ToolType.Pickaxe:
                StartCoroutine(UseToolRoutine("Player_Mining"));
                break;

            case ToolType.Hammer:
                StartCoroutine(UseToolRoutine("Player_Hammer"));
                break;

            case ToolType.WateringCan:
                StartCoroutine(UseToolRoutine("Player_Water"));
                break;

            case ToolType.FishingRod:
                StartCoroutine(UseToolRoutine("Player_Reeling"));
                break;

            case ToolType.Sword:
                StartCoroutine(UseToolRoutine("Player_Attack"));
                break;
        }
    }

    private void PlantSeed(ItemData seed)
    {
        if (seed.cropData == null)
            return;

        Vector3 targetPosition = transform.position;

        bool planted = FarmingManager.Instance.Plant(targetPosition, seed.cropData);

        if (!planted)
            return;

        ItemStack stack = InventoryManager.Instance.GetSelectedStack();

        stack.amount--;

        if (stack.amount <= 0)
        {
            stack.item = null;
            stack.amount = 0;
        }

        InventoryManager.Instance.RefreshInventory();

        Debug.Log("Menanam " + seed.itemName);
    }

    private void HarvestCrop()
    {
        Vector3 targetPosition = transform.position;

        FarmingManager.Instance.Harvest(targetPosition);
    }

    private void WaterCrop()
    {
        Crop crop = FarmingManager.Instance.GetCrop(transform.position);

        if (crop == null)
            return;

        crop.Water();

        Debug.Log("Tanaman disiram");
    }

    private IEnumerator UseToolRoutine(string animationName)
    {
        isUsingTool = true;

        movement = Vector2.zero;

        animator.CrossFade(animationName, 0.1f);

        yield return new WaitForSeconds(0.6f);

        if (animationName == "Player_Dig")
        {
            FarmingManager.Instance.Till(transform.position);
        }

        if (animationName == "Player_Water")
        {
            WaterCrop();
        }

        if (animationName == "Player_Attack")
        {
            HarvestCrop();
        }

        animator.Play("Player_Idle");

        isUsingTool = false;
    }
}