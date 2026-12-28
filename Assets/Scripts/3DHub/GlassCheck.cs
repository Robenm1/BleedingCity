#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Reflection;
using System.IO;
public class GlassCheck : MonoBehaviour {
 [InitializeOnLoadMethod]static void Queue(){EditorApplication.delayCall+=Begin;}
 static void Begin(){
 var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(EditorApplication.isPlayingOrWillChangePlaymode||s.name!="DetectiveHub"||s.isDirty||SessionState.GetBool("GlassPreview2A",false))return;
 SessionState.SetBool("GlassPreview2A",true);
 SessionState.SetBool("RunGlassPreview2",true);
 EditorApplication.EnterPlaymode();}
 [RuntimeInitializeOnLoadMethod]static void Boot(){
 if(!SessionState.GetBool("RunGlassPreview2",false))return;
 SessionState.SetBool("RunGlassPreview2",false);
 new GameObject("Test").AddComponent<GlassCheck>();}
 IEnumerator Start(){
 yield return new WaitForSeconds(.65f);
 var w=FindFirstObjectByType<WardLift>();
 var pc=FindFirstObjectByType<BasementTerminal>();
 var fps=FindFirstObjectByType<DetectiveFirstPersonController>();
 var cc=fps.GetComponent<CharacterController>();
 var cam=fps.GetComponentInChildren<Camera>();
 void Move(Transform root,Vector3 pos,float yaw){
 cc.enabled=false;fps.transform.SetPositionAndRotation(root.TransformPoint(pos),Quaternion.Euler(0,yaw,0));cc.enabled=true;}
 void Shot(string n){
 var rt=n=="desk"?cam.targetTexture:(RenderTexture)pc.display.sharedMaterial.GetTexture("_BaseMap");
 var old=RenderTexture.active;RenderTexture.active=rt;
 var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
 tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
 File.WriteAllBytes("Temp/Glass"+n+".png",tex.EncodeToPNG());Destroy(tex);RenderTexture.active=old;}

 var lib=FindFirstObjectByType<CassetteLibrary>();
 var flags=BindingFlags.Instance|BindingFlags.NonPublic;
 typeof(CassetteLibrary).GetMethod("Open",flags).Invoke(lib,null);
 yield return new WaitForSeconds(.3f);
 var key=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
 key.MakeCurrent();
 UnityEngine.InputSystem.InputSystem.QueueStateEvent(key,new UnityEngine.InputSystem.LowLevel.KeyboardState(UnityEngine.InputSystem.Key.Escape));
 string details="";
 for(int i=0;i<15;i++){
 yield return null;
 if(key.escapeKey.wasPressedThisFrame)details+=" ESC received";
 }
 details+=" focus="+Application.isFocused+" open="+typeof(CassetteLibrary).GetField("open",flags).GetValue(lib);
 UnityEngine.InputSystem.InputSystem.RemoveDevice(key);
 if(!fps.enabled)typeof(CassetteLibrary).GetMethod("Close",flags).Invoke(lib,null);
 yield return new WaitForSeconds(.35f);
 File.WriteAllText("Temp/Glass2.log",details+" cursor "+Cursor.lockState+" visible "+Cursor.visible+" walking "+fps.enabled);
 pc.BeginPreview(cam);
 pc.Arrive();
 Move(pc.transform,new Vector3(0,.1f,3.54f),180);
 yield return new WaitForSeconds(1.5f);
 typeof(BasementTerminal).GetMethod("ApplyCassette",flags).Invoke(pc,new object[]{null});
 yield return new WaitForSeconds(.3f);
 Shot("idle");
 typeof(CassetteLibrary).GetMethod("Remember",flags).Invoke(lib,new object[]{1,false});
 yield return new WaitForSeconds(.45f);
 Shot("deck");Shot("desk");
 EditorApplication.ExitPlaymode();
 }
}
#endif