using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class IsometricStudyWalker : MonoBehaviour
{
    public Camera view;
    public Transform body,leftLeg,rightLeg,leftArm,rightArm;
    public float speed=4.4f;
    CharacterController motor;
    Vector3 offset;
    float phase,weight;
    void Awake(){
        motor=GetComponent<CharacterController>();
        offset=view.transform.position-transform.position;
    }
    void Update(){
        var k=Keyboard.current;
        Vector2 input=Vector2.zero;
        if(k!=null){
            if(k.aKey.isPressed||k.leftArrowKey.isPressed)input.x--;
            if(k.dKey.isPressed||k.rightArrowKey.isPressed)input.x++;
            if(k.wKey.isPressed||k.upArrowKey.isPressed)input.y++;
            if(k.sKey.isPressed||k.downArrowKey.isPressed)input.y--;
        }
        if(Gamepad.current!=null)input+=Gamepad.current.leftStick.ReadValue();
        input=Vector2.ClampMagnitude(input,1);
        Vector3 dir=Quaternion.Euler(0,view.transform.eulerAngles.y,0)*new Vector3(input.x,0,input.y);
        float dt=Time.deltaTime;
        var start=transform.position;
        motor.Move((dir*speed+Vector3.down*3)*dt);
        if(dir.sqrMagnitude>.01f)body.rotation=Quaternion.RotateTowards(body.rotation,Quaternion.LookRotation(dir),dt*810);
        var travel=Vector3.ProjectOnPlane(transform.position-start,Vector3.up).magnitude;
        phase+=travel*3.1f;
        weight=Mathf.MoveTowards(weight,travel>.0001f?1:0,dt*10);
        float swing=Mathf.Sin(phase)*weight*29;
        leftLeg.localRotation=Quaternion.Euler(swing,0,0);
        rightLeg.localRotation=Quaternion.Euler(-swing,0,0);
        leftArm.localRotation=Quaternion.Euler(-swing*.65f,0,0);
        rightArm.localRotation=Quaternion.Euler(swing*.65f,0,0);
        body.localPosition=Vector3.up*(Mathf.Abs(Mathf.Sin(phase))*weight*.055f);
    }
    void LateUpdate(){
        view.transform.position=Vector3.Lerp(view.transform.position,transform.position+offset,1-Mathf.Exp(-11*Time.deltaTime));
    }
}
