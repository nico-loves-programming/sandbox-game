using UnityEngine;

public class ToolVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer toolSpriteRenderer;
    [SerializeField] private ToolController toolController;

    public void SetTool(ToolData tool)
    {
        if (tool == null)
        {
            toolSpriteRenderer.sprite = null;
            HideTool();
            return;
        }

        toolSpriteRenderer.sprite = tool.toolSprite;
        toolSpriteRenderer.flipX = tool.flipX;

        HideTool();
    }

    public void ShowTool()
    {
        toolSpriteRenderer.enabled = true;
    }

    public void HideTool()
    {
        toolSpriteRenderer.enabled = false;
    }

    public void OnSwingFinished()
    {
        HideTool();
        toolController.OnSwingFinished();
    }
}