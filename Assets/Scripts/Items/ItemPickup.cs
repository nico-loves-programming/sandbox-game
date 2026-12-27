using UnityEngine;

[RequireComponent(typeof(Inventory))]
public class ItemPickup : MonoBehaviour
{
    private Inventory inventory;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        ItemDrop itemDrop = other.gameObject.GetComponent<ItemDrop>();

        if (itemDrop == null) return;

        int remaining = inventory.AddItem(itemDrop.GetItemData(), itemDrop.GetAmount());

        if (remaining <= 0) Destroy(itemDrop.gameObject);
        else itemDrop.SetAmount(remaining);
    }
}