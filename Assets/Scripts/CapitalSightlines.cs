using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Camera))]
public sealed class CapitalSightlines : MonoBehaviour
{
    public Transform walker;
    [Min(.1f)] public float clearRadius=1.12f;
    [Min(.01f)] public float fadeWidth=.95f;
    Camera lens;
    Material original,cut;
    readonly List<MeshRenderer> obstacles=new List<MeshRenderer>();
    void Awake(){lens=GetComponent<Camera>();if(!GetComponent<CapitalPixels>())gameObject.AddComponent<CapitalPixels>();}
    public void Restore(){
        foreach(var r in obstacles)if(r&&r.sharedMaterial==cut)r.sharedMaterial=original;
        obstacles.Clear();
        if(cut){
            if(Application.isPlaying)Destroy(cut);else DestroyImmediate(cut);
        }
        cut=null;
    }
    void OnDisable()=>Restore();
    void LateUpdate(){
        if(Mouse.current!=null){
            float wheel=Mouse.current.scroll.ReadValue().y;
            if(wheel!=0)lens.orthographicSize=Mathf.Clamp(lens.orthographicSize-Mathf.Sign(wheel)*.7f,5.5f,14);
        }
        Refresh();
    }
    public void Refresh(){
        if(!walker){Restore();return;}
        if(!cut){
            var shader=Resources.Load<Shader>("CapitalSightline");
            if(!shader||!shader.isSupported)return;
            foreach(var root in gameObject.scene.GetRootGameObjects())
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
                if(r.bounds.size.y<1.25f||r.transform.IsChildOf(walker))continue;
                var mat=r.sharedMaterial;
                if(!mat||mat.name!="Capital")continue;
                if(!cut){
                    original=mat;
                    cut=new Material(shader){hideFlags=HideFlags.HideAndDontSave,enableInstancing=mat.enableInstancing};
                    cut.SetTexture("_BaseMap",mat.GetTexture("_BaseMap"));
                    cut.SetTexture("_EmissionMap",mat.GetTexture("_EmissionMap"));
                    cut.SetColor("_BaseColor",mat.GetColor("_BaseColor"));
                    cut.SetColor("_EmissionColor",mat.GetColor("_EmissionColor"));
                    cut.SetFloat("_Metallic",mat.GetFloat("_Metallic"));
                    cut.SetFloat("_Smoothness",mat.GetFloat("_Smoothness"));
                }
                if(mat!=original)continue;
                obstacles.Add(r);r.sharedMaterial=cut;
            }
        }
        if(!cut)return;
        var p=walker.position+Vector3.up*.92f;
        cut.SetVector("_WalkerCut",new Vector4(p.x,p.y,p.z,clearRadius));
        cut.SetFloat("_Feather",fadeWidth);
    }
}

