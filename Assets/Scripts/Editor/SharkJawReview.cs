using UnityEngine;
using UnityEditor;
using System.IO;
[InitializeOnLoad]
static class SharkJawReview{
 static SharkJawReview(){EditorApplication.delayCall+=()=>EditorApplication.delayCall+=Render;}
 static void Render(){
 if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists("Logs/SharkJaw.once")||File.Exists("Logs/DuneArt.once"))return;
 var dz=Object.FindFirstObjectByType<DezzoMotion>();if(!dz)return;
 var scene=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
 try{
 var obj=new GameObject("Dezzo review");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(obj,scene);var camera=obj.AddComponent<Camera>();camera.enabled=false;
 camera.orthographic=true;camera.orthographicSize=.81f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.13f,.11f,.16f);
 var model=new GameObject("Shark");model.transform.localScale=new Vector3(.73f,.71f,.64f);
 var mat=new Material(Resources.Load<Shader>("DuneShark"));mat.SetFloat("_Floor",-5);
 var type=typeof(SandSharkVisual).Assembly.GetType("SandSharkShape");
 Transform Piece(string key){
 var go=new GameObject(key);go.transform.SetParent(model.transform,false);
 go.AddComponent<MeshFilter>().sharedMesh=(Mesh)type.GetProperty(key).GetValue(null);
 go.AddComponent<MeshRenderer>().sharedMaterial=mat;return go.transform;}
 Piece("Body");var jaw=Piece("Jaw");
 UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(model,scene);camera.scene=scene;
 var rt=RenderTexture.GetTemporary(480,320,24);
 var prev=RenderTexture.active;camera.targetTexture=rt;
 var tex=new Texture2D(960,640,TextureFormat.RGB24,false);
 for(int i=0;i<4;i++){
 jaw.localRotation=Quaternion.Euler(i%2==0?4:46,0,0);
 var target=model.transform.position+new Vector3(0,.1f,-.34f);
 camera.transform.position=target+Quaternion.Euler(0,new[]{90,90,42,42}[i],0)*new Vector3(0,.39f,4);
 camera.transform.LookAt(target);camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,480,320),i%2*480,i<2?320:0);
 }
 tex.Apply();File.WriteAllBytes("ArtSource/Dezzo3D/SharkJaw.png",tex.EncodeToPNG());camera.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);
 Object.DestroyImmediate(tex);Object.DestroyImmediate(mat);File.Delete("Logs/SharkJaw.once");
 }finally{UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);}
 }
}
