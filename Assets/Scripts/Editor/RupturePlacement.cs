using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

internal static class RupturePlacement
{
    [MenuItem("Tools/Bleeding City/Place rupture zones %#F10")]
    static void Place()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/GameScene.unity" || EditorApplication.isPlayingOrWillChangePlaymode)return;
        var grid=GameObject.Find("Grid").transform;
        if(grid.Find("Rupture Zone"))return;
        var source=grid.Find("Capital - Ground").GetComponent<Tilemap>();
        var sr=source.GetComponent<TilemapRenderer>();
        var cache=new Dictionary<string,Tile>();
        var root=new GameObject("Rupture Zone");
        root.transform.SetParent(grid,false);
        Undo.RegisterCreatedObjectUndo(root,"Place rupture zones");
        Undo.RecordObject(sr,"Leave space below road markings");
        sr.sortingOrder=-8;
        Tilemap Layer(string name,int order){
            var obj=new GameObject(name);
            obj.transform.SetParent(root.transform,false);
            var map=obj.AddComponent<Tilemap>();
            var renderer=obj.AddComponent<TilemapRenderer>();
            renderer.sharedMaterial=sr.sharedMaterial;
            renderer.sortingOrder=order;
            renderer.sortOrder=TilemapRenderer.SortOrder.TopRight;
            return map;
        }
        var ground=Layer("Surface transitions",-7);
        var veins=Layer("Crimson faults",-3);
        var flora=Layer("Growth and residue",-3);
        var crystal=Layer("Rupture crystals",-2);
        void Paint(Tilemap map,Vector3Int cell,string name){
            if(!cache.TryGetValue(name,out var tile)){
                tile=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Sprites/TileSet/TheBleedingCity/RuptureZone/Tiles/"+name+".asset");
                if(!tile||!tile.sprite)throw new System.Exception("Missing tile "+name);
                cache[name]=tile;
            }
            map.SetTile(cell,tile);
        }
        // Vertex values are shared by all neighbouring tiles.
        var centers=new Vector3Int[]{
            new(4,-1,3), new(-6,0,2),new(-2,-5,2),new(-2,5,1),
            new(-9,6,3),new(10,11,4),new(7,-12,4),new(-15,-4,3),
            new(1,14,2),new(-5,-15,3),new(15,0,2),new(-16,1,1)};
        int Stage(int x,int y){
            int stage=0;
            foreach(var c in centers){
                float dx=x-c.x,dy=y-c.y;
                float r=Mathf.Sqrt(dx*dx+dy*dy);
                stage=Mathf.Max(stage,Mathf.Min(3,c.z-Mathf.FloorToInt(r*.79f)));
            }
            return stage;
        }
        bool Blocked(int x,int y)=>
            (x>=-13&&x<=-6&&y>=-11&&y<=-5)||
            (x>=-10&&x<-5&&y>=9&&y<12)||
            (x>=3&&x<9&&y>=5&&y<8)||
            (x>=6&&x<11&&y>=-7&&y<-4)||
            (x>=-1&&x<=0&&y>=-1&&y<=0);
        var stages=new[]{"Ordinary","Hairline","Blighted","Ruptured"};
        var faults=new HashSet<Vector3Int>();
        var rng=new System.Random(147);
        foreach(var cell in source.cellBounds.allPositionsWithin){
            int x=cell.x,y=cell.y;
            var baseTile=source.GetTile(cell);
            if(!baseTile||Blocked(x,y))continue;
            int[] corners={Stage(x,y+1),Stage(x+1,y+1),Stage(x+1,y),Stage(x,y)};
            int lo=Mathf.Min(corners),hi=Mathf.Max(corners);
            if(hi==0)continue;
            int mask=0;
            for(int i=0;i<4;i++)if(corners[i]>lo)mask|=1<<i;
            string n=baseTile.name;
            bool curb=n.StartsWith("Curb");
            string material=n.StartsWith("Concrete")||n.StartsWith("Slab")?"Concrete":
                n.StartsWith("Pavers")||curb?"Stone":"Asphalt";
            if(!curb||lo>=2)
                Paint(ground,cell,material+"_"+(lo==hi?stages[hi]+"_"+rng.Next(4):"Shift"+lo+"_"+mask));
            int roll=rng.Next(100);
            if(lo>=2&&roll<18&&y!=1)Paint(crystal,cell,"Prism_"+rng.Next(16));
            else if(roll<hi*10)Paint(flora,cell,(hi>=2?"Growth_":"Residue_")+rng.Next(16));
            if(hi>=2&&lo>=1&&(x+2*y)%5==0){
                faults.Add(cell);
                var next=cell+Vector3Int.right;
                if(source.HasTile(next)&&!Blocked(x+1,y))faults.Add(next);
            }
        }
        foreach(var cell in faults){
            int mask=0;
            var dirs=new[]{Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
            for(int i=0;i<4;i++)if(faults.Contains(cell+dirs[i]))mask|=1<<i;
            Paint(veins,cell,"Fault_"+mask);
        }
        foreach(var map in root.GetComponentsInChildren<Tilemap>())map.CompressBounds();
        EditorSceneManager.MarkSceneDirty(scene);
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.Frame(new Bounds(Vector3.zero,new Vector3(80,44,1)),true);
    }
}
