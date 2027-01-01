using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(150)]
[RequireComponent(typeof(PlayerMovement))]
public sealed class OwlDashTrail3D : MonoBehaviour
{
    [Min(.05f)] public float spacing=.65f;
    [Min(.01f)] public float lifetime=.18f;
    [Range(0,1)] public float opacity=.47f;
    public Color core=new Color(.91f,.08f,.48f);
    public Color rim=new Color(.28f,.86f,1f);
    const int Capacity=8;
    sealed class Sample {
        public GameObject root;
        public MeshRenderer[] parts;
        public float age;
    }
    readonly Sample[] pool=new Sample[Capacity];
    MeshFilter[] source;
    PlayerMovement movement;
    Material material;
    MaterialPropertyBlock block;
    Vector3 last;
    int next;
    bool tracking;

    void Awake(){
        movement=GetComponent<PlayerMovement>();
        var model=GetComponentInChildren<OwlGameplayVisual>();
        var shader=Resources.Load<Shader>("OwlEcho");
        if(!model||!shader){enabled=false;return;}
        source=model.GetComponentsInChildren<MeshFilter>();
        material=new Material(shader);
        material.SetTexture("_Paint",source[0].GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_BaseMap"));
        block=new MaterialPropertyBlock();
        for(int i=0;i<Capacity;i++){
            var s=pool[i]=new Sample{root=new GameObject("Owl dash echo"),parts=new MeshRenderer[source.Length]};
            s.root.SetActive(false);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(s.root,gameObject.scene);
            for(int j=0;j<source.Length;j++){
                var piece=new GameObject(source[j].name);
                piece.layer=source[j].gameObject.layer;
                piece.transform.SetParent(s.root.transform,false);
                piece.AddComponent<MeshFilter>().sharedMesh=source[j].sharedMesh;
                var r=s.parts[j]=piece.AddComponent<MeshRenderer>();
                r.sharedMaterial=material;
                r.shadowCastingMode=ShadowCastingMode.Off;
                r.receiveShadows=false;
                r.lightProbeUsage=LightProbeUsage.Off;
                r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                r.sortingOrder=model.spriteSource.sortingOrder-1;
                r.sortingLayerID=model.spriteSource.sortingLayerID;
            }
        }
    }
    void OnEnable(){movement.OnDashStarted+=Begin;}
    void Begin(){
        tracking=true;
        last=transform.position;
        Capture(Vector3.zero);
    }
    void Capture(Vector3 offset){
        var s=pool[next];
        next=(next+1)%Capacity;
        for(int j=0;j<source.Length;j++){
            var t=source[j].transform;
            var dst=s.parts[j].transform;
            dst.SetPositionAndRotation(t.position+offset,t.rotation);
            dst.localScale=t.lossyScale;
        }
        s.age=0;
        s.root.SetActive(true);
    }
    void LateUpdate(){
        if(Time.deltaTime<=0)return;
        // Only a successful dash starts sampling. A normal step or a clone swap never does.
        if(tracking&&movement.IsDashing()){
            var pos=transform.position;
            var delta=pos-last;
            float step=Mathf.Max(.05f,spacing);
            int count=Mathf.Min(Capacity,Mathf.FloorToInt(delta.magnitude/step));
            for(int i=0;i<count;i++){
                last+=delta.normalized*step;
                Capture(last-pos);
            }
        }else tracking=false;
        foreach(var s in pool){
            if(!s.root.activeSelf)continue;
            float fade=1-s.age/Mathf.Max(.01f,lifetime);
            if(fade<=0){s.root.SetActive(false);continue;}
            block.SetColor("_Core",core);block.SetColor("_Rim",rim);
            block.SetFloat("_Opacity",opacity*fade*fade);
            foreach(var r in s.parts)r.SetPropertyBlock(block);
            s.age+=Time.deltaTime;
        }
    }
    void OnDisable(){
        if(movement)movement.OnDashStarted-=Begin;
        tracking=false;
        foreach(var s in pool)if(s!=null&&s.root)s.root.SetActive(false);
    }
    void OnDestroy(){
        foreach(var s in pool)if(s!=null&&s.root)Destroy(s.root);
        if(material)Destroy(material);
    }
}
