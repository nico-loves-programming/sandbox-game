using UnityEngine;

public class InventoryToolEquipper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private ToolController toolController;

    public void SelectInventorySlot(int slotIndex)
    {
        if (inventory == null || toolController == null)
        {
            Debug.LogWarning("InventoryToolEquipper references are missing.");
            return;
        }

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count)
        {
            Debug.LogWarning($"Invalid inventory slot: {slotIndex}");
            return;
        }

        InventorySlot slot = inventory.Slots[slotIndex];

        if (slot.IsEmpty || slot.itemData.toolData == null)
        {
            toolController.UnequipTool();
            return;
        }

        toolController.EquipTool(slot.itemData.toolData);
    }
}