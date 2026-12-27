using UnityEngine;

public static class ItemDropSpawner
{
    public static void Spawn(GameObject prefab, ItemData itemData, int amount, Vector2 position)
    {
        if (prefab == null || itemData == null || amount <= 0)
        {
            Debug.LogWarning("Invalid item drop configuration.");
            return;
        }

        GameObject dropObject = Object.Instantiate(prefab, position, Quaternion.identity);

        ItemDrop itemDrop = dropObject.GetComponent<ItemDrop>();

        if (itemDrop == null)
        {
            Debug.LogError("ItemDrop component missing on prefab.");
            Object.Destroy(dropObject);
            return;
        }

        itemDrop.Initialize(itemData, amount);
    }
}