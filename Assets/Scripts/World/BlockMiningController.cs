using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BlockMiningController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BlockWorldController blockWorldController;

    [Header("Mining")]
    [SerializeField] private float targetRadius = 0.5f;

    private readonly Dictionary<Vector3Int, float> blockHealth = new();

    public void TryMineBlock(Vector2 hitPosition, ToolData tool)
    {
        Debug.Log($"Trying to mine at position: {hitPosition}");

        if (tool == null || blockWorldController == null) return;
        if (tool.damage <= 0) return;

        Tilemap tilemap = blockWorldController.WorldTilemap;
        if (tilemap == null) return;

        if (!TryFindTargetBlock(tilemap, hitPosition, out Vector3Int blockPosition))
        {
            Debug.Log("No block found at target position.");
            return;
        }

        Debug.Log($"Target block position: {blockPosition}");

        BlockData blockData = blockWorldController.GetBlock(blockPosition);
        if (blockData == null) return;

        if (!CanMineBlock(blockData, tool)) return;

        if (!blockHealth.ContainsKey(blockPosition))
        {
            blockHealth[blockPosition] = blockData.hardness;
        }

        blockHealth[blockPosition] = Mathf.Max(0f, blockHealth[blockPosition] - tool.damage);

        Debug.Log($"{blockData.blockName} took {tool.damage} damage. Remaining health: {blockHealth[blockPosition]}");

        if (blockHealth[blockPosition] <= 0f)
        {
            DestroyBlock(blockPosition, blockData);
        }
    }

    private bool TryFindTargetBlock(Tilemap tilemap, Vector2 hitPosition, out Vector3Int targetPosition)
    {
        targetPosition = tilemap.WorldToCell(hitPosition);

        return blockWorldController.GetBlock(targetPosition) != null;
    }

    private bool CanMineBlock(BlockData blockData, ToolData tool)
    {
        Debug.Log($"Checking tool {tool.toolName} against block {blockData.blockName}");

        if (blockData.requiredTool == null) return true;

        ToolData requiredTool = blockData.requiredTool;

        if (tool.toolType != requiredTool.toolType)
        {
            Debug.Log($"{tool.toolName} cannot mine {blockData.blockName}.");
            return false;
        }

        if (tool.power < requiredTool.power)
        {
            Debug.Log($"{tool.toolName} is not strong enough to mine {blockData.blockName}.");
            return false;
        }

        return true;
    }

    private void DestroyBlock(Vector3Int position, BlockData blockData)
    {
        blockWorldController.RemoveBlock(position);
        blockHealth.Remove(position);

        Debug.Log($"{blockData.blockName} destroyed!");
    }
}