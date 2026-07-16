using UnityEngine;

[CreateAssetMenu(fileName = "New Crop", menuName = "Farming/Crop")]
public class CropData : ScriptableObject
{
    [Header("Basic")]
    public string cropName;

    [Header("Growth")]
    public Sprite[] growthSprites;

    public float growTime = 12;

    [Header("Harvest")]
    public ItemData harvestItem;

    public int harvestAmount = 1;
}