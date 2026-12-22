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
        var detective = FindFirstObjectByType<DetectiveFirstPersonController>();
        if (detective)
        {
            player = detective.transform;
            view = detective.GetComponentInChildren<Camera>();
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
        if (player && view)
        {
            Vector3 eye = transform.InverseTransformPoint(view.transform.position);
            Vector3 delta = button - eye;
            // Keep the doorway open while crossing the threshold or standing inside.
            if (eye.z < 3.2f) called = false;
            prompt = !called && Cursor.lockState == CursorLockMode.Locked &&
                     delta.z > 0f && delta.sqrMagnitude <= buttonRange * buttonRange &&
                     Vector3.Dot(view.transform.forward,transform.TransformDirection(delta)) > 0f;
            if (prompt && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            {
                called = true;
                prompt = false;
            }
            travel = Mathf.MoveTowards(travel, called ? 1f : 0f, Time.deltaTime * (called ? 1.65f : .85f));
            float offset = Mathf.SmoothStep(0f,1.04f,travel);
            leftDoor.localPosition = Vector3.left * offset;
            rightDoor.localPosition = Vector3.right * offset;
        }

        Lamp(faulty,tube,brightness,cold,hallCircuit.Tick(Time.deltaTime,flickerDepth));
        if (entry && entryTube)
            Lamp(entry,entryTube,entryBrightness,entryColor,entryCircuit.Tick(Time.deltaTime,flickerDepth));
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
        if (!prompt || !view || Event.current.type != EventType.Repaint) return;
        Vector3 p = view.WorldToViewportPoint(transform.TransformPoint(button));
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
