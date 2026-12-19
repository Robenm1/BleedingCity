using UnityEngine;

[DisallowMultipleComponent]
public class MoonlightWindow3D : MonoBehaviour
{
    [Header("Window Opening")]
    [Tooltip("Search area for the beam. Make it slightly LARGER than " +
             "the real hole: the beam system measures the real opening " +
             "inside this rectangle.")]
    [Min(0.01f)]
    public float width = 2f;

    [Tooltip("Search area for the beam. Make it slightly LARGER than " +
             "the real hole.")]
    [Min(0.01f)]
    public float height = 3f;

    [Tooltip("Slides the opening along its local forward (Z) axis. " +
             "Use this to put the opening exactly on the wall face " +
             "the light passes through.")]
    public float planeOffset = 0f;

    [Tooltip("Shifts the opening in its local X/Y plane.")]
    public Vector2 centerOffset = Vector2.zero;

    [Header("Opening Rotation")]
    [Tooltip("Additional local rotation of the opening.")]
    public Vector3 openingRotation = Vector3.zero;

    [Header("Beam")]
    [Tooltip("Shrinks the beam inside the opening. Keep at 0 " +
             "so the beam matches the lit floor patch.")]
    [Range(0f, 0.2f)]
    public float edgeInset = 0f;

    public bool allowMoonlight = true;

    [Header("Debug")]
    [SerializeField] private bool alwaysDrawGizmo = true;

    public Quaternion OpeningWorldRotation =>
        transform.rotation * Quaternion.Euler(openingRotation);

    public Vector3 OpeningForward =>
        OpeningWorldRotation * Vector3.forward;

    // Corner order: 0 = (-,-), 1 = (+,-), 2 = (+,+), 3 = (-,+)
    public Vector3 GetCorner(int index)
    {
        float halfWidth = Mathf.Max(
            0.01f,
            width * 0.5f - edgeInset
        );

        float halfHeight = Mathf.Max(
            0.01f,
            height * 0.5f - edgeInset
        );

        Vector3 corner = index switch
        {
            0 => new Vector3(-halfWidth, -halfHeight, 0f),
            1 => new Vector3(halfWidth, -halfHeight, 0f),
            2 => new Vector3(halfWidth, halfHeight, 0f),
            _ => new Vector3(-halfWidth, halfHeight, 0f)
        };

        corner += new Vector3(
            centerOffset.x,
            centerOffset.y,
            planeOffset
        );

        return transform.position +
            OpeningWorldRotation * corner;
    }

    private void OnDrawGizmos()
    {
        if (alwaysDrawGizmo)
            DrawOpeningGizmo();
    }

    private void OnDrawGizmosSelected()
    {
        if (!alwaysDrawGizmo)
            DrawOpeningGizmo();
    }

    private void DrawOpeningGizmo()
    {
        Vector3 a = GetCorner(0);
        Vector3 b = GetCorner(1);
        Vector3 c = GetCorner(2);
        Vector3 d = GetCorner(3);

        Gizmos.color = Color.cyan;

        Gizmos.DrawLine(a, b);
        Gizmos.DrawLine(b, c);
        Gizmos.DrawLine(c, d);
        Gizmos.DrawLine(d, a);

        Vector3 center = (a + b + c + d) * 0.25f;

        // Yellow ray = direction light must travel to enter the room.
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(center, OpeningForward * 1.5f);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(center, 0.08f);
    }
}