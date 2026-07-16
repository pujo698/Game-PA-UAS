using UnityEngine;

public class Crop : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private CropData cropData;

    private float timer;
    private int stage;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Dipanggil saat tanaman pertama kali ditanam
    /// </summary>
    // public void SetCrop(CropData data)
    // {
    //     cropData = data;

    //     stage = 0;
    //     timer = 0;

    //     if (cropData.growthSprites.Length > 0)
    //     {
    //         spriteRenderer.sprite = cropData.growthSprites[0];
    //     }
    // }
    public void SetCrop(CropData data)
    {
        cropData = data;

        stage = 0;

        timer = 0;

        Debug.Log("Crop = " + cropData.cropName);

        Debug.Log("Jumlah Sprite = " + cropData.growthSprites.Length);

        if (cropData.growthSprites.Length > 0)
        {
            Debug.Log("Sprite pertama = " + cropData.growthSprites[0]);

            spriteRenderer.sprite = cropData.growthSprites[0];

            Debug.Log("Sprite Renderer = " + spriteRenderer.sprite);

        }

    }

    private void Update()
    {
        if (cropData == null)
            return;

        // Jika sudah matang, berhenti tumbuh
        if (IsFullyGrown())
            return;

        if (!watered)
            return;

        timer += Time.deltaTime;

        float stageTime = cropData.growTime / cropData.growthSprites.Length;

        if (timer >= stageTime)
        {
            timer = 0;

            stage++;

            if (stage < cropData.growthSprites.Length)
            {
                spriteRenderer.sprite = cropData.growthSprites[stage];
            }
        }
        
    }

    /// <summary>
    /// Apakah tanaman sudah mencapai tahap terakhir
    /// </summary>
    public bool IsFullyGrown()
    {
        return stage >= cropData.growthSprites.Length - 1;
    }

    /// <summary>
    /// Item yang didapat saat panen
    /// </summary>
    public ItemData GetHarvestItem()
    {
        return cropData.harvestItem;
    }

    /// <summary>
    /// Jumlah hasil panen
    /// </summary>
    public int GetHarvestAmount()
    {
        return cropData.harvestAmount;
    }

    public CropData GetCropData()
    {
        return cropData;
    }

    public bool CanHarvest()
    {
        return IsFullyGrown();
    }

    public void Harvest()
    {
        InventoryManager.Instance.AddItem(
            cropData.harvestItem,
            cropData.harvestAmount);

        FarmingManager.Instance.RemoveCrop(transform.position);
    }

    private bool watered = false;

    public void Water()
    {
        watered = true;
    }

    public bool IsWatered()
    {
        return watered;
    }
}