using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

internal static class IndustrialYard
{
    const string Dir="Assets/Sprites/TileSet/TheBleedingCity/IndustrialDistrict/";
    [MenuItem("Tools/Bleeding City/Place industrial sample %#F9")]
    static void Place()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/GameScene.unity" || EditorApplication.isPlayingOrWillChangePlaymode)return;
        var grid=GameObject.Find("Grid").transform;
        const string label="Industrial District";
        if(grid.Find(label)){
            foreach(var r in grid.Find(label).GetComponentsInChildren<TilemapRenderer>()){
                Undo.RecordObject(r,"Correct isometric order");
                r.sortOrder=TilemapRenderer.SortOrder.TopRight;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            return;
        }
        var yard=new GameObject(label);
        yard.transform.SetParent(grid,false);
        var mat=grid.Find("Capital - Ground").GetComponent<TilemapRenderer>().sharedMaterial;
        Tilemap Layer(string name,int order){
            var go=new GameObject(name); go.transform.SetParent(yard.transform,false);
            var map=go.AddComponent<Tilemap>();
            var sr=go.AddComponent<TilemapRenderer>();
            sr.sortOrder=TilemapRenderer.SortOrder.TopRight;
            sr.sharedMaterial=mat; sr.sortingOrder=order;
            return map;
        }
        var ground=Layer("Factory floor",-3);
        var drains=Layer("Drainage and spills",-2);
        var bases=Layer("Platforms",-1);
        var pipes=Layer("Service lines",0);
        var machines=Layer("Plant and barriers",1);
        var walls=Layer("Factory shell",2);
        void Put(Tilemap map,int x,int y,string type,int variant){
            var tile=AssetDatabase.LoadAssetAtPath<Tile>(Dir+"Tiles/"+type+"_"+variant+".asset");
            if(!tile||!tile.sprite)throw new System.Exception("Missing industrial tile "+type+variant);
            map.SetTile(new Vector3Int(x-13,y-11,0),tile);
        }
        var random=new System.Random(893);
        for(int x=0;x<8;x++)for(int y=0;y<7;y++){
            string floor=x==0||x==7||y==0||y==6?"FactoryConcrete":y==3?"Grating":x<4?"Steel":"Tread";
            Put(ground,x,y,floor,random.Next(13));
            if(y==1)Put(drains,x,y,"Drain",10);
            if(y==3)Put(bases,x,y,"Walkway",10);
            if(y==6&&x>1&&x<7)Put(walls,x,y,"FactoryWall",x==6?12:10);
            if(x==7&&y>2&&y<6)Put(walls,x,y,"FactoryWall",5);
        }
        Put(walls,6,6,"FactoryWall",10);Put(walls,7,6,"FactoryWall",12);
        Put(walls,1,6,"Ruin",0);Put(walls,7,2,"Ruin",2);
        for(int x=1;x<7;x++){
            Put(pipes,x,5,"Pipe",x==1?6:x==6?12:x==4?14:10);
            Put(pipes,x,2,"Conduit",x==1?3:x==6?9:10);
        }
        foreach(int x in new[]{1,4,6})Put(pipes,x,4,"Pipe",1);
        for(int x=2;x<=5;x++){
            Put(bases,x,4,"Plinth",x==2?2:x==5?8:10);
            Put(machines,x,4,x==3?"Vent":"Engine",x*2+1);
        }
        for(int x=1;x<=3;x++)Put(machines,x,0,"Barrier",x==1?2:x==3?8:10);
        Put(machines,6,0,"Barrier",6);
        Put(pipes,0,3,"Duct",5);Put(pipes,0,4,"Duct",6);Put(pipes,0,2,"Duct",1);
        Put(drains,5,0,"Spill",6);Put(drains,6,2,"Spill",10);Put(drains,1,4,"Spill",3);
        Put(machines,2,2,"Vent",14);Put(machines,5,2,"Engine",0);
        foreach(var map in yard.GetComponentsInChildren<Tilemap>())map.CompressBounds();
        Undo.RegisterCreatedObjectUndo(yard,"Place Industrial District");
        EditorSceneManager.MarkSceneDirty(scene);
        if(SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.Frame(new Bounds(grid.TransformPoint(new Vector3(-1.5f,-8.5f,0)),new Vector3(49,27,1)),true);
    }
}
