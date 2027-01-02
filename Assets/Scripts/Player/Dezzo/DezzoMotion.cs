using UnityEngine;

public sealed class DezzoMotion:MonoBehaviour{
 Transform l,r,a,b,cape,hood,glass;
 Transform scarf;
 SandRepulseAbility sand;
 DezzoSharkManager sharks;
 bool casting;
 float flutter, sway,velocity;
 PlayerMovement movement;
 Vector3 last;
 float clock,cycle,run,dash,until;
 Quaternion heading;
 void Awake(){
  l=transform.Find("LegL");r=transform.Find("LegR");
  a=transform.Find("ArmL");b=transform.Find("ArmR");
  cape=transform.Find("Mantle");hood=transform.Find("Hood");glass=transform.Find("Hourglass");
  scarf=transform.Find("Cowl");
  sand=GetComponentInParent<SandRepulseAbility>();
  sharks=GetComponentInParent<DezzoSharkManager>();
  movement=GetComponentInParent<PlayerMovement>();
  if(movement && !GetComponent<DezzoSandStep>())gameObject.AddComponent<DezzoSandStep>();
  heading=transform.localRotation;
 }
 void OnEnable(){last=transform.parent?transform.parent.position:transform.position;}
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
  bool active=(sand&&sand.IsOnCooldown)||(sharks&&sharks.overdriveActive);
  if(active&&!casting)flutter=1;
  casting=active;
  flutter=Mathf.MoveTowards(flutter,0,dt*2);
  sway=Mathf.SmoothDamp(sway,run+dash+flutter,ref velocity,.14f,30,dt);
  float wind=Mathf.Sin(clock*4.1f);
  cape.localRotation=Quaternion.Euler(1+1.25f*breath+9*sway,3*s+2*sway*wind,2*s+1.5f*wind);
  scarf.localRotation=Quaternion.Euler(1.3f*breath+4*dash+2*flutter,2*wind+2*s,1.3f*s-2*flutter);
  hood.localRotation=Quaternion.Euler(6*run+7*dash+2*breath,3*s,0);
  glass.localRotation=Quaternion.Euler(-8+13*s,0,-6+4*breath+8*s);
 }
}
