using UnityEngine;
using System.Collections.Generic;

// Shared faceted meshes in local +Z, with the jaw hinge at the origin.
internal static class SandSharkShape
{
    static Mesh body,jaw,patch;
    public static Mesh Patch {
        get {
            if(patch)return patch;
            patch=new Mesh{name="Disturbed sand"};
            patch.vertices=new[]{new Vector3(-1,0,-1),new Vector3(-1,0,1),new Vector3(1,0,1),new Vector3(1,0,-1)};
            patch.triangles=new[]{0,1,2,0,2,3};
            return patch;
        }
    }
    public static Mesh Body => body ? body : body=Make(false);
    public static Mesh Jaw => jaw ? jaw : jaw=Make(true);
    static Mesh Make(bool lower){
        var points=new List<Vector3>();var colors=new List<Color>();
        const int hide=0xce7e25, sun=0xffbc47, shadow=0x8b4219, pale=0xffdf91, dark=0x39182a, tooth=0xfff0b5, fire=0xffeb46;
        Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        void Tri(Vector3 a,Vector3 b,Vector3 c,int tint){
            var color=new Color((tint>>16)/255f,((tint>>8)&255)/255f,(tint&255)/255f);
            if(QualitySettings.activeColorSpace==ColorSpace.Linear)color=color.linear;
            if(tint==fire)color*=3;
            points.Add(a);points.Add(b);points.Add(c);
            colors.Add(color);colors.Add(color);colors.Add(color);
        }
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
            Tri(a,b,c,tint);Tri(a,c,d,tint);
        }
        void Fin(Vector3 a,Vector3 b,Vector3 tip,Vector3 keel){
            Tri(a,b,keel,shadow);Tri(a,keel,tip,hide);Tri(keel,b,tip,sun);
            Tri(a,Vector3.Lerp(a,keel,.20f),tip,pale);
        }
        if(!lower){
            float[] z={0,-.29f,-.64f,-.97f,-1.23f};
            float[] width={.236f,.26f,.194f,.094f,.049f};
            float[] ht={.218f,.255f,.181f,.107f,.065f};
            Vector3 Ring(int k,int j){
                float a=j*Mathf.PI/4;
                return V(Mathf.Sin(a)*width[k],.032f+Mathf.Cos(a)*ht[k],z[k]);
            }
            for(int i=0;i<8;i++){
                for(int k=0;k<4;k++)Quad(Ring(k,i),Ring(k,i+1),Ring(k+1,i+1),Ring(k+1,i),i==0||i==7?sun:i==3||i==4?pale:i==2||i==5?shadow:hide);
                Tri(Ring(0,i),Ring(0,i+1),V(0,0,0),dark);
                Tri(Ring(4,i),Ring(4,i+1),V(0,.035f,-1.29f),hide);
            }
            for(int side=-1;side<=1;side+=2){
                Vector3 S(float x,float y,float depth)=>V(side*x,y,depth);
                var tip=S(0,.747f,-.661f);
                var front=S(0,.226f,-.095f);var rear=S(0,.155f,-.811f);
                var spine=S(.112f,.424f,-.448f);
                var notch=S(.021f,.467f,-.642f);
                Tri(front,rear,spine,shadow);Tri(front,spine,tip,sun);
                Tri(spine,rear,notch,shadow);Tri(spine,notch,tip,hide);
                Tri(front,Vector3.Lerp(front,spine,.22f),tip,pale);
                Fin(S(.17f,.005f,-.05f),S(.183f,-.04f,-.444f),S(.65f,-.151f,-.6f),S(.356f,.048f,-.34f));
                Fin(S(0,.034f,-1.05f),S(0,0,-1.38f),S(0,.43f,-1.58f),S(.06f,.122f,-1.273f));
                Fin(S(0,.02f,-1.08f),S(0,0,-1.38f),S(0,-.233f,-1.48f),S(.048f,-.07f,-1.264f));
                for(int j=0;j<3;j++){
                    float d=-.072f-j*.067f;
                    Tri(S(.195f,.15f,d-.067f),S(.265f,.031f,d),S(.25f,-.064f,d-.039f),dark);
                }
            }
        }
        float sign=lower?-1:1;
        float len=lower?.315f:.37f;
        float Along(int k)=>k/6f;
        Vector3 Lip(int side,int k){
            float t=Along(k);
            return V(side*.232f*(1-.64f*t*t*t),sign*(.013f+.022f*t),t*len);
        }
        Vector3 Ridge(int side,int k){
            float t=Along(k);
            return V(side*.17f*(1-.66f*t*t*t),sign*(.055f+(1-t*t*t)*(lower?.058f:.125f)),len*t);
        }
        Vector3 Crown(int k){
            float t=Along(k);
            return V(0,sign*(.063f+(1-t*t*t)*(lower?.105f:.19f)),t*len);
        }
        for(int i=0;i<6;i++){
            Quad(Lip(-1,i),Lip(1,i),Lip(1,i+1),Lip(-1,i+1),dark);
            for(int side=-1;side<=1;side+=2){
                var a=Lip(side,i);var b=Lip(side,i+1);
                Quad(a,b,Ridge(side,i+1),Ridge(side,i),lower?pale:hide);
                Quad(Ridge(side,i),Ridge(side,i+1),Crown(i+1),Crown(i),lower?shadow:sun);
                var p=Vector3.Lerp(a,b,.55f)+V(-side*.012f,-sign*(i%2==0?.089f:.061f),-.021f);
                Tri(a,b,p,tooth);Tri(a,p,a+V(-side*.026f,0,0),pale);
                if(!lower&&i==1){
                    Tri(V(side*.238f,.075f,.036f),V(side*.177f,.181f,.047f),V(side*.20f,.076f,.228f),dark);
                    Tri(V(side*.233f,.091f,.064f),V(side*.204f,.154f,.075f),V(side*.218f,.088f,.182f),fire);
                }
            }
        }
        var nose=V(0,sign*.044f,len+.024f);
        for(int side=-1;side<=1;side+=2){
            Tri(Lip(side,6),Ridge(side,6),nose,lower?pale:hide);
            Tri(Ridge(side,6),Crown(6),nose,lower?pale:sun);
        }
        Tri(Lip(-1,6),Lip(1,6),nose,dark);
        var mesh=new Mesh{name=lower?"Dune shark jaw":"Dune shark body"};
        mesh.SetVertices(points);mesh.SetColors(colors);
        var ids=new int[points.Count];for(int i=0;i<ids.Length;i++)ids[i]=i;
        mesh.SetTriangles(ids,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        mesh.bounds=new Bounds(Vector3.zero,new Vector3(2,2,4));return mesh;
    }
}
