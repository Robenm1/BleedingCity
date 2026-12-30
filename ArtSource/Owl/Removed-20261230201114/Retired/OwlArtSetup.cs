using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Linq;

internal static class OwlArtSetup
{
    const string Dir="Assets/Animations/Player/Owl/";
    const string Sheet="Assets/Sprites/Player/Owl/OwlMotion.png";
    [MenuItem("Tools/Bleeding City/Install Owl art %#F11")]
    static void Build(){
        if(Application.isPlaying)return;
        try{Install();}catch(System.Exception ex){File.WriteAllText("Logs/OwlArt.txt",ex.ToString());throw;}
    }
    static void Install(){
        var frames=AssetDatabase.LoadAllAssetsAtPath(Sheet).OfType<Sprite>().OrderByDescending(o=>o.rect.y).ThenBy(o=>o.rect.x).ToArray();
        if(frames.Length!=120)throw new System.Exception("Frames "+frames.Length);
        const string file=Dir+"OwlFrost.controller";
        var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(file);
        if(!ctrl)ctrl=AnimatorController.CreateAnimatorControllerAtPath(file);
        var machine=ctrl.layers[0].stateMachine;
        int offset=0;
        string[] poses={"Idle","Run","Dash","Throw","Recall","Clone","Swap"};
        int[] counts={8,8,4,4,6,6,4};
        int[] fps={6,12,24,20,15,13,20};
        for(int d=0;d<3;d++)for(int a=0;a<7;a++){
            string label=poses[a]+new[]{"Front","Side","Back"}[d];
            string path=Dir+label+".anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if(!clip){clip=new AnimationClip();AssetDatabase.CreateAsset(clip,path);}
            clip.frameRate=fps[a];
            var keys=new ObjectReferenceKeyframe[counts[a]];
            for(int j=0;j<keys.Length;j++)
                keys[j]=new ObjectReferenceKeyframe{time=(float)j/fps[a],value=frames[offset++]};
            AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime=a<2||a==5;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            var state=machine.states.Select(x=>x.state).FirstOrDefault(x=>x.name==label);
            if(!state)state=machine.AddState(label,new Vector3(270+220*d,70*a,0));
            state.motion=clip;
            if(d==0&&a==0)machine.defaultState=state;
            EditorUtility.SetDirty(state);EditorUtility.SetDirty(clip);
        }
        EditorUtility.SetDirty(ctrl);EditorUtility.SetDirty(machine);
        AssetDatabase.SaveAssets();
        foreach(string name in new[]{"Owl","clonePrefab"}){
            string path="Assets/Prefabs/Player/Owl/"+name+".prefab";
            var obj=PrefabUtility.LoadPrefabContents(path);
            try{
                var art=name=="Owl"?obj.GetComponentInChildren<Animator>(true).GetComponent<SpriteRenderer>():obj.GetComponent<SpriteRenderer>();
                art.sprite=frames[0];
                if(name!="Owl")art.color=new Color(.49f,.85f,1f,1);
                var anim=art.GetComponent<Animator>();
                if(!anim)anim=art.gameObject.AddComponent<Animator>();
                anim.runtimeAnimatorController=ctrl;
                if(!art.GetComponent<OwlMotion>())art.gameObject.AddComponent<OwlMotion>();
                PrefabUtility.SaveAsPrefabAsset(obj,path,out bool ok);
                if(!ok)throw new System.Exception(path);
            }finally{PrefabUtility.UnloadPrefabContents(obj);}
        }
        AssetDatabase.SaveAssets();
        string report="Frames "+offset+" states "+machine.states.Length;
        var test=new GameObject("Owl clip check",typeof(SpriteRenderer));
        try{
            var player=test.AddComponent<Animator>();
            player.runtimeAnimatorController=ctrl;
            player.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            player.Rebind();
            int i=0;
            foreach(var state in machine.states){
                var clip=(AnimationClip)state.state.motion;
                var keys=AnimationUtility.GetObjectReferenceCurve(clip,AnimationUtility.GetObjectReferenceCurveBindings(clip).Single());
                foreach(var key in keys){
                    player.Play("Base Layer."+state.state.name,0,(key.time+.15f/clip.frameRate)/clip.length);
                    player.Update(0f);
                    if(!key.value||test.GetComponent<SpriteRenderer>().sprite!=key.value)throw new System.Exception("Sample "+clip.name+" time "+key.time+" expected "+key.value+" actual "+test.GetComponent<SpriteRenderer>().sprite);
                    i++;
                }
            }
            report+=" sampled "+i;
        }finally{Object.DestroyImmediate(test);}
        File.WriteAllText("Logs/OwlArt.txt",report);
    }
}
