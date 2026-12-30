using UnityEngine;

public class CraftingStation : MonoBehaviour
{
    [Header("Station Settings")]
    [SerializeField] private CraftingStationType stationType;

    public CraftingStationType StationType => stationType;
}