using UnityEngine;

// Translate the existing controller's displacement into the capital camera's ground plane.

[DefaultExecutionOrder(-50)]
public sealed class CapitalOwlMotor : MonoBehaviour {
    public Camera view;
    CharacterController controller;
    Vector3 offset;
    void Awake(){
        controller=GetComponentInParent<CharacterController>();
        offset=view.transform.position-transform.position;
    }
    public Vector3 Ground(Vector2 screen){
        return Quaternion.Euler(0,view.transform.eulerAngles.y,0)*new Vector3(screen.x,0,screen.y);
    }
    public void Step(Vector2 displacement){
        SyncSwap();
        if(controller.enabled)controller.Move(Ground(displacement)+Vector3.down*(3*Time.fixedDeltaTime));
    }
    // Clone swaps reposition the gameplay root. Move the collision parent to match.
    void SyncSwap(){
        if(transform.localPosition.sqrMagnitude<.000001f)return;
        var target=transform.position;
        controller.enabled=false;
        controller.transform.position=target;
        transform.localPosition=Vector3.zero;
        controller.enabled=true;
    }
    void LateUpdate(){
        SyncSwap();
        view.transform.position=Vector3.Lerp(view.transform.position,transform.position+offset,1-Mathf.Exp(-11*Time.deltaTime));
    }
}
