using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Camera))]
public sealed class CapitalSightlines : MonoBehaviour
{
    public Transform walker;
    Camera lens;
    readonly List<Renderer> obstacles=new List<Renderer>();
    readonly List<Renderer> hidden=new List<Renderer>();
    void Awake(){lens=GetComponent<Camera>();}
    public void Restore(){
        foreach(var r in hidden)if(r)r.shadowCastingMode=ShadowCastingMode.On;
        hidden.Clear();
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
        Restore();
        if(!walker)return;
        if(obstacles.Count==0){
            foreach(var root in gameObject.scene.GetRootGameObjects())
                foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
                    if(r.bounds.size.y>1.3f&&!r.transform.IsChildOf(walker))obstacles.Add(r);
        }
        var ray=new Ray(walker.position+Vector3.up*1.14f,-transform.forward);
        foreach(var r in obstacles){
            if(!r)continue;
            var bounds=r.bounds;
            bounds.Expand(.55f);
            if(!bounds.IntersectRay(ray,out float distance)||distance>30)continue;
            r.shadowCastingMode=ShadowCastingMode.ShadowsOnly;hidden.Add(r);
        }
    }
}
