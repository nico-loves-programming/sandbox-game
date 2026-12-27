using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventorySlotUI[] slotUIs;

    private const int InventoryStartIndex = 10;

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshUI;
        }
    }

    private void Start()
    {
        if (inventory == null)
        {
            Debug.LogError("Inventory reference is missing.");
            return;
        }

        if (slotUIs.Length != 40)
        {
            Debug.LogError("Inventory UI must contain exactly 40 slots.");
            return;
        }

        for (int i = 0; i < slotUIs.Length; i++)
        {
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
        if (inventory == null)
        {
            return;
        }

        for (int i = 0; i < slotUIs.Length; i++)
        {
            int inventoryIndex = InventoryStartIndex + i;

            slotUIs[i].UpdateSlot(inventory.Slots[inventoryIndex]);
        }
    }
}