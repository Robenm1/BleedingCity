using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Procedural CRT / old-TV overlay for 2D top-down games.
/// Layers (bottom -> top): phosphor mask, scanlines, film grain, rolling band,
/// brightness flicker, glitch tears, glass reflection, vignette + rounded corners.
/// Everything is generated at runtime. No assets or shaders needed.
/// </summary>
[DisallowMultipleComponent]
public class TVGlitchOverlay : MonoBehaviour
{
    [Header("Master")]
    [Range(0f, 1f)] public float effectStrength = 0.8f;
    [Tooltip("Keeps the effect animating while Time.timeScale = 0 (pause menus).")]
    public bool useUnscaledTime = true;
    public int sortingOrder = 9999;

    [Header("Screen Shape (Vignette + Rounded Corners)")]
    public bool useVignette = true;
    [Range(0f, 1f)] public float vignetteStrength = 0.55f;
    [Tooltip("Distance from center (0-1) where darkening begins.")]
    [Range(0f, 1f)] public float vignetteStart = 0.45f;
    [Range(0.5f, 4f)] public float vignettePower = 1.6f;
    public Color vignetteTint = new Color(0.02f, 0.03f, 0.04f, 1f);
    public bool useRoundedCorners = true;
    [Range(0f, 0.5f)] public float cornerRadius = 0.12f;
    [Range(0.005f, 0.2f)] public float cornerSoftness = 0.05f;
    [Tooltip("Shrinks the 'glass' so the screen edges darken slightly.")]
    [Range(0f, 0.1f)] public float bezelInset = 0.015f;

    [Header("Scanlines")]
    public bool useScanlines = true;
    [Range(0f, 1f)] public float scanlineAlpha = 0.16f;
    [Tooltip("Number of scanlines across the screen height (resolution independent).")]
    public int scanlineCount = 270;
    [Tooltip("Slow vertical crawl of the lines, in lines per second.")]
    public float scanlineCrawlSpeed = 0.15f;

    [Header("Phosphor RGB Mask")]
    public bool usePhosphorMask = true;
    [Range(0f, 0.3f)] public float phosphorAlpha = 0.05f;

    [Header("Film Grain")]
    public bool useGrain = true;
    [Range(0f, 1f)] public float grainAlpha = 0.10f;
    public int grainTextureWidth = 320;
    public int grainTextureHeight = 180;
    public float grainUpdateRate = 20f;
    [Tooltip("Grain visible over the whole screen.")]
    [Range(0f, 1f)] public float centerGrain = 0.30f;
    [Tooltip("Extra grain added toward the edges.")]
    [Range(0f, 1f)] public float edgeGrain = 0.90f;
    [Range(0f, 1f)] public float edgeStart = 0.40f;
    [Range(0f, 1.5f)] public float edgeFull = 1.00f;

    [Header("Rolling Band")]
    public bool useRollingBand = true;
    [Range(0f, 1f)] public float rollingBandAlpha = 0.10f;
    [Tooltip("Screens per second.")]
    public float rollingBandSpeed = 0.12f;
    [Tooltip("Band height as a fraction of the screen.")]
    [Range(0.05f, 0.6f)] public float rollingBandHeight = 0.22f;

    [Header("Brightness Flicker")]
    public bool useFlicker = true;
    [Range(0f, 0.3f)] public float flickerAmount = 0.04f;
    public float flickerSpeed = 9f;

    [Header("Glitch Bursts")]
    public bool useGlitch = true;
    public int glitchBarCount = 6;
    public float glitchMinGap = 2.5f;
    public float glitchMaxGap = 7f;
    public float glitchMinDuration = 0.15f;
    public float glitchMaxDuration = 0.45f;
    [Tooltip("How often the tears jump to new positions during a burst.")]
    public float glitchStepInterval = 0.05f;
    [Range(0f, 1f)] public float glitchBarAlpha = 0.20f;
    [Tooltip("Red/cyan split distance in canvas pixels.")]
    public float chromaticOffset = 6f;
    [Range(0f, 0.3f)] public float glitchFlickerKick = 0.08f;

    [Header("Glass Reflection")]
    public bool useGlassReflection = true;
    [Range(0f, 0.3f)] public float glassAlpha = 0.05f;

    // ------------------------------------------------------------------

    private class GlitchBar
    {
        public Image main, red, cyan;
    }

    private Canvas canvas;
    private RectTransform root;

    private RawImage phosphorImage, scanlineImage, grainImage, bandImage, glassImage, vignetteImage;
    private Image flickerImage;
    private readonly List<GlitchBar> bars = new List<GlitchBar>();

    private Texture2D phosphorTex, scanlineTex, grainTex, bandTex, glassTex, vignetteTex;
    private Color32[] grainPixels;
    private float[] edgeMask;

    private float grainTimer, scanOffset, bandY, elapsed;
    private float burstLeft, burstLength, burstIntensity, stepTimer, nextBurstIn;
    private int lastW, lastH;
    private bool dirty = true;

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    /// <summary>Fire a glitch burst manually (e.g. on damage, teleport, scene change).</summary>
    public void TriggerGlitch(float intensity = 1f)
    {
        burstIntensity = Mathf.Clamp01(intensity);
        burstLength = burstLeft = Random.Range(glitchMinDuration, glitchMaxDuration);
        stepTimer = 0f;
    }

    public void SetStrength(float value)
    {
        effectStrength = Mathf.Clamp01(value);
    }

    // ------------------------------------------------------------------
    // Lifecycle
    // ------------------------------------------------------------------

    private void OnEnable()
    {
        CreateOverlay();
        ScheduleNextBurst();
    }

    private void OnDisable()
    {
        if (canvas != null)
            Destroy(canvas.gameObject);

        DestroyTex(ref phosphorTex);
        DestroyTex(ref scanlineTex);
        DestroyTex(ref grainTex);
        DestroyTex(ref bandTex);
        DestroyTex(ref glassTex);
        DestroyTex(ref vignetteTex);

        bars.Clear();
        canvas = null;
    }

    private void OnValidate()
    {
        dirty = true;
        if (canvas != null)
            canvas.sortingOrder = sortingOrder;
    }

    private void Update()
    {
        if (canvas == null)
            CreateOverlay();

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        elapsed += dt;

        if (Screen.width != lastW || Screen.height != lastH)
            dirty = true;

        if (dirty)
        {
            RebuildStaticTextures();
            ApplyLayout();
            dirty = false;
        }

        UpdateScanlines(dt);
        UpdateGrain(dt);
        UpdateRollingBand(dt);
        UpdateGlitch(dt);
        UpdateFlicker();
        UpdateColors();
    }

    // ------------------------------------------------------------------
    // Creation
    // ------------------------------------------------------------------

    private void CreateOverlay()
    {
        GameObject canvasObj = new GameObject("TV Glitch Overlay");
        canvasObj.transform.SetParent(transform, false);

        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject rootObj = new GameObject("Overlay Root", typeof(RectTransform));
        rootObj.transform.SetParent(canvasObj.transform, false);
        root = rootObj.GetComponent<RectTransform>();
        Stretch(root);

        // Textures
        phosphorTex = MakePhosphorTexture();
        scanlineTex = MakeScanlineTexture();
        bandTex = MakeBandTexture();
        glassTex = MakeGlassTexture();
        grainTex = new Texture2D(Mathf.Max(16, grainTextureWidth), Mathf.Max(16, grainTextureHeight),
            TextureFormat.RGBA32, false);
        grainTex.filterMode = FilterMode.Bilinear;
        grainTex.wrapMode = TextureWrapMode.Repeat;
        grainPixels = new Color32[grainTex.width * grainTex.height];
        vignetteTex = new Texture2D(256, 144, TextureFormat.RGBA32, false);
        vignetteTex.filterMode = FilterMode.Bilinear;
        vignetteTex.wrapMode = TextureWrapMode.Clamp;

        // Layers, bottom to top
        phosphorImage = CreateRaw("Phosphor Mask", phosphorTex);
        scanlineImage = CreateRaw("Scanlines", scanlineTex);
        grainImage = CreateRaw("Film Grain", grainTex);
        bandImage = CreateRaw("Rolling Band", bandTex);

        GameObject flickerObj = new GameObject("Flicker", typeof(RectTransform));
        flickerObj.transform.SetParent(root, false);
        flickerImage = flickerObj.AddComponent<Image>();
        flickerImage.raycastTarget = false;
        flickerImage.color = new Color(0f, 0f, 0f, 0f);
        Stretch(flickerImage.rectTransform);

        CreateGlitchBars();

        glassImage = CreateRaw("Glass Reflection", glassTex);
        vignetteImage = CreateRaw("Vignette", vignetteTex);

        dirty = true;
        bandY = -rollingBandHeight;
    }

    private RawImage CreateRaw(string objName, Texture tex)
    {
        GameObject obj = new GameObject(objName, typeof(RectTransform));
        obj.transform.SetParent(root, false);

        RawImage img = obj.AddComponent<RawImage>();
        img.raycastTarget = false;
        img.texture = tex;
        Stretch(img.rectTransform);
        return img;
    }

    private void CreateGlitchBars()
    {
        for (int i = 0; i < glitchBarCount; i++)
        {
            GlitchBar bar = new GlitchBar();
            bar.red = CreateBarImage("Glitch Red");
            bar.cyan = CreateBarImage("Glitch Cyan");
            bar.main = CreateBarImage("Glitch Main");
            bars.Add(bar);
        }
    }

    private Image CreateBarImage(string objName)
    {
        GameObject obj = new GameObject(objName, typeof(RectTransform));
        obj.transform.SetParent(root, false);

        Image img = obj.AddComponent<Image>();
        img.raycastTarget = false;
        img.color = new Color(1f, 1f, 1f, 0f);

        RectTransform rt = img.rectTransform;
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.sizeDelta = new Vector2(200f, 6f);
        return img;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void DestroyTex(ref Texture2D tex)
    {
        if (tex != null)
            Destroy(tex);
        tex = null;
    }

    // ------------------------------------------------------------------
    // Texture generation
    // ------------------------------------------------------------------

    // 1 x 4 soft scanline profile. Black with varying alpha.
    private Texture2D MakeScanlineTexture()
    {
        const int h = 4;
        Texture2D t = new Texture2D(1, h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Repeat;

        for (int y = 0; y < h; y++)
        {
            float a = 0.5f + 0.5f * Mathf.Cos(2f * Mathf.PI * y / h);
            a = Mathf.Pow(a, 1.5f);
            t.SetPixel(0, y, new Color(0f, 0f, 0f, a));
        }

        t.Apply();
        return t;
    }

    // 3 x 1 R,G,B column stripes (one texel = one screen pixel).
    private Texture2D MakePhosphorTexture()
    {
        Texture2D t = new Texture2D(3, 1, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Repeat;
        t.SetPixel(0, 0, new Color(1f, 0.15f, 0.15f, 1f));
        t.SetPixel(1, 0, new Color(0.15f, 1f, 0.15f, 1f));
        t.SetPixel(2, 0, new Color(0.15f, 0.35f, 1f, 1f));
        t.Apply();
        return t;
    }

    // Soft vertical falloff for the rolling band (black, alpha = sin^2).
    private Texture2D MakeBandTexture()
    {
        const int h = 64;
        Texture2D t = new Texture2D(1, h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < h; y++)
        {
            float s = Mathf.Sin(Mathf.PI * (y + 0.5f) / h);
            t.SetPixel(0, y, new Color(0f, 0f, 0f, s * s));
        }

        t.Apply();
        return t;
    }

    // Soft white highlight in the upper-left, like light on curved glass.
    private Texture2D MakeGlassTexture()
    {
        const int size = 64;
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;

        Color32[] px = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / (size - 1);
                float v = (float)y / (size - 1);

                float dx = (u - 0.22f) / 0.45f;
                float dy = (v - 0.82f) / 0.30f;
                float a = Mathf.Exp(-(dx * dx + dy * dy) * 2f);

                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }

        t.SetPixels32(px);
        t.Apply();
        return t;
    }

    private void RebuildStaticTextures()
    {
        RebuildVignette();
        BuildEdgeMask();
    }

    private void RebuildVignette()
    {
        if (vignetteTex == null)
            return;

        int w = vignetteTex.width;
        int h = vignetteTex.height;
        float aspect = GetAspect();

        Color32[] px = new Color32[w * h];
        byte tr = (byte)(Mathf.Clamp01(vignetteTint.r) * 255f);
        byte tg = (byte)(Mathf.Clamp01(vignetteTint.g) * 255f);
        byte tb = (byte)(Mathf.Clamp01(vignetteTint.b) * 255f);

        float bx = (1f - bezelInset) * aspect;
        float by = 1f - bezelInset;
        float r = cornerRadius;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float px01 = (float)x / (w - 1);
                float py01 = (float)y / (h - 1);

                float nx = (px01 - 0.5f) * 2f;
                float ny = (py01 - 0.5f) * 2f;

                // Vignette: elliptical, matches the screen shape.
                float e = Mathf.Sqrt(nx * nx + ny * ny) / 1.4142f;
                float vig = 0f;
                if (useVignette)
                {
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(vignetteStart, 1f, e));
                    vig = Mathf.Pow(t, vignettePower) * vignetteStrength;
                }

                // Rounded rectangle signed distance (aspect corrected).
                float cornerA = 0f;
                if (useRoundedCorners)
                {
                    float ax = Mathf.Abs(nx * aspect) - (bx - r);
                    float ay = Mathf.Abs(ny) - (by - r);
                    float outside = Mathf.Sqrt(Mathf.Max(ax, 0f) * Mathf.Max(ax, 0f) +
                                               Mathf.Max(ay, 0f) * Mathf.Max(ay, 0f));
                    float d = outside + Mathf.Min(Mathf.Max(ax, ay), 0f) - r;
                    cornerA = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-cornerSoftness, 0f, d));
                }

                float a = 1f - (1f - vig) * (1f - cornerA);
                px[y * w + x] = new Color32(tr, tg, tb, (byte)(Mathf.Clamp01(a) * 255f));
            }
        }

        vignetteTex.SetPixels32(px);
        vignetteTex.Apply();
    }

    private void BuildEdgeMask()
    {
        if (grainTex == null)
            return;

        int w = grainTex.width;
        int h = grainTex.height;
        float aspect = GetAspect();
        float maxDist = Mathf.Sqrt(aspect * aspect + 1f);

        edgeMask = new float[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float cx = ((float)x / (w - 1) - 0.5f) * 2f * aspect;
                float cy = ((float)y / (h - 1) - 0.5f) * 2f;
                float d = Mathf.Sqrt(cx * cx + cy * cy) / maxDist;

                float end = Mathf.Max(edgeStart + 0.01f, edgeFull);
                edgeMask[y * w + x] = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edgeStart, end, d));
            }
        }
    }

    private static float GetAspect()
    {
        return Screen.width > 0 && Screen.height > 0 ? (float)Screen.width / Screen.height : 16f / 9f;
    }

    private void ApplyLayout()
    {
        lastW = Screen.width;
        lastH = Screen.height;

        if (phosphorImage != null)
            phosphorImage.uvRect = new Rect(0f, 0f, Mathf.Max(1f, lastW / 3f), 1f);
    }

    // ------------------------------------------------------------------
    // Per-frame updates
    // ------------------------------------------------------------------

    private void UpdateScanlines(float dt)
    {
        if (scanlineImage == null)
            return;

        scanOffset += scanlineCrawlSpeed * dt / Mathf.Max(1, scanlineCount) * 4f;
        scanOffset -= Mathf.Floor(scanOffset);

        scanlineImage.uvRect = new Rect(0f, scanOffset, 1f, Mathf.Max(2, scanlineCount));
    }

    private void UpdateGrain(float dt)
    {
        if (!useGrain || grainTex == null)
            return;

        grainTimer -= dt;
        if (grainTimer > 0f)
            return;

        grainTimer = 1f / Mathf.Max(1f, grainUpdateRate);

        if (edgeMask == null || edgeMask.Length != grainPixels.Length)
            BuildEdgeMask();

        uint rng = (uint)Random.Range(1, int.MaxValue);

        for (int i = 0; i < grainPixels.Length; i++)
        {
            rng ^= rng << 13; rng ^= rng >> 17; rng ^= rng << 5;
            float r1 = (rng & 0xFFFFFF) / 16777215f;

            rng ^= rng << 13; rng ^= rng >> 17; rng ^= rng << 5;
            float r2 = (rng & 0xFFFFFF) / 16777215f;

            float amount = (centerGrain + edgeGrain * edgeMask[i]) * r2;
            byte gray = r1 > 0.5f ? (byte)255 : (byte)24;
            byte alpha = (byte)(Mathf.Clamp01(amount) * 255f);

            grainPixels[i] = new Color32(gray, gray, gray, alpha);
        }

        grainTex.SetPixels32(grainPixels);
        grainTex.Apply();
    }

    private void UpdateRollingBand(float dt)
    {
        if (bandImage == null)
            return;

        bandY += rollingBandSpeed * dt;

        float h = rollingBandHeight;
        if (bandY - h * 0.5f > 1f)
            bandY = -h * 0.5f;

        RectTransform rt = bandImage.rectTransform;
        rt.anchorMin = new Vector2(0f, bandY - h * 0.5f);
        rt.anchorMax = new Vector2(1f, bandY + h * 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private void UpdateGlitch(float dt)
    {
        if (!useGlitch)
        {
            HideGlitch();
            burstLeft = 0f;
            return;
        }

        if (burstLeft > 0f)
        {
            burstLeft -= dt;

            if (burstLeft <= 0f)
            {
                HideGlitch();
                ScheduleNextBurst();
                return;
            }

            stepTimer -= dt;
            if (stepTimer <= 0f)
            {
                stepTimer = Mathf.Max(0.01f, glitchStepInterval);

                // Ramp up then down over the burst.
                float progress = 1f - burstLeft / Mathf.Max(0.01f, burstLength);
                float envelope = Mathf.Sin(progress * Mathf.PI);
                RandomizeBars(burstIntensity * Mathf.Clamp01(0.25f + envelope));
            }
        }
        else
        {
            nextBurstIn -= dt;
            if (nextBurstIn <= 0f)
                TriggerGlitch(Random.Range(0.6f, 1f));
        }
    }

    private void ScheduleNextBurst()
    {
        nextBurstIn = Random.Range(glitchMinGap, Mathf.Max(glitchMinGap, glitchMaxGap));
    }

    private void RandomizeBars(float k)
    {
        float strength = Mathf.Clamp01(effectStrength);
        float baseAlpha = glitchBarAlpha * strength * k;

        for (int i = 0; i < bars.Count; i++)
        {
            GlitchBar bar = bars[i];

            // Not every bar shows on every step - looks more organic.
            if (Random.value > 0.65f)
            {
                SetBar(bar, 0f, 0f, 0f, 0f, 0f);
                continue;
            }

            float yNorm = Random.value;
            float height = Random.Range(2f, 22f) * (0.6f + k);
            float shift = Random.Range(-60f, 60f) * k;

            SetBar(bar, yNorm, height, shift, baseAlpha, chromaticOffset * k);
        }
    }

    private void SetBar(GlitchBar bar, float yNorm, float height, float shift, float alpha, float split)
    {
        ApplyBar(bar.main, yNorm, height, shift, new Color(1f, 1f, 1f, alpha * 0.55f));
        ApplyBar(bar.red, yNorm, height, shift + split, new Color(1f, 0.1f, 0.1f, alpha));
        ApplyBar(bar.cyan, yNorm, height, shift - split, new Color(0.1f, 0.9f, 1f, alpha));
    }

    private static void ApplyBar(Image img, float yNorm, float height, float xShift, Color color)
    {
        RectTransform rt = img.rectTransform;
        rt.anchorMin = new Vector2(0f, yNorm);
        rt.anchorMax = new Vector2(1f, yNorm);
        rt.sizeDelta = new Vector2(240f, height);
        rt.anchoredPosition = new Vector2(xShift, 0f);
        img.color = color;
    }

    private void HideGlitch()
    {
        for (int i = 0; i < bars.Count; i++)
        {
            GlitchBar bar = bars[i];
            if (bar.main != null) bar.main.color = new Color(1f, 1f, 1f, 0f);
            if (bar.red != null) bar.red.color = new Color(1f, 0.1f, 0.1f, 0f);
            if (bar.cyan != null) bar.cyan.color = new Color(0.1f, 0.9f, 1f, 0f);
        }
    }

    private void UpdateFlicker()
    {
        if (flickerImage == null)
            return;

        if (!useFlicker && burstLeft <= 0f)
        {
            flickerImage.color = new Color(0f, 0f, 0f, 0f);
            return;
        }

        float strength = Mathf.Clamp01(effectStrength);
        float a = 0f;

        if (useFlicker)
            a += flickerAmount * Mathf.PerlinNoise(elapsed * flickerSpeed, 3.7f);

        if (burstLeft > 0f)
            a += Random.Range(0f, glitchFlickerKick) * burstIntensity;

        flickerImage.color = new Color(0f, 0f, 0f, a * strength);
    }

    private void UpdateColors()
    {
        float s = Mathf.Clamp01(effectStrength);

        SetLayer(phosphorImage, usePhosphorMask, phosphorAlpha * s);
        SetLayer(scanlineImage, useScanlines, scanlineAlpha * s);
        SetLayer(grainImage, useGrain, grainAlpha * s);
        SetLayer(bandImage, useRollingBand, rollingBandAlpha * s);
        SetLayer(glassImage, useGlassReflection, glassAlpha * s);

        // Vignette fades in with master strength but keeps its own baked alpha.
        if (vignetteImage != null)
        {
            vignetteImage.enabled = useVignette || useRoundedCorners;
            vignetteImage.color = new Color(1f, 1f, 1f, s);
        }
    }

    private static void SetLayer(RawImage img, bool enabled, float alpha)
    {
        if (img == null)
            return;

        img.enabled = enabled;
        img.color = new Color(1f, 1f, 1f, alpha);
    }
}