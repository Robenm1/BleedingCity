using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

internal static partial class CapitalFoundry {
    static void AerialRift(){
        var saved=dice;
        dice=new System.Random(184);
        // Local X runs along the avenue. Depth relief faces the isometric lens.
        Vector3 Point(float x,float y,float depth=0){
            return V(x,5.75f+.788f*y+.616f*depth,-2.85f+.616f*y-.788f*depth);
        }
        float Span(float x)=>Mathf.Pow(Mathf.Max(0,1-Mathf.Abs(x)/24),1.35f);
        float Mid(float x)=>.16f*Mathf.Sin(x*.79f)+.09f*Mathf.Sin(x*1.95f);
        void Splinter(float x,float y,float dx,float dy,float width,int m,float d){
            var n=new Vector2(-dy,dx).normalized*width;
            var a=Point(x-dx,y-dy,d);
            var b=Point(x+n.x,y+n.y,d+.015f);
            var c=Point(x+dx,y+dy,d);
            var e=Point(x-n.x,y-n.y,d+.015f);
            Face(a,b,c,e,m);
        }
        for(int sign=-1;sign<=1;sign+=2){
            Vector3[] last=null;
            for(int i=0;i<=144;i++){
                float x=(i-72)/3f,t=Span(x),m=Mid(x);
                float r=t*(2.76f+.17f*Mathf.Sin(x*1.3f+sign)+F(-.13f,.13f))+.018f;
                Vector3 Edge(float scale,float d)=>Point(x,m+sign*r*scale,d);
                var row=new[]{Edge(0,0),Edge(F(.63f,.83f),.03f),Edge(.91f,.08f),Edge(.98f,.15f),
                    Edge(1,.21f),Edge(1.034f,.19f),Edge(1.1f,.12f),Edge(F(1.12f,1.34f),.04f)};
                int[] paint={47,38,32,35,37,35,33};
                if(last!=null)for(int j=0;j<paint.Length;j++){
                    if(sign>0)Face(last[j],last[j+1],row[j+1],row[j],paint[j]);
                    else Face(last[j+1],last[j],row[j],row[j+1],paint[j]);
                }
                last=row;
                if(i%3==0){
                    float y=m+sign*r*1.04f;
                    Splinter(x,y,F(.45f,2.4f),sign*F(-.42f,.42f),.025f+t*.065f,35,.29f);
                    Splinter(x,y,F(.28f,1.18f),sign*.04f,.028f,37,.34f);
                }
                if(t>.06f&&N(3)==0){
                    float y=m+sign*(r*1.19f+F(.2f,1.1f));
                    float h=F(.13f,.88f)*Mathf.Sqrt(t);
                    float dx=F(-.72f,.72f);
                    Splinter(x,y,dx,h,h*.49f,38,.44f);
                    Splinter(x,y,dx,h,h*.11f,35,.51f);
                }
            }
        }
        for(int i=0;i<370;i++){
            float x=F(-19,19),t=Span(x),y=Mid(x)+F(-2.2f,2.2f)*t;
            float size=F(.016f,.058f);
            Splinter(x,y,size*F(1,3),0,size,N(5)==0?37:34,.27f);
            if(i%19==0)Splinter(x,y,0,size*3,.018f,37,.31f);
        }
        // Thin, displaced filaments across the void.
        for(int k=0;k<23;k++){
            float x=F(-15,15),y=Mid(x)+F(-1.6f,1.6f)*Span(x);
            Splinter(x,y,F(.36f,2.7f),F(-.12f,.12f),F(.012f,.056f),k%3==0?35:32,.38f);
        }
        for(int i=0;i<60;i++){
            float x=F(-15,15),r=F(.065f,.29f);
            var p=Point(x,Mid(x)-3.36f*Span(x)-F(.35f,1.76f),F(.35f,1.16f));
            Chip(p.x,p.y,p.z,r,r*F(1.4f,2.7f),N(4)==0?33:38);
        }
        Finish("The horizontal cut");
        dice=saved;
    }
    [MenuItem("Tools/Bleeding City/Rebuild aerial rift")]
    static void RebuildRift(){
        vs.Clear();uv.Clear();ids.Clear();
        refreshMeshes=true;
        try{AerialRift();AssetDatabase.SaveAssetIfDirty(AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"Models/The horizontal cut.asset"));}
        finally{refreshMeshes=false;}
    }
}
