using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

internal static class SaltRoad
{
    [MenuItem("Tools/Bleeding City/Place Salt Road %#F3")]
    static void Paint(){
        if(Application.isPlaying)return;
        var grid=GameObject.Find("Grid").GetComponent<Grid>();
        var root=grid.transform.Find("Dead Shores");
        if(!root || root.Find("08  Salt Road"))return;
        var ground=grid.transform.Find("Capital - Ground").GetComponent<Tilemap>();
        var fringe=System.Array.Find(grid.GetComponentsInChildren<Tilemap>(),t=>t.name=="Outer city pavement");
        var coast=root.Find("01  Red sea and tidal flats").GetComponent<Tilemap>();
        var rocks=root.Find("03  Breakwaters and cliffs").GetComponent<Tilemap>();
        var tiles=new Tile[64];
        for(int i=0;i<64;i++){
            string key=new[]{"SaltConcrete","SaltRoad","SaltRuin","SaltGrass"}[i/16];
            tiles[i]=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Sprites/TileSet/DeadShores/SaltRoad/Tiles/DS_"+key+"_"+(i%16).ToString("00")+".asset");
            if(!tiles[i]||!tiles[i].sprite)throw new System.Exception("Missing "+key+i);
        }
        Tilemap Map(string label,int order){
            var obj=new GameObject(label);obj.transform.SetParent(root,false);
            var map=obj.AddComponent<Tilemap>();
            var sr=obj.AddComponent<TilemapRenderer>();
            sr.sharedMaterial=ground.GetComponent<TilemapRenderer>().sharedMaterial;
            sr.sortingOrder=order;sr.sortOrder=TilemapRenderer.SortOrder.TopRight;
            Undo.RegisterCreatedObjectUndo(obj,"Place Salt Road");
            return map;
        }
        var road=Map("08  Salt Road",-14);
        var grass=Map("09  Dune grass and rebar",-4);
        var verts=new HashSet<Vector3Int>();
        var corners=new[]{new Vector3Int(1,1,0),Vector3Int.right,Vector3Int.zero,Vector3Int.up};
        var sources=new List<Vector3Int>();
        foreach(var map in new[]{ground,fringe})foreach(var p in map.cellBounds.allPositionsWithin){
            if(!map.HasTile(p)||p.x+p.y> -12)continue;
            sources.Add(p);
            foreach(var q in corners)verts.Add(p+q);
        }
        var rng=new System.Random(147);
        foreach(var p in coast.cellBounds.allPositionsWithin){
            if(!coast.HasTile(p)||p.x+p.y< -66||Mathf.Abs(p.x-p.y)>42)continue;
            int best=9999;var near=p;
            foreach(var q in sources){
                int dist=(p-q).sqrMagnitude;
                if(dist<best){near=q;best=dist;}
            }
            if(best>65)continue;
            var baseTile=ground.GetTile(near)??fringe.GetTile(near);
            bool street=baseTile.name.StartsWith("Asphalt")||baseTile.name.StartsWith("Collapse");
            float field=Mathf.PerlinNoise(p.x*.24f+34,p.y*.24f+41);
            if(best<(street?14:3)+30*field*field)
                foreach(var q in corners)verts.Add(p+q);
        }
        foreach(var p in coast.cellBounds.allPositionsWithin){
            var t=coast.GetTile(p);
            if(!t||p.x+p.y< -70||Mathf.Abs(p.x-p.y)>42||rocks.HasTile(p))continue;
            if(!t.name.Contains("Sand")&&!t.name.Contains("Sediment"))continue;
            int m=0;for(int k=0;k<4;k++)if(verts.Contains(p+corners[k]))m|=1<<k;
            int best=999;var near=p;
            foreach(var q in sources){
                int dist=(p-q).sqrMagnitude;
                if(dist<best){near=q;best=dist;}
            }
            if(best>92)continue;
            var tile=ground.GetTile(near)??fringe.GetTile(near);
            bool street=tile.name.StartsWith("Asphalt")||tile.name.StartsWith("Collapse");
            if(m!=0)road.SetTile(p,tiles[m+(street?(best>6?32:16):0)]);
            if(rng.Next(m==15?9:m==0?6:2)==0)
                grass.SetTile(p,tiles[48+rng.Next(m==0?8:16)]);
        }
        road.CompressBounds();grass.CompressBounds();
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        EditorApplication.delayCall+=()=>EditorApplication.ExecuteMenuItem("Tools/Bleeding City/Preview Dead Shores");
    }
}
