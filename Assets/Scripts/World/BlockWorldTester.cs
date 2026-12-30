using System;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class WorldSpawnEntry
{
    public GameObject prefab;

    [Min(0.1f)]
    public float minScale = 1f;

    [Min(0.1f)]
    public float maxScale = 1f;
}

public class BlockWorldTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BlockWorldController blockWorldController;
    [SerializeField] private Grid worldGrid;
    [SerializeField] private Transform player;
    [SerializeField] private BlockData grassBlock;
    [SerializeField] private BlockData dirtBlock;

    [Header("World Settings")]
    [SerializeField] private int groundWidth = 120;
    [SerializeField] private int groundHeight = 8;
    [SerializeField] private int grassHeight = 2;

    [Header("Prefab Spawning")]
    [SerializeField] private WorldSpawnEntry[] spawnEntries;
    [SerializeField] private int minSpawnDistance = 4;
    [SerializeField] private int maxSpawnDistance = 12;
    [SerializeField] private int playerSafeDistance = 6;

    private void Start()
    {
        GenerateTestGround();
        PositionPlayer();
        SpawnWorldObjects();
    }

    private void GenerateTestGround()
    {
        for (int x = 0; x < groundWidth; x++)
        {
            for (int y = 0; y < groundHeight; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);
                BlockData block = y >= groundHeight - grassHeight ? grassBlock : dirtBlock;

                blockWorldController.SetBlock(position, block);
            }
        }

        Debug.Log("Test ground generated!");
    }

    private void PositionPlayer()
    {
        if (player == null || worldGrid == null) return;

        int centerX = groundWidth / 2;
        Vector3 spawnPosition = worldGrid.GetCellCenterWorld(new Vector3Int(centerX, groundHeight, 0));

        player.position = new Vector3(spawnPosition.x, player.position.y, player.position.z);
    }

    private void SpawnWorldObjects()
    {
        if (spawnEntries == null || spawnEntries.Length == 0 || worldGrid == null) return;

        int centerX = groundWidth / 2;
        int currentX = Random.Range(0, minSpawnDistance + 1);

        while (currentX < groundWidth)
        {
            if (Mathf.Abs(currentX - centerX) > playerSafeDistance)
            {
                SpawnRandomPrefab(currentX);
            }

            currentX += Random.Range(minSpawnDistance, maxSpawnDistance + 1);
        }

        Debug.Log("World objects spawned!");
    }

    private void SpawnRandomPrefab(int x)
    {
        WorldSpawnEntry entry = spawnEntries[Random.Range(0, spawnEntries.Length)];

        if (entry == null || entry.prefab == null) return;

        Vector3 spawnPosition = worldGrid.CellToWorld(new Vector3Int(x, groundHeight, 0));
        spawnPosition.x += worldGrid.cellSize.x * 0.5f;

        GameObject spawnedObject = Instantiate(entry.prefab, spawnPosition, Quaternion.identity);

        float randomScale = UnityEngine.Random.Range(entry.minScale, entry.maxScale);
        spawnedObject.transform.localScale = entry.prefab.transform.localScale * randomScale;

        AlignObjectToGround(spawnedObject, spawnPosition.y);
    }

    private void AlignObjectToGround(GameObject spawnedObject, float groundY)
    {
        SpriteRenderer[] renderers = spawnedObject.GetComponentsInChildren<SpriteRenderer>();

        if (renderers.Length == 0) return;

        Bounds combinedBounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            combinedBounds.Encapsulate(renderers[i].bounds);
        }

        float verticalOffset = groundY - combinedBounds.min.y;
        spawnedObject.transform.position += Vector3.up * verticalOffset;
    }
}
