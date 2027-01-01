using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
internal static class OwlRefinement {
    const string Dir="Assets/Capital3D/Owl/";
    [MenuItem("Tools/Bleeding City/Update Owl paints")]
    static void Apply(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        foreach(string file in new[]{"Owl","OwlGlow"}){
            var tex=(TextureImporter)AssetImporter.GetAtPath(Dir+file+".png");
            tex.filterMode=FilterMode.Bilinear;
            tex.mipmapEnabled=false;
            tex.textureCompression=TextureImporterCompression.Uncompressed;
            tex.SaveAndReimport();
        }
        var mat=AssetDatabase.LoadAssetAtPath<Material>(Dir+"OwlPalette.mat");
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor",Color.white*1.65f);
        mat.SetTexture("_EmissionMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"OwlGlow.png"));
        mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
        mat.EnableKeyword("_EMISSION");
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssetIfDirty(mat);
        File.WriteAllText("Logs/OwlRefined.txt","");
        foreach(string name in new[]{"Owl","Owl_Cast"}){
            var importer=(ModelImporter)AssetImporter.GetAtPath(Dir+name+".obj");
            importer.importNormals=ModelImporterNormals.Calculate;
            importer.normalSmoothingAngle=0;
            importer.SaveAndReimport();
            string path=Dir+name+".prefab";
            if(!File.Exists(path)){
                var o=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Dir+name+".obj"));
                try{
                    foreach(var r in o.GetComponentsInChildren<MeshRenderer>())r.sharedMaterials=r.sharedMaterials.Select(m=>mat).ToArray();
                    PrefabUtility.SaveAsPrefabAsset(o,path);
                }finally{Object.DestroyImmediate(o);}
            }
            var go=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var meshes=go.GetComponentsInChildren<MeshFilter>();
            File.AppendAllText("Logs/OwlRefined.txt",name+" "+meshes.Length+" parts, "+meshes.Sum(m=>m.sharedMesh.triangles.Length/3)+" triangles. Painted: "+go.GetComponentsInChildren<MeshRenderer>().All(r=>r.sharedMaterial==mat)+" emission "+mat.IsKeywordEnabled("_EMISSION")+"\n");
        }
    }
}


