using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class HubWindowAmbience : MonoBehaviour
{
    [SerializeField] private Mesh windowWallMesh;
    [SerializeField, Range(0,1)] private float roomVolume = .22f;
    [SerializeField, Range(0,1)] private float windowVolume = .29f;
    private readonly List<MeshRenderer> windows = new List<MeshRenderer>();
    private float rescan;
    private AudioSource source;
    private AudioClip ambience;
    private const int Rate = 24000;
    private volatile float target;
    private volatile float room;
    private volatile float outside;

    private void OnEnable()
    {
        if (!source)
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = true;
            ambience = AudioClip.Create("Bleeding City - lab and exterior wind", Rate * 30,
                2, Rate, true, FillAudio);
            source.clip = ambience;
        }
        rescan = 0;
        source.Play();
    }

    private void OnDisable()
    {
        if (source) source.Stop();
    }

    private void OnDestroy()
    {
        if (source) Destroy(source);
        if (ambience) Destroy(ambience);
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime >= rescan)
        {
            rescan = Time.unscaledTime + 1;
            windows.Clear();
            foreach (var panel in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
                if (panel.gameObject.scene == gameObject.scene && panel.sharedMesh == windowWallMesh &&
                    panel.TryGetComponent<MeshRenderer>(out var wall)) windows.Add(wall);
        }
        float best = 0;
        foreach (var wall in windows)
        {
            if (!wall || !wall.enabled || !wall.gameObject.activeInHierarchy) continue;
            Transform frame = wall.transform;
            Vector3 center = frame.TransformPoint(new Vector3(-.05133f,.657f,-.356405f));
            Vector3 delta = center - transform.position;
            float proximity = Mathf.SmoothStep(0,1,Mathf.InverseLerp(8f,1.3f,delta.magnitude));
            float facing = Vector3.Dot(transform.forward,delta.normalized);
            float focus = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,.98f,facing));
            // Measure where the view crosses the opening, including its upper corners.
            Vector3 eye = frame.InverseTransformPoint(transform.position);
            Vector3 ray = frame.InverseTransformVector(transform.forward);
            float through = 0;
            if (Mathf.Abs(ray.z) > .0001f)
            {
                float depth = (-.356405f-eye.z)/ray.z;
                if (depth > 0)
                {
                    Vector3 hit = eye + ray*depth;
                    float edge = Mathf.Max(Mathf.Abs(hit.x+.05133f)/1.02939f,Mathf.Abs(hit.y-.657f)/.893f);
                    through = Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.35f,.83f,edge));
                }
            }
            // Max avoids doubling the volume at overlapping wall meshes.
            best = Mathf.Max(best,proximity * (.31f + .22f*focus + .47f*through));
        }
        target = best;
        room = roomVolume;
        outside = windowVolume;
    }

    // Audio thread only. Continuous filter state also spans the streaming clip boundary.
    private uint seed = 134177;
    private float RandomSample()
    {
        unchecked { seed = seed * 1664525u + 1013904223u; }
        return (seed >> 8) * (1f/8388608f) - 1f;
    }

    private float mix, gain, bass, sub, air, airLow, side, sideLow;
    private float howlLow, howlBand, muffled, roomLow, envelope, softAir, softSide, draftLevel;
    private float weather, breeze, flutter, weatherGoal, breezeGoal, flutterGoal;
    private int weatherTicks, breezeTicks, flutterTicks;

    private void FillAudio(float[] data)
    {
        float goal = target, quiet = room, loud = outside;
        for (int i=0; i<data.Length; i+=2)
        {
            mix += (goal-mix) * (goal>mix ? .000036f : .000058f);
            gain += (quiet+(loud-quiet)*mix-gain)*.00011f;

            // Irregular long gusts with shorter eddies riding over them.
            if (--weatherTicks <= 0)
            {
                weatherGoal = RandomSample();
                weatherTicks = (int)(Rate*(5f+2.6f*RandomSample()));
            }
            if (--breezeTicks <= 0)
            {
                breezeGoal = RandomSample();
                breezeTicks = (int)(Rate*(1.55f+.95f*RandomSample()));
            }
            if (--flutterTicks <= 0)
            {
                flutterGoal = RandomSample();
                flutterTicks = (int)(Rate*(.22f+.13f*RandomSample()));
            }
            weather += .000023f*(weatherGoal-weather);
            breeze += .000083f*(breezeGoal-breeze);
            flutter += .00039f*(flutterGoal-flutter);
            float gust = .71f+.33f*weather+.21f*breeze+.065f*flutter;

            float n = RandomSample();
            bass += .038f*(n-bass);
            sub += .012f*(bass-sub);
            air += (.19f+.16f*gust)*(n-air);
            airLow += .075f*(air-airLow);
            side += .21f*(RandomSample()-side);
            sideLow += .037f*(side-sideLow);

            // Wind resonating in the frame, excited by noise instead of a fixed tone.
            float pitch = .046f+.037f*gust+.004f*breeze;
            howlLow += pitch*howlBand;
            howlBand += pitch*(n-howlLow-.24f*howlBand);
            float wind = gust*(.61f*(bass-sub)+.17f*gust*(air-airLow)+.135f*howlBand);

            // Two low-pass stages and a linked compressor for the sound behind walls.
            muffled += .092f*(wind-muffled);
            roomLow += .092f*(muffled-roomLow);
            float level = Math.Abs(roomLow);
            envelope += (level-envelope)*(level>envelope ? .0017f : .00013f);
            float compressed = .93f*roomLow/(1f+18f*envelope);
            // Keep the indoor bed, with a low, broad draft at the glass.
            softAir += .067f * (air - airLow - softAir);
            softSide += .055f * (side - sideLow - softSide);
            float draft = (.56f + .30f * gust) * (.46f * (bass - sub) + .038f * softAir);
            float magnitude = Math.Abs(draft);
            draftLevel += (magnitude - draftLevel) * (magnitude > draftLevel ? .0017f : .00013f);
            float close = draft / (1f + 12f * draftLevel);
            float center = compressed + mix * .72f * (close - compressed);
            float width = .016f * mix * gust * softSide;
            data[i] = gain*(center+width);
            data[i+1] = gain*(center-width);
        }
    }
}
