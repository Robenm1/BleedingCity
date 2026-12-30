using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Motion=CapitalAtmosphere.Motion;

internal static class AftermathBuilder
{
    const string Dir="Assets/Sprites/TileSet/TheBleedingCity/Aftermath/";
    [MenuItem("Tools/Bleeding City/Install capital districts %#F7")]
    static void Build()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/GameScene.unity"||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var grid=GameObject.Find("Grid").GetComponent<Grid>();
        var basis=grid.transform.Find("Capital - Ground").GetComponent<Tilemap>();
        var previous=grid.transform.Find("The Capital");
        if(previous && previous.Find("09   Evacuation routes")){
            var wound=previous.Find("01   Ground Zero/Wound");
            Undo.RecordObject(wound,"Frame wound");
            wound.localScale=Vector3.one*.45f;
            EditorSceneManager.MarkSceneDirty(scene);
            Physics2D.SyncTransforms();
            var visited=new HashSet<Vector2Int>();
            var queue=new Queue<Vector2Int>();
            queue.Enqueue(Vector2Int.zero);
            while(queue.Count>0){
                var pos=queue.Dequeue();
                if(Mathf.Abs(pos.x)>86||Mathf.Abs(pos.y)>49||visited.Contains(pos))continue;
                if(Physics2D.OverlapCircle(pos,.6f,1<<10))continue;
                visited.Add(pos);
                queue.Enqueue(pos+Vector2Int.up);queue.Enqueue(pos+Vector2Int.down);
                queue.Enqueue(pos+Vector2Int.left);queue.Enqueue(pos+Vector2Int.right);
            }
            string report="Reachable samples "+visited.Count;
            foreach(var pos in new[]{new Vector2Int(-43,2),new Vector2Int(0,29),new Vector2Int(39,6),new Vector2Int(-4,-26),new Vector2Int(63,6),new Vector2Int(0,5)})
                report+="\\n"+pos+" "+visited.Contains(pos);
            File.WriteAllText("Logs/CapitalRoutes.txt",report);
            var camera=Camera.main;
            var target=RenderTexture.GetTemporary(1280,720,24);
            var active=RenderTexture.active;
            var initial=camera.targetTexture;
            var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try{
                camera.targetTexture=target;
                camera.Render();
                RenderTexture.active=target;
                tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
                File.WriteAllBytes("ArtSource/Aftermath/CapitalPreview.png",tex.EncodeToPNG());
            }finally{
                camera.targetTexture=initial;RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(tex);
            }
            return;
        }
        var art=new Dictionary<string,Sprite>();
        foreach(string file in Directory.GetFiles(Dir,"*.png")){
            var path=file.Replace('\\','/');
            var key=Path.GetFileNameWithoutExtension(path);
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType=TextureImporterType.Sprite;
            imp.spriteImportMode=SpriteImportMode.Single;
            imp.spritePixelsPerUnit=32;
            imp.textureCompression=TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled=false;
            imp.filterMode=FilterMode.Point;
            imp.alphaIsTransparency=true;
            var settings=new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteAlignment=(int)SpriteAlignment.Custom;
            settings.spritePivot=key switch{
                "Arcade"=>new Vector2(1f/3,0),"Bunker"=>new Vector2(64f/144,0),
                "Shell" or "Tenement"=>new Vector2(.375f,0),
                "Lamp"=>new Vector2(.28f,0),
                "Stacks" or "Standard" or "Wound"=>new Vector2(.5f,0),
                _=>new Vector2(.5f,.5f)};
            settings.spriteMeshType=SpriteMeshType.FullRect;
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
            art[key]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!art[key])throw new System.Exception(path);
        }
        if(previous)Undo.DestroyObjectImmediate(previous.gameObject);
        var root=new GameObject("The Capital");
        root.transform.SetParent(grid.transform,false);
        Undo.RegisterCreatedObjectUndo(root,"Place capital districts");
        var old=grid.transform.Find("Rupture Zone");
        if(old){Undo.RecordObject(old.gameObject,"Retire test patches");old.gameObject.SetActive(false);}
        var mat=basis.GetComponent<TilemapRenderer>().sharedMaterial;
        var rng=new System.Random(905);
        int R(int n)=>rng.Next(n);
        float U()=> (float)rng.NextDouble();
        Vector3 Cell(int x,int y)=>grid.CellToLocal(new Vector3Int(x,y,0));
        Transform Group(string name){
            var o=new GameObject(name);o.transform.SetParent(root.transform,false);return o.transform;
        }
        var heart=Group("01   Ground Zero");
        var home=Group("02   Evacuation quarter");
        var market=Group("03   Exchange and shopping streets");
        var mill=Group("04   Ironworks");
        var govt=Group("05   Ministry perimeter");
        var rail=Group("06   Last services");
        var highway=Group("07   Broken expressway");
        var haze=Group("08   Ash and crimson mist");
        SpriteRenderer Draw(Transform parent,string key,Vector3 pos,int order,float scale=1,float alpha=1){
            var go=new GameObject(key);
            go.transform.SetParent(parent,false);
            go.transform.localPosition=pos;
            go.transform.localScale=Vector3.one*scale;
            var s=go.AddComponent<SpriteRenderer>();s.sprite=art[key];s.sharedMaterial=mat;s.sortingOrder=order;
            s.color=new Color(1,1,1,alpha);return s;
        }
        void Animate(SpriteRenderer s,Motion m,float range,float period,float phase){
            var fx=s.gameObject.AddComponent<CapitalAtmosphere>();
            fx.motion=m;fx.range=range;fx.period=period;fx.phase=phase;
        }
        Tilemap Map(string name,int order){
            var go=Group(name).gameObject;
            var tm=go.AddComponent<Tilemap>();var r=go.AddComponent<TilemapRenderer>();
            r.sortOrder=TilemapRenderer.SortOrder.TopRight;r.sharedMaterial=mat;r.sortingOrder=order;
            return tm;
        }
        var tiles=new Dictionary<string,Tile>();
        void Put(Tilemap map,Vector3Int p,string n,string set="CapitalGround"){
            string path="Assets/Sprites/TileSet/TheBleedingCity/"+set+"/Tiles/"+n+".asset";
            if(!tiles.TryGetValue(path,out var tile)){
                tile=AssetDatabase.LoadAssetAtPath<Tile>(path);
                if(tile==null)throw new System.Exception(path);
                tiles[path]=tile;
            }
            map.SetTile(p,tile);
        }
        var fringe=Map("Outer city pavement",-9);
        var damage=Map("Fallout gradient",-7);
        var detail=Map("Burnt streets",-3);
        var obstructions=Map("Military cordon",-2);
        // Keep the existing map and continue its pavement under distant ruins.
        for(int x=-31;x<=31;x++)for(int y=-31;y<=31;y++){
            var p=new Vector3Int(x,y,0);
            if(basis.HasTile(p)||Mathf.Abs(x-y)>41||Mathf.Abs(x+y)>45)continue;
            Put(fringe,p,Mathf.Abs(x%12)<2||Mathf.Abs(y%10)<2?"Asphalt_"+R(5):"Concrete_"+R(7));
        }
        int Stage(int x,int y){
            float a=x-2,b=y-2;
            float radius=Mathf.Sqrt(a*a+b*b)+Mathf.Sin(a*.67f+b*.35f)*.9f+Mathf.Sin(b*.85f)*.58f;
            return radius<3.6f?3:radius<6.4f?2:radius<9.5f?1:0;
        }
        foreach(var c in basis.cellBounds.allPositionsWithin){
            int x=c.x,y=c.y;
            var original=basis.GetTile(c);
            if(!original||x>=-13&&x<=-6&&y>=-11&&y<=-5)continue;
            int[] corners={Stage(x,y+1),Stage(x+1,y+1),Stage(x+1,y),Stage(x,y)};
            int lo=Mathf.Min(corners),hi=Mathf.Max(corners),mask=0;
            for(int j=0;j<4;j++)if(corners[j]>lo)mask|=1<<j;
            string n=original.name;
            bool road=n.StartsWith("Asphalt")||n.StartsWith("Collapse");
            string type=road?"Asphalt":n.StartsWith("Concrete")||n.StartsWith("Slab")?"Concrete":"Stone";
            if(hi>0&&(!n.StartsWith("Curb")||lo>=2)){
                string[] level={"Ordinary","Hairline","Blighted","Ruptured"};
                Put(damage,c,type+"_"+(hi==lo?level[lo]+"_"+R(4):"Shift"+lo+"_"+mask),"RuptureZone");
            }
            if(x>=-1&&x<=0&&y>=-1&&y<=0)continue;
            if(hi>=2&&R(7)==0)Put(detail,c,(R(3)==0?"Prism_":"Growth_")+R(16),"RuptureZone");
            else if(R(17)==0)Put(detail,c,"Scatter_"+R(13));
        }
        void Solid(SpriteRenderer s,int w,int d){
            s.gameObject.layer=LayerMask.NameToLayer("wall");s.gameObject.tag="wall";
            var col=s.gameObject.AddComponent<PolygonCollider2D>();
            Vector2 a=new Vector2(w/32f,w/64f),b=new Vector2(-d/32f,d/64f);
            col.points=new[]{Vector2.zero,a,a+b,b};
        }
        void Building(Transform district,string key,int x,int y){
            var s=Draw(district,key,Cell(x,y),-1);
            Solid(s,key=="Arcade"?96:80,key=="Bunker"?64:48);
            if(key=="Shell")s.color=new Color(.91f,.86f,.91f);
            var origin=new Vector3Int(x,y,0);
            for(int i=0;i<3;i++)if(R(3)!=0)Put(detail,origin+new Vector3Int(i,-1,0),"Scatter_"+(5+R(8)));
        }
        Building(home,"Tenement",-15,5);Building(home,"Shell",-15,9);
        Building(home,"Tenement",-11,14);Building(home,"Tenement",-7,14);
        Building(home,"Shell",-18,13);Building(home,"Tenement",-21,5);
        Building(home,"Shell",-20,-3);Building(home,"Tenement",-18,-9);
        Building(market,"Arcade",5,9);Building(market,"Shell",10,8);
        Building(market,"Arcade",5,13);Building(market,"Shell",9,14);
        Building(market,"Shell",3,16);Building(market,"Arcade",10,4);
        Building(market,"Arcade",6,-11);Building(market,"Shell",10,-11);
        Building(market,"Arcade",-5,-9);
        Building(mill,"Shell",-17,-10);Building(mill,"Bunker",-16,-6);
        Building(mill,"Shell",-10,-16);Building(mill,"Bunker",-6,-17);
        Building(govt,"Bunker",13,-8);Building(govt,"Bunker",17,-8);
        Building(govt,"Shell",17,-4);Building(govt,"Bunker",16,4);
        Building(govt,"Shell",20,-11);
        foreach(var a in new[]{(-14,-8),(-12,-13),(-8,-15),(-17,-5)}){
            Draw(mill,"Stacks",Cell(a.Item1,a.Item2),0);
            for(int j=0;j<3;j++)Put(obstructions,new Vector3Int(a.Item1+j,a.Item2-1,0),"Engine_"+R(16),"IndustrialDistrict");
        }
        for(int i=0;i<10;i++){
            int x=11+i;
            if(i!=3&&i!=4)Put(obstructions,new Vector3Int(x,-10,0),"Barricade_"+R(8));
            if(i%3==0)Draw(govt,"Standard",Cell(x,-9),1);
            if(i!=5)Put(obstructions,new Vector3Int(11,-9+i,0),"Barrier_5","IndustrialDistrict");
        }
        for(int i=0;i<5;i++)if(i!=3)Draw(highway,"Viaduct",Cell(-23+i*4,-1),-1);
        var routes=Group("09   Evacuation routes");
        foreach(var p in new[]{(-20,2),(-13,2),(-7,2),(-3,-3),(3,-3),(8,2),(15,2),(19,2),(-5,7),(2,9),(-5,-6),(2,-9),(-5,-14),(2,15)}){
            var post=Draw(routes,"Lamp",Cell(p.Item1,p.Item2),0);
            post.flipX=p.Item2==-3;
        }
        foreach(var p in new[]{(-19,0),(-15,0),(-7,-2),(-10,1),(6,-2),(10,0),(19,0),(21,1),(-2,9),(0,14),(-1,-10),(-1,-14),(-2,-15),(-4,-13),(16,-9)}){
            var wreck=Draw(routes,"Wreck",Cell(p.Item1,p.Item2),0);
            wreck.flipX=p.Item2>3||p.Item2< -4;
            if(R(2)==0)wreck.color=new Color(.73f,.77f,.81f);
        }
        for(int i=0;i<5;i++)if(i!=2)Draw(govt,"Fence",Cell(12+i*2,-11),0);
        // Secondary skylines frame the long city approaches.
        foreach(var p in new[]{(-21,9),(-17,15),(-12,18),(-6,21),(-2,22),(3,21),(8,19),(13,14),(15,10),(19,7),(22,3),(22,-4),(14,-14),(9,-19),(6,-22),(-1,-21),(-6,-23),(-11,-20),(-17,-15),(-22,-11),(-25,-5),(-25,3)}){
            Building(p.Item1<0?home:market,R(3)==0?"Shell":p.Item1<0?"Tenement":"Arcade",p.Item1,p.Item2);
        }
        for(int i=-13;i<-5;i++)Put(detail,new Vector3Int(i,-1,0),"Scatter_"+(5+R(6)));

        void Subway(int x,int y){
            var center=Cell(x,y);
            Draw(rail,"Underpass",center,0);
            var tunnel=new GameObject("Underground cutaway");
            tunnel.transform.SetParent(rail,false);tunnel.transform.localPosition=center;
            var mask=tunnel.AddComponent<SpriteMask>();mask.sprite=art["TunnelMask"];
            mask.isCustomRangeActive=true;mask.frontSortingOrder=4;mask.backSortingOrder=1;
            for(int j=-1;j<=1;j++){
                var car=Draw(rail,"Carriage",center,3);
                car.maskInteraction=SpriteMaskInteraction.VisibleInsideMask;
                Animate(car,Motion.Train,0,24,j*3.18f);
            }
        }
        Subway(-4,3);Subway(14,1);
        var zero=new Vector3(0,1.95f,0);
        Draw(heart,"Impact",zero,1);
        Animate(Draw(heart,"Wound",zero+Vector3.down*.24f,4,.45f),Motion.Pulse,0,3.8f,0);
        for(int i=0;i<17;i++){
            float side=i%2==0?1:-1;
            var p=zero+new Vector3(side*(1+U()*1.8f),U()*2.6f-.25f,0);
            Animate(Draw(heart,"Splinter",p,5,.24f+U()*.77f),Motion.Suspended,.09f+U()*.22f,3+U()*5,U());
        }
        for(int i=0;i<32;i++){
            var p=zero+new Vector3(U()*6-3,U()*.9f-.6f,0);
            Animate(Draw(heart,"Cinder",p,6,.45f+U()*.73f),Motion.Cinder,1+U()*5,3+U()*4,U());
        }
        for(int i=0;i<60;i++){
            float a=U()*6.283185f,r=U()*U()*17;
            var p=zero+new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r*.54f,0);
            var mist=Draw(haze,"Mist",p,i%4==0?6:2,.8f+U()*1.8f,.04f+U()*.068f);
            mist.transform.localScale=Vector3.Scale(mist.transform.localScale,new Vector3(1,.62f,1));
            Animate(mist,Motion.Mist,3+U()*4,8+U()*13,U());
        }
        foreach(var map in root.GetComponentsInChildren<Tilemap>())map.CompressBounds();
        Physics2D.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(scene);
        File.WriteAllText("Logs/AftermathBuild.txt","Sprites "+root.GetComponentsInChildren<SpriteRenderer>().Length+
            " blocks "+root.GetComponentsInChildren<PolygonCollider2D>().Length+
            " spawn clear "+(Physics2D.OverlapCircle(new Vector2(-.15f,-.12f),.6f,1<<10)==null));
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.Frame(new Bounds(new Vector3(0,4,0),new Vector3(50,27,1)),true);
    }
}
