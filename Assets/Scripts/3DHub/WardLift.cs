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
        promptPoint = inside ? basement.downKey.position : transform.TransformPoint(button);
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
                case "Lift 7": case "Lift 8": case "Cab lights": case "Cab light":
                case "Cab lining": case "Cab rear": case "Lift return": case "Lift landing":
                case "LeftDoor": case "RightDoor": case "Indicator":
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
        for(float t=0;t<1;t+=Time.deltaTime/3.6f)
        {
            float eased = Mathf.SmoothStep(0,1,t);
            cab.localPosition = Vector3.up * (drop*eased);
            Physics.SyncTransforms();
            lightInCab.intensity = strength*(1f-.42f*Mathf.Sin(t*Mathf.PI));
            yield return null;
        }
        cab.localPosition = Vector3.up*drop;
        lightInCab.intensity = strength;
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
