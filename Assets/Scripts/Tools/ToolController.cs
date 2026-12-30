using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class ToolController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference useToolAction;

    [Header("References")]
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private BlockMiningController blockMiningController;
    [SerializeField] private Camera worldCamera;

    [Header("Equipped Tool")]
    [SerializeField] private ToolData equippedTool;

    [Header("Available Tools")]
    [SerializeField] private ToolData axe;
    [SerializeField] private ToolData pickaxe;
    [SerializeField] private ToolData sword;

    [Header("Tool Visual")]
    [SerializeField] private ToolVisual toolVisual;

    [Header("Tool Animation")]
    [SerializeField] private Animator toolAnimator;

    private float nextUseTime;
    private bool isSwinging;
    private bool isUseHeld;

    public ToolData EquippedTool => equippedTool;

    private bool IsInventoryOpen =>
        inventoryController != null && inventoryController.IsInventoryOpen;

    private void OnEnable()
    {
        useToolAction.action.Enable();

        useToolAction.action.performed += OnUseToolPerformed;
        useToolAction.action.canceled += OnUseToolCanceled;
    }

    private void OnDisable()
    {
        useToolAction.action.performed -= OnUseToolPerformed;
        useToolAction.action.canceled -= OnUseToolCanceled;

        useToolAction.action.Disable();

        StopToolUse();
    }

    private void OnUseToolPerformed(InputAction.CallbackContext ctx)
    {
        if (IsInventoryOpen) return;

        isUseHeld = true;
        UseTool();
    }

    private void OnUseToolCanceled(InputAction.CallbackContext ctx)
    {
        isUseHeld = false;
    }

    private void Update()
    {
        if (IsInventoryOpen)
        {
            StopToolUse();
            return;
        }

        if (!isUseHeld) return;
        if (isSwinging) return;
        if (Time.time < nextUseTime) return;

        UseTool();
    }

    public void EquipTool(ToolData tool)
    {
        if (tool == null) return;

        equippedTool = tool;
        toolVisual.SetTool(equippedTool);

        Debug.Log($"Equipped {equippedTool.toolName}");
    }

    public void UseTool()
    {
        if (IsInventoryOpen) return;
        if (equippedTool == null) return;
        if (!isUseHeld) return;
        if (isSwinging) return;
        if (Time.time < nextUseTime) return;

        isSwinging = true;
        nextUseTime = Time.time + equippedTool.useCooldown;

        toolVisual.ShowTool();

        toolAnimator.ResetTrigger("Swing");
        toolAnimator.SetTrigger("Swing");

        Debug.Log($"Using {equippedTool.toolName} ({equippedTool.toolType})");
    }

    public void OnSwingFinished()
    {
        isSwinging = false;
        toolVisual.HideTool();
    }

    public void OnToolHit()
    {
        if (IsInventoryOpen || equippedTool == null) return;
        if (Mouse.current == null) return;

        Camera cameraToUse = worldCamera != null ? worldCamera : Camera.main;
        if (cameraToUse == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = cameraToUse.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, Mathf.Abs(cameraToUse.transform.position.z - transform.position.z)));

        Vector2 hitPosition = worldPosition;

        float distance = Vector2.Distance(transform.position, hitPosition);

        if (distance > equippedTool.range)
        {
            Debug.Log("Target is out of tool range.");
            return;
        }

        // Existing resource mining
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitPosition, 0.5f);

        foreach (Collider2D hit in hits)
        {
            ResourceNode resourceNode = hit.GetComponentInParent<ResourceNode>();

            if (resourceNode != null)
            {
                resourceNode.TakeDamage(equippedTool);
            }
        }

        // Tilemap block mining
        if (blockMiningController == null) return;

        blockMiningController.TryMineBlock(hitPosition, equippedTool);
    }

    public void UnequipTool()
    {
        equippedTool = null;

        StopToolUse();

        Debug.Log("Unequipped tool");
    }

    private void StopToolUse()
    {
        isUseHeld = false;
        isSwinging = false;

        if (toolVisual != null)
        {
            toolVisual.HideTool();
        }
    }
}
