using UnityEngine;
using UnityEngine.UI;

public class InventoryDragController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image draggedItemIcon;

    [Header("World Drop")]
    [SerializeField] private ItemDrop itemDropPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float dropOffset = 1f;

    private int sourceSlotIndex = -1;
    private bool isDragging;
    private bool droppedOnSlot;

    public bool IsDragging => isDragging;

    private RectTransform canvasRect;

    private void Awake()
    {
        if (canvas != null) canvasRect = canvas.GetComponent<RectTransform>();

        if (draggedItemIcon != null)
        {
            draggedItemIcon.raycastTarget = false;
            draggedItemIcon.gameObject.SetActive(false);
        }
    }

    public void BeginDrag(int slotIndex, InventorySlot slot)
    {
        if (inventory == null || slot == null || slot.IsEmpty) return;

        if (draggedItemIcon == null || canvasRect == null)
        {
            Debug.LogError("Drag controller references are missing.");
            return;
        }

        sourceSlotIndex = slotIndex;
        isDragging = true;
        droppedOnSlot = false;

        draggedItemIcon.sprite = slot.itemData.icon;
        draggedItemIcon.gameObject.SetActive(true);
    }

    public void UpdateDrag(Vector2 screenPosition, Camera eventCamera)
    {
        if (!isDragging || draggedItemIcon == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, eventCamera, out Vector2 localPoint))
        {
            draggedItemIcon.rectTransform.localPosition = localPoint;
        }
    }

    public void DropOnSlot(int destinationSlotIndex)
    {
        if (!isDragging || inventory == null) return;

        droppedOnSlot = true;

        inventory.SwapSlots(sourceSlotIndex, destinationSlotIndex);
    }

    public void EndDrag()
    {
        if (!isDragging) return;

        if (!droppedOnSlot) DropItemIntoWorld();

        isDragging = false;
        sourceSlotIndex = -1;
        droppedOnSlot = false;

        if (draggedItemIcon != null)
            draggedItemIcon.gameObject.SetActive(false);
    }

    private void DropItemIntoWorld()
    {
        if (inventory == null || playerTransform == null || itemDropPrefab == null)
        {
            Debug.LogError("World drop references are missing.");
            return;
        }

        if (sourceSlotIndex < 0 || sourceSlotIndex >= inventory.Slots.Count) return;

        InventorySlot slot = inventory.Slots[sourceSlotIndex];

        if (slot.IsEmpty) return;

        ItemData itemData = slot.itemData;
        int amount = slot.quantity;

        float direction = playerTransform.localScale.x >= 0 ? 1f : -1f;

        Vector3 spawnPosition = playerTransform.position + new Vector3(direction * dropOffset, 0.25f, 0f);

        ItemDrop spawnedDrop = Instantiate(itemDropPrefab, spawnPosition, Quaternion.identity);

        spawnedDrop.Initialize(itemData, amount);

        inventory.RemoveAllFromSlot(sourceSlotIndex);
    }
}
