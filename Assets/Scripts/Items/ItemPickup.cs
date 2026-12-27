using UnityEngine;

[RequireComponent(typeof(ItemCollection))]
public class ItemPickup : MonoBehaviour
{
    private ItemCollection itemCollection;

    private void Awake()
    {
        itemCollection = GetComponent<ItemCollection>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        ItemDrop itemDrop = other.gameObject.GetComponent<ItemDrop>();

        if (itemDrop == null) return;

        ItemData itemData = itemDrop.GetItemData();

        if (itemData == null) return;

        itemCollection.AddItem(itemData, itemDrop.GetAmount());

        Destroy(itemDrop.gameObject);
    }
}