using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Crafting/Recipe")]
public class RecipeData : ScriptableObject
{
    [Header("Ingredients")]
    public List<CraftingIngredient> ingredients = new();

    [Header("Output")]
    public ItemData outputItem;
    public int outputAmount = 1;
}