using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private HotbarController hotbarController;
    [SerializeField] private InventorySlotUI[] hotbarSlotUIs;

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
        RefreshUI();

        string[] hotkeys =
        {
            "1", "2", "3", "4", "5",
            "6", "7", "8", "9", "0"
        };

        for (int i = 0; i < hotbarSlotUIs.Length; i++)
        {
            hotbarSlotUIs[i].SetHotkey(hotkeys[i]);
        }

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
        if (inventory == null || hotbarSlotUIs == null)
        {
            return;
        }

        int slotCount = Mathf.Min(hotbarSlotUIs.Length, 10);

        for (int i = 0; i < slotCount; i++)
        {
            hotbarSlotUIs[i].UpdateSlot(inventory.Slots[i]);
        }
    }

    private void UpdateSelection(int selectedIndex)
    {
        if (hotbarSlotUIs == null)
        {
            return;
        }

        for (int i = 0; i < hotbarSlotUIs.Length; i++)
        {
            hotbarSlotUIs[i].SetSelected(i == selectedIndex);
        }
    }
}