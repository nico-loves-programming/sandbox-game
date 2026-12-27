using System.Collections.Generic;
using UnityEngine;

public class ItemCollection : MonoBehaviour
{
    private readonly Dictionary<ItemData, int> collectedItems = new();

    public void AddItem(ItemData itemData, int amount)
    {
        if (itemData == null || amount <= 0) return;

        if (collectedItems.ContainsKey(itemData))
        {
            collectedItems[itemData] += amount;
        }
        else
        {
            collectedItems.Add(itemData, amount);
        }

        Debug.Log(
            $"Collected {amount}x {itemData.itemName}. " +
            $"Total: {collectedItems[itemData]}"
        );
    }

    public int GetItemAmount(ItemData itemData)
    {
        if (itemData == null) return 0;

        return collectedItems.TryGetValue(itemData, out int amount) ? amount : 0;
    }
}