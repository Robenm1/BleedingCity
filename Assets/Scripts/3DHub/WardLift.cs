using UnityEngine;
using UnityEngine.InputSystem;

public sealed class WardLift : MonoBehaviour
{
    public Transform leftDoor, rightDoor;
    public Light faulty;
    public Renderer tube;
    [Range(0,1)] public float flickerDepth = 1f;
    [Range(.2f,1f)] public float corridorBrightness = 1f;
    [Min(.5f)] public float buttonRange = 1.8f;
    // Local to the baked Ward07 model, on the right-hand call plate.
    [SerializeField] private Vector3 button = new Vector3(1.43f,1.39f,5.79f);

    private Transform player;
    private Camera view;
    private bool called, prompt;
    private float travel;
    private Light entry;
    private Renderer entryTube;
    private float brightness, entryBrightness;
    private readonly Ballast hallCircuit = new Ballast(17, 1.35f);
    private readonly Ballast entryCircuit = new Ballast(71, 3.8f);

    // Relay opens instantly, attempts a weak strike, then latches back on.
    private sealed class Ballast
    {
        private readonly System.Random random;
        private float remaining;
        private int stage;
        private float output = 1f;
        public Ballast(int seed, float delay)
        {
            random = new System.Random(seed);
            remaining = delay;
        }
        private float Between(float low, float high) => low + (high-low)*(float)random.NextDouble();
        public float Tick(float dt, float depth)
        {
            remaining -= dt;
            if (remaining <= 0f)
            {
                switch (stage)
                {
                    case 0:
                        output = 0f;
                        remaining = Between(.15f,.52f);
                        stage = random.Next(3) == 0 ? 3 : 1;
                        break;
                    case 1:
                        output = Between(.32f,.74f);
                        remaining = Between(.075f,.15f);
                        stage = 2;
                        break;
                    case 2:
                        output = 0f;
                        remaining = Between(.21f,.9f);
                        stage = 3;
                        break;
                    default:
                        output = 1f;
                        remaining = Between(2.4f,6.7f);
                        stage = 0;
                        break;
                }
            }
            return 1f - depth*(1f-output);
        }
    }

    private MaterialPropertyBlock block;
    private Color cold, entryColor;

    void Start()
    {
        basement = FindFirstObjectByType<BasementTerminal>();
        if(basement)FitCar();
        var detective = FindFirstObjectByType<DetectiveFirstPersonController>();
        if (detective)
        {
            player = detective.transform;
            view = detective.GetComponentInChildren<Camera>();
            if (view) view.nearClipPlane = Mathf.Min(view.nearClipPlane,.04f);
        }
        entry = transform.Find("Entry strip")?.GetComponent<Light>();
        entryTube = transform.Find("Infirmary lights")?.GetComponent<Renderer>();
        brightness = faulty.intensity;
        block = new MaterialPropertyBlock();
        cold = tube.sharedMaterial.GetColor("_EmissionColor");
        if (entry && entryTube)
        {
            entryBrightness = entry.intensity;
            entryColor = entryTube.sharedMaterial.GetColor("_EmissionColor");
        }
    }

    // The exported light and sign batches each span both the landing and car.
    // Split at the empty gap between their disconnected pieces.
    readonly System.Collections.Generic.List<Mesh> generated = new();
    readonly System.Collections.Generic.List<Material> finishes = new();
    Transform carLamp;
    GameObject[] bars;
    Light passing;
    AudioClip rideSound;
    AudioSource motor;
    Transform callKey, carKey;
    Material steel, enamel, dark, amber, lit;
    Mesh Section(Mesh mesh,bool rear)
    {
        var v=mesh.vertices;
        var ix=mesh.triangles;
        var keep=new System.Collections.Generic.List<int>();
        for(int i=0;i<ix.Length;i+=3)
            if ((v[ix[i]].z>6.6f)==rear)
            {keep.Add(ix[i]);keep.Add(ix[i+1]);keep.Add(ix[i+2]);}
        var result=Instantiate(mesh);
        result.triangles=keep.ToArray();
        generated.Add(result);
        return result;
    }

    Material Finish(int tile,Color tint,float glow=0)
    {
        var m=new Material(leftDoor.GetComponent<Renderer>().sharedMaterial);
        float width=m.GetTexture("_BaseMap").width;
        m.SetTextureScale("_BaseMap",new Vector2(29f/width,27f/512f));
        m.SetTextureOffset("_BaseMap",new Vector2((257.5f+32*(tile%8))/width,(386.5f+32*(tile/8))/512f));
        m.SetColor("_BaseColor",tint);
        if(glow>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",tint.linear*glow);}
        finishes.Add(m);
        return m;
    }
    Transform Trim(Transform root,string label,Material finish,float x,float y,float z,float w,float h,float d,bool round=false)
    {
        var g=GameObject.CreatePrimitive(round?PrimitiveType.Cylinder:PrimitiveType.Cube);
        g.name=label;
        g.transform.SetParent(root,false);
        g.transform.localPosition=new Vector3(x,y,z);
        g.transform.localScale=round?new Vector3(w,d*.5f,w):new Vector3(w,h,d);
        if(round)g.transform.localRotation=Quaternion.Euler(90,0,0);
        g.GetComponent<Collider>().enabled=false;
        Destroy(g.GetComponent<Collider>());
        g.GetComponent<Renderer>().sharedMaterial=finish;
        return g.transform;
    }

    Transform Panel(Transform root)
    {
        Trim(root,"Brushed bezel",steel,0,0,0,.29f,.49f,.074f);
        Trim(root,"Recess",dark,0,0,-.041f,.258f,.455f,.018f);
        Trim(root,"Faceplate",enamel,0,0,-.052f,.237f,.428f,.012f);
        foreach(int s in new[]{-1,1}){
            foreach(int j in new[]{-1,1})
                Trim(root,"Rivet",steel,s*.097f,j*.19f,-.062f,.017f,0,.012f,true);
            Trim(root,"Vent",dark,0,-.153f+s*.014f,-.061f,.126f,.009f,.009f);
        }
        Trim(root,"Socket",dark,0,0,-.068f,.202f,0,.026f,true);
        Trim(root,"Brass ring",amber,0,0,-.086f,.177f,0,.016f,true);
        var key=Trim(root,"Push",dark,0,0,-.098f,.144f,0,.022f,true);
        for(int s=-1;s<=1;s+=2)
            Trim(root,"Down",lit,s*.022f,-.005f,-.112f,.016f,.071f,.007f).localRotation=Quaternion.Euler(0,0,-45*s);
        Trim(root,"Pilot",lit,0,.157f,-.062f,.067f,.016f,.009f);
        return key;
    }

    void FitCar()
    {
        var lights=transform.Find("Cab lights").GetComponent<MeshFilter>();
        var source=lights.sharedMesh;
        lights.sharedMesh=Section(source,false);
        carLamp=Instantiate(lights.gameObject,transform).transform;
        carLamp.name="Car diffuser";
        carLamp.GetComponent<MeshFilter>().sharedMesh=Section(source,true);
        var sign=transform.Find("Indicator").GetComponent<MeshFilter>();
        sign.sharedMesh=Section(sign.sharedMesh,false);
        steel=Finish(21,Color.white);
        dark=Finish(28,new Color(.65f,.7f,.73f));
        enamel=Finish(27,new Color(.62f,.85f,.85f));
        amber=Finish(18,Color.white);
        lit=Finish(21,new Color(.42f,1,.77f),.65f);
        var call=new GameObject("Landing call").transform;
        call.SetParent(transform,false);
        call.localPosition=new Vector3(1.43f,1.39f,5.81f);
        callKey=Panel(call);
        var panel=basement.downKey.parent;
        foreach(Transform old in panel)old.gameObject.SetActive(false);
        panel.localPosition+=panel.forward*.006f;
        carKey=Panel(panel);
        basement.downKey=carKey;

        Trim(panel,"Depth gauge",dark,0,.355f,0,.282f,.123f,.065f);
        bars=new GameObject[8];
        for(int i=0;i<8;i++)
            bars[i]=Trim(panel,"Level",lit,-.106f+i*.03f,.355f,-.036f,.019f,.062f,.01f).gameObject;
        var lamp=new GameObject("Shaft light");
        lamp.transform.SetParent(panel,false);
        passing=lamp.AddComponent<Light>();
        passing.color=new Color(1,.56f,.23f);
        passing.range=3.1f;
        passing.intensity=0;
        motor=panel.gameObject.AddComponent<AudioSource>();
        motor.playOnAwake=false;
        motor.spatialBlend=.25f;
        motor.volume=.38f;
    }

    void StartMotor()
    {
        const int rate=24000;
        float[] samples=new float[rate*5];
        var rng=new System.Random(87);
        float phase=0,noise=0;
        float[] hits={0f,.115f,4.17f,4.29f};
        for(int i=0;i<samples.Length;i++){
            float t=(float)i/rate;
            float speed=Mathf.Clamp01(Mathf.Min(t,4.2f-t)*1.3f);
            phase+=2*Mathf.PI*(43+23*speed)/rate;
            noise+=.08f*((float)rng.NextDouble()*2-1-noise);
            float clunk=0;
            foreach(float hit in hits){
                float age=t-hit;
                if(age>=0)clunk+=Mathf.Exp(-16*age)*(.32f*Mathf.Sin(470*age)+.56f*noise);
            }
            samples[i]=clunk+speed*(.102f*Mathf.Sin(phase)+.035f*Mathf.Sin(phase*2.02f)+.22f*noise);
        }
        rideSound=AudioClip.Create("Cab traction",samples.Length,1,rate,false);
        rideSound.SetData(samples,0);
        motor.PlayOneShot(rideSound);
    }

    void OnDestroy()
    {
        foreach(var m in generated)Destroy(m);
        foreach(var m in finishes)Destroy(m);
        if(rideSound)Destroy(rideSound);
    }

    void Update()
    {
        prompt = false;
        HandleLift();
        Lamp(faulty,tube,brightness,cold,hallCircuit.Tick(Time.deltaTime,flickerDepth));
        if (entry && entryTube)
            Lamp(entry,entryTube,entryBrightness,entryColor,entryCircuit.Tick(Time.deltaTime,flickerDepth));
    }

    private BasementTerminal basement;
    private bool riding, arrived;
    private Vector3 promptPoint;

    void HandleLift()
    {
        if (!player || !view || riding || arrived) return;
        Vector3 eye = transform.InverseTransformPoint(view.transform.position);
        if (eye.z < 3.2f) called = false;
        bool inside = called && travel >= 1f && eye.z > 6.73f && basement;
        promptPoint = inside ? carKey.position : callKey ? callKey.position : transform.TransformPoint(button);
        Vector3 delta = promptPoint - view.transform.position;
        prompt = (inside || (!called && eye.z < button.z)) &&
                 Cursor.lockState == CursorLockMode.Locked &&
                 delta.sqrMagnitude <= buttonRange * buttonRange &&
                 (Vector3.Dot(view.transform.forward, delta.normalized) > (inside ? .64f : 0f) ||
                  (inside && delta.sqrMagnitude < .24f && Vector3.Dot(view.transform.forward,basement.downKey.forward) > .35f));
        if (prompt && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            prompt = false;
            if (inside) { StartCoroutine(Descend()); return; }
            called = true;
        }
        Slide(called);
    }

    void Slide(bool open)
    {
        travel = Mathf.MoveTowards(travel, open ? 1f : 0f, Time.deltaTime * (open ? 1.65f : .85f));
        float offset = Mathf.SmoothStep(0f,1.04f,travel);
        leftDoor.localPosition = Vector3.left * offset;
        rightDoor.localPosition = Vector3.right * offset;
    }

    System.Collections.IEnumerator Descend()
    {
        riding = true;
        var capsule = player.GetComponent<CharacterController>();
        var cab = new GameObject("Moving cab").transform;
        cab.SetParent(transform,false);
        var pieces = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in transform)
        {
            switch(child.name)
            {
                case "Lift 7": case "Lift 8": case "Car diffuser": case "Cab light":
                case "Cab lining": case "Cab rear": case "Lift return":
                case "LeftDoor": case "RightDoor":
                    pieces.Add(child); break;
            }
        }
        foreach (var piece in pieces) piece.SetParent(cab,true);
        basement.downKey.parent.SetParent(cab,true);
        basement.BeginPreview(view);
        // The visual cab originally relied on the lab slab for its floor.
        var deck = cab.gameObject.AddComponent<BoxCollider>();
        deck.center = new Vector3(0,-.041f,7.55f);
        deck.size = new Vector3(3.05f,.16f,2.96f);

        // Guard the doorway from the first frame so the closing panels cannot
        // pinch a player walking back toward the hall.
        var gate = cab.gameObject.AddComponent<BoxCollider>();
        gate.center = new Vector3(0,1.45f,6.23f);
        gate.size = new Vector3(2.84f,2.9f,.14f);
        Physics.SyncTransforms();
        while (travel > 0) { Slide(false); yield return null; }

        // Ride in local space. CharacterController.Move still resolves the
        // player's own steps against the moving walls and deck.
        var oldParent = player.parent;
        player.SetParent(cab,true);
        var slab = GameObject.Find("LabFloor (1)")?.GetComponent<BoxCollider>();
        bool ignoreSlab = slab && !Physics.GetIgnoreCollision(capsule,slab);
        if (ignoreSlab) Physics.IgnoreCollision(capsule,slab,true);

        // Only the moving car should be visible while crossing the building and terrain.
        var hidden = new System.Collections.Generic.List<Renderer>();
        foreach (var item in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (item.gameObject.scene != gameObject.scene || item.forceRenderingOff ||
                item.transform.IsChildOf(cab) || item.transform.IsChildOf(player)) continue;
            hidden.Add(item);
            item.forceRenderingOff = true;
        }
        var lightInCab = cab.Find("Cab light").GetComponent<Light>();
        float strength = lightInCab.intensity;
        float drop = transform.InverseTransformPoint(basement.transform.position).y;
        var rider=player.GetComponent<DetectiveFirstPersonController>();
        StartMotor();
        for(float t=0;t<1;t+=Time.deltaTime/4.2f)
        {
            float eased = Mathf.SmoothStep(0,1,t);
            cab.localPosition = Vector3.up * (drop*eased);
            Physics.SyncTransforms();
            float speed=4*t*(1-t);
            float motion=t*4.2f;
            float stage=eased*8;
            float sweep=stage-Mathf.Floor(stage);
            passing.transform.localPosition=new Vector3(0,-1.7f+sweep*3.5f,-.5f);
            passing.intensity=1.35f*speed*Mathf.Sin(sweep*Mathf.PI);
            for(int i=0;i<bars.Length;i++)bars[i].SetActive(i<8-Mathf.FloorToInt(stage));
            rider.LiftOffset=.035f*Mathf.Sin(t*2*Mathf.PI)+speed*(.003f*Mathf.Sin(motion*52)+.002f*Mathf.Sin(motion*73));
            lightInCab.intensity=strength*(1f-.38f*speed);

            yield return null;
        }
        cab.localPosition = Vector3.up*drop;
        passing.intensity=0;
        lightInCab.intensity = strength;
        for(float t=0;t<.52f;t+=Time.deltaTime){
            rider.LiftOffset=-.025f*Mathf.Sin(t*23f)*Mathf.Exp(-8*t);
            yield return null;
        }
        rider.LiftOffset=0;
        player.SetParent(oldParent,true);
        gate.enabled = false;
        Destroy(gate);
        foreach (var item in hidden)
            if (item) item.forceRenderingOff = false;
        Physics.SyncTransforms();
        if (ignoreSlab && slab) Physics.IgnoreCollision(capsule,slab,false);
        arrived = true;
        riding = false;
        basement.Arrive();
        while (travel < 1f) { Slide(true); yield return null; }
    }

    void Lamp(Light lightSource, Renderer strip, float original, Color color, float level)
    {
        lightSource.intensity = original * corridorBrightness * level;
        strip.GetPropertyBlock(block);
        block.SetColor("_EmissionColor",color * (corridorBrightness * level * level));
        strip.SetPropertyBlock(block);
    }

    // Draw the pixel keycap above the button, after the low-res image is upscaled.
    void OnGUI()
    {
        if (prompt) Keycap(view,promptPoint);
    }

    public static void Keycap(Camera view, Vector3 point)
    {
        if (!view || Event.current.type != EventType.Repaint) return;
        Vector3 p = view.WorldToViewportPoint(point);
        if (p.z <= 0f) return;
        int unit = Mathf.Max(2,Mathf.RoundToInt(Screen.height/300f));
        float x = Mathf.Clamp(Mathf.Round(p.x*Screen.width),9*unit,Screen.width-9*unit);
        float y = Mathf.Clamp(Mathf.Round((1f-p.y)*Screen.height)-14*unit,9*unit,Screen.height-9*unit);
        Color previous = GUI.color;
        GUI.depth = -100;
        GUI.color = new Color(.035f,.055f,.065f,.95f);
        GUI.DrawTexture(new Rect(x-7*unit,y-7*unit,14*unit,14*unit),Texture2D.whiteTexture);
        GUI.color = new Color(.64f,1f,.88f);
        GUI.DrawTexture(new Rect(x-6*unit,y-6*unit,12*unit,12*unit),Texture2D.whiteTexture);
        GUI.color = new Color(.035f,.09f,.1f);
        GUI.DrawTexture(new Rect(x-3*unit,y-4*unit,2*unit,8*unit),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x-3*unit,y-4*unit,6*unit,2*unit),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x-3*unit,y-unit,5*unit,2*unit),Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
