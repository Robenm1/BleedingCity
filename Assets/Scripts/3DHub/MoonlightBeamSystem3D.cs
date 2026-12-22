using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Builds a visible light shaft for every MoonlightWindow3D.
///
/// Instead of trusting the window rectangle, this traces the actual
/// light path: every sample point on the window rectangle is tested
/// with a ray travelling in the real moonlight direction, starting
/// outside the building. If walls (colliders) block that ray, the
/// sample is dark. The shaft is built only from samples that really
/// receive light, and it ends wherever the light really lands.
///
/// Requirements: walls, floor and anything that blocks light must have
/// colliders and be on the "Occluder Layers".
/// </summary>
[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class MoonlightBeamSystem3D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light moonlight;
    [SerializeField] private Material beamMaterial;

    [Header("Light Occlusion")]
    [Tooltip("Everything that blocks moonlight: walls, floor, furniture. " +
             "Do NOT include glass you want light to pass through.")]
    [SerializeField] private LayerMask occluderLayers = ~0;

    [Tooltip("Floor layers. A light ray that lands on these is always " +
             "accepted, even right behind the window.")]
    [SerializeField] private LayerMask floorLayers;

    [Tooltip("Set this to the thickness of the wall at the window. " +
             "Rays that hit a non-floor surface within this distance " +
             "behind the window plane are treated as clipped by the " +
             "inside of the hole.")]
    [SerializeField, Min(0f)]
    private float wallThickness = 0.3f;

    [SerializeField, Min(1f)]
    private float maxProjectionDistance = 100f;

    [Tooltip("How far outside the window the light rays start.")]
    [SerializeField, Min(1f)]
    private float lightSourceDistance = 50f;

    [Tooltip("Lifts the beam end slightly off surfaces to avoid z-fighting.")]
    [SerializeField, Min(0f)]
    private float surfaceOffset = 0.005f;

    [Header("Quality")]
    [Tooltip("Samples per side across each window. Higher = more " +
             "accurate edges, more raycasts.")]
    [SerializeField, Range(4, 64)]
    private int gridResolution = 32;

    [Tooltip("Seconds between beam rebuilds. 0 = every frame.")]
    [SerializeField, Min(0f)]
    private float updateInterval = 0.05f;

    [Tooltip("Ignore colliders that are children of the window object " +
             "(frames, glass). Leave OFF if the window component sits " +
             "on the wall itself.")]
    [SerializeField] private bool ignoreWindowHierarchy = false;

    [Header("Visibility")]
    [SerializeField] private bool followLightState = true;

    [SerializeField, Range(0f, 1f)]
    private float minimumFacing = 0.01f;

    [Header("Debug")]
    [SerializeField] private bool forceBeamVisible = false;
    [SerializeField] private bool showDebugRays = false;

    [Tooltip("Prints a Console warning explaining why a beam is hidden.")]
    [SerializeField] private bool logWhyHidden = true;

    [Header("Occluder Overrides")]
    [Tooltip("Colliders that must NOT block light, for example a wall " +
             "collider that covers the window hole. While ignored, the " +
             "window rectangle itself defines the opening, so size it to " +
             "the real hole.")]
    [SerializeField] private Collider[] ignoredColliders;

    private MoonSystem3D moons;
    [SerializeField, Min(0f)] private float bounceStrength = .38f;
    [SerializeField, Min(0f)] private float crimsonStrength = 5f;

    [Header("Automatic window walls")]
    [SerializeField] private Mesh windowWallMesh;
    [SerializeField] private MoonlightWindow3D windowTemplate;
    private readonly List<MeshFilter> panels = new List<MeshFilter>();
    private float nextScan;

    // WallWiWindow.obj inner edges, in model units. Unity mirrors OBJ X.
    private static readonly Vector3 Aperture = new Vector3(-.05133f, .657f, -.356405f);
    private static readonly Vector3 HalfSize = new Vector3(1.02939f, .893f, .143595f);

    private bool ScanPanels()
    {
        nextScan = Time.time + 1f;
        if (!windowWallMesh || !windowTemplate) return false;
        int seen = 0;
        bool changed = false;
        foreach (var filter in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
        {
            if (filter.sharedMesh != windowWallMesh || filter.gameObject.scene != gameObject.scene ||
                !filter.TryGetComponent<MeshRenderer>(out var render) || !render.enabled) continue;
            if (seen == panels.Count) { panels.Add(filter); changed = true; }
            else if (panels[seen] != filter) { panels[seen] = filter; changed = true; }
            seen++;
        }
        if (seen < panels.Count)
        {
            panels.RemoveRange(seen, panels.Count - seen);
            changed = true;
        }
        return changed;
    }

    private static bool SameOpening(Transform a, Transform b)
    {
        Vector3 delta = a.InverseTransformPoint(b.TransformPoint(Aperture)) - Aperture;
        return delta.sqrMagnitude < .04f && Mathf.Abs(Vector3.Dot(a.forward,b.forward)) > .999f;
    }

    // Project the outer reveal onto the inner face and intersect both.
    // Overlapping copies only transmit light through their shared opening.
    private bool FitOpening(Transform frame, Vector3 direction, out Vector3 corner,
        out Vector3 across, out Vector3 up)
    {
        corner = across = up = Vector3.zero;
        Vector3 ray = frame.InverseTransformVector(direction);
        if (Mathf.Abs(ray.z) < .0001f) return false;
        float z = Aperture.z + Mathf.Sign(ray.z) * HalfSize.z;
        Vector2 slope = new Vector2(ray.x,ray.y) / ray.z;
        Vector2 low = new Vector2(-1000,-1000), high = -low;
        foreach (var panel in panels)
        {
            if (!panel || !SameOpening(frame,panel.transform)) continue;
            Matrix4x4 map = frame.worldToLocalMatrix * panel.transform.localToWorldMatrix;
            for (int face = -1; face <= 1; face += 2)
            {
                Vector3 center = map.MultiplyPoint3x4(Aperture + Vector3.forward * (face * HalfSize.z));
                Vector2 projected = new Vector2(center.x,center.y) + slope * (z-center.z);
                Vector2 half = new Vector2(map.MultiplyVector(Vector3.right).magnitude * HalfSize.x,
                    map.MultiplyVector(Vector3.up).magnitude * HalfSize.y);
                low = Vector2.Max(low,projected-half);
                high = Vector2.Min(high,projected+half);
            }
        }
        if (high.x <= low.x || high.y <= low.y) return false;
        corner = frame.TransformPoint(new Vector3(low.x,low.y,z));
        across = frame.TransformVector(Vector3.right * (high.x-low.x));
        up = frame.TransformVector(Vector3.up * (high.y-low.y));
        return true;
    }

    private class BeamInstance
    {
        public Transform frame;
        public bool automatic;
        public MoonlightWindow3D window;
        public GameObject gameObject;
        public Mesh mesh;
        public MeshRenderer renderer;

        public int resolution = -1;
        public Vector3[] vertices;   // top samples, then bottom samples
        public bool[] lit;
        public bool[] cellLit;
        public readonly List<int> triangles = new List<int>(4096);

        public bool crimson;
        public Light spill;
        public MaterialPropertyBlock tint = new MaterialPropertyBlock();
        public float nextUpdate;
        public float nextLog;
    }

    private readonly List<BeamInstance> beams = new List<BeamInstance>();
    private readonly RaycastHit[] hitBuffer = new RaycastHit[64];

    private const float PlaneTolerance = 0.01f;

    private enum TraceResult
    {
        Lit = 0,
        NoHit = 1,
        BlockedBeforeWindow = 2,
        ClippedByHole = 3
    }

    private readonly int[] traceCounts = new int[4];

    private readonly Dictionary<Collider, int> blockerCounts =
        new Dictionary<Collider, int>();

    private float lastAfterPlane;

    private void Start()
    {
        RebuildBeams();
    }

    private void OnValidate()
    {
        foreach (BeamInstance beam in beams)
            beam.nextUpdate = 0f;
    }

    [ContextMenu("Rebuild Moonlight Beams")]
    public void RebuildBeams()
    {
        ClearBeams();

        if (moonlight == null || beamMaterial == null)
        {
            Debug.LogError(
                "MoonlightBeamSystem3D: " +
                "Assign Moonlight and Beam Material.",
                this
            );

            return;
        }

        moons = GetComponent<MoonSystem3D>();
        MoonlightWindow3D[] windows =
            FindObjectsByType<MoonlightWindow3D>(
                FindObjectsSortMode.None
            );

        ScanPanels();
        var unique = new List<Transform>();
        foreach (var panel in panels)
        {
            Transform frame = panel.transform;
            if (unique.Exists(other => SameOpening(other,frame))) continue;
            unique.Add(frame);
            CreateBeam(windowTemplate, false, frame);
            if (moons && moons.CrimsonMoon) CreateBeam(windowTemplate, true, frame);
        }
        foreach (MoonlightWindow3D window in windows)
        {
            if (window.gameObject.scene != gameObject.scene || window == windowTemplate && windowWallMesh) continue;
            Vector3 center = (window.GetCorner(0) + window.GetCorner(2)) * .5f;
            if (unique.Exists(f => (f.TransformPoint(Aperture)-center).sqrMagnitude < .09f)) continue;
            CreateBeam(window, false);
            if (moons && moons.CrimsonMoon) CreateBeam(window, true);
        }

        Debug.Log(
            $"MoonlightBeamSystem3D: Created " +
            $"{beams.Count} beam(s).",
            this
        );
    }

    private void CreateBeam(MoonlightWindow3D window, bool crimson, Transform frame = null)
    {
        GameObject beamObject = new GameObject(
            (crimson ? "CrimsonBeam_" : "MoonBeam_") + (frame ? frame.name : window.name)
        );

        beamObject.transform.SetParent(
            transform,
            false
        );

        MeshFilter filter =
            beamObject.AddComponent<MeshFilter>();

        MeshRenderer renderer =
            beamObject.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh
        {
            name = "MoonBeamMesh_" + window.name
        };

        mesh.MarkDynamic();

        filter.sharedMesh = mesh;

        renderer.sharedMaterial = beamMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.enabled = false;

        Light spill = null;
        if (moons && moons.CrimsonMoon)
        {
            var child = new GameObject(crimson ? "Crimson window light" : "Moonlight floor bounce");
            child.transform.SetParent(beamObject.transform, false);
            spill = child.AddComponent<Light>();
            spill.enabled = false;
            spill.type = crimson ? LightType.Spot : LightType.Point;
            spill.range = crimson ? 11f : 6f;
            spill.shadows = LightShadows.None;
        }

        beams.Add(new BeamInstance
        {
            crimson = crimson,
            spill = spill,
            frame = frame,
            automatic = frame != null,
            window = window,
            gameObject = beamObject,
            mesh = mesh,
            renderer = renderer
        });
    }

    private void Allocate(BeamInstance beam, int n)
    {
        int stride = n + 1;
        int sampleCount = stride * stride;

        beam.resolution = n;
        beam.vertices = new Vector3[sampleCount * 2];
        beam.lit = new bool[sampleCount];
        beam.cellLit = new bool[n * n];

        beam.mesh.Clear();
    }

    private void LateUpdate()
    {
        if (moonlight == null)
            return;

        if (Time.time >= nextScan && ScanPanels()) RebuildBeams();
        // Direction of actual moonlight rays.
        Vector3 lightDirection =
            moonlight.transform.forward.normalized;

        foreach (BeamInstance beam in beams)
        {
            if (beam.crimson)
            {
                if (!moons || !moons.CrimsonMoon || !moons.CrimsonMoon.gameObject.activeInHierarchy)
                {
                    HideBeam(beam);
                    continue;
                }
                UpdateBeam(beam, moons.CrimsonDirection.normalized);
            }
            else UpdateBeam(beam, lightDirection);
        }
    }

    private void UpdateBeam(
        BeamInstance beam,
        Vector3 lightDirection
    )
    {
        if (!beam.window || !beam.window.isActiveAndEnabled || (beam.automatic && (!beam.frame || !beam.frame.gameObject.activeInHierarchy)))
        {
            HideBeam(beam);
            return;
        }

        Vector3 inward = beam.frame ? beam.frame.forward : beam.window.OpeningForward.normalized;
        if (beam.frame && Vector3.Dot(inward, transform.position - beam.frame.position) < 0f)
            inward = -inward;
        float facing = Vector3.Dot(
            lightDirection,
            inward
        );

        bool visible =
            beam.window.allowMoonlight &&
            (beam.crimson ? lightDirection.y < 0f : (!followLightState || moonlight.enabled)) &&
            facing > minimumFacing;

        if (forceBeamVisible)
            visible = true;

        if (!visible)
        {
            HideBeam(beam);
            beam.nextUpdate = 0f;

            if (logWhyHidden && Time.time >= beam.nextLog)
            {
                beam.nextLog = Time.time + 2f;

                Debug.LogWarning(
                    $"MoonlightBeamSystem3D: beam '{beam.window.name}' " +
                    $"is hidden BEFORE tracing. " +
                    $"allowMoonlight={beam.window.allowMoonlight}, " +
                    $"moonlightEnabled={moonlight.enabled}, " +
                    $"facing={facing:F3} (needs > {minimumFacing}). " +
                    $"Negative facing means the window faces the wrong " +
                    $"way: rotate its Opening Rotation Y by 180.",
                    this
                );
            }

            return;
        }

        if (Time.time < beam.nextUpdate)
            return;

        beam.nextUpdate = Time.time + updateInterval;

        int n = beam.crimson ? Mathf.Max(8, gridResolution / 2) : gridResolution;
        Vector3 sourceSum = Vector3.zero, hitSum = Vector3.zero;
        int valid = 0;

        if (beam.resolution != n)
            Allocate(beam, n);

        int stride = n + 1;
        int sampleCount = stride * stride;
        float invN = 1f / n;

        Transform beamTransform = beam.gameObject.transform;

        // Window rectangle used as the search area.
        // Corner order: 0 = (0,0), 1 = (1,0), 2 = (1,1), 3 = (0,1)
        Vector3 c0 = beam.window.GetCorner(0);
        Vector3 u = beam.window.GetCorner(1) - c0;
        Vector3 v = beam.window.GetCorner(3) - c0;

        if (beam.frame && !FitOpening(beam.frame, lightDirection, out c0, out u, out v))
        {
            HideBeam(beam);
            return;
        }

        for (int k = 0; k < traceCounts.Length; k++)
            traceCounts[k] = 0;

        blockerCounts.Clear();

        TraceResult centerResult = TraceResult.NoHit;
        Collider centerBlocker = null;
        float centerAfter = 0f;

        // 1) Trace the real light path through every sample point.
        for (int j = 0; j <= n; j++)
        {
            for (int i = 0; i <= n; i++)
            {
                int idx = j * stride + i;

                Vector3 top = c0 + u * (i * invN) + v * (j * invN);

                TraceResult result = TraceLight(
                    beam.window,
                    top,
                    lightDirection,
                    out Vector3 bottom,
                    out Collider blocker
                );

                bool lit = result == TraceResult.Lit;

                traceCounts[(int)result]++;

                if (logWhyHidden && !lit && blocker != null)
                {
                    blockerCounts.TryGetValue(blocker, out int c);
                    blockerCounts[blocker] = c + 1;
                }

                if (i == n / 2 && j == n / 2)
                {
                    centerResult = result;
                    centerBlocker = blocker;
                    centerAfter = lastAfterPlane;

                    if (showDebugRays)
                    {
                        Debug.DrawLine(
                            top - lightDirection * 5f,
                            top,
                            Color.yellow
                        );
                    }
                }

                if (lit)
                {
                    sourceSum += top;
                    hitSum += bottom;
                    valid++;
                }
                beam.lit[idx] = lit;

                beam.vertices[idx] =
                    beamTransform.InverseTransformPoint(top);

                beam.vertices[idx + sampleCount] =
                    beamTransform.InverseTransformPoint(bottom);

                if (showDebugRays && (i % 4 == 0) && (j % 4 == 0))
                {
                    if (lit)
                        Debug.DrawLine(top, bottom, Color.cyan);
                    else
                        Debug.DrawRay(top, lightDirection * 0.5f, Color.red);
                }
            }
        }

        // 2) Build the mesh from cells where all four corners are lit.
        beam.triangles.Clear();

        for (int j = 0; j < n; j++)
        {
            for (int i = 0; i < n; i++)
            {
                int a = j * stride + i;
                int b = a + 1;
                int c = a + stride + 1;
                int d = a + stride;

                beam.cellLit[j * n + i] =
                    beam.lit[a] && beam.lit[b] &&
                    beam.lit[c] && beam.lit[d];
            }
        }

        for (int j = 0; j < n; j++)
        {
            for (int i = 0; i < n; i++)
            {
                if (!beam.cellLit[j * n + i])
                    continue;

                int a = j * stride + i;
                int b = a + 1;
                int c = a + stride + 1;
                int d = a + stride;

                // Window face.
                AddTri(beam, a, b, c);
                AddTri(beam, a, c, d);

                // Side walls, only where the lit area ends.
                bool bottomOpen =
                    j == 0 || !beam.cellLit[(j - 1) * n + i];

                bool rightOpen =
                    i == n - 1 || !beam.cellLit[j * n + i + 1];

                bool topOpen =
                    j == n - 1 || !beam.cellLit[(j + 1) * n + i];

                bool leftOpen =
                    i == 0 || !beam.cellLit[j * n + i - 1];

                if (bottomOpen) AddSide(beam, a, b, sampleCount);
                if (rightOpen) AddSide(beam, b, c, sampleCount);
                if (topOpen) AddSide(beam, c, d, sampleCount);
                if (leftOpen) AddSide(beam, d, a, sampleCount);
            }
        }

        if (beam.triangles.Count == 0)
        {
            HideBeam(beam);

            if (logWhyHidden && Time.time >= beam.nextLog)
            {
                beam.nextLog = Time.time + 2f;

                Debug.LogWarning(
                    $"MoonlightBeamSystem3D: beam '{beam.window.name}' " +
                    $"is hidden because no light reaches the room. " +
                    $"Samples: lit={traceCounts[0]}, " +
                    $"noHit={traceCounts[1]}, " +
                    $"blockedBeforeWindow={traceCounts[2]}, " +
                    $"clippedByHole={traceCounts[3]}. " +
                    $"Center sample: {centerResult}, " +
                    $"blocker=" +
                    $"{(centerBlocker != null ? centerBlocker.name : "none")}, " +
                    $"travel past window plane={centerAfter:F3} m " +
                    $"(negative = that collider is in FRONT of the window " +
                    $"plane). Blockers: {DescribeBlockers()}",
                    this
                );
            }

            return;
        }

        beam.mesh.SetVertices(beam.vertices);
        beam.mesh.SetTriangles(beam.triangles, 0, true);
        beam.mesh.RecalculateNormals();

        // Fit the spill to the rays that actually entered the window.
        if (beam.spill && valid > 0)
        {
            float amount = Mathf.Sqrt(valid / (float)sampleCount) * Mathf.Clamp01(facing * 1.4f);
            float area = Vector3.Cross(u,v).magnitude;
            amount *= Mathf.Clamp01(area / 4.5f);
            float eclipse = moons.Eclipse;
            Color tint;
            if (beam.crimson)
            {
                float strength = Mathf.Lerp(.11f, 1f, eclipse);
                Vector3 origin = sourceSum / valid;
                float length = Vector3.Distance(origin, hitSum / valid);
                beam.spill.transform.SetPositionAndRotation(origin + lightDirection * .32f,
                    Quaternion.LookRotation(lightDirection));
                beam.spill.spotAngle = Mathf.Clamp(2f * Mathf.Atan2(.62f * Mathf.Sqrt(u.sqrMagnitude + v.sqrMagnitude), Mathf.Max(.1f,length-.32f)) * Mathf.Rad2Deg, 20f, 85f);
                beam.spill.innerSpotAngle = beam.spill.spotAngle * .39f;
                beam.spill.range = Mathf.Clamp(length + 2.5f, 4f, 14f);
                beam.spill.color = new Color(1f,.21f,.11f);
                beam.spill.intensity = crimsonStrength * strength * amount;
                tint = new Color(1f,.24f,.13f,.024f * strength);
            }
            else
            {
                beam.spill.transform.position = hitSum / valid - lightDirection * 1.55f;
                beam.spill.color = Color.Lerp(moonlight.color, new Color(1f,.27f,.15f), eclipse);
                beam.spill.intensity = bounceStrength * amount * Mathf.Lerp(1f,.52f,eclipse);
                tint = new Color(.78f,.86f,1f,.013f * Mathf.Clamp01(moonlight.intensity / .55f));
            }
            beam.spill.enabled = beam.spill.intensity > .001f;
            beam.tint.SetColor("_BaseColor", tint);
            beam.renderer.SetPropertyBlock(beam.tint);
        }
        beam.renderer.enabled = true;
    }

    // Traces one ray that follows the real moonlight direction and passes
    // through "point" on the window plane. The ray starts outside, so any
    // wall in between blocks it, exactly like a shadow.
    // Returns true if the light really passes through that point.
    private TraceResult TraceLight(
        MoonlightWindow3D window,
        Vector3 point,
        Vector3 lightDirection,
        out Vector3 endPoint,
        out Collider blocker
    )
    {
        endPoint = point;
        blocker = null;
        lastAfterPlane = float.NaN;

        Vector3 origin = point - lightDirection * lightSourceDistance;
        float maxDistance = lightSourceDistance + maxProjectionDistance;

        int count = Physics.RaycastNonAlloc(
            origin,
            lightDirection,
            hitBuffer,
            maxDistance,
            occluderLayers,
            QueryTriggerInteraction.Ignore
        );

        float bestDistance = float.MaxValue;
        int best = -1;

        for (int k = 0; k < count; k++)
        {
            RaycastHit h = hitBuffer[k];

            if (ignoreWindowHierarchy &&
                h.collider.transform.IsChildOf(window.transform))
                continue;

            if (ignoredColliders != null &&
                System.Array.IndexOf(ignoredColliders, h.collider) >= 0)
                continue;

            if (h.distance < bestDistance)
            {
                bestDistance = h.distance;
                best = k;
            }
        }

        if (best < 0)
            return TraceResult.NoHit;

        RaycastHit hit = hitBuffer[best];

        // Distance travelled past the window plane.
        float afterPlane = bestDistance - lightSourceDistance;
        lastAfterPlane = afterPlane;

        // Blocked before reaching the window plane (the wall).
        if (afterPlane < -PlaneTolerance)
        {
            blocker = hit.collider;
            return TraceResult.BlockedBeforeWindow;
        }

        bool isFloor =
            (floorLayers.value &
             (1 << hit.collider.gameObject.layer)) != 0;

        // Clipped by the inside of a thick hole.
        float clipDistance = Mathf.Max(wallThickness, 0.02f);

        if (!isFloor && afterPlane < clipDistance)
        {
            blocker = hit.collider;
            return TraceResult.ClippedByHole;
        }

        endPoint = hit.point + hit.normal * surfaceOffset;
        return TraceResult.Lit;
    }

    // Short summary of which colliders blocked the most samples.
    private string DescribeBlockers()
    {
        if (blockerCounts.Count == 0)
            return "none";

        string result = "";

        for (int shown = 0; shown < 4; shown++)
        {
            Collider top = null;
            int topCount = 0;

            foreach (KeyValuePair<Collider, int> pair in blockerCounts)
            {
                if (pair.Value > topCount && !result.Contains(
                        "[" + pair.Key.GetInstanceID() + "]"))
                {
                    top = pair.Key;
                    topCount = pair.Value;
                }
            }

            if (top == null)
                break;

            result +=
                $"{top.name} x{topCount} [{top.GetInstanceID()}]; ";
        }

        return result;
    }

    private static void AddTri(BeamInstance beam, int a, int b, int c)
    {
        beam.triangles.Add(a);
        beam.triangles.Add(b);
        beam.triangles.Add(c);
    }

    // Quad between top edge (p -> q) and the matching bottom edge.
    private static void AddSide(BeamInstance beam, int p, int q, int offset)
    {
        AddTri(beam, p, p + offset, q + offset);
        AddTri(beam, p, q + offset, q);
    }

    private static void HideBeam(BeamInstance beam)
    {
        beam.renderer.enabled = false;
        if (beam.spill) beam.spill.enabled = false;
        beam.nextUpdate = 0f;
    }

    private void OnDisable()
    {
        foreach (var beam in beams) HideBeam(beam);
    }

    private void ClearBeams()
    {
        foreach (BeamInstance beam in beams)
        {
            if (beam.gameObject != null)
            {
                beam.gameObject.SetActive(false);
                if (Application.isPlaying) Destroy(beam.gameObject);
                else
                    DestroyImmediate(beam.gameObject);
            }

            if (beam.mesh != null)
            {
                if (Application.isPlaying)
                    Destroy(beam.mesh);
                else
                    DestroyImmediate(beam.mesh);
            }
        }

        beams.Clear();
    }

    private void OnDestroy()
    {
        ClearBeams();
    }
}