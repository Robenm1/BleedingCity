using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
internal static class OwlAssembly {
    const string Dir="Assets/Capital3D/Owl/";
    [MenuItem("Tools/Bleeding City/Assemble Owl prefab")]
    static void Build(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(Dir+"Owl.prefab"))return;
        var tex=(TextureImporter)AssetImporter.GetAtPath(Dir+"Owl.png");
        tex.textureType=TextureImporterType.Default;
        tex.filterMode=FilterMode.Point;tex.mipmapEnabled=false;
        tex.textureCompression=TextureImporterCompression.Uncompressed;tex.SaveAndReimport();
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Dir+"Owl.obj");
        var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"Owl.png"));
        mat.SetFloat("_Smoothness",.08f);
        AssetDatabase.CreateAsset(mat,Dir+"OwlPalette.mat");
        var o=(GameObject)PrefabUtility.InstantiatePrefab(model);
        try{
            foreach(var r in o.GetComponentsInChildren<MeshRenderer>())r.sharedMaterials=r.sharedMaterials.Select(m=>mat).ToArray();
            o.name="Owl";
            var meshes=o.GetComponentsInChildren<MeshFilter>();
            File.WriteAllText("Logs/OwlImport.txt",meshes.Length+" meshes, "+meshes.Sum(m=>m.sharedMesh.triangles.Length/3)+" triangles");
            PrefabUtility.SaveAsPrefabAsset(o,Dir+"Owl.prefab");
        }finally{Object.DestroyImmediate(o);}
    }
}

