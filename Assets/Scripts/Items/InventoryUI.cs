using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventorySlotUI[] slotUIs;
    [SerializeField] private InventoryDragController dragController;

    private const int InventoryStartIndex = 10;

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshUI;
            RefreshUI();
        }
    }

    private void Start()
    {
        if (inventory == null)
        {
            Debug.LogError("Inventory reference is missing.");
            return;
        }

        if (slotUIs == null || slotUIs.Length != 40)
        {
            Debug.LogError("Inventory UI must contain exactly 40 slots.");
            return;
        }

        if (inventory.Slots.Count < 50)
        {
            Debug.LogError("Inventory must contain at least 50 slots.");
            return;
        }

        for (int i = 0; i < slotUIs.Length; i++)
        {
            int inventoryIndex = InventoryStartIndex + i;
            slotUIs[i].Initialize(inventoryIndex, inventory, dragController);
            slotUIs[i].SetHotkey("");
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshUI;
        }
    }

    private void RefreshUI()
    {
        if (inventory == null || slotUIs == null) return;

        for (int i = 0; i < slotUIs.Length; i++)
        {
            int inventoryIndex = InventoryStartIndex + i;

            if (inventoryIndex >= inventory.Slots.Count) return;

            slotUIs[i].UpdateSlot(inventory.Slots[inventoryIndex]);
        }
    }
}