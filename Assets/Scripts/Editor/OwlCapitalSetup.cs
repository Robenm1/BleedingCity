using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Linq;

internal static class OwlCapitalSetup {
    [MenuItem("Tools/Bleeding City/Check Capital Owl")]
    static void Check(){
        var scene=SceneManager.GetSceneByPath("Assets/Scenes/Capital3D.unity");
        if(!scene.isLoaded)return;
        var owls=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<OwlGameplayVisual>(true)).ToArray();
        if(owls.Length!=1){Debug.LogError("Expected one Owl, found "+owls.Length);return;}
        var v=owls[0];
        var motor=v.GetComponentInParent<CapitalOwlMotor>();
        if(!motor||!motor.view||!motor.GetComponentInParent<CharacterController>()||
           v.transform.lossyScale!=Vector3.one||v.transform.up!=Vector3.up)
            Debug.LogError("Check Owl scale, orientation, camera and collision parent.",v);
        else Debug.Log("One upright Owl at the original 1:1 scale.",v);
    }
}
