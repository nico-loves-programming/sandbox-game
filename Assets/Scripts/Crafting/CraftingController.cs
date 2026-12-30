using System.Collections.Generic;
using UnityEngine;

public class CraftingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private CraftingStationDetector stationDetector;

    [Header("Recipes")]
    [SerializeField] private List<RecipeData> recipes = new();

    public IReadOnlyList<RecipeData> Recipes => recipes;

    public bool CanCraft(RecipeData recipe)
    {
        if (inventory == null || recipe == null) return false;
        if (recipe.outputItem == null || recipe.outputAmount <= 0) return false;
        if (recipe.ingredients == null || recipe.ingredients.Count == 0) return false;
        if (!HasRequiredStation(recipe)) return false;

        Dictionary<ItemData, int> requiredItems = GetRequiredItems(recipe);

        if (requiredItems == null) return false;

        foreach (KeyValuePair<ItemData, int> ingredient in requiredItems)
        {
            if (inventory.GetItemAmount(ingredient.Key) < ingredient.Value)
                return false;
        }

        return inventory.CanAddItem(recipe.outputItem, recipe.outputAmount);
    }

    public bool Craft(RecipeData recipe)
    {
        if (!CanCraft(recipe)) return false;

        Dictionary<ItemData, int> requiredItems = GetRequiredItems(recipe);

        foreach (KeyValuePair<ItemData, int> ingredient in requiredItems)
        {
            bool removed = inventory.RemoveItem(ingredient.Key, ingredient.Value);

            if (!removed)
            {
                Debug.LogError("Failed to consume crafting ingredients.");
                return false;
            }
        }

        int remaining = inventory.AddItem(recipe.outputItem, recipe.outputAmount);

        if (remaining > 0)
        {
            Debug.LogError("Failed to add crafted item to inventory.");
            return false;
        }

        Debug.Log($"Successfully crafted {recipe.outputAmount}x {recipe.outputItem.name}.");

        return true;
    }

    public bool HasRequiredStation(RecipeData recipe)
    {
        if (recipe == null) return false;

        if (recipe.requiredStation == CraftingStationType.None)
            return true;

        if (stationDetector == null)
            return false;

        return stationDetector.CurrentStationType == recipe.requiredStation;
    }

    private Dictionary<ItemData, int> GetRequiredItems(RecipeData recipe)
    {
        Dictionary<ItemData, int> requiredItems = new();

        foreach (CraftingIngredient ingredient in recipe.ingredients)
        {
            if (ingredient == null || ingredient.itemData == null || ingredient.amount <= 0)
                return null;

            if (requiredItems.ContainsKey(ingredient.itemData))
                requiredItems[ingredient.itemData] += ingredient.amount;
            else
                requiredItems.Add(ingredient.itemData, ingredient.amount);
        }

        return requiredItems.Count > 0 ? requiredItems : null;
    }

    public int GetIngredientAmount(ItemData itemData)
    {
        if (inventory == null || itemData == null) return 0;

        return inventory.GetItemAmount(itemData);
    }
}