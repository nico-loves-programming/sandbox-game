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

    private float nextUseTime;

    public ToolData EquippedTool => equippedTool;

    private void OnEnable()
    {
        useToolAction.action.Enable();
        equipAxeAction.action.Enable();
        equipPickaxeAction.action.Enable();
        equipSwordAction.action.Enable();

        useToolAction.action.performed += OnUseToolPerfomed;
        equipAxeAction.action.performed += OnEquipAxe;
        equipPickaxeAction.action.performed += OnEquipPickaxe;
        equipSwordAction.action.performed += OnEquipSword;
    }

    private void OnDisable()
    {
        useToolAction.action.Disable();
        equipAxeAction.action.Disable();
        equipPickaxeAction.action.Disable();
        equipSwordAction.action.Disable();

        useToolAction.action.performed -= OnUseToolPerfomed;
        equipAxeAction.action.performed -= OnEquipAxe;
        equipPickaxeAction.action.performed -= OnEquipPickaxe;
        equipSwordAction.action.performed -= OnEquipSword;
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

    private void OnUseToolPerfomed(InputAction.CallbackContext ctx)
    {
        UseTool();
    }

    public void EquipTool(ToolData tool)
    {
        if (tool == null) return;

        equippedTool = tool;

        Debug.Log($"Equipped {equippedTool.toolName}");
    }

    public void UseTool()
    {
        if (equippedTool == null) return;

        if (Time.time < nextUseTime) return;

        nextUseTime = Time.time + equippedTool.useCooldown;

        Debug.Log($"Using {equippedTool.toolName} ({equippedTool.toolType})");
    }
}