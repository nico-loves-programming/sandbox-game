using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryToolEquipper toolEquipper;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference selectHotbarSlotAction;

    [Header("Settings")]
    [SerializeField] private int hotbarSlotCount = 10;

    private int selectedSlotIndex;

    public int SelectedSlotIndex => selectedSlotIndex;

    public event Action<int> OnSelectedSlotChanged;

    private void OnEnable()
    {
        if (selectHotbarSlotAction == null)
        {
            Debug.LogError("Hotbar input action is missing.");
        }
        else
        {
            selectHotbarSlotAction.action.Enable();
            selectHotbarSlotAction.action.performed += OnHotbarSlotSelected;
        }

        if (inventory != null)
            inventory.OnInventoryChanged += RefreshSelectedSlot;
    }

    private void Start()
    {
        SelectSlot(0);
    }

    private void OnDisable()
    {
        if (selectHotbarSlotAction != null)
        {
            selectHotbarSlotAction.action.performed -= OnHotbarSlotSelected;
            selectHotbarSlotAction.action.Disable();
        }

        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshSelectedSlot;
    }

    private void OnHotbarSlotSelected(InputAction.CallbackContext ctx)
    {
        string key = ctx.control.name;

        if (!int.TryParse(key, out int number)) return;

        int slotIndex = number == 0 ? 9 : number - 1;

        SelectSlot(slotIndex);
    }

    public void SelectSlot(int slotIndex)
    {
        if (inventory == null || toolEquipper == null)
        {
            Debug.LogWarning("Hotbar references are missing.");
            return;
        }

        if (slotIndex < 0 || slotIndex >= hotbarSlotCount) return;
        if (slotIndex >= inventory.Slots.Count) return;

        selectedSlotIndex = slotIndex;

        toolEquipper.SelectInventorySlot(selectedSlotIndex);

        OnSelectedSlotChanged?.Invoke(selectedSlotIndex);
    }

    private void RefreshSelectedSlot()
    {
        if (toolEquipper == null) return;

        toolEquipper.SelectInventorySlot(selectedSlotIndex);
    }
}