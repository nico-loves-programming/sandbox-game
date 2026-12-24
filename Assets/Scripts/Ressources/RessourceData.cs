using UnityEngine;

[CreateAssetMenu(fileName = "NewResource", menuName = "Resources/Resource")]
public class ResourceData : ScriptableObject
{
    [Header("General")]
    public string resourceName;

    [Header("Requirements")]
    public ToolType requiredToolType;
    public int requiredToolPower = 1;

    [Header("Properties")]
    public int maxHealth = 5;
}