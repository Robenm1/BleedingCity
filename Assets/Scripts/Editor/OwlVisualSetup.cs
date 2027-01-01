using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.Rendering.Universal;
internal static class OwlVisualSetup {
    [MenuItem("Tools/Bleeding City/Preview gameplay Owl")]
    static void Preview(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        var scene=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
        var rt=RenderTexture.GetTemporary(720,320,24);
        var previous=RenderTexture.active;
        var img=new Texture2D(720,320,TextureFormat.RGB24,false);
        try{
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Owl/Owl.prefab");
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
            var view=obj.GetComponentInChildren<OwlGameplayVisual>();
            var go=new GameObject("Owl verification",typeof(Camera),typeof(UniversalAdditionalCameraData));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,scene);
            var cam=go.GetComponent<Camera>();cam.scene=scene;cam.orthographic=true;
            cam.orthographicSize=1.77f;cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.27f,.32f,.36f);
            cam.targetTexture=rt;cam.transform.position=new Vector3(0,.15f,-10);
            var origin=view.transform.localPosition;
            for(int i=0;i<3;i++){
                var clone=i==0?view: Object.Instantiate(view,obj.transform);
                clone.transform.localPosition=origin+Vector3.right*((i-1)*2.56f);
                clone.rig.localRotation=Quaternion.Euler(0,new[]{180,127,0}[i],0);
                if(i==1){clone.hipL.localRotation=Quaternion.Euler(25,0,0);clone.hipR.localRotation=Quaternion.Euler(-25,0,0);}
            }
            foreach(var canvas in obj.GetComponentsInChildren<Canvas>())canvas.enabled=false;
            cam.Render();RenderTexture.active=rt;
            img.ReadPixels(new Rect(0,0,720,320),0,0);img.Apply();
            File.WriteAllBytes("ArtSource/Owl3D/GameplayOwl.png",img.EncodeToPNG());
        }finally{
            RenderTexture.active=previous;
            UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);
            RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(img);
        }
    }
}

