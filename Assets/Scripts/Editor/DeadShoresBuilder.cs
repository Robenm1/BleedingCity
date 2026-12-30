using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

internal static class DeadShoresBuilder
{
    [MenuItem("Tools/Bleeding City/Build Dead Shores")]
    static void Build(){try{Generate();}catch(System.Exception e){File.WriteAllText("Logs/DeadShores.txt",e.ToString());throw;}}
    static void Generate(){
        File.WriteAllText("Logs/DeadShores.txt","Started");
        if(Application.isPlaying)return;
        var grid=GameObject.Find("Grid").GetComponent<Grid>();
        var basis=grid.transform.Find("Capital - Ground").GetComponent<Tilemap>();
        if(!basis)return;
        var prior=grid.transform.Find("Dead Shores");
        if(prior)return;
        var fringe=System.Array.Find(grid.GetComponentsInChildren<Tilemap>(),t=>t.name=="Outer city pavement");
        var tiles=new Dictionary<string,Tile>();
        foreach(var path in Directory.GetFiles("Assets/Sprites/TileSet/DeadShores","*.asset",SearchOption.AllDirectories)){
            var t=AssetDatabase.LoadAssetAtPath<Tile>(path.Replace('\\','/'));
            if(t&&t.sprite)tiles[t.name]=t;
        }
        File.AppendAllText("Logs/DeadShores.txt"," tiles="+tiles.Count);if(tiles.Count<385)throw new System.Exception("Incomplete Dead Shores import: "+tiles.Count);
        var root=new GameObject("Dead Shores");
        root.transform.SetParent(grid.transform,false);
        Undo.RegisterCreatedObjectUndo(root,"Build Dead Shores");
        Tilemap Map(string label,int order){
            var obj=new GameObject(label);obj.transform.SetParent(root.transform,false);
            var map=obj.AddComponent<Tilemap>();
            var sr=obj.AddComponent<TilemapRenderer>();
            sr.sharedMaterial=basis.GetComponent<TilemapRenderer>().sharedMaterial;
            sr.sortingOrder=order;sr.sortOrder=TilemapRenderer.SortOrder.TopRight;
            return map;
        }
        var sea=Map("01  Red sea and tidal flats",-15);
        var finds=Map("02  Wrack line",-14);
        var land=Map("03  Breakwaters and cliffs",-13);
        var port=Map("04  Quays and fishing piers",-12);
        var props=Map("05  Saltworks and fishing village",-11);
        var beacon=Map("06  Abandoned lighthouse",-10);
        var high=Map("07  Cliff settlement",-10);
        high.transform.localPosition=Vector3.up;
        var rng=new System.Random(32419);
        int R(int max)=>rng.Next(max);
        Vector3Int P(int i,int j)=>new Vector3Int(i,j,0);
        void Put(Tilemap map,Vector3Int p,string id,int k){
            map.SetTile(p,tiles["DS_"+id+"_"+k.ToString("00")]);
        }
        float Sq(float x)=>x*x;
        float Shore(float x,float y){
            float line=45+3*Mathf.Sin(x*.23f)+2*Mathf.Sin(x*.54f)+
                12*Mathf.Exp(-Sq((x-23)/8))+7*Mathf.Exp(-Sq((x+28)/8))
                +4*(Mathf.PerlinNoise(x*.18f+53,y*.22f+30)-.5f);
            return Mathf.Min(y+line,39-Mathf.Abs(x)+2*Mathf.Sin(y*.42f)+Mathf.Clamp((y+33)*.35f,0,4));
        }
        var rock=new HashSet<Vector3Int>();
        var docks=new Dictionary<Vector3Int,string>();
        var pier=new HashSet<Vector3Int>();
        var dirs=new[]{Vector3Int.up,Vector3Int.right,Vector3Int.down,Vector3Int.left};
        int Edges(Vector3Int p,System.Func<Vector3Int,bool> test){
            int mask=0;for(int k=0;k<4;k++)if(test(p+dirs[k]))mask|=1<<k;
            return mask;
        }
        void Yard(int i,int j,int w,int h,string key){
            for(int a=0;a<w;a++)for(int b=0;b<h;b++)docks[P(i+a,j+b)]=key;
        }
        Yard(-56,-46,13,10,"Quay");
        Yard(-59,-46,4,8,"Iron");
        Yard(-54,-50,8,5,"Wharf");
        Yard(-65,-45,7,3,"Iron");
        Yard(-67,-46,4,5,"Wharf");
        Yard(-52,-60,3,11,"Wharf");
        Yard(-54,-61,7,3,"Wharf");
        Yard(-43,-31,6,6,"Wharf");
        Yard(-49,-31,6,2,"Wharf");
        Yard(-42,-39,2,9,"Wharf");
        for(int i=-75;i<=-66;i++)pier.Add(P(i,-44));
        for(int j=-68;j<=-61;j++)pier.Add(P(-50,j));
        for(int j=-47;j<=-39;j++)pier.Add(P(-41,j));
        for(int i=-135;i<=32;i++)for(int j=-135;j<=32;j++){
            var p=P(i,j);
            int x=i-j;float y=(i+j+1)*.5f;
            if(y> -9||y< -84||Mathf.Abs(x)>57||basis.HasTile(p)||fringe.HasTile(p))continue;
            
            float a=Shore(x,y+.5f),b=Shore(x+1,y),c=Shore(x,y-.5f),d=Shore(x-1,y);
            int Mask(float t)=>(a>t?1:0)|(b>t?2:0)|(c>t?4:0)|(d>t?8:0);
            float h=Shore(x,y);
            if(Mask(-4)==0)Put(sea,p,"Deep",R(6));
            else if(Mask(-4)!=15)Put(sea,p,"Depth",Mask(-4));
            else if(Mask(0)==0)Put(sea,p,"Shallow",R(6));
            else if(Mask(0)!=15)Put(sea,p,R(3)==0?"FoamB":"FoamA",Mask(0));
            else if(Mask(3)==0)Put(sea,p,"WetSand",R(4));
            else if(Mask(3)!=15)Put(sea,p,"Sand",Mask(3));
            else if(h>5 && Mathf.PerlinNoise(i*.15f+100,j*.15f+100)>.6f)Put(sea,p,"WetSand",R(4));
            else Put(sea,p,"DrySand",R(4));
            if(docks.ContainsKey(p)||pier.Contains(p))continue;
            float noise=Mathf.PerlinNoise(i*.28f+200,j*.28f+200);
            bool Cape(float cx,float cy,float rx,float ry)=>Sq((x-cx)/rx)+Sq((y-cy)/ry)<.58f+noise*.86f;
            if(Cape(23,-56,8,5)||Cape(32,-40,6,9)||Cape(13,-32,7,4)||
                Cape(-32,-42,6,9)||Cape(-20,-29,6,3)||Cape(7,-53,4,2)||
                Cape(36,-59,3,2)||Cape(-31,-58,4,2)||Cape(16,-63,3,1.5f)){
                rock.Add(p);continue;
            }
            if(h>.65f && R(h<5?5:12)==0)
                Put(finds,p,new[]{"Pebbles","Driftwood","Shells","Tidepool"}[R(4)],R(4));
            if(h>4 && (Mathf.Abs(x-3*Mathf.Sin(y*.31f))<1.6f||
                Mathf.Abs(y+35-2*Mathf.Sin(x*.25f))<1.2f && Mathf.Abs(x)<26 ||
                Mathf.Abs(x-20-3*Mathf.Sin(y*.39f))<1.5f && y< -35)){
                finds.SetTile(p,null);Put(land,p,"Platform",R(4));
            }
        }
        foreach(var p in rock){
            int m=Edges(p,q=>!rock.Contains(q));
            string kind=(p.x+p.y< -119)?"Collapse":(p.x-p.y<0?"Eroded":"Scarp");
            if(m==0 && R(6)==0){Put(land,p,"Scarp",0);Put(high,p,"Platform",4+R(8));}
            else if((m==8||m==4||m==12) && (p.x*7+p.y)%6==0)Put(land,p,"Cave",m==12?8+R(4):2*R(4)+(m==4?1:0));
            else Put(land,p,kind,m);
            if(m==0 && R(11)==0)Put(high,p,"Pebbles",R(4));
        }
        foreach(var kv in docks){
            int mask=Edges(kv.Key,q=>!docks.ContainsKey(q)&&!pier.Contains(q));
            Put(port,kv.Key,kv.Value,mask);
        }
        foreach(var p in pier){
            int m=Edges(p,q=>pier.Contains(q)||docks.ContainsKey(q));
            if(!docks.ContainsKey(p))Put(port,p,(p.x+p.y)%4==0?"BrokenPier":"Pier",m);
        }
        void Place(int i,int j,int v)=>Put(rock.Contains(P(i,j))?high:props,P(i,j),"Waterfront",v);
        for(int a=0;a<5;a++){
            Place(-54+a*2,-37,a%4);Place(-54+a*2,-39,(a+1)%4);
            Place(-38+a*2,-28,4+a%4);
        }
        foreach(var p in new[]{P(-57,-40),P(-57,-45),P(-65,-44),P(-49,-49),P(-53,-59),P(-42,-30)})Place(p.x,p.y,8+R(4));
        foreach(var p in new[]{P(-47,-43),P(-49,-43),P(-53,-45),P(-41,-27),P(-40,-31),P(-33,-39),P(-31,-41),P(-45,-65),P(-43,-64),P(-44,-62)})Place(p.x,p.y,4+R(4));
        foreach(var p in docks.Keys)if(!props.HasTile(p)&&R(8)==0)Put(props,p,"Cargo",R(12));
        foreach(var p in new[]{P(-52,-56),P(-50,-60),P(-65,-42),P(-42,-36)})Place(p.x,p.y,12+R(4));
        foreach(var p in rock){
            if(p.x==-49 && p.y<=-64 && p.y>=-67){
                Put(port,p,"Ascent",0);high.SetTile(p,null);
            }
            if(p.x==-47 && p.y<=-66 && p.y>=-71 && !high.HasTile(p))Put(high,p,"Cargo",R(7));
        }
        foreach(var p in new[]{P(-33,-40),P(-35,-42),P(-30,-41),P(-30,-43),P(-41,-26),P(-38,-26),P(-37,-28),P(-45,-39),P(-35,-33),P(-36,-32),P(-33,-31)})
            if(!props.HasTile(p)&&!rock.Contains(p))Put(props,p,"Cargo",R(12));
        beacon.transform.localPosition=Vector3.up;
        beacon.SetTile(P(-45,-68),tiles["DS_Lighthouse"]);
        foreach(var t in root.GetComponentsInChildren<Tilemap>())t.CompressBounds();
        EditorSceneManager.MarkSceneDirty(root.scene);
        EditorApplication.delayCall+=Preview;
    }
    [MenuItem("Tools/Bleeding City/Preview Dead Shores %#F2")]
    static void Preview(){
        var cam=Camera.main;if(!cam||Application.isPlaying)return;
        var old=cam.targetTexture;var active=RenderTexture.active;var pos=cam.transform.position;var size=cam.orthographicSize;
        var rt=RenderTexture.GetTemporary(1152,648,24);
        var img=new Texture2D(1152,648,TextureFormat.RGB24,false);
        try{
            cam.targetTexture=rt;
            void Shot(string label,float x,float y,float zoom){
                cam.transform.position=new Vector3(x*3,y*3,pos.z);cam.orthographicSize=zoom*3;
                cam.Render();RenderTexture.active=rt;
                img.ReadPixels(new Rect(0,0,1152,648),0,0);img.Apply();
                File.WriteAllBytes("ArtSource/DeadShores/"+label+".png",img.EncodeToPNG());
            }
            Shot("Crossing",-9,-23,6);Shot("District",0,-44,31);Shot("Port",-11,-49,7);Shot("Cape",23,-55,6);
        }finally{
            cam.targetTexture=old;cam.transform.position=pos;cam.orthographicSize=size;RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(img);
        }
    }
}


