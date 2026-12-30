using UnityEngine;

public class PlayerStartingInventory : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;

    [Header("Starting Items")]
    [SerializeField] private ItemData sword;
    [SerializeField] private ItemData pickaxe;
    [SerializeField] private ItemData axe;
    [SerializeField] private ItemData workbench;

    private void Start()
    {
        if (inventory == null)
        {
            Debug.LogError("PlayerStartingInventory: Inventory reference is missing.");
            return;
        }

        inventory.TrySetItemInSlot(0, sword);
        inventory.TrySetItemInSlot(1, pickaxe);
        inventory.TrySetItemInSlot(2, axe);
        //inventory.TrySetItemInSlot(3, workbench);
    }
}