using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private HotbarController hotbarController;
    [SerializeField] private InventorySlotUI[] hotbarSlotUIs;
    [SerializeField] private InventoryDragController dragController;

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshUI;
        }

        if (hotbarController != null)
        {
            hotbarController.OnSelectedSlotChanged += UpdateSelection;
        }
    }

    private void Start()
    {
        if (inventory == null || inventory.Slots.Count < 10)
        {
            Debug.LogError("Inventory must contain at least 10 slots.");
            return;
        }

        if (hotbarSlotUIs == null || hotbarSlotUIs.Length != 10)
        {
            Debug.LogError("Hotbar UI must contain exactly 10 slots.");
            return;
        }

        string[] hotkeys =
        {
            "1", "2", "3", "4", "5",
            "6", "7", "8", "9", "0"
        };

        for (int i = 0; i < hotbarSlotUIs.Length; i++)
        {
            hotbarSlotUIs[i].Initialize(i, inventory, dragController);

            hotbarSlotUIs[i].SetHotkey(hotkeys[i]);
        }

        RefreshUI();

        if (hotbarController != null)
        {
            UpdateSelection(hotbarController.SelectedSlotIndex);
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshUI;
        }

        if (hotbarController != null)
        {
            hotbarController.OnSelectedSlotChanged -= UpdateSelection;
        }
    }

    private void RefreshUI()
    {
        if (inventory == null || hotbarSlotUIs == null) return;

        int slotCount = Mathf.Min(hotbarSlotUIs.Length, 10);

        for (int i = 0; i < slotCount; i++)
        {
            hotbarSlotUIs[i].UpdateSlot(inventory.Slots[i]);
        }
    }

    private void UpdateSelection(int selectedIndex)
    {
        if (hotbarSlotUIs == null) return;

        for (int i = 0; i < hotbarSlotUIs.Length; i++)
        {
            hotbarSlotUIs[i].SetSelected(i == selectedIndex);
        }
    }
}
