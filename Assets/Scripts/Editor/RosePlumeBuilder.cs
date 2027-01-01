using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

internal static class RosePlumeBuilder {
    const string dir="Assets/Capital3D/Owl/",path="Assets/Prefabs/Player/Owl/featherPrefab.prefab";
    [InitializeOnLoadMethod]
    static void Queue(){
        if(!File.Exists(dir+"RosePlume.asset"))EditorApplication.delayCall+=Build;
    }
    [MenuItem("Tools/Bleeding City/Rebuild Owl feather")]
    static void Build(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        var vertices=new List<Vector3>();var colors=new List<Color>();var ids=new List<int>();
        Color ivory=new Color(1,.72f,.96f),light=new Color(1,.21f,.66f),pink=new Color(.89f,.009f,.32f),plum=new Color(.33f,.004f,.2f);
        void Tri(Vector3 a,Vector3 b,Vector3 c,Color ca,Color cb,Color cc){
            int n=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);
            colors.Add(ca);colors.Add(cb);colors.Add(cc);
            ids.Add(n);ids.Add(n+1);ids.Add(n+2);
        }
        Vector3 Spine(float t)=>new Vector3(-1.22f*t,.19f*t*t,.06f*Mathf.Sin(4*t));
        Vector3 Shaft(int j,float t){
            float a=j*Mathf.PI*.5f;
            return Spine(t)+new Vector3(0,Mathf.Sin(a),Mathf.Cos(a))*(.023f-.018f*t);
        }
        for(int i=0;i<12;i++)for(int j=0;j<4;j++){
            float t=i/12f,u=(i+1)/12f;
            var a=Shaft(j,t);var b=Shaft(j+1,t);var c=Shaft(j+1,u);var d=Shaft(j,u);
            Tri(a,b,c,ivory,light,ivory);Tri(a,c,d,ivory,ivory,ivory);
        }
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<12;i++){
                float t=.19f+.061f*i+(side>0?.02f:0);
                float rise=.082f+.069f*Mathf.Sin(i*.24f);
                float w=(side>0?.17f:.128f)*Mathf.Pow(Mathf.Sin(Mathf.PI*(i+1)/13),.71f);
                bool notch=i==(side>0?4:6)||i==9;
                Vector3 Edge(float f,float v)=>Spine(f)+new Vector3(0,side*w*v,-.044f*v+.017f*Mathf.Sin(i*.87f)*v);
                var a=Spine(t);var b=Spine(t+.074f);
                var tip=Edge(t+rise+.045f,1);
                var edge=Edge(t+rise-.022f,notch?.42f:.87f);
                var ridge=Edge(t+rise*.56f,.62f)+Vector3.forward*.018f;
                var shade=side==1?pink:plum;
                Tri(a,edge,ridge,light,shade,shade);
                Tri(edge,tip,ridge,shade,light,shade);
                Tri(ridge,tip,b,shade,light,pink);
                Tri(a,ridge,b,ivory,pink,light);
            }
        }
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(dir+"RosePlume.asset");
        if(!mesh){mesh=new Mesh{name="Rose Plume"};AssetDatabase.CreateAsset(mesh,dir+"RosePlume.asset");}
        mesh.Clear();mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(ids,0);mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
        var mat=AssetDatabase.LoadAssetAtPath<Material>(dir+"RosePlume.mat");
        if(!mat){mat=new Material(Shader.Find("BleedingCity/RosePlume"));AssetDatabase.CreateAsset(mat,dir+"RosePlume.mat");}
        AssetDatabase.SaveAssetIfDirty(mesh);
        var root=PrefabUtility.LoadPrefabContents(path);
        try{
            var legacy=root.transform.Find("FeatherVisual");
            legacy.GetComponent<SpriteRenderer>().enabled=false;
            var plume=root.transform.Find("Rose Plume");
            if(!plume){
                plume=new GameObject("Rose Plume",typeof(MeshFilter),typeof(MeshRenderer)).transform;
                plume.SetParent(root.transform,false);
            }
            Vector3 scale=root.transform.localScale;
            plume.localScale=new Vector3(1/scale.x,1/scale.y,1/scale.z);
            plume.GetComponent<MeshFilter>().sharedMesh=mesh;
            var r=plume.GetComponent<MeshRenderer>();r.sharedMaterial=mat;r.sortingOrder=9;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var trail=root.GetComponent<RetroSmoothBulletTrail>();
            trail.trailColors=new[]{new Color(1,.54f,.91f),new Color(1,.025f,.52f),new Color(.49f,.008f,.42f)};
            trail.trailWidth=.11f;trail.trailTime=.17f;trail.startAlpha=.9f;trail.endAlpha=0;
            PrefabUtility.SaveAsPrefabAsset(root,path,out bool saved);
            File.WriteAllText("Logs/RosePlume.txt","Saved "+saved+" triangles "+ids.Count/3+" shader errors "+ShaderUtil.ShaderHasError(mat.shader));
        }finally{PrefabUtility.UnloadPrefabContents(root);}
    }
}
