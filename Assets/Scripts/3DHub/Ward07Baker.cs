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
    [Serializable] class Part { public string name; public float[] from, to, rotation, origin;
        public Dictionary<string,float[]> vertices;
        public Dictionary<string,Face> faces;
    }
    class Face { public string[] vertices; public Dictionary<string,float[]> uv; }
    #pragma warning restore 0649
    static Vector3 V(float[] a) => a == null ? Vector3.zero : new Vector3(a[0],a[1],a[2]);

    [InitializeOnLoadMethod]
    static void QueueFirstBake()
    {
        if (!File.Exists(Output) && File.Exists("Ward07.bbmodel") && !Directory.Exists(Dir))
            EditorApplication.delayCall += Bake;
    }

    [MenuItem("Tools/Bleeding City/Rebuild Ward 07 from Blockbench")]
    static void Bake() => BakeWard(false);

    [MenuItem("Tools/Bleeding City/Update Ward 07 plant meshes")]
    static void BakeMeshDetails() => BakeWard(true);

    // The center of every palette cell stays flat for props and foliage.
    static Vector2 WallUV(Part part,int color,Vector3 corner,bool side,Vector2 fallback)
    {
        switch(part.name.Split('_')[0])
        {
            case "porcelain": case "kick": case "column": case "rib": case "band":
            case "stripe": case "skirt": case "reveal": case "partition": case "bulkhead": break;
            default: return fallback;
        }
        int start = color switch { 0=>0, 1=>4, 2=>12, 3=>20, 4=>32, 6=>44, 7=>50, _=>-1 };
        if(start<0) return fallback;
        int count = color switch { 0=>4, 1 or 2=>8, 3 or 4=>12, _=>6 };
        Vector3 o=V(part.origin);
        int slot=start+Mathf.Abs(Mathf.FloorToInt(o.z*1.25f+o.x*5+.5f))%count;
        float x=(side ? corner.z : corner.x)>0 ? 30.5f : 1.5f;
        float y=corner.y>0 ? 125.5f : 2.5f;
        return new Vector2((slot%16*32+x)/512f,(slot/16*128+y)/512f);
    }

    // The last eight strips contain four short wear patterns each.
    static Vector2 SurfaceUV(Part part,int color,Vector3 corner,Vector3 normal,Vector2 fallback)
    {
        (int start,int count) = part.name switch
        {
            "tile_1" => (0, 4),
            "tile_2" => (4, 5),
            "tile_24" => (9, 2),
            "ceiling_2" => (11, 3),
            "ceiling_3" => (14, 4),
            "cab_2" => (4, 5),
            "roof_1" => (11, 3),
            "sill_3" => (14, 4),
            "threshold_8" => (18, 1),
            "wayline_8" => (18, 1),
            "lining_4" => (20, 2),
            "lining_5" => (22, 2),
            "rear_4" => (20, 2),
            "liftwall_3" => (24, 2),
            "partition_2" => (26, 2),
            "jamb_0" => (28, 1),
            "lintel_1" => (29, 1),
            "LeftDoor_0" => (28, 1),
            "LeftDoor_2" => (30, 1),
            "LeftDoor_3" => (24, 1),
            "LeftDoor_8" => (18, 1),
            "RightDoor_0" => (28, 1),
            "RightDoor_2" => (31, 1),
            "RightDoor_3" => (25, 1),
            "RightDoor_8" => (19, 1),
            _ => (-1, 1)
        };
        bool horizontal=Mathf.Abs(normal.y)>.5f;
        bool side=Mathf.Abs(normal.x)>.5f;
        if(start<0) return horizontal ? fallback : WallUV(part,color,corner,side,fallback);
        string kind=part.name.Split('_')[0];
        bool flat=kind is "tile" or "ceiling" or "cab" or "roof" or "sill" or "threshold" or "wayline";
        if(flat!=horizontal) return fallback;
        Vector3 o=V(part.origin);
        int slot=start+Mathf.Abs(Mathf.FloorToInt(o.z*1.25f+o.x*2.5f+.5f))%count;
        float u=257.5f+32*(slot%8)+((side ? corner.z : corner.x)>0 ? 29f : 0f);
        float v=386.5f+32*(slot/8)+((flat ? corner.z : corner.y)>0 ? 27f : 0f);
        return new Vector2(u/512f,v/512f);
    }

    // The first 512 columns retain the old UVs. Four variants per plant type
    // sit in the right strip. Project each whole mesh before triangulation.
    static Vector2 GrowthUV(Part part,int color,float u,float v)
    {
        Vector3 o=V(part.origin);
        int variant=Mathf.Abs(Mathf.FloorToInt(o.z*9f+o.y*7f+.5f))%4;
        if(part.name.Split('_')[0] is "moss" or "stem" or "gills") variant+=4;
        return new Vector2((512.5f+variant*16+15*u)/512f,(color*16+.5f+15*v)/512f);
    }

    static void BakeWard(bool meshesOnly)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/WardPalette.asset");
        bool weathered = atlas && atlas.width == 512 && atlas.height == 512;
        var source = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Ward07.bbmodel"));
        // Cuboids use a UV rectangle. Only mesh faces have per-vertex UV maps.
        foreach (Newtonsoft.Json.Linq.JObject part in source["elements"])
            if ((string)part["type"] == "cube") part.Remove("faces");
        var growth=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/WardGrowth.asset");
        var model = source.ToObject<Model>();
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
        Material surface=null, wet=null, lamp=null, pulse=null, sign=null;
        if (!meshesOnly)
        {
            var palette = atlas;
            if (!weathered)
            {
                palette = new Texture2D(32,16,TextureFormat.RGBA32,false);
                palette.LoadImage(File.ReadAllBytes("WardPalette.png"));
                palette.filterMode = FilterMode.Point;
                palette.wrapMode = TextureWrapMode.Clamp;
                palette.name = "WardPalette";
                palette = Store(palette, "WardPalette.asset");
            }
            surface = MakeMaterial("Painted steel",growth ? growth : palette,Color.black,.23f);
            if(growth) surface.SetTextureScale("_BaseMap",new Vector2(512f/growth.width,1f));
            wet = MakeMaterial("Damp patches",palette,new Color(.008f,.018f,.024f),.88f);
            lamp = MakeMaterial("Porcelain lights",palette,new Color(1.3f,1.25f,1.08f),.31f);
            pulse = MakeMaterial("Failing ballast",palette,new Color(.038f,.065f,.075f),.31f);
            pulse.SetColor("_BaseColor",new Color(.32f,.36f,.38f));
            sign = MakeMaterial("Lift indicator",palette,new Color(.09f,.95f,.56f),.27f);
        }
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
                if(meshesOnly && !pair.Value.Exists(p=>p.vertices!=null)) continue;
                var go = Child(root,label);
                var positions = new List<Vector3>();
                var norms = new List<Vector3>();
                var uv = new List<Vector2>();
                var indices = new List<int>();
                foreach (Part part in pair.Value)
                {
                    int color = int.Parse(part.name.Substring(part.name.LastIndexOf('_')+1));
                    Vector2 texel = new Vector2((color%8+.5f)/8f,1f-(color/8+.5f)/4f);
                    if (part.vertices != null)
                    {
                        Vector3 angles = V(part.rotation);
                        var rotation = Quaternion.AngleAxis(angles.z,Vector3.forward)
                            * Quaternion.AngleAxis(angles.y,Vector3.up)*Quaternion.AngleAxis(angles.x,Vector3.right);
                        Vector3 Point(string id) => (V(part.origin)+rotation*V(part.vertices[id]))*.25f;
                        Vector3 low=Vector3.positiveInfinity,high=Vector3.negativeInfinity;
                        foreach(var value in part.vertices.Values)
                        {
                            low=Vector3.Min(low,V(value));
                            high=Vector3.Max(high,V(value));
                        }
                        string kind=part.name.Split('_')[0];
                        int uAxis=kind=="leaf"?2:0;
                        int vAxis=kind=="leaf"||kind=="stalk"?1:2;
                        foreach(var face in part.faces.Values)
                        {
                            var ids=face.vertices;
                            for(int j=1;j+1<ids.Length;j++)
                            {
                                Vector3 a=Point(ids[0]), b=Point(ids[j]), c=Point(ids[j+1]);
                                Vector3 normal=Vector3.Cross(b-a,c-a).normalized;
                                var coord=face.uv[ids[0]];
                                var swatch=new Vector2((Mathf.Floor(coord[0]/4f)+.5f)/8f,
                                    1f-(Mathf.Floor(coord[1]/4f)+.5f)/4f);
                                for(int k=0;k<3;k++)
                                {
                                    indices.Add(positions.Count);
                                    positions.Add(k==0?a:k==1?b:c);
                                    norms.Add(normal);
                                    var local=V(part.vertices[ids[k==0 ? 0 : j+k-1]]);
                                    int tint=Mathf.FloorToInt(coord[0]/4f)+8*Mathf.FloorToInt(coord[1]/4f);
                                    uv.Add(growth ? GrowthUV(part,tint,
                                        Mathf.InverseLerp(low[uAxis],high[uAxis],local[uAxis]),
                                        Mathf.InverseLerp(low[vAxis],high[vAxis],local[vAxis])) : swatch);
                                }
                            }
                        }
                        continue;
                    }
                    Vector3 size = (V(part.to)-V(part.from))*.25f;
                    Vector3 center = (V(part.to)+V(part.from))*.125f;
                    Vector3 e = V(part.rotation);
                    Quaternion q = Quaternion.AngleAxis(e.z,Vector3.forward)*Quaternion.AngleAxis(e.y,Vector3.up)*Quaternion.AngleAxis(e.x,Vector3.right);
                    int start = positions.Count;
                    for(int i=0;i<vertices.Length;i++)
                    {
                        positions.Add(center+q*Vector3.Scale(vertices[i],size));
                        norms.Add(q*normals[i]);
                        Vector3 corner = vertices[i];
                        if(growth && (part.name.StartsWith("stem_") || part.name.StartsWith("moss_")))
                            uv.Add(GrowthUV(part,color,corner[Mathf.Abs(normals[i].x)>.5f?2:0]+.5f,
                                corner[Mathf.Abs(normals[i].y)>.5f?2:1]+.5f));
                        else uv.Add(weathered ? SurfaceUV(part,color,corner,normals[i],texel) : texel);
                    }
                    foreach (int i in triangles) indices.Add(start+i);
                }
                string path=Dir+"/"+label+".asset";
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool create = !mesh;
                if(create) mesh=new Mesh {name=label};
                else mesh.Clear();
                if(positions.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(positions);
                mesh.SetNormals(norms);
                mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0);
                mesh.RecalculateBounds();
                if(create) AssetDatabase.CreateAsset(mesh,path);
                else EditorUtility.SetDirty(mesh);
                mesh.UploadMeshData(false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                if (meshesOnly) continue;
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
            if(meshesOnly) { AssetDatabase.SaveAssets(); return; }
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