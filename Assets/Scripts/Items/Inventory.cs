using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int slotCount = 20;

    private readonly List<InventorySlot> slots = new();

    public event Action OnInventoryChanged;

    public IReadOnlyList<InventorySlot> Slots => slots;

    private void Awake()
    {
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        slots.Clear();

        for (int i = 0; i < slotCount; i++)
        {
            slots.Add(new InventorySlot());
        }
    }

    public int AddItem(ItemData itemData, int amount)
    {
        if (itemData == null || amount <= 0) return amount;

        int remaining = amount;

        // fill existing stacks first
        foreach (InventorySlot slot in slots)
        {
            if (!slot.CanStack(itemData)) continue;

            remaining = slot.AddItem(itemData, remaining);

            if (remaining <= 0) break;
        }

        // use empty slots for remaining items
        if (remaining > 0)
        {
            foreach (InventorySlot slot in slots)
            {
                if (!slot.IsEmpty) continue;

                remaining = slot.AddItem(itemData, remaining);

                if (remaining <= 0) break;
            }
        }

        if (remaining != amount) OnInventoryChanged?.Invoke();

        return remaining;
    }

    public bool RemoveItem(ItemData itemData, int amount)
    {
        if (itemData == null || amount <= 0) return false;

        if (GetItemAmount(itemData) < amount) return false;

        int remaining = amount;

        foreach (InventorySlot slot in slots)
        {
            if (slot.itemData != itemData) continue;

            remaining = slot.RemoveItem(remaining);

            if (remaining <= 0) break;
        }

        OnInventoryChanged?.Invoke();

        return true;
    }

    public int GetItemAmount(ItemData itemData)
    {
        if (itemData == null) return 0;

        int total = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.itemData == itemData) total += slot.quantity;
        }

        return total;
    }

    public bool TrySetItemInSlot(int slotIndex, ItemData itemData, int amount = 1)
    {
        if (itemData == null || amount <= 0) return false;
        if (slotIndex < 0 || slotIndex >= slots.Count) return false;
        if (amount > itemData.maxStackSize) return false;

        InventorySlot slot = slots[slotIndex];

        if (!slot.IsEmpty) return false;

        slot.AddItem(itemData, amount);

        OnInventoryChanged?.Invoke();

        return true;
    }


    public bool SwapSlots(int firstIndex, int secondIndex)
    {
        if (firstIndex < 0 || firstIndex >= slots.Count) return false;
        if (secondIndex < 0 || secondIndex >= slots.Count) return false;

        if (firstIndex == secondIndex) return false;

        InventorySlot firstSlot = slots[firstIndex];
        InventorySlot secondSlot = slots[secondIndex];

        ItemData tempItem = firstSlot.itemData;
        int tempQuantity = firstSlot.quantity;

        firstSlot.itemData = secondSlot.itemData;
        firstSlot.quantity = secondSlot.quantity;

        secondSlot.itemData = tempItem;
        secondSlot.quantity = tempQuantity;

        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool RemoveAllFromSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count)
            return false;

        InventorySlot slot = slots[slotIndex];

        if (slot.IsEmpty)
            return false;

        slot.Clear();

        OnInventoryChanged?.Invoke();

        return true;
    }
}
