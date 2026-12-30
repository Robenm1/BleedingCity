using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

internal static class CityMistBuilder
{
    const string Dir="Assets/Sprites/TileSet/TheBleedingCity/Aftermath/";
    [MenuItem("Tools/Bleeding City/Install city mist %#F5")]
    static void Build()
    {
        if(Application.isPlaying)return;
        var center=GameObject.Find("Grid/The Capital/01   Ground Zero/Impact");
        if(!center||GameObject.Find("Citywide crimson mist"))return;
        var tex=new Texture2D(96,48,TextureFormat.RGBA32,false);
        for(int y=0;y<48;y++)for(int x=0;x<96;x++){
            float u=(x-47.5f)/47.5f,v=(y-23.5f)/23.5f;
            float noise=Mathf.PerlinNoise(x*.081f,y*.127f);
            float f=Mathf.Clamp01(1-u*u-v*v);
            float a=f*f*Mathf.Clamp01(.16f+noise*.95f+(Mathf.PerlinNoise(x*.033f,y*.075f)-.5f)*.7f);
            tex.SetPixel(x,y,new Color(1,1,1,Mathf.Round(a*26)/26));
        }
        string path=Dir+"CrimsonVapor.png";
        File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;
        importer.wrapMode=TextureWrapMode.Clamp;importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var material=new Material(Shader.Find("Sprites/Default"));
        material.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        AssetDatabase.CreateAsset(material,Dir+"CrimsonVapor.mat");
        var root=new GameObject("Citywide crimson mist");
        root.transform.SetParent(center.transform.parent.parent,false);
        root.transform.position=center.transform.position;
        Undo.RegisterCreatedObjectUndo(root,"Add city mist");
        void Field(string name,float width,float height,float rate,float size,float alpha,float speed,int seed){
            var go=new GameObject(name);
            go.transform.SetParent(root.transform,false);
            var ps=go.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed=false;ps.randomSeed=(uint)seed;
            var main=ps.main;
            main.duration=28;main.loop=true;main.prewarm=true;main.playOnAwake=true;
            main.scalingMode=ParticleSystemScalingMode.Local;
            main.simulationSpace=ParticleSystemSimulationSpace.Local;
            main.startSpeed=0;main.startLifetime=new ParticleSystem.MinMaxCurve(15,24);
            main.maxParticles=Mathf.CeilToInt(26*rate);
            main.startSize3D=true;
            main.startSizeX=new ParticleSystem.MinMaxCurve(size*.76f,size*1.35f);
            main.startSizeY=new ParticleSystem.MinMaxCurve(size*.27f,size*.58f);
            main.startSizeZ=1;
            main.startRotation=new ParticleSystem.MinMaxCurve(-.19f,.19f);
            main.startColor=new ParticleSystem.MinMaxGradient(new Color(.54f,.015f,.075f,alpha),new Color(.97f,.055f,.13f,alpha*.8f));
            var emission=ps.emission;emission.enabled=true;emission.rateOverTime=rate;
            var shape=ps.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=new Vector3(width,height,.01f);shape.position=new Vector3(-speed*8,0,0);
            var drift=ps.velocityOverLifetime;drift.enabled=true;drift.space=ParticleSystemSimulationSpace.Local;
            drift.x=new ParticleSystem.MinMaxCurve(speed*.45f,speed*1.45f);
            drift.y=new ParticleSystem.MinMaxCurve(-.15f,.23f);
            drift.z=new ParticleSystem.MinMaxCurve(0f,0f);
            var fade=ps.colorOverLifetime;fade.enabled=true;
            var grad=new Gradient();
            grad.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.27f),new GradientAlphaKey(.85f,.64f),new GradientAlphaKey(0,1)});
            fade.color=grad;
            var renderer=go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial=material;renderer.sortingOrder=7;renderer.maxParticleSize=2;
            renderer.renderMode=ParticleSystemRenderMode.Billboard;
        }
        Field("Outskirts",294,178,61,23,.115f,.52f,268);
        Field("Inner districts",145,104,23,20,.14f,.38f,821);
        Field("Blast radius",76,56,11,17,.19f,.62f,623);
        Field("Rupture",40,24,4.5f,14,.22f,.33f,179);
        EditorSceneManager.MarkSceneDirty(center.scene);
    }
}
