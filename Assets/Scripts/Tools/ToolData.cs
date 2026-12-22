using UnityEngine;

public enum ToolType
{
    Axe,
    Pickaxe,
    Sword
}

[CreateAssetMenu(fileName = "NewTool", menuName = "Tools/Tool")]
public class ToolData : ScriptableObject
{
    [Header("General")]
    public string toolName;
    public ToolType toolType;

    [Header("Properties")]
    public int damage;
    public float useCooldown;
    public float range;
    public int power;

    [Header("Visual")]
    public Sprite toolSprite;
    public bool flipX;
}