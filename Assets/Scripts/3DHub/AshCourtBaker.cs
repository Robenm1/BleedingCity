#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public static class AshCourtBaker
{
    const string Dir="Assets/Prefabs/3DPrefabs/AshCourt";
    #pragma warning disable 0649
    [System.Serializable] class Model { public Cube[] elements; public Group[] outliner; }
    [System.Serializable] class Group { public string[] children; }
    [System.Serializable] class Cube { public string uuid; public float[] from,to,rotation; }
    #pragma warning restore 0649
    static Vector3 V(float[] a)=>a==null?Vector3.zero:new Vector3(a[0],a[1],a[2]);
    static System.Random rng;
    static float R(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
    static readonly List<Vector3> pos=new List<Vector3>(), norm=new List<Vector3>();
    static readonly List<Color> cols=new List<Color>();
    static readonly List<int> ix=new List<int>();
    static Vector3[] verts,normals;
    static int[] indices;
    static Model model;
    static GameObject root;
    static Material mat;

    [InitializeOnLoadMethod]
    static void Setup()
    {
        if(!Directory.Exists(Dir) && File.Exists("AshTrees.bbmodel")) EditorApplication.delayCall+=Bake;
    }

    static void Box(Vector3 center,Vector3 size,Quaternion rot,Color shade)
    {
        int start=pos.Count;
        for(int i=0;i<verts.Length;i++)
        {
            pos.Add(center+rot*Vector3.Scale(verts[i],size));
            norm.Add(rot*normals[i]);
            cols.Add(shade);
        }
        foreach(int i in indices) ix.Add(i+start);
    }
    static void Triangle(Vector3 a,Vector3 b,Vector3 c,Color shade)
    {
        Vector3 n=Vector3.Cross(b-a,c-a).normalized;
        if(n.y<0)n=-n;
        for (int j=0;j<3;j++){ix.Add(pos.Count);pos.Add(j==0?a:j==1?b:c);norm.Add(n);cols.Add(shade);}
    }
    static void Flush(string label)
    {
        var mesh=new Mesh{name=label};
        if(pos.Count>65000) mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(pos);mesh.SetNormals(norm);mesh.SetColors(cols);mesh.SetTriangles(ix,0);
        mesh.RecalculateBounds();
        var go=new GameObject(label);
        go.transform.SetParent(root.transform,false);
        go.AddComponent<MeshFilter>().sharedMesh=Store(mesh,label+".asset");
        var renderer=go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=mat;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.lightProbeUsage=LightProbeUsage.Off;
        renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        pos.Clear();norm.Clear();cols.Clear();ix.Clear();
    }
    static T Store<T>(T obj,string file) where T:UnityEngine.Object
    {
        string path=Dir+"/"+file;
        var current=AssetDatabase.LoadAssetAtPath<T>(path);
        if (!current) { AssetDatabase.CreateAsset(obj,path); return obj; }
        EditorUtility.CopySerialized(obj,current);
        Object.DestroyImmediate(obj);
        EditorUtility.SetDirty(current);
        return current;
    }
    // d is distance out from the west wall, z runs along the facade.
    static Vector3 P(float d,float z)
    {
        float n=Mathf.PerlinNoise(81+d*.143f,51+z*.13f)-.5f;
        float y=-2.65f + Mathf.SmoothStep(0,3.18f,Mathf.InverseLerp(2,18,d))
                +n*1.6f+.31f*Mathf.Sin(z*.43f+d*.37f)+.12f*Mathf.Cos(z*2.1f-d);
        return new Vector3(-11.64f-d,y,z-1.56f);
    }
    static void Tree(int index,float d,float z,float scale)
    {
        Vector3 anchor=P(d,z);
        var spin=Quaternion.Euler(0,R(0,360),0);
        var ids=new HashSet<string>(model.outliner[index].children);
        float brightness=R(.63f,1.3f);
        foreach(var part in model.elements)
        {
            if(!ids.Contains(part.uuid))continue;
            Vector3 center=(V(part.from)+V(part.to))*.125f-Vector3.right*(index*5-7.5f);
            Vector3 e=V(part.rotation);
            Quaternion rot=Quaternion.AngleAxis(e.z,Vector3.forward)*Quaternion.AngleAxis(e.y,Vector3.up)*Quaternion.AngleAxis(e.x,Vector3.right);
            Box(anchor+spin*center*scale,(V(part.to)-V(part.from))*(scale*.25f),spin*rot,
                new Color(.009f,.007f,.0095f)*brightness*R(.68f,1.28f));
        }
    }
    [MenuItem("Tools/Bleeding City/Rebuild ash court")]
    static void Bake()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        var shader=Shader.Find("BleedingCity/Ash Court");
        if(!shader) {Debug.LogError("Ash Court shader not imported");return;}
        if(!Directory.Exists(Dir)) AssetDatabase.CreateFolder("Assets/Prefabs/3DPrefabs","AshCourt");
        rng=new System.Random(271);
        model=JsonUtility.FromJson<Model>(File.ReadAllText("AshTrees.bbmodel"));
        root=new GameObject("Ash Court");
        var temp=GameObject.CreatePrimitive(PrimitiveType.Cube);
        var cube=temp.GetComponent<MeshFilter>().sharedMesh;
        verts=cube.vertices;normals=cube.normals;indices=cube.triangles;
        Object.DestroyImmediate(temp);
        mat=Store(new Material(shader){name="Oxide haze"},"Oxide.mat");
        pos.Clear();norm.Clear();cols.Clear();ix.Clear();
        try
        {
            var q=Quaternion.identity;
            var soil=new Color(.025f,.023f,.026f);
            var stone=new Color(.043f,.047f,.05f);
            for(float d=-4;d<98;)
            {
                float step=d<18?1:d<40?2:4;
                for(float z=-100;z<100;z+=2)
                {
                    var a=P(d,z);var b=P(d+step,z);var c=P(d+step,z+2);var e=P(d,z+2);
                    var rock=soil*R(.77f,1.08f);
                    Triangle(a,b,c,rock);
                    Triangle(a,c,e,rock*R(.78f,1.14f));
                }
                d+=step;
            }
            Flush("Ash slope");
            Box(new Vector3(-11.5f,-2,-1.56f),new Vector3(1.7f,3.85f,21),q,stone*.43f);
            for(int j=-7;j<=7;j++)
            {
                float z=j*1.75f;
                Box(P(2.4f,z),new Vector3(2.3f,.28f,1.71f),Quaternion.Euler(R(-6,6),R(-3,3),R(-5,5)),stone*.75f);
                if(j%4!=0)Box(P(4,z),new Vector3(.35f,R(.5f,1.75f),1.71f),Quaternion.Euler(R(-6,6),0,R(-8,8)),stone*.68f);
            }
            for(int i=0;i<310;i++)
            {
                float d=R(2,25),z=R(-20,20),s=R(.09f,.95f);
                Box(P(d,z),new Vector3(s,s*R(.21f,.83f),s*R(.56f,1.48f)),Quaternion.Euler(R(-28,28),R(0,360),R(-32,32)),stone*R(.29f,.95f));
            }
            for(int i=-6;i<7;i++)
            {
                float z=i*2.4f;
                if(i==0||i==-1||i==4)continue;
                Box(P(13,z),new Vector3(.34f,R(.6f,2.4f),2.29f),Quaternion.Euler(R(-8,8),0,R(-7,7)),stone*.49f);
                for(int k=0;k<3;k++)Box(P(13,z)+new Vector3(0,.82f,k*.41f-.53f),new Vector3(.045f,R(1,2.2f),.045f),Quaternion.Euler(R(-9,9),0,R(-14,14)),soil*.26f);
            }
            Flush("Fractured retaining wall");
            Tree(0,5.6f,-3.7f,1.16f);Tree(1,7.3f,4.2f,1.05f);
            Tree(2,10.6f,-7.4f,1.28f);Tree(3,12.2f,8.7f,.91f);
            Tree(1,16.3f,-3.5f,.77f);Tree(0,18,6.8f,.83f);
            for(int i=0;i<28;i++)
            {
                float d=R(8,41), z=R(7,35)*(i%2==0?1:-1);
                Tree(i%4,d,z,R(.48f,1.32f));
            }
            Flush("Bare trees");
            PrefabUtility.SaveAsPrefabAsset(root,Dir+"/AshCourt.prefab");
            AssetDatabase.SaveAssets();
        }
        finally { Object.DestroyImmediate(root); }
    }
}
#endif