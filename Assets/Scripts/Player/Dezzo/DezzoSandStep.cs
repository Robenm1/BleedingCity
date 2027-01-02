using UnityEngine;
using UnityEngine.Rendering;

// Only the visual rig dissolves. The player and ability colliders keep their normal timing.
[DefaultExecutionOrder(80)]
public sealed class DezzoSandStep : MonoBehaviour
{
    const int Core=400, Count=640;
    struct Grain {
        public Transform part;
        public Vector3 local;
        public float seed,angle,spread;
        public Color32 tint;
    }
    readonly Grain[] samples=new Grain[Count];
    readonly ParticleSystem.Particle[] particles=new ParticleSystem.Particle[Count];
    PlayerMovement motor;
    ParticleSystem sand;
    Material dust;
    MeshRenderer[] parts;
    MaterialPropertyBlock block;
    Vector3 origin,direction,landing;
    float elapsed,returnTime;
    bool running,returning;
    static readonly int Dissolve=Shader.PropertyToID("_SandStep");

    void Awake(){
        motor=GetComponentInParent<PlayerMovement>();
        parts=GetComponentsInChildren<MeshRenderer>();
        block=new MaterialPropertyBlock();
        var filters=GetComponentsInChildren<MeshFilter>();
        var vertices=new Vector3[filters.Length][];
        for(int i=0;i<filters.Length;i++)vertices[i]=filters[i].sharedMesh.vertices;
        var random=new System.Random(1351);
        float Next()=>(float)random.NextDouble();
        for(int i=0;i<Count;i++){
            int k=random.Next(filters.Length);
            float tone=Next();
            samples[i]=new Grain{part=filters[k].transform,local=vertices[k][random.Next(vertices[k].Length)],
                seed=Next(),angle=Next()*6.28318f,spread=Next(),
                tint=tone<.32f?new Color32(101,53,28,255):tone<.76f?new Color32(217,133,43,255):new Color32(255,215,119,255)};
        }
        var go=new GameObject("Sand step grains");
        go.transform.SetParent(transform,false);
        sand=go.AddComponent<ParticleSystem>();sand.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=sand.main;main.playOnAwake=false;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.maxParticles=Count;main.loop=true;
        var emission=sand.emission;emission.enabled=false;
        var shape=sand.shape;shape.enabled=false;
        var renderer=go.GetComponent<ParticleSystemRenderer>();
        dust=new Material(Resources.Load<Shader>("SandStep"));
        renderer.sharedMaterial=dust;renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
    }
    void OnEnable(){if(motor)motor.OnDashStarted+=StartStep;}
    void OnDisable(){
        if(motor)motor.OnDashStarted-=StartStep;
        if(running)Finish();
    }
    void OnDestroy(){if(dust)Destroy(dust);}
    void StartStep(){
        origin=landing=transform.position;direction=transform.forward;
        elapsed=returnTime=0;running=true;returning=false;
        sand.Play();
    }
    void SetMask(float amount){
        foreach(var r in parts){
            if(!r)continue;
            r.GetPropertyBlock(block);
            block.SetVector(Dissolve,new Vector4(amount,transform.position.y,0,0));
            r.SetPropertyBlock(block);
        }
    }
    void Finish(){
        running=false;
        SetMask(0);
        if(sand)sand.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
    }
    void LateUpdate(){
        if(!running||Time.deltaTime<=0)return;
        float dt=Time.deltaTime;
        elapsed+=dt;
        if(!returning){
            landing=transform.position;
            var displacement=landing-origin;displacement.y=0;
            if(displacement.sqrMagnitude>.0001f)direction=displacement.normalized;
            returning=!motor.IsDashing();
        }
        if(returning)returnTime+=dt;
        if(returnTime>=.34f){Finish();return;}
        float scatter=Mathf.SmoothStep(0,1,elapsed/.045f);
        float reform=Mathf.SmoothStep(0,1,returnTime/.145f);
        float amount=scatter*(1-reform);
        SetMask(amount);
        Vector3 side=Vector3.Cross(Vector3.up,direction);
        int n=0;
        for(int i=0;i<Count;i++){
            var g=samples[i];
            float radius=.12f+.4f*g.spread;
            float a=g.angle+elapsed*15;
            var swirl=side*Mathf.Cos(a)+direction*Mathf.Sin(a);
            float scale;
            Vector3 position;
            if(i<Core){
                if(amount<.001f)continue;
                var skin=g.part.TransformPoint(g.local);
                float y=.1f+g.seed*g.seed*1.03f;
                var plume=transform.position+swirl*radius+Vector3.up*y-direction*(1-g.seed)*.58f;
                position=Vector3.Lerp(skin,plume,amount);
                scale=(.046f+.081f*g.spread)*Mathf.Sqrt(amount);
            }else{
                float life=1-Mathf.SmoothStep(0,1,(returnTime+.08f*(1-g.seed))/.32f);
                if(life<.01f)continue;
                float height=.04f+g.spread*g.spread*(.64f+.65f*(1-g.seed))*life;
                position=Vector3.Lerp(origin,landing,g.seed)+swirl*radius*(.54f+returnTime*3)+Vector3.up*height;
                scale=(.032f+.087f*g.spread)*life*scatter;
            }
            particles[n++]=new ParticleSystem.Particle{
                position=position,startSize=scale,startColor=g.tint,
                rotation=a*57.2958f,startLifetime=1,remainingLifetime=1
            };
        }
        sand.SetParticles(particles,n);
    }
}
