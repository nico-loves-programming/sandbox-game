using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/Item")]
public class ItemData : ScriptableObject
{
    [Header("General")]
    public string itemName;

    [Header("Visuals")]
    public Sprite icon;

    [Header("Stacking")]
    [Min(1)]
    public int maxStackSize = 999;

    [Header("Tool")]
    public ToolData toolData;

    [Header("Placeable Object")]
    public PlaceableObjectData placeableObjectData;
}