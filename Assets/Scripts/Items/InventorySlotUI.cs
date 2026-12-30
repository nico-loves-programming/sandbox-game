using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private GameObject selectionFrame;
    [SerializeField] private TMP_Text hotkeyText;

    private int slotIndex = -1;
    private Inventory inventory;
    private InventoryDragController dragController;

    public void Initialize(int index, Inventory inventoryReference, InventoryDragController controller)
    {
        slotIndex = index;
        inventory = inventoryReference;
        dragController = controller;
    }

    public void UpdateSlot(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            itemIcon.enabled = false;
            itemIcon.sprite = null;
            quantityText.text = "0";
            return;
        }

        itemIcon.enabled = true;
        itemIcon.sprite = slot.itemData.icon;
        quantityText.text = slot.quantity.ToString();
    }

    public void SetSelected(bool selected)
    {
        if (selectionFrame != null)
        {
            selectionFrame.SetActive(selected);
        }
    }

    public void SetHotkey(string key)
    {
        if (hotkeyText == null) return;

        hotkeyText.text = key;
        hotkeyText.gameObject.SetActive(!string.IsNullOrEmpty(key));
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (inventory == null || dragController == null) return;
        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count) return;

        dragController.BeginDrag(slotIndex, inventory.Slots[slotIndex]);

        if (dragController.IsDragging)
        {
            dragController.UpdateDrag(eventData.position, eventData.pressEventCamera);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragController == null) return;

        dragController.UpdateDrag(eventData.position, eventData.pressEventCamera);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragController == null) return;

        dragController.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (dragController == null || !dragController.IsDragging) return;

        dragController.DropOnSlot(slotIndex);
    }
}
