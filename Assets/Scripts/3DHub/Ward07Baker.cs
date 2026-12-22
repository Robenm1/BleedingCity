#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Bakes the native Blockbench cuboids once. The result is a regular editable prefab.
public static class Ward07Baker
{
    const string Dir = "Assets/Prefabs/3DPrefabs/Ward07";
    const string Output = Dir + "/Ward07.prefab";
    #pragma warning disable 0649
    [Serializable] class Model { public Part[] elements; }
    [Serializable] class Part { public string name; public float[] from, to, rotation, origin; }
    #pragma warning restore 0649
    static Vector3 V(float[] a) => a == null ? Vector3.zero : new Vector3(a[0],a[1],a[2]);

    [InitializeOnLoadMethod]
    static void QueueFirstBake()
    {
        if (!File.Exists(Output) && File.Exists("Ward07.bbmodel") && !Directory.Exists(Dir))
            EditorApplication.delayCall += Bake;
    }

    [MenuItem("Tools/Bleeding City/Rebuild Ward 07 from Blockbench")]
    static void Bake()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var model = JsonUtility.FromJson<Model>(File.ReadAllText("Ward07.bbmodel"));
        if (!Directory.Exists(Dir)) AssetDatabase.CreateFolder("Assets/Prefabs/3DPrefabs","Ward07");
        var root = new GameObject("Ward07");
        var lift = root.AddComponent<WardLift>();
        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var cube = temp.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(temp);
        var vertices = cube.vertices;
        var normals = cube.normals;
        var triangles = cube.triangles;
        var batches = new Dictionary<string,List<Part>>();
        var palette = new Texture2D(32,16,TextureFormat.RGBA32,false);
        palette.LoadImage(File.ReadAllBytes("WardPalette.png"));
        palette.filterMode = FilterMode.Point;
        palette.wrapMode = TextureWrapMode.Clamp;
        palette.name = "WardPalette";
        palette = Store(palette, "WardPalette.asset");
        var surface = MakeMaterial("Painted steel",palette,Color.black,.23f);
        var wet = MakeMaterial("Damp patches",palette,new Color(.008f,.018f,.024f),.88f);
        var lamp = MakeMaterial("Porcelain lights",palette,new Color(1.3f,1.25f,1.08f),.31f);
        var pulse = MakeMaterial("Failing ballast",palette,new Color(.038f,.065f,.075f),.31f);
        pulse.SetColor("_BaseColor",new Color(.32f,.36f,.38f));
        var sign = MakeMaterial("Lift indicator",palette,new Color(.09f,.95f,.56f),.27f);
        try
        {
            foreach (Part part in model.elements)
            {
                string kind = part.name.Split('_')[0];
                float z = V(part.origin).z/4f;
                string group = kind switch
                {
                    "LeftDoor" or "RightDoor" => kind,
                    "glyph" or "button" => "Indicator",
                    "flicker" => z > 0 ? "Ballast" : "Infirmary lights",
                    "beacon" or "diffuser" => "Cab lights",
                    "wet" => "Water",
                    _ => (z >= 6 ? "Lift " : "Hall ") + Mathf.FloorToInt((z+8)/2f)
                };
                if (!batches.TryGetValue(group,out var parts)) batches[group]=parts=new List<Part>();
                parts.Add(part);
            }
            foreach (var pair in batches)
            {
                string label = pair.Key;
                var go = Child(root,label);
                var positions = new List<Vector3>();
                var norms = new List<Vector3>();
                var uv = new List<Vector2>();
                var indices = new List<int>();
                foreach (Part part in pair.Value)
                {
                    int color = int.Parse(part.name.Substring(part.name.LastIndexOf('_')+1));
                    Vector2 texel = new Vector2((color%8+.5f)/8f,1f-(color/8+.5f)/4f);
                    Vector3 size = (V(part.to)-V(part.from))*.25f;
                    Vector3 center = (V(part.to)+V(part.from))*.125f;
                    Vector3 e = V(part.rotation);
                    Quaternion q = Quaternion.AngleAxis(e.z,Vector3.forward)*Quaternion.AngleAxis(e.y,Vector3.up)*Quaternion.AngleAxis(e.x,Vector3.right);
                    int start = positions.Count;
                    for(int i=0;i<vertices.Length;i++)
                    {
                        positions.Add(center+q*Vector3.Scale(vertices[i],size));
                        norms.Add(q*normals[i]);
                        uv.Add(texel);
                    }
                    foreach (int i in triangles) indices.Add(start+i);
                }
                var mesh = new Mesh {name=label};
                mesh.SetVertices(positions);
                mesh.SetNormals(norms);
                mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0);
                mesh.RecalculateBounds();
                go.AddComponent<MeshFilter>().sharedMesh = Store(mesh,label+".asset");
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = label switch {
                    "Ballast" or "Infirmary lights" => pulse, "Cab lights" => lamp,
                    "Indicator" => sign, "Water" => wet, _ => surface };
                if(label=="Ballast") lift.tube=r;
                if(label=="LeftDoor" || label=="RightDoor")
                {
                    bool left=label=="LeftDoor";
                    if(left) lift.leftDoor=go.transform; else lift.rightDoor=go.transform;
                    var col=go.AddComponent<BoxCollider>();
                    col.center=new Vector3(left?-.525f:.525f,1.38f,6.18f);
                    col.size=new Vector3(1.05f,2.7f,.17f);
                }
            }
            foreach(int side in new[]{-1,1})
            {
                Barrier(root,"Corridor lining",side*2.235f,1.55f,-1,.19f,3,14.4f);
                Barrier(root,"Lift return",side*1.72f,1.5f,6.1f,1.45f,3,.4f);
                Barrier(root,"Cab lining",side*1.49f,1.5f,7.63f,.19f,3,3);
            }
            Barrier(root,"Cab rear",0,1.5f,8.94f,3.2f,3,.22f);
            Barrier(root,"Entry wall",0,1.5f,-7.97f,4.7f,3,.23f);
            Lamp(root,"Entry strip",-4.75f,3.22f,.46f,6.8f,new Color(.79f,.91f,.94f));
            lift.faulty=Lamp(root,"Failing ceiling strip",1.95f,3.18f,.62f,6.6f,new Color(.73f,.92f,1));
            Lamp(root,"Lift landing",5.21f,2.66f,3.6f,3.92f,new Color(1,.93f,.81f));
            Lamp(root,"Cab light",7.62f,2.71f,7.5f,3.7f,new Color(1,.96f,.9f));
            if(!lift.leftDoor || !lift.rightDoor || !lift.tube) throw new Exception("Missing Ward07 moving parts");
            PrefabUtility.SaveAsPrefabAsset(root,Output);
            AssetDatabase.SaveAssets();
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    static T Store<T>(T obj,string file) where T:UnityEngine.Object
    {
        string path=Dir+"/"+file;
        var current=AssetDatabase.LoadAssetAtPath<T>(path);
        if (!current) { AssetDatabase.CreateAsset(obj,path); return obj; }
        EditorUtility.CopySerialized(obj,current);
        UnityEngine.Object.DestroyImmediate(obj);
        EditorUtility.SetDirty(current);
        return current;
    }
    static Material MakeMaterial(string label, Texture palette, Color glow, float smooth)
    {
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=label};
        m.SetTexture("_BaseMap",palette);
        m.SetFloat("_Smoothness",smooth);
        if(glow.maxColorComponent>0)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",glow);
            m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
        }
        return Store(m,label+".mat");
    }
    static GameObject Child(GameObject root,string label)
    {
        var go=new GameObject(label);
        go.transform.SetParent(root.transform,false);
        return go;
    }
    static void Barrier(GameObject parent,string label,float x,float y,float z,float w,float h,float d)
    {
        var c=Child(parent,label).AddComponent<BoxCollider>();
        c.center=new Vector3(x,y,z);
        c.size=new Vector3(w,h,d);
    }
    static Light Lamp(GameObject root,string label,float z,float y,float strength,float range,Color color)
    {
        var light=Child(root,label).AddComponent<Light>();
        light.type=LightType.Point;
        light.transform.localPosition=new Vector3(0,y,z);
        light.intensity=strength;
        light.range=range;
        light.color=color;
        return light;
    }
}
#endif