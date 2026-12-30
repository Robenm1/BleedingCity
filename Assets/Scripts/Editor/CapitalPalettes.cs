using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

// Each Assets/Sprites/TileSet/TheBleedingCity/<set>/Tiles folder supplies its own isometric palette.
internal sealed class CapitalPalettes : AssetPostprocessor
{
    
    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] from, bool reload)
    {
        if (!reload && !imported.Concat(moved).Any(p => p.StartsWith("Assets/Sprites/TileSet/") && p.Contains("/Tiles/") && p.EndsWith(".asset"))) return;
        EditorApplication.delayCall -= CreateMissing;
        EditorApplication.delayCall += CreateMissing;
    }

    [MenuItem("Tools/Bleeding City/Create missing tile palettes")]
    static void CreateMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !AssetDatabase.IsValidFolder("Assets/Sprites/TileSet")) return;
        foreach (var folder in AssetDatabase.GetSubFolders("Assets/Sprites/TileSet").SelectMany(area => new[]{area}.Concat(AssetDatabase.GetSubFolders(area))))
        {
            var source = folder + "/Tiles";
            if (!AssetDatabase.IsValidFolder(source)) continue;
            string name = ObjectNames.NicifyVariableName(Path.GetFileName(folder));
            string path = folder + "/" + name + ".prefab";
            if (File.Exists(path)) continue; // Preserve edits to existing palettes.
            var tiles = AssetDatabase.FindAssets("t:TileBase", new[]{source})
                .Select(g => AssetDatabase.LoadAssetAtPath<Tile>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(t => t && t.sprite)
                .OrderBy(t => t.sprite.texture.name).ThenByDescending(t => t.sprite.rect.y)
                .ThenBy(t => t.sprite.rect.x).ThenBy(t => t.name).ToArray();
            if (tiles.Length == 0) continue;
            
            GridPaletteUtility.CreateNewPalette(folder, name, GridLayout.CellLayout.Isometric,
                GridPalette.CellSizing.Manual, new Vector3(2,1,0), GridLayout.CellSwizzle.XYZ);
            var contents = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var map = contents.GetComponentInChildren<Tilemap>();
                int stride = Mathf.Max(1, Mathf.CeilToInt(tiles.Max(t => t.sprite.rect.height/t.sprite.pixelsPerUnit)));
                for (int i=0; i<tiles.Length; ++i)
                {
                    // Advance along screen axes without overlapping tall sprites.
                    int col = i%16, row = i/16*stride;
                    map.SetTile(new Vector3Int(col-row,-col-row,0), tiles[i]);
                }
                map.CompressBounds();
                PrefabUtility.SaveAsPrefabAsset(contents,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(contents); }
            var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentInChildren<Tilemap>();
            if (saved.GetUsedTilesCount()!=tiles.Length || !AssetDatabase.LoadAllAssetsAtPath(path).OfType<GridPalette>().Any())
                Debug.LogError("Check saved tile palette " + path);
        }
    }
}

