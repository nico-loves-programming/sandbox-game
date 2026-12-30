using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftingRecipeUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    [SerializeField] private Image outputIcon;
    [SerializeField] private Button recipeButton;

    private RecipeData recipe;
    private Action<RecipeData> onHover;
    private Action<RecipeData> onHoverExit;
    private Action<RecipeData> onSelect;

    public void Initialize(RecipeData recipeData, Action<RecipeData> hoverCallback, Action<RecipeData> hoverExitCallback, Action<RecipeData> selectCallback)
    {
        recipe = recipeData;
        onHover = hoverCallback;
        onHoverExit = hoverExitCallback;
        onSelect = selectCallback;

        if (recipe == null) return;

        if (outputIcon != null)
        {
            outputIcon.sprite = recipe.outputItem != null ? recipe.outputItem.icon : null;
            outputIcon.enabled = recipe.outputItem != null && recipe.outputItem.icon != null;
        }

        if (recipeButton != null)
        {
            recipeButton.onClick.RemoveAllListeners();
            recipeButton.onClick.AddListener(() => onSelect?.Invoke(recipe));
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        onHover?.Invoke(recipe);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        onHoverExit?.Invoke(recipe);
    }
}