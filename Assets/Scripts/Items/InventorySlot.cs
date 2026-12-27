using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData itemData;
    public int quantity;

    public bool IsEmpty => itemData == null || quantity <= 0;

    public bool CanStack(ItemData item)
    {
        return !IsEmpty && itemData == item && quantity < itemData.maxStackSize;
    }

    public int AddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return amount;

        if (IsEmpty)
        {
            itemData = item;
            quantity = 0;
        }

        if (itemData != item) return amount;

        int availableSpace = itemData.maxStackSize - quantity;
        int amountToAdd = Mathf.Min(amount, availableSpace);

        quantity += amountToAdd;

        return amount - amountToAdd;
    }

    public int RemoveItem(int amount)
    {
        if (IsEmpty || amount <= 0) return amount;

        int amountToRemove = Mathf.Min(amount, quantity);

        quantity -= amountToRemove;

        if (quantity <= 0) Clear();

        return amount - amountToRemove;
    }

    public void Clear()
    {
        itemData = null;
        quantity = 0;
    }
}