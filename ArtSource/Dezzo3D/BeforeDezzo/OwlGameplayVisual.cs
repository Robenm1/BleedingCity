using UnityEngine;

// Visual poses only. Movement, attack timing and collision remain on the parent.
public sealed class OwlGameplayVisual : MonoBehaviour
{
    public SpriteRenderer spriteSource;
    public Transform rig, hipL, hipR, shoulderL, shoulderR, neck, tail;
    public float stride = 2.45f;
    PlayerMovement movement;
    OwlCloneAbility clone;
    bool onGround;
    Vector3 last, rest, hairRest;
    Quaternion facing, tailRest;
    float phase, blend, lean, clock, charge, movingUntil;
    float shot=-10, pull=-10, release=-10, swap=-10;
    Quaternion shotAim;
    Renderer leftLeg,rightLeg,leftArm,rightArm;
    Transform feather;
    static readonly Vector3 elbowPivot=new Vector3(0,1.04f,0);
    static readonly Vector3 palm=new Vector3(.305f,.913f,.015f);
    static Vector3 Grip(float bend)=>elbowPivot+Quaternion.Euler(bend,0,0)*(palm-elbowPivot);
    MaterialPropertyBlock block;
    static readonly int BendId=Shader.PropertyToID("_OwlBend");

    void Awake(){
        movement=GetComponentInParent<PlayerMovement>();
        clone=GetComponentInParent<OwlCloneAbility>();
        onGround=GetComponentInParent<CapitalOwlMotor>()!=null;
        rest=rig.localPosition;
        hairRest=tail.localPosition;
        tailRest=tail.localRotation;
        facing=rig.localRotation;
        block=new MaterialPropertyBlock();
        leftLeg=hipL.GetComponentInChildren<MeshRenderer>();
        rightLeg=hipR.GetComponentInChildren<MeshRenderer>();
        leftArm=shoulderL.GetComponentInChildren<MeshRenderer>();
        rightArm=shoulderR.Find("Arm_R")?.GetComponent<MeshRenderer>();
        var shooter=GetComponentInParent<OwlFeatherShooter>();
        var source=shooter && shooter.featherPrefab ? shooter.featherPrefab.transform.Find("Rose Plume") : null;
        if(source && rightArm){
            var old=shoulderR.Find("Featherblades");
            if(old)old.gameObject.SetActive(false);
            // Copy only the display mesh, never the projectile or its hitbox.
            feather=Instantiate(source,rig,false);
            feather.name="Owl hand feather";
            feather.localScale=new Vector3(.49f,.65f,.49f);
            feather.gameObject.layer=rightArm.gameObject.layer;
        }
    }
    void OnEnable(){
        last=transform.parent.position;
        spriteSource.forceRenderingOff=true;
    }
    void OnDisable(){
        if(spriteSource)spriteSource.forceRenderingOff=false;
    }
    static Quaternion Look(Vector2 d)=>Quaternion.Euler(0,Mathf.Atan2(d.x,d.y)*Mathf.Rad2Deg,0);
    public void Throw(Vector2 direction){
        shot=clock;
        shotAim=Look(direction);
    }
    public void Recall()=>pull=clock;
    public Quaternion Heading => Quaternion.Euler(0,rig.localEulerAngles.y,0);
    public void Freeze()=>release=clock;
    public void Exchange()=>swap=clock;

    void Bend(Renderer part,float height,float angle){
        if(!part)return;
        part.GetPropertyBlock(block);
        block.SetVector(BendId,new Vector4(height,angle*Mathf.Deg2Rad,0,0));
        part.SetPropertyBlock(block);
    }
    static float Ramp(float t,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
    static float Beat(float t,float peak,float end)=>Ramp(t,0,peak)*(1-Ramp(t,peak,end));

    void LateUpdate(){
        float dt=Time.deltaTime;
        var pos=transform.parent.position;
        var step=pos-last;
        Vector2 delta=onGround?new Vector2(step.x,step.z):(Vector2)step;
        last=pos;
        if(dt<=0)return;
        clock+=dt;
        bool dash=movement&&movement.IsDashing();
        float distance=delta.magnitude;
        if(distance>.0001f&&distance<Mathf.Max(1f,dt*40f)&&clock-swap>.06f){
            facing=Look(delta);
            movingUntil=clock+.055f;
            phase+=distance*2*Mathf.PI/Mathf.Max(.1f,stride);
        }
        blend=Mathf.MoveTowards(blend,clock<movingUntil?1:0,dt*9);
        lean=Mathf.MoveTowards(lean,dash?1:0,dt*(dash?18:6));
        charge=Mathf.MoveTowards(charge,clone&&clone.IsCharging?1:0,dt*7);
        float blink=Beat(clock-swap,.06f,.38f);
        float rush=Mathf.Max(lean,blink);
        float cast=Beat(clock-release,.09f,.44f)*(1-rush);
        float reach=Beat(clock-pull,.08f,.28f)*(1-rush);
        float draw=Beat(clock-pull-.12f,.12f,.42f)*(1-rush);
        float toss=Beat(clock-shot,.067f,.35f)*(1-rush)*(1-Mathf.Max(reach,draw));
        float summon=Mathf.Max(charge,cast)*(1-rush);
        float sprint=blend*(1-Mathf.Max(reach,draw))*(1-summon);
        toss*=(1-sprint)*(1-summon);
        float aim=(1-sprint)*(1-summon)*(1-Ramp(clock-shot,.16f,.44f))*(1-rush);
        if(blend<.05f&&aim>.9f)facing=shotAim;
        var heading=Quaternion.Slerp(facing,shotAim,aim);
        if(clone&&summon>0)heading=Quaternion.Slerp(heading,Look(clone.CastDirection),summon);
        float run=blend*(1-rush);
        float swing=Mathf.Sin(phase)*run, breath=Mathf.Sin(clock*2.7f);
        float twist=13*toss-10*cast+6*swing+28*blink;
        float pitch=(7+20*sprint)*run+39*rush+6*toss+8*cast-5*draw;
        var goal=heading*Quaternion.Euler(pitch,twist,2*swing-6*charge+5*draw);
        rig.localRotation=Quaternion.RotateTowards(rig.localRotation,goal,dt*1350);
        // Tilt around the pelvis, keeping the planted foot close to the floor.
        var pivot=Vector3.up*.93f;
        float lift=.055f*swing*swing+.009f*breath-.055f*rush-.032f*cast;
        rig.localPosition=rest+pivot-rig.localRotation*pivot+Vector3.up*lift;
        float strideSign=Vector3.Dot(heading*Vector3.forward,facing*Vector3.forward);
        float kneeL=7+36*Mathf.Max(0,Mathf.Cos(phase))*run+25*rush+13*cast;
        float kneeR=7+36*Mathf.Max(0,-Mathf.Cos(phase))*run+42*rush+13*cast;
        hipL.localRotation=Quaternion.Euler(25*swing*strideSign-pitch-kneeL*.52f-23*rush,-twist,-3);
        hipR.localRotation=Quaternion.Euler(-25*swing*strideSign-pitch-kneeR*.52f+25*rush,-twist,3);
        Bend(leftLeg,.48f,kneeL); Bend(rightLeg,.48f,kneeR);
        float back=Mathf.Max(sprint,rush);
        float elbow=17+43*draw;
        var left=Quaternion.Euler(breath*2-58*reach+14*draw+18*toss,0,-5-30*reach-21*draw-15*toss);
        left=Quaternion.Slerp(left,Quaternion.Euler(54+4*swing,0,-12),back);
        shoulderL.localRotation=Quaternion.Slerp(left,Quaternion.Euler(-90-pitch,0,10),summon);
        Bend(leftArm,1.04f,-Mathf.Lerp(Mathf.Lerp(elbow,7,back),4,summon));

        var arm=Quaternion.Euler(-breath*2-81*toss-56*reach+18*draw+10*cast,-14*toss,6+17*toss+30*reach+22*draw);
        arm=Quaternion.Slerp(arm,Quaternion.Euler(54-4*swing,0,12),sprint);
        const float folded=-110;
        // Bring the knuckles to the cheek using the same elbow pivot as the vertex shader.
        var hand=rightArm ? rightArm.transform.localPosition+Grip(folded) : Vector3.down;
        var guard=Quaternion.FromToRotation(hand,new Vector3(-.14f,.155f,.22f));
        shoulderR.localRotation=Quaternion.Slerp(arm,guard,rush);
        float right=Mathf.Lerp(-Mathf.Lerp(elbow,5,Mathf.Max(toss,sprint)),folded,rush);
        Bend(rightArm,1.04f,right);
        if(feather){
            var grip=rightArm.transform.TransformPoint(Grip(right));
            Vector3 axis=Vector3.Slerp(new Vector3(.76f,.58f,.30f),new Vector3(.21f,.31f,-1),sprint);
            axis=Vector3.Slerp(axis,new Vector3(-.87f,.52f,.18f),rush).normalized;
            var up=Vector3.Cross(new Vector3(0,-.65f,-1),axis);
            feather.localRotation=Quaternion.LookRotation(Vector3.Cross(-axis,up),up);
            feather.localPosition=rig.InverseTransformPoint(grip)-axis*.073f;
        }
        neck.localRotation=Quaternion.Euler(-pitch*.68f+breath*1.3f+6*cast,-twist*.8f,-2*swing+4*charge);
        var hair=Quaternion.Euler(5*breath-14*run-29*rush+9*cast,10*swing+16*draw,4*breath+7*swing);
        var tie=new Vector3(.10f,1.70f,-.06f);
        tail.localRotation=tailRest*hair;
        tail.localPosition=hairRest+tailRest*tie-tail.localRotation*tie;
    }
}

