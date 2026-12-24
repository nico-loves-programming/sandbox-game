using UnityEngine;

public class ToolAnimationEventRelay : MonoBehaviour
{
    [SerializeField] private ToolController toolController;

    public void OnToolHit()
    {
        toolController.OnToolHit();
    }
}