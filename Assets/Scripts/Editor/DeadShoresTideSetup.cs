using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using System.IO;
using System.Linq;

internal static class DeadShoresTideSetup
{
    [MenuItem("Tools/Bleeding City/Apply and preview tide %#F1")]
    static void Apply(){
        if(Application.isPlaying)return;
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/GameScene.unity");
        bool opened=!scene.isLoaded;
        if(opened)scene=EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity",OpenSceneMode.Additive);
        try{RenderTide(scene);if(opened&&scene.isDirty)EditorSceneManager.SaveScene(scene);}
        finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
    }
    static void RenderTide(UnityEngine.SceneManagement.Scene scene){
        if(Application.isPlaying)return;
        var ground=GameObject.Find("Grid/Dead Shores/01  Red sea and tidal flats").GetComponent<TilemapRenderer>();
        var root=ground.transform.parent;
        Undo.RecordObject(ground,"Restore beach");
        ground.sharedMaterial=root.Find("02  Wrack line").GetComponent<TilemapRenderer>().sharedMaterial;
        EditorSceneManager.MarkSceneDirty(scene);
        var shader=Shader.Find("Bleeding City/Dead Shores Tide");
        string path="Assets/Sprites/TileSet/DeadShores/DeadShoresTide.mat";
        string log="Logs/Tide.txt";
        File.WriteAllText(log,string.Join("\n",ShaderUtil.GetShaderMessages(shader).Select(m=>m.message)));
        if(ShaderUtil.ShaderHasError(shader))return;
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){
            mat=new Material(shader);
            AssetDatabase.CreateAsset(mat,path);
        }
        var src=ground.GetComponent<Tilemap>();
        var child=root.Find("01b  Moving water");
        if(!child){
            child=new GameObject("01b  Moving water").transform;
            child.SetParent(root,false);
            child.gameObject.AddComponent<Tilemap>();
            child.gameObject.AddComponent<TilemapRenderer>();
            Undo.RegisterCreatedObjectUndo(child.gameObject,"Add surf");
        }
        var overlay=child.GetComponent<Tilemap>();
        var map=child.GetComponent<TilemapRenderer>();
        map.sortingOrder=ground.sortingOrder+1;
        map.sortOrder=ground.sortOrder;
        overlay.ClearAllTiles();
        var bounds=src.cellBounds;
        var tiles=src.GetTilesBlock(bounds);
        for(int i=0;i<tiles.Length;i++){
            if(!tiles[i])continue;
            string key=tiles[i].name;
            if(!(key.StartsWith("DS_Deep_")||key.StartsWith("DS_Shallow_")||key.StartsWith("DS_Depth_")||key.StartsWith("DS_Foam"))) tiles[i]=null;
        }
        overlay.SetTilesBlock(bounds,tiles);
        overlay.CompressBounds();
        File.AppendAllText(log,"Water cells "+tiles.Count(t=>t!=null)+" ");
        map.sharedMaterial=mat;
        EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
        AssetDatabase.SaveAssets();
        var cam=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Camera>()).First(c=>c.CompareTag("MainCamera"));
        var old=cam.targetTexture;var active=RenderTexture.active;var pos=cam.transform.position;var size=cam.orthographicSize;
        var rt=RenderTexture.GetTemporary(800,450,24);
        var img=new Texture2D(800,450,TextureFormat.RGB24,false);
        var preview=new Material(mat);
        bool asyncState=ShaderUtil.allowAsyncCompilation;
        try{
            ShaderUtil.allowAsyncCompilation=false;
            cam.targetTexture=rt;map.sharedMaterial=preview;
            cam.orthographicSize=12;
            for(int j=0;j<4;j++){
                cam.transform.position=j==3?new Vector3(0,-90,pos.z):j==2?new Vector3(-42,-153,pos.z):new Vector3(36,-137,pos.z);
                preview.SetFloat("_PreviewTime",j==0?.45f:2.55f);
                cam.Render();RenderTexture.active=rt;
                img.ReadPixels(new Rect(0,0,800,450),0,0);img.Apply();
                File.WriteAllBytes("ArtSource/DeadShores/Tide"+j+".png",img.EncodeToPNG());
            }
        }finally{
            map.sharedMaterial=mat;Object.DestroyImmediate(preview);ShaderUtil.allowAsyncCompilation=asyncState;
            cam.targetTexture=old;cam.transform.position=pos;cam.orthographicSize=size;RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(img);
        }
        File.AppendAllText(log,"Rendered "+string.Join("\n",ShaderUtil.GetShaderMessages(shader).Select(m=>m.message)));
    }
}
