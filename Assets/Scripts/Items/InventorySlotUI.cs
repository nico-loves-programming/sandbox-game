using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private GameObject selectionFrame;
    [SerializeField] private TMP_Text hotkeyText;

    public void UpdateSlot(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            itemIcon.enabled = false;
            quantityText.text = "0";
            return;
        }

        itemIcon.enabled = true;
        itemIcon.sprite = slot.itemData.icon;
        quantityText.text = slot.quantity.ToString();
    }

    public void SetSelected(bool selected)
    {
        if (selectionFrame != null)
        {
            selectionFrame.SetActive(selected);
        }
    }

    public void SetHotkey(string key)
    {
        if (hotkeyText == null) return;

        hotkeyText.text = key;
        hotkeyText.gameObject.SetActive(!string.IsNullOrEmpty(key));
    }
}