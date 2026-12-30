using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "NewBlock", menuName = "World/Block")]
public class BlockData : ScriptableObject
{
    [Header("General")]
    public string blockName;

    [Header("Visuals")]
    public TileBase tile;

    [Header("Mining")]
    [Min(0.1f)]
    public float hardness = 1f;
    public ToolData requiredTool;

    [Header("Drops")]
    public ItemData dropItem;
    [Min(0)]
    public int dropAmount = 1;
}