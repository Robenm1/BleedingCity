using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using UnityEditor.SceneManagement;
using System.IO;

internal static class ReclaimedCity
{
    [MenuItem("Tools/Bleeding City/Reclaim streets %#F4")]
    static void Build(){
        if(Application.isPlaying)return;
        var grid=GameObject.Find("Grid").GetComponent<Grid>();
        var city=grid.transform.Find("The Capital");
        if(!city)return;
        if(!city.Find("Reclaimed streets")){
        var ground=grid.transform.Find("Capital - Ground").GetComponent<Tilemap>();
        var mat=ground.GetComponent<TilemapRenderer>().sharedMaterial;
        string dir="Assets/Sprites/TileSet/TheBleedingCity/Reclaimed/";
        Directory.CreateDirectory(dir+"Tiles");
        AssetDatabase.Refresh();
        var tiles=new Tile[17];
        for(int i=1;i<=16;i++){
            string path=dir+"Green"+i+".png";
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType=TextureImporterType.Sprite;
            imp.spriteImportMode=SpriteImportMode.Single;
            imp.spritePixelsPerUnit=32;
            imp.textureCompression=TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled=false;imp.filterMode=FilterMode.Point;
            var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);
            settings.spriteAlignment=9;settings.spritePivot=new Vector2(.5f,.14f);
            settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);imp.SaveAndReimport();
            var tile=ScriptableObject.CreateInstance<Tile>();
            tile.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            tile.colliderType=Tile.ColliderType.None;
            tiles[i]=tile;
            AssetDatabase.CreateAsset(tile,dir+"Tiles/Green"+i+".asset");
        }
        var root=new GameObject("Reclaimed streets");
        root.transform.SetParent(city,false);
        Undo.RegisterCreatedObjectUndo(root,"Reclaim streets");
        Tilemap Map(string name,int order){
            var o=new GameObject(name);o.transform.SetParent(root.transform,false);
            var map=o.AddComponent<Tilemap>();var sr=o.AddComponent<TilemapRenderer>();
            sr.sharedMaterial=mat;sr.sortingOrder=order;sr.sortOrder=TilemapRenderer.SortOrder.TopRight;
            return map;
        }
        var grass=Map("Grass and rainwater",-3);
        var trees=Map("Street trees and shrubs",0);
        var rng=new System.Random(389);
        foreach(var p in ground.cellBounds.allPositionsWithin){
            var b=ground.GetTile(p);if(!b)continue;
            int x=p.x,y=p.y;
            if(x>=-13&&x<=-6&&y>=-11&&y<=-5)continue;
            var pos=grid.GetCellCenterWorld(p);
            if(Physics2D.OverlapCircle(pos,1,1<<10)||pos.magnitude<5)continue;
            bool road=b.name.StartsWith("Asphalt")||b.name.StartsWith("Collapse");
            bool curb=b.name.StartsWith("Curb");
            float field=Mathf.PerlinNoise(x*.23f+89,y*.23f+33);
            if(!road&&(curb||field>.39f)||road&&rng.Next(10)==0)
                grass.SetTile(p,tiles[rng.Next(9,15)]);
            else if(rng.Next(18)==0)grass.SetTile(p,tiles[rng.Next(15,17)]);
            if(!road&&field>.41f&&rng.Next(4)==0)trees.SetTile(p,tiles[rng.Next(1,9)]);
        }
        foreach(var r in city.GetComponentsInChildren<SpriteRenderer>()){
            if(r.name=="Wound"||r.name=="Impact"||r.name=="Splinter"){
                Undo.RecordObject(r,"Balance daylight");
                var c=r.color;c.a*=r.name=="Impact"?.77f:.91f;r.color=c;
            }
            if(r.name=="Wreck"||r.name=="Lamp"){
                var p=grid.WorldToCell(r.transform.position);
                grass.SetTile(p,tiles[rng.Next(9,15)]);
            }
        }
        grass.CompressBounds();trees.CompressBounds();
        }
        foreach(var r in city.GetComponentsInChildren<SpriteRenderer>()){
            if(r.name!="Mist")continue;
            Undo.RecordObject(r,"Crimson ground mist");
            var c=r.color;
            if(c.a<.039f)c.a/=.32f;
            r.color=c;
        }
        var fog=city.Find("Citywide crimson mist");
        if(!fog)fog=GameObject.Find("Citywide crimson mist")?.transform;
        if(fog)foreach(var ps in fog.GetComponentsInChildren<ParticleSystem>()){
            Undo.RecordObject(ps,"Crimson mist");
            var main=ps.main;
            float alpha=ps.name=="Rupture"?.22f:ps.name=="Blast radius"?.19f:ps.name=="Inner districts"?.14f:.115f;
            main.startColor=new ParticleSystem.MinMaxGradient(new Color(.54f,.015f,.075f,alpha),new Color(.97f,.055f,.13f,alpha*.8f));
        }
        var crt=Camera.main.GetComponent<TVGlitchOverlay>();
        if(crt){Undo.RecordObject(crt,"Daylight");crt.effectStrength=.22f;}
        EditorSceneManager.MarkSceneDirty(grid.gameObject.scene);
        AssetDatabase.SaveAssets();
        var camera=Camera.main;
        var prev=camera.targetTexture;var active=RenderTexture.active;var pos0=camera.transform.position;
        var rt=RenderTexture.GetTemporary(960,540,24);
        var shot=new Texture2D(960,540,TextureFormat.RGB24,false);
        try{
            camera.targetTexture=rt;
            foreach(var pos in new[]{pos0,new Vector3(-47,6,-10)}){
                camera.transform.position=pos;camera.Render();RenderTexture.active=rt;
                shot.ReadPixels(new Rect(0,0,960,540),0,0);shot.Apply();
                File.WriteAllBytes("ArtSource/Reclaimed/"+(pos==pos0?"Center":"Street")+".png",shot.EncodeToPNG());
            }
        }finally{camera.transform.position=pos0;camera.targetTexture=prev;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(shot);}
    }
}
