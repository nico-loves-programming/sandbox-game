using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private InputActionReference inventoryAction;

    public bool IsInventoryOpen { get; private set; }

    private void OnEnable()
    {
        if (inventoryAction != null)
        {
            inventoryAction.action.performed += ToggleInventory;
            inventoryAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (inventoryAction != null)
        {
            inventoryAction.action.performed -= ToggleInventory;
            inventoryAction.action.Disable();
        }
    }

    private void Start()
    {
        CloseInventory();
    }

    private void ToggleInventory(InputAction.CallbackContext context)
    {
        if (IsInventoryOpen)
        {
            CloseInventory();
        }
        else
        {
            OpenInventory();
        }
    }

    public void OpenInventory()
    {
        IsInventoryOpen = true;
        inventoryPanel.SetActive(true);
    }

    public void CloseInventory()
    {
        IsInventoryOpen = false;
        inventoryPanel.SetActive(false);
    }
}