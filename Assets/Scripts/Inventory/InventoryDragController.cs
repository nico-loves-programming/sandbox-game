using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class InventoryDragController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image draggedItemIcon;

    [Header("Cursor Quantity")]
    [SerializeField] private TMPro.TMP_Text draggedQuantityText;

    [Header("World Drop")]
    [SerializeField] private ItemDrop itemDropPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float dropOffset = 1f;

    [Header("Right Click Settings")]
    [SerializeField] private float holdThreshold = 0.2f;
    [SerializeField] private float initialRepeatInterval = 0.15f;
    [SerializeField] private float acceleration = 0.9f;
    [SerializeField] private float minimumRepeatInterval = 0.025f;

    private InventorySlot carriedStack = new InventorySlot();

    private bool isDragging;
    private bool droppedOnSlot;

    private bool isRightClickHeld;
    private bool rightHoldTriggered;
    private int rightClickSlotIndex = -1;

    private float rightClickStartTime;
    private float nextRepeatTime;
    private float currentRepeatInterval;

    private RectTransform canvasRect;
    private readonly List<RaycastResult> raycastResults = new();

    public bool IsDragging => isDragging;
    public bool HasCarriedItem => !carriedStack.IsEmpty;

    private void Awake()
    {
        if (canvas != null)
            canvasRect = canvas.GetComponent<RectTransform>();

        UpdateCarriedItem();
    }

    private void Update()
    {
        UpdateCursorPosition();
        UpdateRightClickHold();
        CheckWorldDrop();
    }

    private void UpdateCursorPosition()
    {
        if (carriedStack.IsEmpty || Mouse.current == null) return;
        if (draggedItemIcon == null || canvasRect == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Camera eventCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, mousePosition, eventCamera, out Vector2 localPoint))
            draggedItemIcon.rectTransform.localPosition = localPoint;
    }

    private void UpdateRightClickHold()
    {
        if (!isRightClickHeld || rightHoldTriggered) return;
        if (Time.unscaledTime - rightClickStartTime < holdThreshold) return;

        rightHoldTriggered = true;
        currentRepeatInterval = initialRepeatInterval;

        if (!TakeSingleItem(rightClickSlotIndex))
        {
            EndRightClick();
            return;
        }

        nextRepeatTime = Time.unscaledTime + currentRepeatInterval;
    }

    private void LateUpdate()
    {
        if (!isRightClickHeld || !rightHoldTriggered) return;
        if (Time.unscaledTime < nextRepeatTime) return;

        if (!TakeSingleItem(rightClickSlotIndex))
        {
            EndRightClick();
            return;
        }

        currentRepeatInterval = Mathf.Max(minimumRepeatInterval, currentRepeatInterval * acceleration);
        nextRepeatTime = Time.unscaledTime + currentRepeatInterval;
    }

    private void CheckWorldDrop()
    {
        if (Mouse.current == null || carriedStack.IsEmpty) return;
        if (isDragging || isRightClickHeld) return;
        if (!Mouse.current.leftButton.wasReleasedThisFrame) return;
        if (IsPointerOverInventorySlot()) return;

        DropItemIntoWorld();
        UpdateCarriedItem();
    }

    private bool IsPointerOverInventorySlot()
    {
        if (EventSystem.current == null) return false;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };

        raycastResults.Clear();
        EventSystem.current.RaycastAll(pointerData, raycastResults);

        foreach (RaycastResult result in raycastResults)
        {
            if (result.gameObject.GetComponentInParent<InventorySlotUI>() != null)
                return true;
        }

        return false;
    }

    public void OnLeftClickSlot(int slotIndex)
    {
        if (inventory == null) return;

        if (carriedStack.IsEmpty)
        {
            InventorySlot takenStack = inventory.TakeFromSlot(slotIndex, GetSlotAmount(slotIndex));

            if (takenStack != null)
                carriedStack = takenStack;

            UpdateCarriedItem();
            return;
        }

        inventory.PlaceStackInSlot(slotIndex, carriedStack);
        UpdateCarriedItem();
    }

    public void BeginDrag(int slotIndex, InventorySlot slot)
    {
        if (inventory == null) return;

        if (carriedStack.IsEmpty)
        {
            if (slot == null || slot.IsEmpty) return;

            carriedStack = inventory.TakeFromSlot(slotIndex, slot.quantity);

            if (carriedStack == null || carriedStack.IsEmpty) return;
        }

        isDragging = true;
        droppedOnSlot = false;

        UpdateCarriedItem();
    }

    public void UpdateDrag(Vector2 screenPosition, Camera eventCamera)
    {
        if (!isDragging || draggedItemIcon == null || canvasRect == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, eventCamera, out Vector2 localPoint))
            draggedItemIcon.rectTransform.localPosition = localPoint;
    }

    public void DropOnSlot(int destinationSlotIndex)
    {
        if (!isDragging || carriedStack.IsEmpty) return;

        droppedOnSlot = true;

        inventory.PlaceStackInSlot(destinationSlotIndex, carriedStack);
        UpdateCarriedItem();
    }

    public void EndDrag()
    {
        if (!isDragging) return;

        if (!droppedOnSlot && !carriedStack.IsEmpty)
            DropItemIntoWorld();

        isDragging = false;
        droppedOnSlot = false;

        UpdateCarriedItem();
    }

    public void BeginRightClick(int slotIndex)
    {
        if (inventory == null) return;

        if (!carriedStack.IsEmpty)
        {
            PlaceSingleItem(slotIndex);
            return;
        }

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count) return;
        if (inventory.Slots[slotIndex].IsEmpty) return;

        isRightClickHeld = true;
        rightHoldTriggered = false;
        rightClickSlotIndex = slotIndex;
        rightClickStartTime = Time.unscaledTime;
    }

    public void EndRightClick()
    {
        if (!isRightClickHeld) return;

        if (!rightHoldTriggered)
        {
            int amount = GetSlotAmount(rightClickSlotIndex);
            int halfAmount = Mathf.CeilToInt(amount / 2f);

            InventorySlot takenStack = inventory.TakeFromSlot(rightClickSlotIndex, halfAmount);

            if (takenStack != null && !takenStack.IsEmpty)
                carriedStack = takenStack;

            UpdateCarriedItem();
        }

        isRightClickHeld = false;
        rightHoldTriggered = false;
        rightClickSlotIndex = -1;
    }

    private bool TakeSingleItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count) return false;

        InventorySlot takenStack = inventory.TakeFromSlot(slotIndex, 1);

        if (takenStack == null || takenStack.IsEmpty) return false;

        if (carriedStack.IsEmpty)
            carriedStack = takenStack;
        else if (carriedStack.itemData == takenStack.itemData)
            carriedStack.quantity += takenStack.quantity;
        else
            return false;

        UpdateCarriedItem();
        return true;
    }

    private void PlaceSingleItem(int slotIndex)
    {
        if (carriedStack.IsEmpty) return;

        int remaining = inventory.AddToSlot(slotIndex, carriedStack.itemData, 1);

        if (remaining == 0)
        {
            carriedStack.RemoveItem(1);
            UpdateCarriedItem();
        }
    }

    private int GetSlotAmount(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count) return 0;

        InventorySlot slot = inventory.Slots[slotIndex];

        return slot.IsEmpty ? 0 : slot.quantity;
    }

    private void UpdateCarriedItem()
    {
        if (draggedItemIcon != null)
        {
            if (carriedStack.IsEmpty)
            {
                draggedItemIcon.gameObject.SetActive(false);
            }
            else
            {
                draggedItemIcon.sprite = carriedStack.itemData.icon;
                draggedItemIcon.gameObject.SetActive(true);
            }
        }

        if (draggedQuantityText != null)
        {
            draggedQuantityText.text = carriedStack.IsEmpty ? "" : carriedStack.quantity.ToString();
            draggedQuantityText.gameObject.SetActive(!carriedStack.IsEmpty && carriedStack.quantity > 1);
        }
    }

    private void DropItemIntoWorld()
    {
        if (playerTransform == null || itemDropPrefab == null)
        {
            Debug.LogError("World drop references are missing.");
            return;
        }

        if (carriedStack.IsEmpty) return;

        float direction = playerTransform.localScale.x >= 0 ? 1f : -1f;
        Vector3 spawnPosition = playerTransform.position + new Vector3(direction * dropOffset, 0.25f, 0f);

        ItemDrop spawnedDrop = Instantiate(itemDropPrefab, spawnPosition, Quaternion.identity);
        spawnedDrop.Initialize(carriedStack.itemData, carriedStack.quantity);

        carriedStack.Clear();
    }
}