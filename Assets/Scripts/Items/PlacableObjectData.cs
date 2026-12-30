using UnityEngine;

[CreateAssetMenu(fileName = "NewPlaceableObject", menuName = "Items/Placeable Object")]
public class PlaceableObjectData : ScriptableObject
{
    [Header("World Prefab")]
    public GameObject prefab;
}