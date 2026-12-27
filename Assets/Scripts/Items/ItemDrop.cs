using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class ItemDrop : MonoBehaviour
{
    [Header("Item Data")]
    [SerializeField] private ItemData itemData;
    [SerializeField] private int amount = 1;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(ItemData data, int itemAmount)
    {
        if (data == null || itemAmount <= 0)
        {
            Debug.LogError("Invalid item drop data.");
            Destroy(gameObject);
            return;
        }

        itemData = data;
        amount = itemAmount;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        spriteRenderer.sprite = itemData.icon;
    }

    public ItemData GetItemData()
    {
        return itemData;
    }

    public int GetAmount()
    {
        return amount;
    }

    public void SetAmount(int newAmount)
    {
        amount = newAmount;
    }
}