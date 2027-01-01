using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;
using System.Collections.Generic;

internal static class CapitalOwl {
    const string log="Logs/CapitalOwl.txt";
    const string folder="Assets/Capital3D/Owl/";
    [MenuItem("Tools/Bleeding City/Install Owl in Capital3D")]
    static void Install(){
        var scene=SceneManager.GetActiveScene();
        if(scene.name!="Capital3D"||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var w=scene.GetRootGameObjects().Select(r=>r.GetComponent<IsometricStudyWalker>()).FirstOrDefault(t=>t);
        if(!w||!w.body||w.body.name!="Figure")return;
        bool save=!scene.isDirty;
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(folder+"Owl.prefab");
        var parts=source.GetComponentsInChildren<MeshFilter>().ToDictionary(f=>f.name.Replace(" ","_"));
        File.WriteAllText(log,string.Join("\n",parts.Select(p=>p.Key+" "+p.Value.sharedMesh.bounds))+"\n");
        var quill=parts["Featherblades"].sharedMesh.bounds.center;
        var root=new GameObject("Owl Walker");
        try{
            Transform Pivot(string name,Vector3 position,Transform parent){
                var p=new GameObject(name).transform;p.SetParent(parent,false);p.position=position;return p;
            }
            void Piece(string key,Transform parent){
                var src=parts[key];
                var t=new GameObject(key).transform;t.SetParent(parent,false);
                t.position=source.transform.InverseTransformPoint(src.transform.position);
                t.rotation=Quaternion.Inverse(source.transform.rotation)*src.transform.rotation;
                t.localScale=src.transform.lossyScale;
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=src.sharedMesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=src.GetComponent<MeshRenderer>().sharedMaterial;
            }
            var rig=Pivot("Rig",Vector3.zero,root.transform);
            Piece("Harness",rig);
            var head=Pivot("Neck",Vector3.up*1.44f,rig);
            Piece("Head",head);Piece("Ponytail",head);
            foreach(string side in new[]{"L","R"}){
                float sign=Mathf.Sign(parts["Arm_"+side].sharedMesh.bounds.center.x);
                var arm=Pivot("Shoulder "+side,new Vector3(sign*.19f,1.33f,0),rig);
                Piece("Arm_"+side,arm);
                if(side=="R")Piece("Featherblades",arm);
                Piece("Leg_"+side,Pivot("Hip "+side,new Vector3(sign*.08f,.93f,0),rig));
            }
            if(quill.z<0)rig.localRotation=Quaternion.Euler(0,180,0);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,folder+"OwlWalker.prefab");
            if(!prefab)return;
            var avatar=((GameObject)PrefabUtility.InstantiatePrefab(prefab,scene)).transform;
            avatar.SetParent(w.transform,false);
            avatar.localRotation=Quaternion.Euler(0,225,0);
            var old=w.body;
            Undo.RegisterCreatedObjectUndo(avatar.gameObject,"Install Owl");
            Undo.RecordObject(w,"Connect Owl");
            w.body=avatar;
            w.leftLeg=avatar.Find("Rig/Hip L");w.rightLeg=avatar.Find("Rig/Hip R");
            w.leftArm=avatar.Find("Rig/Shoulder L");w.rightArm=avatar.Find("Rig/Shoulder R");
            Undo.DestroyObjectImmediate(old.gameObject);
            EditorSceneManager.MarkSceneDirty(scene);
            if(save)save=EditorSceneManager.SaveScene(scene);
            File.AppendAllText(log,"Installed. Saved "+save+"\n");
        }finally{Object.DestroyImmediate(root);}
    }
}
