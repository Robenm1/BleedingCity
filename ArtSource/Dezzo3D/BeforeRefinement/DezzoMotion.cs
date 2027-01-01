using UnityEngine;

public sealed class DezzoMotion:MonoBehaviour{
 Transform l,r,a,b,cape,hood,glass;
 PlayerMovement movement;
 Vector3 last;
 float clock,cycle,run,dash,until;
 Quaternion heading;
 void Awake(){
  l=transform.Find("LegL");r=transform.Find("LegR");
  a=transform.Find("ArmL");b=transform.Find("ArmR");
  cape=transform.Find("Mantle");hood=transform.Find("Hood");glass=transform.Find("Hourglass");
  movement=GetComponentInParent<PlayerMovement>();
  heading=transform.localRotation;
 }
 void OnEnable(){last=transform.position;}
 void LateUpdate(){
  float dt=Time.deltaTime;clock+=dt;
  var p=transform.parent?transform.parent.position:transform.position;
  var d=p-last;last=p;d.y=0;
  if(d.sqrMagnitude>.000001f){
   cycle+=d.magnitude*2.7f;until=clock+.055f;heading=Quaternion.LookRotation(d);
  }
  run=Mathf.MoveTowards(run,clock<until?1:0,dt*9);
  dash=Mathf.MoveTowards(dash,movement&&movement.IsDashing()?1:0,dt*12);
  float s=run*Mathf.Sin(cycle)*(1-dash),breath=Mathf.Sin(clock*2.6f);
  transform.localRotation=Quaternion.RotateTowards(transform.localRotation,heading,dt*960);
  l.localRotation=Quaternion.Euler(31*s-28*dash,0,0);
  r.localRotation=Quaternion.Euler(-31*s+19*dash,0,0);
  a.localRotation=Quaternion.Euler(-17*s+37*dash,0,-6);
  b.localRotation=Quaternion.Euler(21*s-48*dash-9+3*breath,0,7);
  cape.localRotation=Quaternion.Euler(2+2*breath+13*run+17*dash,5*s,3*s);
  hood.localRotation=Quaternion.Euler(6*run+7*dash+2*breath,3*s,0);
  glass.localRotation=Quaternion.Euler(-8+13*s,0,-6+4*breath+8*s);
 }
}
