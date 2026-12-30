using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingDetailsUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image outputIcon;
    [SerializeField] private TMP_Text outputNameText;
    [SerializeField] private TMP_Text ingredientListText;
    [SerializeField] private TMP_Text requiredStationText;
    [SerializeField] private Button craftButton;

    private CraftingController craftingController;
    private RecipeData displayedRecipe;
    private Action<RecipeData> onCraft;

    public void Initialize(CraftingController controller, Action<RecipeData> craftCallback)
    {
        craftingController = controller;
        onCraft = craftCallback;

        if (craftButton != null)
        {
            craftButton.onClick.RemoveAllListeners();
            craftButton.onClick.AddListener(OnCraftClicked);
        }

        ClearDetails();
    }

    public void DisplayRecipe(RecipeData recipe)
    {
        displayedRecipe = recipe;

        if (recipe == null || recipe.outputItem == null)
        {
            ClearDetails();
            return;
        }

        if (outputIcon != null)
        {
            outputIcon.sprite = recipe.outputItem.icon;
            outputIcon.enabled = recipe.outputItem.icon != null;
        }

        if (outputNameText != null)
            outputNameText.text = recipe.outputItem.itemName;

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (displayedRecipe == null || craftingController == null) return;

        UpdateIngredientList();
        UpdateRequiredStation();

        if (craftButton != null)
            craftButton.interactable = craftingController.CanCraft(displayedRecipe);
    }

    private void UpdateIngredientList()
    {
        if (ingredientListText == null) return;

        StringBuilder builder = new();
        Dictionary<ItemData, int> requiredItems = new();

        foreach (CraftingIngredient ingredient in displayedRecipe.ingredients)
        {
            if (ingredient == null || ingredient.itemData == null || ingredient.amount <= 0) continue;

            if (requiredItems.ContainsKey(ingredient.itemData))
                requiredItems[ingredient.itemData] += ingredient.amount;
            else
                requiredItems.Add(ingredient.itemData, ingredient.amount);
        }

        foreach (KeyValuePair<ItemData, int> ingredient in requiredItems)
        {
            int ownedAmount = craftingController.GetIngredientAmount(ingredient.Key);
            builder.AppendLine($"{ingredient.Key.itemName}: {ownedAmount}/{ingredient.Value}");
        }

        ingredientListText.text = builder.ToString().TrimEnd();
    }

    private void UpdateRequiredStation()
    {
        if (requiredStationText == null) return;

        bool hasRequiredStation = craftingController.HasRequiredStation(displayedRecipe);

        if (hasRequiredStation)
        {
            requiredStationText.text = "";
            requiredStationText.gameObject.SetActive(false);
            return;
        }

        string stationName = displayedRecipe.requiredStation.ToString();
        requiredStationText.text = $"{stationName} required";
        requiredStationText.gameObject.SetActive(true);
    }

    private void OnCraftClicked()
    {
        if (displayedRecipe == null) return;

        onCraft?.Invoke(displayedRecipe);
    }

    private void ClearDetails()
    {
        displayedRecipe = null;

        if (outputIcon != null)
        {
            outputIcon.sprite = null;
            outputIcon.enabled = false;
        }

        if (outputNameText != null)
            outputNameText.text = "";

        if (ingredientListText != null)
            ingredientListText.text = "";

        if (requiredStationText != null)
        {
            requiredStationText.text = "";
            requiredStationText.gameObject.SetActive(false);
        }

        if (craftButton != null)
            craftButton.interactable = false;
    }
}