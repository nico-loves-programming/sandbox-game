using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BlockWorldController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Tilemap worldTilemap;

    private readonly Dictionary<Vector3Int, BlockData> placedBlocks = new();

    public Tilemap WorldTilemap => worldTilemap;

    private void Awake()
    {
        if (worldTilemap == null)
        {
            Debug.LogError("World Tilemap is missing!", this);
            return;
        }

        InitializePlacedBlocks();
    }

    private void InitializePlacedBlocks()
    {
        placedBlocks.Clear();

        BoundsInt bounds = worldTilemap.cellBounds;

        foreach (Vector3Int position in bounds.allPositionsWithin)
        {
            TileBase tile = worldTilemap.GetTile(position);

            if (tile == null) continue;

            Debug.LogWarning($"Tile at {position} has no BlockData assigned.");
        }
    }

    public bool SetBlock(Vector3Int position, BlockData blockData)
    {
        if (blockData == null || blockData.tile == null) return false;
        if (worldTilemap.HasTile(position)) return false;

        worldTilemap.SetTile(position, blockData.tile);
        placedBlocks[position] = blockData;

        return true;
    }

    public bool RemoveBlock(Vector3Int position)
    {
        if (!worldTilemap.HasTile(position)) return false;

        worldTilemap.SetTile(position, null);
        placedBlocks.Remove(position);

        return true;
    }

    public BlockData GetBlock(Vector3Int position)
    {
        placedBlocks.TryGetValue(position, out BlockData blockData);
        return blockData;
    }

    public bool HasBlock(Vector3Int position)
    {
        return worldTilemap.HasTile(position);
    }
}