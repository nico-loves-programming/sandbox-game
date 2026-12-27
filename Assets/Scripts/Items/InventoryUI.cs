using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventorySlotUI[] slotUIs;

    private void Start()
    {
        if (inventory == null)
        {
            Debug.LogError("Inventory reference is missing.");
            return;
        }

        if (slotUIs.Length != inventory.Slots.Count)
        {
            Debug.LogError("Inventory slot count and UI slot count do not match.");
            return;
        }

        inventory.OnInventoryChanged += RefreshUI;

        RefreshUI();
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshUI;
        }
    }

    private void RefreshUI()
    {
        for (int i = 0; i < inventory.Slots.Count; i++)
        {
            slotUIs[i].UpdateSlot(inventory.Slots[i]);
        }
    }
}