using System.Collections.Generic;
using UnityEngine;

public class CraftingUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CraftingController craftingController;
    [SerializeField] private Inventory inventory;
    [SerializeField] private CraftingStationDetector stationDetector;
    [SerializeField] private Transform recipeContainer;
    [SerializeField] private CraftingRecipeUI recipePrefab;
    [SerializeField] private CraftingDetailsUI detailsUI;

    private readonly List<CraftingRecipeUI> recipeUIs = new();

    private RecipeData selectedRecipe;
    private RecipeData hoveredRecipe;

    private bool isInitialized;

    private void OnEnable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged += RefreshUI;

        if (stationDetector != null)
            stationDetector.OnStationChanged += HandleStationChanged;

        if (isInitialized)
            RefreshUI();
    }

    private void Start()
    {
        if (craftingController == null || inventory == null || recipeContainer == null || recipePrefab == null || detailsUI == null)
        {
            Debug.LogError("Crafting UI references are missing.");
            return;
        }

        detailsUI.Initialize(craftingController, TryCraftRecipe);

        BuildRecipeList();

        isInitialized = true;
        RefreshUI();
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshUI;

        if (stationDetector != null)
            stationDetector.OnStationChanged -= HandleStationChanged;
    }

    private void BuildRecipeList()
    {
        foreach (Transform child in recipeContainer)
            Destroy(child.gameObject);

        recipeUIs.Clear();

        foreach (RecipeData recipe in craftingController.Recipes)
        {
            if (recipe == null) continue;

            CraftingRecipeUI recipeUI = Instantiate(recipePrefab, recipeContainer);
            recipeUI.Initialize(recipe, HandleRecipeHover, HandleRecipeHoverExit, HandleRecipeSelect);

            recipeUIs.Add(recipeUI);
        }
    }

    private void HandleStationChanged(CraftingStationType stationType)
    {
        RefreshUI();
    }

    private void HandleRecipeHover(RecipeData recipe)
    {
        hoveredRecipe = recipe;
        detailsUI.DisplayRecipe(recipe);
    }

    private void HandleRecipeHoverExit(RecipeData recipe)
    {
        if (hoveredRecipe != recipe) return;

        hoveredRecipe = null;
        detailsUI.DisplayRecipe(selectedRecipe);
    }

    private void HandleRecipeSelect(RecipeData recipe)
    {
        selectedRecipe = recipe;
        detailsUI.DisplayRecipe(recipe);
    }

    private void TryCraftRecipe(RecipeData recipe)
    {
        if (recipe == null || !craftingController.Craft(recipe)) return;

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (!isInitialized || detailsUI == null) return;

        RecipeData currentRecipe = hoveredRecipe != null ? hoveredRecipe : selectedRecipe;

        detailsUI.DisplayRecipe(currentRecipe);
        detailsUI.RefreshUI();
    }
}