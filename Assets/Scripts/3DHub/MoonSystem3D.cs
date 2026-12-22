using UnityEngine;

[DisallowMultipleComponent]
public class MoonSystem3D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform moonOrbitPivot;
    [SerializeField] private Transform moonVisual;
    [SerializeField] private Light moonlight;

    [Header("Moon Orbit")]
    [SerializeField] private bool enableOrbit = true;

    [SerializeField, Min(0f)]
    private float orbitSpeed = 0.5f;

    [Tooltip("Local axis around which the moon orbits.")]
    [SerializeField] private Vector3 orbitAxis = Vector3.right;

    [Header("Lighting")]
    [SerializeField] private Transform lightTarget;

    [SerializeField]
    private Color moonlightColor =
        new Color(0.66f, 0.77f, 0.91f);

    [SerializeField, Min(0f)]
    private float moonlightIntensity = 0.6f;

    [Header("Shadows")]
    [Tooltip("Lower bias values keep the lit floor patch " +
             "aligned with the window beam.")]
    [SerializeField] private bool overrideShadowSettings = true;

    [SerializeField] private LightShadows shadowType = LightShadows.Soft;

    [SerializeField, Range(0f, 2f)]
    private float shadowBias = 0.05f;

    [SerializeField, Range(0f, 3f)]
    private float shadowNormalBias = 0.2f;

    [SerializeField, Range(0.01f, 10f)]
    private float shadowNearPlane = 0.2f;

    [Header("Horizon")]
    [SerializeField] private bool disableLightBelowHorizon = true;

    [SerializeField, Range(-1f, 1f)]
    private float minimumMoonHeight = 0f;

    [Header("Optional red moon")]
    [SerializeField] private Transform satellite;
    [SerializeField] private Transform eclipseViewer;
    [SerializeField, Min(1f)] private float satellitePeriod = 360f;
    [SerializeField, Min(1f)] private float satelliteDistance = 17f;
    [SerializeField] private float firstEclipseSeconds = 65f;
    public Transform CrimsonMoon => satellite;
    public float Eclipse { get; private set; }
    public Vector3 CrimsonDirection => (lightTarget ? lightTarget.position : transform.position) - satellite.position;

    private float satelliteTime;
    private Renderer primaryRenderer;
    private Renderer satelliteRenderer;
    private MaterialPropertyBlock moonProperties;

    private void Awake()
    {
        if (moonlight != null)
            moonlight.type = LightType.Directional;

        ApplyShadowSettings();
    }

    private void OnValidate()
    {
        ApplyShadowSettings();
    }

    private void ApplyShadowSettings()
    {
        if (!overrideShadowSettings || moonlight == null)
            return;

        moonlight.shadows = shadowType;
        moonlight.shadowBias = shadowBias;
        moonlight.shadowNormalBias = shadowNormalBias;
        moonlight.shadowNearPlane = shadowNearPlane;
    }

    private void Update()
    {
        if (enableOrbit && moonOrbitPivot != null)
        {
            Vector3 axis = orbitAxis.sqrMagnitude > 0.001f
                ? orbitAxis.normalized
                : Vector3.right;

            moonOrbitPivot.Rotate(
                axis,
                orbitSpeed * Time.deltaTime,
                Space.Self
            );
        }
    }

    private void LateUpdate()
    {
        Eclipse = UpdateSatellite();
        UpdateMoonlight(Eclipse);
    }

    // Keep the orbit edge-on to the detective, even when moving at the window.
    private float UpdateSatellite()
    {
        if (!satellite || !eclipseViewer || !moonVisual || !satellite.gameObject.activeInHierarchy)
            return 0f;

        Vector3 sight = moonVisual.position - eclipseViewer.position;
        float distance = sight.magnitude;
        if (distance < .001f) return 0f;
        Vector3 axis = sight / distance;
        Vector3 side = Vector3.Cross(Vector3.up, axis).normalized;
        if (enableOrbit) satelliteTime += Time.deltaTime;
        float phase = (satelliteTime - firstEclipseSeconds) * (2f * Mathf.PI / Mathf.Max(1f, satellitePeriod));
        float front = Mathf.Cos(phase);
        satellite.position = moonVisual.position + satelliteDistance * (side * Mathf.Sin(phase) - axis * front);

        if (!primaryRenderer) primaryRenderer = moonVisual.GetComponent<Renderer>();
        if (!satelliteRenderer) satelliteRenderer = satellite.GetComponent<Renderer>();
        if (satelliteRenderer) satelliteRenderer.sortingOrder = front > 0f ? 1 : -1;
        Vector3 redSight = satellite.position - eclipseViewer.position;
        float separation = Vector3.Angle(sight, redSight) * Mathf.Deg2Rad;
        float white = Mathf.Asin(Mathf.Clamp01(.5f * moonVisual.lossyScale.x / distance));
        float red = Mathf.Asin(Mathf.Clamp01(.5f * satellite.lossyScale.x / Mathf.Max(.001f, redSight.magnitude)));
        float cover = front > 0f ? Mathf.InverseLerp(white + red, Mathf.Max(0f, red - white), separation) : 0f;
        cover = Mathf.SmoothStep(0f, 1f, cover);
        if (primaryRenderer)
        {
            if (moonProperties == null) moonProperties = new MaterialPropertyBlock();
            primaryRenderer.GetPropertyBlock(moonProperties);
            moonProperties.SetFloat("_Eclipse", cover);
            primaryRenderer.SetPropertyBlock(moonProperties);
        }
        return cover;
    }

    private void UpdateMoonlight(float eclipse)
    {
        if (moonVisual == null || moonlight == null)
            return;

        Vector3 targetPosition = lightTarget != null
            ? lightTarget.position
            : transform.position;

        // Light rays travel FROM the moon TOWARD the target.
        Vector3 lightDirection =
            targetPosition - moonVisual.position;

        if (lightDirection.sqrMagnitude < 0.001f)
            return;

        lightDirection.Normalize();

        // Unity directional lights shine along their forward axis.
        moonlight.transform.rotation =
            Quaternion.LookRotation(lightDirection, Vector3.up);

        moonlight.color = moonlightColor;
        moonlight.intensity = moonlightIntensity * (1f - .95f * eclipse);

        if (disableLightBelowHorizon)
        {
            Vector3 moonDirection =
                (moonVisual.position - targetPosition).normalized;

            moonlight.enabled =
                Vector3.Dot(moonDirection, Vector3.up)
                > minimumMoonHeight;
        }
        else
        {
            moonlight.enabled = true;
        }
    }
}