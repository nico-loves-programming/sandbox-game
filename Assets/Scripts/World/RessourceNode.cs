using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    [Header("Resource Data")]
    [SerializeField] private ResourceData resourceData;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damagedColor = new Color(0.35f, 0.35f, 0.35f);

    private int currentHealth;
    private Color originalColor;

    private void Awake()
    {
        if (resourceData == null)
        {
            Debug.LogError($"Missing ResourceData on {gameObject.name}");
            return;
        }

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError($"Missing SpriteRenderer on {gameObject.name}");
            return;
        }

        currentHealth = resourceData.maxHealth;
        originalColor = spriteRenderer.color;
    }

    public void TakeDamage(ToolData tool)
    {
        if (resourceData == null || tool == null) return;

        if (tool.toolType != resourceData.requiredToolType)
        {
            Debug.Log($"{tool.toolName} cannot damage {resourceData.resourceName}.");
            return;
        }

        if (tool.power < resourceData.requiredToolPower)
        {
            Debug.Log($"{tool.toolName} is not strong enough.");
            return;
        }

        if (tool.damage <= 0) return;

        currentHealth -= tool.damage;
        currentHealth = Mathf.Max(0, currentHealth);

        UpdateVisual();

        Debug.Log($"{resourceData.resourceName} took {tool.damage} damage. " + $"Remaining health: {currentHealth}");

        if (currentHealth <= 0) DestroyResource();
    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null) return;

        float damagePercentage = 1f - (float)currentHealth / resourceData.maxHealth;

        spriteRenderer.color = Color.Lerp(originalColor, damagedColor, damagePercentage);
    }

    private void DestroyResource()
    {
        Debug.Log($"{resourceData.resourceName} destroyed!");

        ItemDropSpawner.Spawn(resourceData.itemDropPrefab, resourceData.dropItem, resourceData.dropAmount, transform.position);

        Destroy(gameObject);
    }
}
