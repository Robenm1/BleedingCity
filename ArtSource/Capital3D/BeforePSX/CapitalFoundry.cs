using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;
using System.Linq;

internal static class CapitalFoundry
{
    const string Dir="Assets/Capital3D/", ScenePath="Assets/Scenes/Capital3D.unity";
    static System.Random dice;
    static float F(float a,float b)=>Mathf.Lerp(a,b,(float)dice.NextDouble());
    static int N(int n)=>dice.Next(n);
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static Material wall;
    static Dictionary<string,GameObject> kit=new Dictionary<string,GameObject>();
    static Dictionary<string,Transform> groups=new Dictionary<string,Transform>();
    static string[] colors=(
        "435159 56636A 38464D BDBAAA 8B958E A8ACA2 707D7B 61696A "+
        "202B35 354751 53616C 27333A C8BFA6 D9D5BD 908B7E 545351 "+
        "734E41 915B43 AB6B48 533E39 434B49 52645D 74857B 95A69A "+
        "344638 4C6145 687C50 86945C 9DA26B 57483E 393739 3C2B32 "+
        "541F30 8A2C39 B83742 F72643 FF5361 FFB1A0 251C2C 5A3948 "+
        "687782 859198 9BA296 B7BAB1 546459 374247 2A343B 171E27 "+
        "A79778 B5A37F D6C184 E6CA83 E8EAC9 7D3D34 684441 363A43 "+
        "383940 545B5F 697172 808780 505E69 636F79 737E85 8C9899").Split(' ');
    static void Atlas(){
        int size=512;
        var pixels=new Color32[size*size];
        var emission=new Color32[pixels.Length];
        for(int i=0;i<64;i++){
            ColorUtility.TryParseHtmlString("#"+colors[i],out var c);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++){
                int k=(i/8*64+y)*size+i%8*64+x;
                float field=Mathf.PerlinNoise(i*24+x*.122f,y*.114f);
                float tone=1+Mathf.Round((field-.5f)*6)*.035f;
                if(N(25)==0)tone+=F(-.18f,.12f);
                if(field<.24f)tone-=.14f;
                if(i==16||i==17||i==53||i==54){
                    if(y%9==0||(x+9*(y/9))%19==0)tone*=.71f;
                }
                if(i>=8&&i<=10)tone+=((x+y/2)%21<4?.13f:0);
                if((i==4||i==5||i==12||i==14||i==20||i==22)&&Mathf.PerlinNoise(i+x*.39f,y*.033f)<.24f)
                    tone*=.79f;
                Color ink=c*tone;ink.a=1;
                pixels[k]=ink;
                emission[k]=(i>=35&&i<=37||i==51||i==52)?c:Color.black;
            }
        }
        Texture2D Texture(string name,Color32[] data){
            string path=Dir+name+".png";
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
            tex.SetPixels32(data);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.mipmapEnabled=false;imp.filterMode=FilterMode.Point;
            imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        var paint=Texture("Weathered surfaces",pixels);var light=Texture("Lit windows and crimson",emission);
        wall=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Prefabs/3DPrefabs/Ward07/Painted steel.mat"));
        wall.name="Capital";wall.SetTextureScale("_BaseMap",Vector2.one);wall.SetTexture("_BaseMap",paint);wall.SetTexture("_EmissionMap",light);
        wall.SetColor("_EmissionColor",Color.white*1.3f);wall.EnableKeyword("_EMISSION");wall.SetFloat("_Smoothness",.09f);
        wall.enableInstancing=true;
        Save(wall,Dir+"Capital.mat");wall=AssetDatabase.LoadAssetAtPath<Material>(Dir+"Capital.mat");
    }
    static void Save(Object obj,string path){
        var old=AssetDatabase.LoadMainAssetAtPath(path);
        if(!old)AssetDatabase.CreateAsset(obj,path);
        else{EditorUtility.CopySerialized(obj,old);EditorUtility.SetDirty(old);Object.DestroyImmediate(obj);}
    }
    static List<Vector3> vs=new List<Vector3>();
    static List<Vector2> uv=new List<Vector2>();
    static List<int> ids=new List<int>();
    static void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int mat){
        int n=vs.Count;
        vs.Add(a);vs.Add(b);vs.Add(c);vs.Add(d);
        float w=Mathf.Clamp((d-a).magnitude*13,5,61),h=Mathf.Clamp((b-a).magnitude*13,5,61);
        float u=mat%8*64+F(1,63-w),v=mat/8*64+F(1,63-h);
        uv.Add(new Vector2(u,v)/512);uv.Add(new Vector2(u,v+h)/512);
        uv.Add(new Vector2(u+w,v+h)/512);uv.Add(new Vector2(u+w,v)/512);
        ids.Add(n);ids.Add(n+1);ids.Add(n+2);ids.Add(n);ids.Add(n+2);ids.Add(n+3);
    }
    static void Box(float x,float y,float z,float w,float h,float d,int mat,float yaw=0,float roll=0,float pitch=0){
        var rot=Quaternion.Euler(pitch,yaw,roll);
        var p=V(x,y,z);var a=rot*V(w*.5f,0,0);var b=rot*V(0,h*.5f,0);var c=rot*V(0,0,d*.5f);
        Face(p-a-b-c,p-a+b-c,p+a+b-c,p+a-b-c,mat);
        Face(p+a-b+c,p+a+b+c,p-a+b+c,p-a-b+c,mat);
        Face(p-a+b-c,p-a+b+c,p+a+b+c,p+a+b-c,mat);
        Face(p-a-b+c,p-a-b-c,p+a-b-c,p+a-b+c,mat);
        Face(p+a-b-c,p+a+b-c,p+a+b+c,p+a-b+c,mat);
        Face(p-a-b+c,p-a+b+c,p-a+b-c,p-a-b-c,mat);
    }
    static void Drum(float x,float y,float z,float r,float h,int m,int count=10,float taper=1){
        Vector3 p=V(x,y,z),q=p+Vector3.up*h;
        for(int i=0;i<count;i++){
            Vector3 a=Quaternion.Euler(0,360f*i/count,0)*Vector3.forward*r,b=Quaternion.Euler(0,360f*(i+1)/count,0)*Vector3.forward*r;
            Face(p+b,q+b*taper,q+a*taper,p+a,m);
            Face(q,q+a*taper,q+b*taper,q,m);
        }
    }
    static void Beam(Vector3 a,Vector3 b,float w,int m){
        var mid=(a+b)*.5f;var v=b-a;var e=Quaternion.FromToRotation(Vector3.up,v).eulerAngles;
        Box(mid.x,mid.y,mid.z,w,v.magnitude,w,m,e.y,e.z,e.x);
    }
    static void Finish(string name,float width=0,float height=0,float depth=0){
        var mesh=new Mesh{name=name,indexFormat=vs.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16};
        mesh.SetVertices(vs);mesh.SetUVs(0,uv);mesh.SetTriangles(ids,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        vs.Clear();ids.Clear();uv.Clear();
        var path=Dir+"Models/"+name;
        Save(mesh,path+".asset");
        var o=new GameObject(name);o.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(path+".asset");
        o.AddComponent<MeshRenderer>().sharedMaterial=wall;
        if(width>0){
            var box=o.AddComponent<BoxCollider>();box.size=V(width,height,depth);box.center=V(0,height/2,0);
        }
        kit[name]=PrefabUtility.SaveAsPrefabAsset(o,path+".prefab");Object.DestroyImmediate(o);
    }
    static Transform Place(string id,string group,float x,float z,float yaw=0,float y=0,float scale=1){
        if(!groups.TryGetValue(group,out var root)){
            root=new GameObject(group).transform;groups[group]=root;
        }
        var t=((GameObject)PrefabUtility.InstantiatePrefab(kit[id])).transform;t.SetParent(root,false);
        t.localPosition=V(x,y,z);t.localRotation=Quaternion.Euler(0,yaw,0);t.localScale=Vector3.one*scale;return t;
    }

    static void Turn(int from,int degrees){
        var rot=Quaternion.Euler(0,degrees,0);
        for(int i=from;i<vs.Count;i++)vs[i]=rot*vs[i];
    }
    static void Ivy(float x,float y,float z,float width,float length){
        for(int i=0;i<width*5;i++){
            float u=x+i*.2f-width/2,drop=F(.18f,length);
            Box(u,y-drop*.5f,z,.18f,drop,.12f,24+N(3));
            for(float b=0;b<drop;b+=.34f)
                Box(u+F(-.09f,.09f),y-b,z-.1f,.26f,.23f,.22f,25+N(3),F(-25,25),F(-38,38));
        }
    }
    static void House(string name,int floors,int plaster,int type){
        bool wreck=type==1,shop=type==2,gov=type==3,works=type==4;
        float high=floors*3;
        Box(0,.27f,0,6.85f,.54f,6.85f,7);
        Box(0,high*.5f,0,6.45f,high,6.45f,plaster);
        Box(0,high+.09f,0,6.7f,.18f,6.7f,45);
        for(int side=0;side<4;side++){
            int start=vs.Count;
            for(int i=0;i<floors;i++){
                float h=i*3;
                Box(0,h+.25f,-3.3f,6.8f,.21f,.31f,i==0?6:14);
                Box(-3.17f,h+1.6f,-3.25f,.37f,2.85f,.28f,gov?13:14);
                for(int j=-1;j<2;j++){
                    float x=j*2.03f;
                    bool door=i==0&&j==0;
                    bool smashed=wreck||N(6)==0;
                    float wh=door?2.45f:1.55f;
                    float cy=h+(door?1.24f:1.63f);
                    float ww=works?1.77f:1.25f;
                    Box(x,cy,-3.25f,ww+.2f,wh+.19f,.17f,gov?13:6);
                    Box(x,cy,-3.355f,ww,wh,.06f,door?45:smashed?47:N(27)==0?51:8+N(3));
                    Box(x,cy+wh/2+.1f,-3.42f,ww+.36f,.15f,.31f,12);
                    Box(x,cy-wh/2,-3.43f,ww+.3f,.14f,.38f,14);
                    if(door){
                        Box(x,cy+.81f,-3.406f,ww-.15f,.33f,.06f,8);
                        Box(x,.12f,-3.62f,1.92f,.24f,.62f,4);
                        Box(x+.35f,1.15f,-3.42f,.06f,.31f,.06f,49);
                    }else if(!smashed){
                        Box(x,cy,-3.42f,.055f,wh,.06f,45);
                        Box(x,cy+.31f,-3.42f,ww,.056f,.06f,45);
                    }else{
                        Box(x+.21f,cy+.46f,-3.425f,.075f,.69f,.07f,7,0,13);
                        if(N(3)==0)Box(x,cy,-3.5f,ww+.33f,.24f,.07f,29,0,F(-28,29));
                    }
                    if(gov)Box(x-.91f,h+1.55f,-3.56f,.31f,3.05f,.52f,12);
                    if(i==1&&j==-1&&!gov&&!works){
                        Box(x,h+.62f,-3.7f,1.99f,.16f,1.05f,7);
                        Box(x,h+1.51f,-4.18f,2,.07f,.07f,11);
                        for(int k=0;k<7;k++)Box(x-.95f+k*.31f,h+1.07f,-4.18f,.04f,.88f,.05f,11);
                    }
                }
                if(wreck)for(int j=0;j<10;j++)Box(F(-3,3),h+F(.4f,2.9f),-3.245f,F(.21f,.6f),F(.17f,.52f),.055f,16+N(2));
            }
            if(shop){
                for(int j=0;j<15;j++){
                    int m=j%2==0?53:48;
                    Box(-2.8f+j*.4f,2.64f,-3.9f,.4f,.12f,1.25f,m,0,0,-13);
                    Box(-2.8f+j*.4f,2.38f,-4.51f,.4f,.25f,.08f,m);
                }
            }
            if(gov){
                Box(0,high-.12f,-3.5f,7.2f,.47f,.63f,12);
                Box(2.07f,high-1.6f,-3.61f,1.04f,3.2f,.12f,53);
                Box(2.07f,high-1.27f,-3.7f,.41f,.41f,.05f,50,0,45);
            }
            Box(0,high+.21f,-3.38f,6.9f,.34f,.32f,plaster);
            Box(0,high+.44f,-3.42f,7,.13f,.46f,12);
            Box(2.92f,high/2,-3.54f,.115f,high,.13f,19);
            if(!gov&&N(4)>0)Ivy(F(-2,2),high+.5f,-3.68f,F(.85f,2.25f),F(2,high));
            Turn(start,side*90);
        }
        if(wreck){
            for(int j=0;j<19;j++){
                float h=F(.25f,1.8f);
                Box(-3+j*.33f,high+h/2,2.95f,.35f,h,.39f,16+N(2));
                Box(F(-2.8f,2.8f),high+.35f,F(-2.7f,2.7f),F(.45f,1.65f),F(.24f,.8f),.72f,6+N(2),N(180),F(-24,24));
            }
            for(int j=0;j<4;j++)Box(2.8f,high+1.2f,j*.28f,.05f,2.4f,.055f,19,0,F(-13,8));
        }else{
            Box(-1.5f,high+.65f,1.4f,1.65f,1.2f,1.35f,6);
            for(int i=0;i<6;i++)Box(-1.5f,high+.36f+i*.12f,.7f,1.45f,.069f,.1f,11);
            Box(1.7f,high+.77f,-1,1.2f,1.6f,.87f,17);
            Box(1.7f,high+1.6f,-1,1.44f,.14f,1.05f,4);
            Box(0,high+.22f,0,4,.09f,.15f,7);
        }
        Finish(name,6.9f,high,6.9f);
    }
    static void StreetKit(){
        for(int i=0;i<3;i++){
            for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++)
                Box(a*2,-.12f,b*2,2,.24f,2,0);
            for(int j=0;j<14;j++){
                float x=F(-2.6f,2.6f),z=F(-2.6f,2.6f);
                Box(x,.004f,z,F(.04f,.34f),.005f,.06f,N(2)==0?1:2,90*N(2));
            }
            if(i==1)for(int j=-1;j<=1;j++)Box(0,.016f,j*2,.087f,.015f,1.33f,3);
            if(i==2)for(int j=-3;j<=3;j++)Box(j*.84f,.018f,0,.4f,.02f,2.35f,3);
            Finish("Road"+i);
        }
        for(int i=0;i<9;i++)for(int j=0;j<9;j++)
            Box(i*2-8,.045f,j*2-8,1.985f,.1f,1.985f,N(4)==0?4:5);
        for(int k=0;k<4;k++){
            int from=vs.Count;
            for(int j=0;j<12;j++)Box(-8.25f+j*1.5f,.088f,-8.92f,1.47f,.19f,.19f,14);
            Turn(from,k*90);
        }
        Finish("Pavement");
        Box(0,.006f,0,.9f,.018f,.9f,11);
        for(int i=-3;i<=3;i++)Box(i*.119f,.023f,0,.057f,.02f,.82f,7);
        Finish("Drain");
        for(int i=-1;i<=1;i+=2){
            Box(.8f*i,.016f,0,.24f,.029f,6,19);
            Box(.8f*i,.035f,0,.087f,.02f,6,41);
        }
        for(int i=-4;i<=4;i++)Box(0,.012f,i*.67f,2.1f,.016f,.17f,29);
        Finish("Tram tracks");
        Drum(0,0,0,.12f,4.6f,11,8,.65f);Drum(0,0,0,.19f,.62f,45);
        Beam(V(0,4.54f,0),V(.5f,5.08f,0),.14f,11);
        Box(1,5.08f,0,1.12f,.12f,.14f,11);Box(1.61f,5,0,.8f,.21f,.34f,45);
        Box(1.61f,4.88f,0,.71f,.065f,.29f,52);
        Finish("Streetlight",.33f,4,.33f);
        for(int i=0;i<3;i++){
            int m=new[]{22,53,40}[i];
            Box(0,.52f,0,1.82f,.62f,3.99f,m);
            Box(0,.96f,-.21f,1.58f,.61f,2.29f,8);
            Box(0,1.29f,-.21f,1.65f,.14f,2.36f,m);
            for(int a=-1;a<=1;a+=2){
                for(int b=-1;b<=1;b+=2){
                    Box(a*.82f,.36f,b*1.28f,.3f,.66f,.69f,47);
                    Box(a*.98f,.36f,b*1.28f,.053f,.33f,.33f,7,0,22);
                    Box(a*.79f,1,b*1.09f-.21f,.095f,.61f,.1f,m);
                }
                Box(a*.8f,1,-.28f,.09f,.61f,.11f,m);
                Box(a*.65f,.65f,-2,.34f,.18f,.07f,33);
                Box(a*.63f,.65f,2,.43f,.16f,.06f,12);
                for(int j=0;j<5;j++)Box(.913f*a,F(.33f,.74f),F(-1.85f,1.85f),.026f,.098f,F(.12f,.4f),16);
            }
            Box(0,.3f,-2,1.8f,.14f,.13f,7);Box(0,.56f,2,.69f,.23f,.05f,2);
            Finish("Wreck"+i,1.87f,1.25f,4);
        }
    }

    static void DetailKit(){
        for(int v=0;v<3;v++){
            Drum(0,0,0,.26f,3.8f,29,7,.51f);
            for(int j=0;j<8;j++){
                float a=j*2.39f;var end=V(Mathf.Sin(a)*F(1,2),F(2.6f,4.7f),Mathf.Cos(a)*F(1,2));
                Beam(V(0,F(1.3f,2.4f),0),end,.16f,29);
                Beam(end,end+V(.34f,1,.25f),.084f,29);
                if(v==2)continue;
                Drum(end.x,end.y-.37f,end.z,F(.89f,1.42f),1.43f,24+N(3),7,.67f);
                Drum(end.x,end.y+1,end.z,.77f,.54f,26+N(2),7,.49f);
            }
            Finish("Tree"+v,.55f,3,.55f);
            for(int j=0;j<25;j++){
                float x=F(-1,1),z=F(-.72f,.72f),h=F(.13f,.61f);
                Box(x,h*.49f,z,.084f,h,.12f,25+N(4),N(180),F(-32,32));
                if(j%4==0)Box(x,.12f,z,.45f,.34f,.45f,24+N(3),N(180),F(-12,12));
            }
            Finish("Grass"+v);
            for(int j=0;j<14;j++)Box(F(-1.3f,1.3f),.12f,F(-.85f,.85f),F(.17f,.69f),F(.09f,.48f),F(.21f,.54f),new[]{6,7,14,16,19}[N(5)],N(180),F(-21,21));
            Finish("Rubble"+v);
        }
        Box(0,.35f,0,3,.7f,.63f,6);
        for(int j=-3;j<=3;j++)Box(j*.4f,.42f,-.33f,.21f,.56f,.038f,j%2==0?48:19,0,-18);
        Finish("Barrier",3,.7f,.65f);
        Box(0,.42f,0,1.08f,.84f,.92f,29);
        for(int j=-1;j<=1;j++){
            Box(j*.4f,.47f,-.48f,.1f,.86f,.08f,48);
            Box(0,.88f,j*.34f,1.17f,.12f,.09f,48);
        }
        Finish("Freight",1.14f,.95f,1);
        for(int i=0;i<3;i++){
            int m=new[]{44,40,30}[i];
            Box(0,.16f,0,.54f,.29f,.87f,m,N(8));
            Box(0,.2f,.59f,.34f,.33f,.34f,29);
            for(int k=-1;k<=1;k+=2){
                Box(.2f*k,.12f,-.79f,.21f,.22f,.9f,45,k*9);
                Box(.26f*k,.1f,-1.23f,.23f,.23f,.29f,47);
                Box(.4f*k,.15f,.05f,.17f,.18f,.67f,m,k*(i==k?62:21));
            }
            Box(.17f,.026f,.27f,.92f,.031f,.65f,31,32);
            Finish("Fallen"+i);
        }
        for(int i=0;i<6;i++)Drum(0,i*1.6f,0,1.18f-i*.088f,1.61f,i%2==0?17:14,12,.92f);
        Drum(0,9.58f,0,.84f,.25f,11);
        Finish("Smokestack",2.3f,10,2.3f);
        Drum(0,0,0,1.72f,4,22,12);
        for(int j=0;j<4;j++)Drum(0,j*1.27f,0,1.78f,.11f,19,12);
        Drum(0,4,0,1.72f,.53f,6,12,.28f);
        Box(0,4.7f,0,.54f,.48f,.51f,11);
        Finish("Tank",3.4f,4,3.4f);
        Box(0,1.42f,0,2.65f,2.31f,8.5f,21);
        Box(0,2.64f,0,2.78f,.26f,8.64f,7);
        Box(0,2.91f,-1.5f,1.29f,.33f,3.41f,45);
        for(int k=-1;k<=1;k+=2){
            for(int j=0;j<7;j++){
                Box(k*1.34f,1.83f,j*1.16f-3.5f,.07f,.93f,.99f,N(3)==0?47:9);
                Box(k*1.38f,1.17f,j*1.16f-3.5f,.043f,.13f,1.16f,49);
            }
            Box(0,1.86f,k*4.27f,2.31f,1,.06f,8);
            Box(0,.51f,k*4.3f,2.8f,.3f,.21f,11);
            Box(k*.85f,.85f,-4.29f,.34f,.21f,.09f,50);
            for(int j=-1;j<=1;j+=2)Box(k, .32f,j*2.84f,.51f,.52f,1.5f,47);
        }
        Finish("Last tram",2.85f,3,8.61f);
        Box(0,1.56f,0,1.42f,3.12f,1.44f,6);
        Box(0,3,0,4.9f,.61f,2.2f,14);Box(0,3.64f,0,5.4f,.7f,5.9f,7);
        for(int j=-1;j<=1;j+=2)Box(j*2.54f,4.23f,0,.28f,.61f,5.9f,4);
        for(int j=0;j<7;j++)Box(F(-2,2),3.7f,3.27f,.053f,.058f,F(.93f,1.91f),19,0,0,F(-13,10));
        Finish("Overpass",1.5f,3,1.5f);
        for(int i=0;i<7;i++){
            float x=F(-.83f,.83f),z=F(-.71f,.71f),h=F(.6f,2.8f);
            Drum(x,0,z,.37f,h,32+N(3),5,.03f);
            Beam(V(x,.12f,z-.32f),V(x,h,z),.052f,35);
        }
        Finish("Bloodglass",1.58f,1.6f,1.44f);
        for(int i=0;i<48;i++){
            float x=i*.75f-18, z=.57f*Mathf.Sin(x*1.5f)+.6f*Mathf.Sin(x*.6f);
            float w=4.4f*(1-Mathf.Abs(x)/19);
            Box(x,.076f,z,1.05f,.076f,w+F(0,1.38f),38,F(-16,16));
            Box(x,.129f,z,.87f,.035f,w*.52f+.22f,32,F(-14,14));
            Box(x,.171f,z,.94f,.03f,w*.16f+.33f,35,F(-28,28));
            Box(x,.204f,z,.98f,.025f,.14f,37,F(-27,27));
            for(int j=-1;j<=1;j+=2){
                float reach=w*.5f+F(.4f,3.6f);
                Beam(V(x,.095f,z),V(x+F(-1,1),.064f,j*reach),.086f,i%4==0?35:33);
                Box(x,F(.08f,.23f),j*(w*.5f+.54f),.75f,F(.17f,.68f),F(.54f,1.31f),38+N(2),N(180),F(-25,25));
            }
        }
        Finish("The horizontal cut");
    }

    static void Streets(){
        const string streets="01  Roads and tram line",center="02  Ground Zero",line="07  Last service";
        for(int i=-12;i<=12;i++)for(int j=-12;j<=12;j++){
            bool xv=Mathf.Abs(i)%4==2,zv=Mathf.Abs(j)%4==2;
            if(!xv&&!zv&&Mathf.Abs(i)<10&&Mathf.Abs(j)<10&&(Mathf.Abs(i)>1||Mathf.Abs(j)>1))continue;
            int x=i*6,z=j*6;
            int road=(!xv&&!zv||xv&&zv)?0:((xv?j:i)+40)%4==1?2:1;
            if(x==-12)road=0;
            Place("Road"+road,streets,x,z,xv?0:90);
            if(x==-12)Place("Tram tracks",line,x,z);
            if(xv!=zv&&Mathf.Abs(i)<11&&Mathf.Abs(j)<11){
                int sign=N(2)*2-1;
                if(N(4)==0)Place("Wreck"+N(3),streets,x+(xv?sign*1.7f:0),z+(xv?0:sign*1.7f),(xv?0:90)+F(-13,13));
                if(N(3)==0)Place("Drain",streets,x+(xv?2.36f:0),z+(xv?0:2.36f));
            }
        }
        for(int i=-2;i<=2;i++)for(int j=-2;j<=2;j++){
            if(i==0&&j==0)continue;
            int x=24*i,z=24*j;
            bool factory=j<0&&i<=0,gov=i>=1&&j<=0,homes=i<0&&j>=0;
            string group=factory?"05  Ironworks":gov?"06  Ministry perimeter":homes?"03  Evacuation quarter":"04  Exchange";
            Place("Pavement",streets,x,z);
            for(int k=0;k<4;k++){
                float a=x+(k%2==0?-4.47f:4.47f),b=z+(k<2?-4.47f:4.47f);
                bool damaged=Mathf.Abs(i)+Mathf.Abs(j)==1;
                float yaw=k<2?0:180;
                if((factory&&k==2)||(k==1&&i==2&&j==0)){
                    Place("Smokestack",group,a-1.6f,b-1.5f,0,.1f);
                    Place("Tank",group,a+1.6f,b+1.46f,0,.1f);
                    Place("Freight",group,a-1.85f,b+1.7f,30,.1f);
                }else if((k==1&&(i+j)%2==0)||(damaged&&k==2)){
                    Place("Tree"+N(3),group,a,b,0,.1f);
                    for(int e=0;e<11;e++)Place("Grass"+N(3),group,a+F(-3,3),b+F(-3,3),N(180),.1f,F(.8f,1.35f));
                    Place("Barrier",group,a,b-3.1f,N(28),.1f);
                    Place("Wreck"+N(3),group,a-2.2f,b,N(33),.1f);
                }else{
                    string id=damaged&&k%2==0||N(7)==0?"Ruin":factory?"Foundry":gov?"Ministry":homes?"Flats"+N(2):"Arcade";
                    Place(id,group,a,b,yaw,.1f);
                }
                Place("Rubble"+N(3),group,x+F(-8,8),z+(k%2==0?1:-1)*8.55f,N(180),.1f);
                Place("Grass"+N(3),group,x+(k%2==0?1:-1)*8.5f,z+F(-8,8),N(180),.1f);
            }
            Place("Streetlight",group,x-8.55f,z-8.55f,180,.1f);
            Place("Streetlight",group,x+8.55f,z+8.55f,0,.1f);
            if(gov)for(int m=-1;m<=1;m++)Place("Barrier",group,x+m*4,z-9.49f,0,.02f);
        }
        for(int j=-9;j<=9;j++){
            if(j==-2||j==2||j==0||j==5)continue;
            Place("Overpass","08  Broken expressway",j*6,-36,90);
        }
        Place("Last tram",line,-12,1,0,.04f);
        Place("Last tram",line,-12,9.9f,-3,.04f);
        Place("Last tram",line,-12,38,0,.04f);
        Place("The horizontal cut",center,0,0,45);
        for(int i=-6;i<=6;i++){
            int side=i%2==0?1:-1;
            var p=Quaternion.Euler(0,45,0)*V(i*2.35f,0,side*F(1.6f,2.9f));
            if(i!=0&&i!=1&&Mathf.Abs(i)<5)Place("Bloodglass",center,p.x,p.z,N(180),0,F(.48f,1.4f));
        }
        for(int j=0;j<90;j++){
            var p=Quaternion.Euler(0,45,0)*V(F(-17,17),0,(j%2==0?1:-1)*F(3.1f,9));
            if(Mathf.Abs(p.x)>9||Mathf.Abs(p.z)>9||Vector3.Distance(p,V(-3,0,-3))<1.6f)continue;
            Place(j%3==0?"Fallen"+N(3):"Rubble"+N(3),center,p.x,p.z,N(360),.02f,F(.74f,1.04f));
        }
        Place("Wreck1",center,5,4,135);
        Place("Wreck0",center,-6,-2,67);
        Place("Tree2",center,-7,4,0,0,1.36f);
        for(int k=0;k<4;k++){
            var q=Quaternion.Euler(0,k*90,0);
            for(int n=-7;n<=7;n++){
                var a=q*V(n*8,0,65);
                Place(n%3==0?"Ruin":"Flats0","09  Outer blocks",a.x,a.z,k*90);
            }
            var boundary=new GameObject("District limit");boundary.transform.position=q*V(0,1,61);
            boundary.transform.rotation=q;boundary.AddComponent<BoxCollider>().size=V(124,4,.45f);
        }
        var ground=new GameObject("Continuous collision floor");
        ground.AddComponent<BoxCollider>().size=V(156,1,156);ground.transform.position=V(0,-.46f,0);
    }
    static void Air(){
        var mist=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        mist.SetFloat("_Surface",1);mist.SetFloat("_Blend",0);
        mist.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);mist.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        mist.SetFloat("_ZWrite",0);mist.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mist.renderQueue=3000;
        mist.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprites/TileSet/TheBleedingCity/Aftermath/CrimsonVapor.png"));
        Save(mist,Dir+"Red mist.mat");
        for(int i=0;i<3;i++){
            var ps=new GameObject(new[]{"Ash haze","Red mist","Rift vapor"}[i]).AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.transform.position=V(0,.71f,0);ps.transform.rotation=Quaternion.Euler(0,45,0);
            var main=ps.main;main.loop=true;main.prewarm=true;main.startLifetime=13;main.startSpeed=0;
            main.startSize=new ParticleSystem.MinMaxCurve(5,13);
            main.startColor=new Color(.91f,.18f,.22f,new[]{.09f,.12f,.18f}[i]);
            var emission=ps.emission;emission.rateOverTime=new[]{21f,8f,3f}[i];
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new[]{V(160,2,160),V(53,1,42),V(29,1,5)}[i];
            var vel=ps.velocityOverLifetime;vel.enabled=true;vel.x=.46f;vel.y=.07f;vel.z=.16f;
            var life=ps.colorOverLifetime;life.enabled=true;var g=new Gradient();
            g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.32f),new GradientAlphaKey(.92f,.65f),new GradientAlphaKey(0,1)});life.color=g;
            var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Dir+"Red mist.mat");
            r.maxParticleSize=1.6f;
        }
        for(int i=-2;i<=2;i++){
            var l=new GameObject("Crimson reflection").AddComponent<Light>();l.type=LightType.Point;
            l.transform.position=V(i*3,1.55f,-i*3);l.range=6;l.intensity=5;l.color=new Color(1,.05f,.085f);
        }
    }

    static void Landmarks(){
        Box(0,.15f,0,2.95f,.3f,2.95f,6);
        Box(0,.44f,0,2.5f,.3f,2.5f,14);
        Box(0,.83f,0,1.94f,.57f,1.94f,45);
        for(int i=0;i<4;i++){
            int first=vs.Count;
            Box(0,2.15f,-.79f,1.58f,2.6f,.28f,4);
            Box(0,2.12f,-.96f,.86f,2.1f,.12f,19);
            Box(0,2.74f,-1.03f,.42f,.42f,.085f,50,0,45);
            Box(.6f,3.54f,-.65f,.31f,5.3f,.32f,45);
            Box(.61f,5.35f,-.66f,.12f,1.4f,.35f,50);
            Turn(first,i*90);
        }
        Box(0,4.93f,0,1.07f,1.07f,1.07f,53,45,45);
        Box(0,3.6f,0,2.01f,.26f,2.01f,12);
        Finish("Ministry memorial",2.95f,6,2.95f);
        Drum(0,0,0,1.31f,.28f,7,8);Drum(0,.28f,0,.81f,.46f,22,8);
        Box(0,2.32f,0,.79f,3.5f,.79f,21);
        Box(0,3.72f,0,1.84f,.22f,1.84f,19);
        Box(0,4.59f,0,1.62f,1.58f,1.62f,45);
        for(int i=0;i<4;i++){
            int first=vs.Count;
            for(int j=0;j<12;j++){
                float angle=j*Mathf.PI/6;
                Box(.61f*Mathf.Sin(angle),4.59f+.61f*Mathf.Cos(angle),-.83f,.068f,.14f,.05f,50,0,-30*j);
            }
            Beam(V(0,4.59f,-.89f),V(.31f,4.78f,-.89f),.085f,13);
            Beam(V(0,4.59f,-.89f),V(-.3f,4.23f,-.89f),.065f,13);
            Turn(first,i*90);
        }
        Box(0,5.49f,0,1.92f,.23f,1.92f,22);
        Drum(0,5.59f,0,1.31f,1.28f,21,4,.09f);
        Finish("Exchange clock",2.1f,5.8f,2.1f);
        for(int j=-1;j<=1;j+=2){
            Box(j*1.48f,1.23f,.32f,.11f,2.46f,.12f,45);
            Box(j*1.48f,1.25f,-.35f,.08f,2.5f,.11f,45);
            Box(j*1.33f,.34f,.03f,.12f,.68f,.4f,11);
        }
        for(int i=0;i<10;i++)Box(i*.345f-1.55f,2.49f,0,.34f,.15f,1.64f,i%2==0?44:49,0,0,-7);
        Box(0,.76f,0,3.1f,.18f,1.1f,29);
        for(int i=0;i<5;i++)Box(i*.57f-1.14f,.96f,F(-.19f,.15f),.51f,.31f,.47f,N(2)==0?48:19);
        Finish("Stall",3.17f,2.6f,1.35f);
        Box(0,.3f,0,.87f,.62f,.72f,7);
        Box(0,2,0,.33f,3.88f,.34f,45);
        Box(0,3.85f,0,3.67f,.18f,.33f,19);
        for(int j=-2;j<=2;j++)Drum(j*.74f,3.93f,0,.12f,.23f,21);
        Finish("Power pole",.8f,4,.7f);
        for(int j=-1;j<=1;j++)for(int k=0;k<8;k++){
            Vector3 Peg(int n)=>V(j*1.48f,4.07f-.8f*Mathf.Sin(n*Mathf.PI/8),n*1.5f);
            Beam(Peg(k),Peg(k+1),.033f,11);
        }
        Finish("Wire span");
        for(int i=0;i<5;i++){
            Drum(0,i*.47f,0,1.05f,.46f,i%2==1?29:19);
            Drum(0,i*.47f,0,1.1f,.056f,11);
        }
        Drum(0,2.35f,0,1.22f,.66f,7,8,.14f);
        Finish("Roof cistern");
        for(int i=0;i<16;i++){
            float x=F(-1.5f,1.5f),z=F(-1.16f,1.16f);
            Box(x,.013f,z,.13f,.012f,.18f,N(2)==0?12:48,N(90));
        }
        Finish("Scattered papers");
        string group="10  Landmarks";
        Place("Exchange clock",group,14.05f,37.5f);
        Place("Ministry memorial",group,38.1f,-10.5f);
        for(int j=0;j<3;j++){
            Place("Stall",group,7+j*4,33.89f,0);
            Place("Stall",group,9.78f,39+j*4,90);
        }
        for(int i=-4;i<=3;i++){
            Place("Power pole",group,-14.51f,i*12+4);
            if(i<3)Place("Wire span",group,-14.51f,i*12+4);
        }
        foreach(var t in SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<MeshFilter>()).ToArray()){
            var a=t.transform.position;
            if(t.name.StartsWith("Flats")&&N(2)==0)
                Place("Roof cistern",group,a.x+1.33f,a.z+1.4f,0,(t.name=="Flats0"?9:12)+.28f);
            if(t.name=="Road0"&&N(4)==0&&Mathf.Abs(a.x)<59&&Mathf.Abs(a.z)<59)
                Place("Scattered papers",group,a.x+.6f,a.z-.65f,N(180));
        }
    }
    static Transform group;
    static Transform Node(string name,Transform parent=null){
        var t=new GameObject(name).transform;t.SetParent(parent,false);return t;
    }
    static void Part(string name,float x,float y,float z,float w,float h,float d,string tint){
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;
        o.transform.SetParent(group,false);o.transform.localPosition=V(x,y,z);o.transform.localScale=V(w,h,d);
        Object.DestroyImmediate(o.GetComponent<BoxCollider>());
        o.GetComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/IsometricStudy/"+tint+".mat");
    }
    static Camera Setup(){
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.69f,.76f,.86f);
        RenderSettings.skybox=null;
        var sun=Node("Cold daylight").gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=1.48f;sun.color=new Color(1,.933f,.84f);
        sun.transform.rotation=Quaternion.Euler(51,122,0);sun.shadows=LightShadows.Hard;sun.shadowStrength=.79f;
        RenderSettings.sun=sun;
        var cam=Node("Capital camera").gameObject.AddComponent<Camera>();
        cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=8.2f;cam.farClipPlane=100;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.53f,.63f,.67f);
        cam.GetUniversalAdditionalCameraData().SetRenderer(0);
        cam.transform.rotation=Quaternion.Euler(38,45,0);
        cam.gameObject.AddComponent<AudioListener>();
        var player=Node("Walker");
        player.position=V(-3,.06f,-3);
        cam.transform.position=player.position+Vector3.up*.68f-cam.transform.forward*30;
        cam.gameObject.AddComponent<CapitalSightlines>().walker=player;

            var cc=player.gameObject.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.3f;cc.center=Vector3.up*.91f;cc.stepOffset=.28f;
            var w=player.gameObject.AddComponent<IsometricStudyWalker>();w.view=cam;w.speed=5.8f;
            var body=Node("Figure",player);w.body=body;group=body;body.rotation=Quaternion.Euler(0,200,0);
            Part("Coat",0,1.04f,0,.54f,.72f,.37f,"263650");
            Part("Belt",0,.92f,0,.56f,.085f,.4f,"342C34");
            Part("Fur",0,1.39f,0,.69f,.18f,.48f,"E9EADC");
            Part("Head",0,1.63f,0,.41f,.42f,.39f,"CCA584");
            Part("Hair",0,1.83f,-.04f,.46f,.19f,.48f,"B9C9E1");
            Part("Ponytail",.21f,1.63f,-.25f,.2f,.58f,.2f,"849AB8");
            Part("Visor",0,1.67f,.208f,.42f,.073f,.05f,"98F1FF");
            for(int j=-1;j<=1;j+=2){
                group=Node("Boot",body);group.localPosition=new Vector3(.15f*j,.75f,0);
                if(j<0)w.leftLeg=group;else w.rightLeg=group;
                Part("Leg",0,-.355f,0,.21f,.69f,.24f,"222936");
                Part("Toe",0,-.64f,.04f,.23f,.16f,.34f,"362D32");
                group=Node("Sleeve",body);group.localPosition=new Vector3(.36f*j,1.32f,0);
                if(j<0)w.leftArm=group;else w.rightArm=group;
                Part("Arm",0,-.26f,0,.18f,.57f,.24f,"3F5274");
                Part("Glove",0,-.56f,.02f,.18f,.16f,.22f,"171D28");
            }

        return cam;
    }
    static void Preview(Camera cam){
        var rt=RenderTexture.GetTemporary(1104,621,24);
        var active=RenderTexture.active;var image=new Texture2D(1104,621,TextureFormat.RGB24,false);
        var pos=cam.transform.position;float size=cam.orthographicSize;
        var walker=cam.GetComponent<CapitalSightlines>().walker;
        var initial=walker.position;
        var motor=walker.GetComponent<CharacterController>();motor.enabled=false;
        try{
            cam.targetTexture=rt;Directory.CreateDirectory("ArtSource/Capital3D");
            void Shot(string title,float x,float z,float scale){
                walker.position=V(x,.08f,z);cam.transform.position=walker.position+Vector3.up*.68f-cam.transform.forward*30;
                cam.orthographicSize=scale;cam.GetComponent<CapitalSightlines>().Refresh();
                cam.Render();RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,1104,621),0,0);image.Apply();
                File.WriteAllBytes("ArtSource/Capital3D/"+title+".png",image.EncodeToPNG());
            }
            Shot("GroundZero",-3,-3,8.2f);Shot("Exchange",12,36,9);Shot("Ironworks",-12,-36,10);Shot("IronworksYard",-36,-12,9);
            Shot("Transit",-12,-5,9);Shot("Ministry",36,-12,8);Shot("Evacuation",-36,12,8);
            cam.GetComponent<CapitalSightlines>().Restore();cam.farClipPlane=450;cam.transform.position=Vector3.up*2-cam.transform.forward*205;
            cam.orthographicSize=69;cam.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,1104,621),0,0);image.Apply();File.WriteAllBytes("ArtSource/Capital3D/Overview.png",image.EncodeToPNG());
        }finally{
            cam.targetTexture=null;cam.transform.position=pos;cam.orthographicSize=size;cam.farClipPlane=100;
            walker.position=initial;motor.enabled=true;
            RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);
        }
    }
    [MenuItem("Tools/Bleeding City/Check 3D capital")]
    static void Check(){
        if(EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(ScenePath))return;
        if(SceneManager.GetSceneByPath(ScenePath).isLoaded)return;
        string path="Logs/CityFinalValidation.txt";
        File.WriteAllText(path,"Checking\n");
        var prior=SceneManager.GetActiveScene();
        var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        try{
            SceneManager.SetActiveScene(scene);
            var roots=scene.GetRootGameObjects();
            var items=roots.SelectMany(o=>o.GetComponentsInChildren<Transform>()).ToArray();
            foreach(var t in items)t.gameObject.layer=30;
            var cam=roots.Select(o=>o.GetComponent<Camera>()).First(c=>c);
            cam.cullingMask=1<<30;
            var cc=cam.GetComponent<CapitalSightlines>().walker.GetComponent<CharacterController>();
            cc.enabled=false;
            Physics.SyncTransforms();
            var start=new Vector2Int(-3,-3);
            var queue=new Queue<Vector2Int>();var visited=new HashSet<Vector2Int>();
            queue.Enqueue(start);
            var steps=new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
            while(queue.Count>0){
                var p=queue.Dequeue();
                if(Mathf.Abs(p.x)>60||Mathf.Abs(p.y)>60||visited.Contains(p))continue;
                if(Physics.CheckCapsule(V(p.x,.44f,p.y),V(p.x,1.58f,p.y),.33f,1<<30,QueryTriggerInteraction.Ignore))continue;
                visited.Add(p);foreach(var dir in steps)queue.Enqueue(p+dir);
            }
            File.AppendAllText(path,"Accessible samples "+visited.Count+"\n");
            foreach(var target in new[]{new Vector2Int(-36,12),new Vector2Int(12,36),new Vector2Int(-12,-36),new Vector2Int(36,-12),new Vector2Int(-12,-5),new Vector2Int(-40,-36),new Vector2Int(58,58)})
                File.AppendAllText(path,target+" "+visited.Contains(target)+"\n");
            foreach(var ps in roots.Select(o=>o.GetComponent<ParticleSystem>()).Where(p=>p))ps.Simulate(9);
            Preview(cam);
            File.AppendAllText(path,"Previews rendered\n");
        }catch(System.Exception ex){File.AppendAllText(path,ex.ToString());throw;}
        finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(prior);}
    }
    [MenuItem("Tools/Bleeding City/Build 3D Capital")]
    static void Build(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(File.Exists(ScenePath))return;
        var prior=SceneManager.GetActiveScene();
        bool solo=SceneManager.sceneCount==1&&!prior.isDirty&&!string.IsNullOrEmpty(prior.path);
        string report="Logs/Capital3D.txt";
        try{
            File.WriteAllText(report,"Building");
            dice=new System.Random(1406);kit.Clear();groups.Clear();vs.Clear();uv.Clear();ids.Clear();
            if(!AssetDatabase.IsValidFolder("Assets/Capital3D"))AssetDatabase.CreateFolder("Assets","Capital3D");
            if(!AssetDatabase.IsValidFolder(Dir+"Models"))AssetDatabase.CreateFolder("Assets/Capital3D","Models");
            Atlas();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            House("Flats0",3,5,0);House("Flats1",4,14,0);House("Ruin",1,16,1);
            House("Arcade",2,12,2);House("Ministry",3,4,3);House("Foundry",2,17,4);
            StreetKit();DetailKit();Streets();Landmarks();Air();var cam=Setup();AssetDatabase.SaveAssets();
            if(solo)EditorSceneManager.CloseScene(prior,true);
            Physics.SyncTransforms();
            var items=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>()).ToArray();
            foreach(var t in items)t.gameObject.layer=30;
            cam.cullingMask=1<<30;
            try{Preview(cam);}finally{cam.cullingMask=-1;foreach(var t in items)t.gameObject.layer=0;}
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException(ScenePath);
            File.WriteAllText(report,"Saved "+kit.Count+" models, "+scene.GetRootGameObjects().Sum(o=>o.GetComponentsInChildren<MeshRenderer>().Length)+" renderers");
            if(!solo){EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(prior);}
        }catch(System.Exception e){File.WriteAllText(report,e.ToString());throw;}
    }
}


