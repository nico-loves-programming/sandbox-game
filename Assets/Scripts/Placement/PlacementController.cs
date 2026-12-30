using UnityEngine;
using UnityEngine.InputSystem;

public class PlacementController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private HotbarController hotbarController;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private Camera mainCamera;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference placeAction;

    [Header("Placement Settings")]
    [SerializeField] private Vector2 gridCellSize = Vector2.one;
    [SerializeField] private LayerMask placementBlockers;

    [Header("Preview Colors")]
    [SerializeField] private Color validColor = new(0f, 1f, 0f, 0.5f);
    [SerializeField] private Color invalidColor = new(1f, 0f, 0f, 0.5f);

    private GameObject previewObject;
    private SpriteRenderer[] previewRenderers;
    private BoxCollider2D previewCollider;
    private PlaceableObjectData currentPlaceableData;
    private Vector3 placementPosition;
    private bool isPlacementValid;

    private void OnEnable()
    {
        if (placeAction != null)
        {
            placeAction.action.Enable();
            placeAction.action.performed += OnPlacePerformed;
        }
    }

    private void OnDisable()
    {
        if (placeAction != null)
        {
            placeAction.action.performed -= OnPlacePerformed;
            placeAction.action.Disable();
        }

        DestroyPreview();
        currentPlaceableData = null;
    }

    private void Update()
    {
        if (inventoryController != null && inventoryController.IsInventoryOpen)
        {
            DestroyPreview();
            currentPlaceableData = null;
            return;
        }

        UpdateSelectedItem();

        if (currentPlaceableData == null) return;

        UpdatePreviewPosition();
        UpdatePreviewAppearance();
    }

    private void UpdateSelectedItem()
    {
        if (inventory == null || hotbarController == null) return;

        int slotIndex = hotbarController.SelectedSlotIndex;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count) return;

        InventorySlot slot = inventory.Slots[slotIndex];
        PlaceableObjectData newPlaceableData = null;

        if (!slot.IsEmpty && slot.itemData != null)
            newPlaceableData = slot.itemData.placeableObjectData;

        if (currentPlaceableData == newPlaceableData) return;

        currentPlaceableData = newPlaceableData;
        CreatePreview();
    }

    private void CreatePreview()
    {
        DestroyPreview();

        if (currentPlaceableData == null || currentPlaceableData.prefab == null) return;

        previewObject = Instantiate(currentPlaceableData.prefab);
        previewObject.name = "PlacementPreview";

        previewCollider = previewObject.GetComponent<BoxCollider2D>();

        if (previewCollider == null)
        {
            Debug.LogError("Placeable prefab requires a BoxCollider2D on its root.");
            DestroyPreview();
            return;
        }

        previewRenderers = previewObject.GetComponentsInChildren<SpriteRenderer>();

        foreach (MonoBehaviour behaviour in previewObject.GetComponentsInChildren<MonoBehaviour>())
            behaviour.enabled = false;

        foreach (Collider2D collider in previewObject.GetComponentsInChildren<Collider2D>())
            collider.enabled = false;

        foreach (SpriteRenderer spriteRenderer in previewRenderers)
            spriteRenderer.color = validColor;
    }

    private void UpdatePreviewPosition()
    {
        if (previewObject == null || mainCamera == null || Mouse.current == null) return;

        Vector3 mousePosition = Mouse.current.position.ReadValue();
        mousePosition.z = Mathf.Abs(mainCamera.transform.position.z);

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mousePosition);
        placementPosition = SnapToGrid(worldPosition);

        previewObject.transform.position = placementPosition;

        isPlacementValid = IsValidPlacement();

    }

    private Vector3 SnapToGrid(Vector3 position)
    {
        float cellX = Mathf.Max(0.01f, gridCellSize.x);
        float cellY = Mathf.Max(0.01f, gridCellSize.y);

        return new Vector3(
            Mathf.Round(position.x / cellX) * cellX,
            Mathf.Round(position.y / cellY) * cellY,
            0f
        );
    }

    private bool IsValidPlacement()
    {
        if (previewCollider == null) return false;

        Vector2 center = placementPosition + (Vector3)previewCollider.offset;
        Vector2 size = previewCollider.size;

        Collider2D hit = Physics2D.OverlapBox(center, size, 0f, placementBlockers);

        return hit == null;
    }

    private void UpdatePreviewAppearance()
    {
        if (previewRenderers == null) return;

        Color previewColor = isPlacementValid ? validColor : invalidColor;

        foreach (SpriteRenderer spriteRenderer in previewRenderers)
            spriteRenderer.color = previewColor;
    }

    private void OnPlacePerformed(InputAction.CallbackContext context)
    {
        if (inventoryController != null && inventoryController.IsInventoryOpen) return;
        if (currentPlaceableData == null || !isPlacementValid) return;
        if (inventory == null || hotbarController == null) return;

        int slotIndex = hotbarController.SelectedSlotIndex;

        if (slotIndex < 0 || slotIndex >= inventory.Slots.Count) return;

        InventorySlot slot = inventory.Slots[slotIndex];

        if (slot.IsEmpty || slot.itemData == null) return;
        if (slot.itemData.placeableObjectData != currentPlaceableData) return;

        InventorySlot placedItem = inventory.TakeFromSlot(slotIndex, 1);

        if (placedItem == null || placedItem.IsEmpty) return;

        Instantiate(currentPlaceableData.prefab, placementPosition, Quaternion.identity);
    }

    private void DestroyPreview()
    {
        if (previewObject != null)
            Destroy(previewObject);

        previewObject = null;
        previewRenderers = null;
        previewCollider = null;
        isPlacementValid = false;
    }
}