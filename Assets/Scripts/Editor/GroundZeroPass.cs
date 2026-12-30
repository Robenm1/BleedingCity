using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

internal static class GroundZeroPass
{
    [MenuItem("Tools/Bleeding City/Install horizontal rupture %#F6")]
    static void Build(){
        var grid=GameObject.Find("Grid");
        if(!grid||Application.isPlaying)return;
        var heart=grid.transform.Find("The Capital/01   Ground Zero");
        if(!heart)return;
        var existing=heart.Find("Blast radius");
        if(existing){
            foreach(Transform piece in existing){
                var sr=piece.GetComponent<SpriteRenderer>();
                if(sr.sortingOrder!=2)continue;
                Undo.RecordObject(sr,"Ground debris");
                sr.sortingOrder=-2;
                if(piece.name=="Spall"){
                    Undo.RecordObject(piece,"Scale debris");
                    piece.localScale*=.62f;
                }
            }
            EditorSceneManager.MarkSceneDirty(grid.scene);
            return;
        }
        var sprites=new Dictionary<string,Sprite>();
        foreach(var file in Directory.GetFiles("Assets/Sprites/TileSet/TheBleedingCity/Aftermath","*.png")){
            string k=Path.GetFileNameWithoutExtension(file);
            if(k!="Horizon"&&k!="Spall"&&!k.StartsWith("Fallen"))continue;
            string path=file.Replace('\\','/');
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType=TextureImporterType.Sprite;
            imp.spriteImportMode=SpriteImportMode.Single;
            imp.spritePixelsPerUnit=32;imp.mipmapEnabled=false;
            imp.textureCompression=TextureImporterCompression.Uncompressed;
            imp.filterMode=FilterMode.Point;imp.SaveAndReimport();
            sprites[k]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        var tear=heart.Find("Wound").GetComponent<SpriteRenderer>();
        var center=heart.Find("Impact").localPosition;
        Undo.RecordObject(tear,"Change tear");Undo.RecordObject(tear.transform,"Frame tear");
        tear.sprite=sprites["Horizon"];tear.transform.localPosition=center+Vector3.up*.45f;
        tear.transform.localScale=new Vector3(1.02f,1,1);
        var impact=heart.Find("Impact");Undo.RecordObject(impact,"Crater");
        impact.localScale=new Vector3(1.85f,1.25f,1);
        var root=new GameObject("Blast radius");root.transform.SetParent(heart,false);
        Undo.RegisterCreatedObjectUndo(root,"Blast damage");
        var rng=new System.Random(48);
        float U()=>(float)rng.NextDouble();
        foreach(Transform t in heart){
            if(t.name!="Splinter"&&t.name!="Cinder")continue;
            Undo.RecordObject(t,"Spread fragments");
            t.localPosition=center+new Vector3((U()-.5f)*14,(U()-.24f)*2,0);
        }
        var placed=new List<Vector3>();
        int bodies=0;
        for(int i=0;i<600&&placed.Count<164;i++){
            float a=U()*6.283185f,r=1.6f+U()*11;
            var pos=center+new Vector3(Mathf.Cos(a)*r*1.35f,Mathf.Sin(a)*r*.76f,0);
            if(pos.magnitude<1.12f||Mathf.Abs(pos.y-center.y)<.8f&&Mathf.Abs(pos.x)<7||Physics2D.OverlapCircle(heart.TransformPoint(pos),.9f,1<<10)||placed.Exists(v=>(v-pos).sqrMagnitude<.49f))continue;
            bool rubble=i%3==0;
            if(!rubble)bodies++;
            string key=rubble?"Spall":"Fallen"+rng.Next(1,9);
            var obj=new GameObject(key);obj.transform.SetParent(root.transform,false);
            obj.transform.localPosition=pos;
            obj.transform.localRotation=Quaternion.Euler(0,0,U()*360);
            obj.transform.localScale=Vector3.one*(rubble?.36f+U()*.4f:.78f+U()*.28f);
            var sr=obj.AddComponent<SpriteRenderer>();sr.sprite=sprites[key];sr.sharedMaterial=tear.sharedMaterial;sr.sortingOrder=-2;
            sr.flipX=U()<.5f;placed.Add(pos);
        }
        EditorSceneManager.MarkSceneDirty(grid.scene);
        File.WriteAllText("Logs/GroundZero.txt",bodies+" fallen, "+(placed.Count-bodies)+" rubble");
    }
}
