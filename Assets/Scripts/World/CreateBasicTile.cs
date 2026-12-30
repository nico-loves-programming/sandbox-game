using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class CreateBasicTile
{
    [MenuItem("Assets/Create/World/Basic Tile")]
    private static void CreateTile()
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();

        string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Tiles/NewTile.asset");

        AssetDatabase.CreateAsset(tile, path);
        AssetDatabase.SaveAssets();

        Selection.activeObject = tile;
    }
}