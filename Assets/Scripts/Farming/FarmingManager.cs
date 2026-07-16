using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FarmingManager : MonoBehaviour
{
    public static FarmingManager Instance;

    [Header("Tilemaps")]
    public Tilemap farmingTilemap;
    public Tilemap tilledTilemap;

    [Header("Tiles")]
    public TileBase tilledTile;

    [Header("Prefabs")]
    public Crop cropPrefab;

    // Semua tanaman yang sedang ditanam
    private Dictionary<Vector3Int, Crop> plantedCrops =
        new Dictionary<Vector3Int, Crop>();

    private void Awake()
    {
        Instance = this;
    }

    // ==========================================================
    // Mencangkul
    // ==========================================================
    public void Till(Vector3 worldPosition)
    {
        Vector3Int cell = farmingTilemap.WorldToCell(worldPosition);

        Debug.Log("Till Cell : " + cell);

        if (!farmingTilemap.HasTile(cell))
            return;

        if (tilledTilemap.HasTile(cell))
            return;

        tilledTilemap.SetTile(cell, tilledTile);

        Debug.Log("Tanah berhasil dicangkul");
    }

    // ==========================================================
    // Menanam
    // ==========================================================
    // public void Plant(Vector3 worldPosition, CropData cropData)
    // {
    //     Vector3Int cell = farmingTilemap.WorldToCell(worldPosition);

    //     // Harus area farming
    //     if (!farmingTilemap.HasTile(cell))
    //         return;

    //     // Harus sudah dicangkul
    //     if (!tilledTilemap.HasTile(cell))
    //         return;

    //     // Tidak boleh ada tanaman
    //     if (plantedCrops.ContainsKey(cell))
    //         return;

    //     Vector3 spawnPosition =
    //         tilledTilemap.GetCellCenterWorld(cell);

    //     Crop crop =
    //         Instantiate(cropPrefab, spawnPosition, Quaternion.identity);

    //     crop.SetCrop(cropData);

    //     plantedCrops.Add(cell, crop);

    //     Debug.Log("Menanam " + cropData.cropName);
    // }
    // public void Plant(Vector3 worldPos, CropData cropData)
    // {
    //     Vector3Int cell = farmingTilemap.WorldToCell(worldPos);

    //     Debug.Log("Cell : " + cell);

    //     Debug.Log("Farming : " + farmingTilemap.HasTile(cell));

    //     Debug.Log("Tilled : " + tilledTilemap.HasTile(cell));

    //     Debug.Log("Sudah ada tanaman : " + plantedCrops.ContainsKey(cell));

    //     if (!farmingTilemap.HasTile(cell))
    //     {
    //         Debug.Log("Bukan tanah farming");
    //         return;
    //     }

    //     if (!tilledTilemap.HasTile(cell))
    //     {
    //         Debug.Log("Tanah belum dicangkul");
    //         return;
    //     }

    //     if (plantedCrops.ContainsKey(cell))
    //     {
    //         Debug.Log("Sudah ada tanaman");
    //         return;
    //     }

    //     Vector3 spawnPos = tilledTilemap.GetCellCenterWorld(cell);

    //     Crop crop = Instantiate(cropPrefab, spawnPos, Quaternion.identity);

    //     crop.SetCrop(cropData);

    //     plantedCrops.Add(cell, crop);

    //     Debug.Log("=== TANAMAN BERHASIL DIBUAT ===");
    // }

    public bool Plant(Vector3 worldPos, CropData cropData)
    {
        Vector3Int cell = farmingTilemap.WorldToCell(worldPos);

        if (!farmingTilemap.HasTile(cell))
            return false;

        if (!tilledTilemap.HasTile(cell))
            return false;

        if (plantedCrops.ContainsKey(cell))
            return false;

        Vector3 spawnPos = tilledTilemap.GetCellCenterWorld(cell);

        Crop crop = Instantiate(cropPrefab, spawnPos, Quaternion.identity);

        crop.SetCrop(cropData);

        plantedCrops.Add(cell, crop);

        Debug.Log("=== TANAMAN BERHASIL DIBUAT ===");

        return true;
    }

    // ==========================================================
    // Mengambil tanaman berdasarkan tile
    // ==========================================================
    public Crop GetCrop(Vector3 worldPosition)
    {
        Vector3Int cell = farmingTilemap.WorldToCell(worldPosition);

        if (plantedCrops.TryGetValue(cell, out Crop crop))
            return crop;

        return null;
    }

    // ==========================================================
    // Menghapus tanaman (dipakai saat panen)
    // ==========================================================
    public void RemoveCrop(Vector3 worldPosition)
    {
        Vector3Int cell = farmingTilemap.WorldToCell(worldPosition);

        if (!plantedCrops.ContainsKey(cell))
            return;

        Destroy(plantedCrops[cell].gameObject);

        plantedCrops.Remove(cell);
    }

    // public void Harvest(Vector3 worldPosition)
    // {
    //     Crop crop = GetCrop(worldPosition);

    //     if (crop == null)
    //         return;

    //     if (!crop.CanHarvest())
    //     {
    //         Debug.Log("Tanaman belum matang");
    //         return;
    //     }

    //     crop.Harvest();

    //     Debug.Log("Panen berhasil");
    // }

    public void Harvest(Vector3 worldPosition)
    {
        Crop crop = GetCrop(worldPosition);

        if (crop == null)
            return;

        if (!crop.IsFullyGrown())
        {
            Debug.Log("Tanaman belum matang");
            return;
        }

        InventoryManager.Instance.AddItem(
            crop.GetHarvestItem(),
            crop.GetHarvestAmount());

        RemoveCrop(worldPosition);

        Debug.Log("Panen berhasil");
    }

}