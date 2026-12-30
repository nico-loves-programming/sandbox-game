using UnityEngine;
using UnityEngine.UI;

public class CraftingMenuToggle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button craftingButton;
    [SerializeField] private GameObject craftingPanel;

    private void OnEnable()
    {
        if (craftingPanel != null)
            craftingPanel.SetActive(false);

        if (craftingButton != null)
            craftingButton.onClick.AddListener(ToggleCraftingMenu);
    }

    private void OnDisable()
    {
        if (craftingButton != null)
            craftingButton.onClick.RemoveListener(ToggleCraftingMenu);
    }

    private void ToggleCraftingMenu()
    {
        if (craftingPanel == null) return;

        craftingPanel.SetActive(!craftingPanel.activeSelf);
    }
}