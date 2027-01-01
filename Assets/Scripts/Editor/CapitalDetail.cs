using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.SceneManagement;
using System.Linq;

internal static partial class CapitalFoundry {
    static bool refreshMeshes;
    [MenuItem("Tools/Bleeding City/Refine capital meshes")]
    static void Detail(){
        dice=new System.Random(1406);
        wall=AssetDatabase.LoadAssetAtPath<Material>(Dir+"Capital.mat");
        vs.Clear();ids.Clear();uv.Clear();refreshMeshes=true;
        try{
            House("Flats0",3,5,0);House("Flats1",4,14,0);House("Ruin",1,16,1);
            House("Arcade",2,12,2);House("Ministry",3,4,3);House("Foundry",2,17,4);
            StreetKit();DetailKit();AssetDatabase.SaveAssets();
        }finally{refreshMeshes=false;}
    }
    static void Chip(float x,float y,float z,float r,float h,int m){
        var p=V(x,y,z);
        var peak=p+V(r*.2f,h,r*.16f);
        var ring=new Vector3[6];
        for(int i=0;i<6;i++){
            float a=i*1.0472f+F(-.19f,.19f);
            ring[i]=p+V(Mathf.Sin(a)*r*F(.78f,1.22f),h*F(.31f,.8f),Mathf.Cos(a)*r*.85f);
        }
        for(int i=0;i<6;i++){
            var a=ring[i];var b=ring[(i+1)%6];
            Face(peak,a,b,peak,m);
            Face(p,b,a,p,m);
        }
    }
    static void Crown(Vector3 p,int v){
        Chip(p.x,p.y-.65f,p.z,1.45f,2.1f,24+v);
        for(int i=0;i<8;i++){
            float a=i*2.4f;
            float t=F(-.37f,1.15f);
            Chip(p.x+Mathf.Cos(a)*.94f,p.y+t,p.z+Mathf.Sin(a)*.9f,F(.49f,.95f),F(.72f,1.33f),t>.5f?26+N(2):24+N(3));
        }
    }
    static void Ridge(float y,int type){
        if(type==4){
            for(int j=-1;j<=1;j++){
                float z=j*2.1f;
                Face(V(-3,y,z-1),V(-3,y+1.23f,z+.96f),V(3,y+1.23f,z+.96f),V(3,y,z-1),7);
                Box(0,y+.61f,z+.97f,6,1.22f,.1f,8);
                for(int k=-5;k<=5;k++)Box(k*.56f,y+.61f,z+1,.05f,1.22f,.1f,19);
                for(int k=-1;k<=1;k+=2){
                    var a=V(k*3,y,z-1);var b=V(k*3,y+1.23f,z+.96f);var c=V(k*3,y,z+.96f);
                    Face(a,b,c,a,19);Face(c,b,a,c,19);
                }
            }
            return;
        }
        int m=type==2?16:11;
        for(int s=0;s<4;s++){
            int start=vs.Count;
            var a=V(-3.52f,y,-3.52f);var b=V(-1.32f,y+1.92f,-1.32f);
            Face(a,b,V(1.32f,b.y,b.z),V(3.52f,y,a.z),m);
            Beam(a,b,.12f,7);
            for(int k=-3;k<=3;k++)
                Beam(V(k,y,-3.52f),V(k*.375f,y+1.92f,-1.32f),.04f,7);
            Box(0,y+.48f,-2.62f,1.14f,1.17f,.83f,6);
            Box(0,y+.59f,-3.06f,.87f,.82f,.07f,8);
            Box(0,y+.59f,-3.12f,.06f,.84f,.07f,12);
            for(int j=-1;j<=1;j+=2)Box(.33f*j,y+1.12f,-2.57f,.82f,.14f,1.22f,7,0,-24*j);
            Turn(start,s*90);
        }
        Box(0,y+1.93f,0,2.78f,.15f,2.78f,7);
        Box(1.67f,y+1.47f,.4f,.72f,2.92f,1.08f,16);
        Box(1.67f,y+2.91f,.4f,.87f,.2f,1.2f,6);
        for(int i=0;i<2;i++)Drum(1.67f,y+3,.17f+i*.49f,.2f,.47f,19,7,.81f);
    }
    static void Sedan(int i){
        int m=new[]{22,53,40}[i];
        Vector3[] prev=null;
        void Section(float z,float w,float y,float t,float top,int glass){
            var v=new[]{V(-w+.12f,.25f,z),V(-w,.46f,z),V(-w,y,z),V(-t,top,z),V(t,top,z),V(w,y,z),V(w,.46f,z),V(w-.12f,.25f,z)};
            if(prev==null||z==2){
                for(int k=0;k<8;k++){
                    var a=v[k];var b=v[(k+1)%8];var c=V(0,.5f,z);
                    if(z<0)Face(c,a,b,c,m);else Face(c,b,a,c,m);
                }
            }
            if(prev!=null)for(int k=0;k<8;k++){
                int n=(k+1)%8;
                Face(prev[k],v[k],v[n],prev[n],k==3?glass:k==2||k==4?8:m);
            }
            prev=v;
        }
        Section(-2,.78f,.69f,.72f,.73f,m);
        Section(-1.53f,.93f,.79f,.84f,.81f,m);
        Section(-.99f,.94f,.82f,.84f,.87f,m);
        Section(-.41f,.93f,.83f,.68f,1.39f,8);
        Section(.66f,.92f,.82f,.68f,1.4f,m);
        Section(1.35f,.92f,.78f,.81f,.82f,9);
        Section(2,.78f,.7f,.72f,.74f,m);
        for(int s=-1;s<=1;s+=2){
            for(int j=-1;j<=1;j+=2){
                int first=vs.Count;
                Drum(0,.75f,0,.36f,.25f,47,10);Drum(0,1,0,.21f,.03f,7,8);Drum(0,1.03f,0,.1f,.04f,19,6);
                for(int k=first;k<vs.Count;k++)vs[k]=Quaternion.Euler(0,0,-90*s)*vs[k]+V(0,.36f,1.29f*j);
                Box(.94f*s,.74f,j*.43f,.04f,.05f,.24f,11);
                Box(.58f*s,.58f,j*2,.32f,.16f,.06f,j<0?12:33);
                Beam(V(.92f*s,.81f,j*1.1f+.12f),V(.68f*s,1.4f,j*.54f+.12f),.085f,m);
            }
            Beam(V(.94f*s,.79f,.19f),V(.68f*s,1.4f,.19f),.095f,11);
            Box(0,.35f,2*s,1.67f,.14f,.15f,7);
            Box(.99f*s,.92f,-.79f,.24f,.13f,.19f,m);
            for(int k=0;k<6;k++)Box(.94f*s,F(.4f,.68f),F(-.85f,.85f),.035f,.09f,.19f,16);
        }
        for(int k=0;k<3;k++)Box(0,.48f+k*.072f,-2.02f,.72f,.042f,.05f,11);
    }

    static void RenderPSX(Camera cam,RenderTexture output){
        var low=RenderTexture.GetTemporary(640,360,24);
        low.filterMode=FilterMode.Point;
        var mat=new Material(Resources.Load<Shader>("CapitalDither"));
        try{
            cam.targetTexture=low;cam.Render();
            Graphics.Blit(low,output,mat);
        }finally{
            cam.targetTexture=output;
            RenderTexture.ReleaseTemporary(low);
            Object.DestroyImmediate(mat);
        }
    }

}
