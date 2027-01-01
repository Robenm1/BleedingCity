using UnityEngine;
using UnityEngine.Rendering;

public sealed class SandSharkVisual : MonoBehaviour
{
    Transform body,jaw,patch;
    static Material sand;
    Material hide;
    ParticleSystem grit;
    static Material dust;
    float phase,rise,impact=10,ground;
    Vector3 facing,attackDir;
    void Awake(){
        var shader=Resources.Load<Shader>("DuneShark");
        hide=new Material(shader);
        if(!dust){dust=new Material(shader);dust.SetFloat("_Floor",-10000);}
        Transform Piece(string label,Mesh mesh,Transform parent){
            var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(parent,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.GetComponent<MeshRenderer>();renderer.sharedMaterial=hide;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            return go.transform;
        }
        body=Piece("Amber sand shark",SandSharkShape.Body,transform);
        jaw=Piece("Bite",SandSharkShape.Jaw,body);
        body.localScale=new Vector3(.73f,.71f,.64f);
        if(!sand)sand=new Material(Resources.Load<Shader>("SharkSand"));
        patch=Piece("Churning sand",SandSharkShape.Patch,transform);
        patch.GetComponent<MeshRenderer>().sharedMaterial=sand;
        var wake=new GameObject("Sand wake");wake.transform.SetParent(transform,false);
        grit=wake.AddComponent<ParticleSystem>();grit.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=grit.main;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.maxParticles=110;main.loop=true;main.startLifetime=.28f;main.gravityModifier=1.6f;
        var emission=grit.emission;emission.enabled=false;
        var shape=grit.shape;shape.enabled=false;
        var renderer=grit.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=dust;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        var size=grit.sizeOverLifetime;size.enabled=true;
        size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
        grit.Play();
    }
    void OnDestroy(){if(hide)Destroy(hide);}
    float grains;
    void Spray(int count,float scale){
        for(int i=0;i<count;i++){
            // Deterministic dispersion keeps visual randomness out of combat rolls.
            grains+=2.39996f;
            float t=.5f+.5f*Mathf.Sin(grains*3.13f);
            var side=new Vector3(Mathf.Cos(grains),0,Mathf.Sin(grains));
            var p=transform.position-.31f*facing+side*.13f;p.y=ground+.04f;
            var seed=new ParticleSystem.EmitParams{
                position=p,velocity=(side*(.54f+t)+Vector3.up*(.45f+1.12f*t))*scale-facing*.78f,
                startSize=.032f+.055f*t,startLifetime=.14f+.16f*t,
                startColor=Color.Lerp(new Color(.72f,.32f,.068f),new Color(1,.83f,.32f),t)
            };
            grit.Emit(seed,1);
        }
    }
    public void Snap(){
        impact=0;attackDir=facing;Spray(25,2.4f);
    }
    public void Swim(DezzoShark.State state,Vector2 velocity,Transform target,float range,int index){
        float dt=Time.deltaTime;
        if(dt<=0)return;
        var p=transform.position;
        ground=p.y-.06f;
        if(Physics.Raycast(p+Vector3.up*.39f,Vector3.down,out var hit,1.3f,1,QueryTriggerInteraction.Ignore)&&hit.normal.y>.65f)
            ground=hit.point.y;
        hide.SetFloat("_Floor",ground+.006f);
        phase+=dt*(10+velocity.magnitude*.75f);
        hide.SetFloat("_Swim",phase+index*Mathf.PI);
        var dir=new Vector3(velocity.x,0,velocity.y);
        float leap=0;
        if(target&&(state==DezzoShark.State.Seek||state==DezzoShark.State.BiteWindup)){
            dir=target.position-p;dir.y=0;
            leap=Mathf.SmoothStep(0,1,Mathf.InverseLerp(range+Mathf.Max(1.7f,velocity.magnitude*.226f),range,dir.magnitude));
            if(state==DezzoShark.State.BiteWindup)leap=1;
        }
        if(dir.sqrMagnitude<.0001f)dir=facing==Vector3.zero?Vector3.forward:facing;
        if(facing==Vector3.zero)facing=dir.normalized;
        facing=Vector3.RotateTowards(facing,dir.normalized,dt*(leap>0?24:12),1);
        if(rise<.25f&&leap>=.25f)Spray(18,1.9f);
        rise=leap;
        float height=-.321f+.012f*Mathf.Sin(phase*.52f)+1.225f*leap;
        float pitch=-leap*(14+32*Mathf.Sin(leap*Mathf.PI));
        float gape=7+39*leap;
        Vector3 heading=facing;
        if(impact<.47f){
            float t=Mathf.Clamp01(impact/.29f);
            height=.904f-1.82f*t*t;
            pitch=Mathf.Lerp(-14,62,t);
            gape=4+4*Mathf.Sin(t*Mathf.PI);
            heading=Vector3.Slerp(attackDir,facing,Mathf.SmoothStep(0,1,t));
            if(impact<.205f&&impact+dt>=.205f)Spray(25,2);
            if(impact>.29f)height=Mathf.Lerp(-.916f,-.321f,Mathf.SmoothStep(0,1,(impact-.29f)/.18f));
            if(impact>.29f)pitch=Mathf.Lerp(62,0,(impact-.29f)/.18f);
        }
        impact+=dt;
        // Center the swim ripple under the fin. Extend the shorter jaw on contact.
        float strike=impact<.47f ? 1-Mathf.SmoothStep(0,1,impact/.21f) : leap;
        hide.SetFloat("_Surface",.72f*(1-strike)*Mathf.SmoothStep(0,1,impact/.46f));
        body.position=new Vector3(p.x,ground+height,p.z)+heading*(.38f*strike);
        patch.position=new Vector3(p.x,ground+.036f+index*.001f,p.z)-heading*.305f;
        patch.rotation=Quaternion.LookRotation(heading);
        float swell=1+.22f*strike+.038f*Mathf.Sin(phase);
        patch.localScale=new Vector3(.435f,1,.69f)*swell;
        body.rotation=Quaternion.LookRotation(heading)*Quaternion.Euler(pitch,0,5*Mathf.Sin(phase));
        jaw.localRotation=Quaternion.Euler(gape,0,0);
        if(height<.07f&&height>-.45f){
            wakeBudget+=dt*34;
            int n=Mathf.FloorToInt(wakeBudget);wakeBudget-=n;Spray(Mathf.Min(n,10),.65f);
        }
    }
    float wakeBudget;
}
