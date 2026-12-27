using UnityEngine;
using UnityEngine.InputSystem;

public class ToolController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference equipAxeAction;
    [SerializeField] private InputActionReference equipPickaxeAction;
    [SerializeField] private InputActionReference equipSwordAction;
    [SerializeField] private InputActionReference useToolAction;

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

    private void OnEnable()
    {
        useToolAction.action.Enable();
        equipAxeAction.action.Enable();
        equipPickaxeAction.action.Enable();
        equipSwordAction.action.Enable();

        useToolAction.action.performed += OnUseToolPerformed;
        useToolAction.action.canceled += OnUseToolCanceled;
        equipAxeAction.action.performed += OnEquipAxe;
        equipPickaxeAction.action.performed += OnEquipPickaxe;
        equipSwordAction.action.performed += OnEquipSword;
    }

    private void OnDisable()
    {
        useToolAction.action.performed -= OnUseToolPerformed;
        useToolAction.action.canceled -= OnUseToolCanceled;
        equipAxeAction.action.performed -= OnEquipAxe;
        equipPickaxeAction.action.performed -= OnEquipPickaxe;
        equipSwordAction.action.performed -= OnEquipSword;

        useToolAction.action.Disable();
        equipAxeAction.action.Disable();
        equipPickaxeAction.action.Disable();
        equipSwordAction.action.Disable();

        isSwinging = false;
        toolVisual.HideTool();
    }

    private void OnUseToolPerformed(InputAction.CallbackContext ctx)
    {
        isUseHeld = true;
        UseTool();
    }

    private void OnUseToolCanceled(InputAction.CallbackContext ctx)
    {
        isUseHeld = false;
    }

    private void OnEquipAxe(InputAction.CallbackContext ctx)
    {
        EquipTool(axe);
    }

    private void OnEquipPickaxe(InputAction.CallbackContext ctx)
    {
        EquipTool(pickaxe);
    }

    private void OnEquipSword(InputAction.CallbackContext ctx)
    {
        EquipTool(sword);
    }

    private void Update()
    {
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
        if (equippedTool == null) return;

        Vector2 hitPosition = transform.position;

        float direction = transform.localScale.x >= 0 ? 1f : -1f;

        hitPosition += Vector2.right * direction * equippedTool.range;

        Collider2D[] hits = Physics2D.OverlapCircleAll(hitPosition, 0.5f);

        foreach (Collider2D hit in hits)
        {
            ResourceNode resourceNode = hit.GetComponent<ResourceNode>();

            if (resourceNode == null) continue;

            resourceNode.TakeDamage(equippedTool);
        }
    }

    public void UnequipTool()
    {
        equippedTool = null;
        isUseHeld = false;
        isSwinging = false;

        toolVisual.HideTool();

        Debug.Log("Unequipped tool");
    }
}
