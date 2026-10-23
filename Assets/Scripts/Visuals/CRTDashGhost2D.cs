
using System.Collections.Generic;
using UnityEngine;

public class CRTDashGhost2D : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The SpriteRenderer of your player.")]
    public SpriteRenderer playerSprite;

    [Tooltip("Optional Rigidbody2D. Used for more reliable speed detection.")]
    public Rigidbody2D playerRigidbody;

    [Header("Dash Detection")]
    [Tooltip("Minimum speed required to activate the CRT ghost effect.")]
    public float dashSpeedThreshold = 11f;

    [Tooltip("How quickly speed must increase to recognize a dash.")]
    public float minimumSpeedIncrease = 3f;

    [Tooltip("Minimum time the ghost effect remains active after detecting a dash.")]
    public float dashDetectionHoldTime = 0.12f;

    [Header("Ghost Timing")]
    public float spawnInterval = 0.025f;
    public float ghostLifetime = 0.12f;
    public float cyanDelay = 0.015f;

    [Header("Ghost Position")]
    public float backDistance = 0.06f;
    public float ghostScale = 1.002f;

    [Header("Old TV Colors")]
    public Color redGhostColor =
        new Color(0.55f, 0.03f, 0.02f, 0.11f);

    public Color cyanGhostColor =
        new Color(0.02f, 0.35f, 0.40f, 0.10f);

    [Header("Rendering")]
    public int sortingOrderOffset = -1;

    [Header("Debug")]
    [SerializeField] private bool dashDetected;
    [SerializeField] private float currentSpeed;

    private Vector3 previousPosition;
    private Vector3 moveDirection = Vector3.right;

    private float previousSpeed;
    private float dashHoldTimer;
    private float spawnTimer;

    private class Ghost
    {
        public GameObject gameObject;
        public SpriteRenderer renderer;
        public Color baseColor;
        public float lifetime;
        public float remainingTime;
    }

    private readonly List<Ghost> activeGhosts = new List<Ghost>();

    private void Awake()
    {
        if (playerSprite == null)
            playerSprite = GetComponentInChildren<SpriteRenderer>();

        if (playerRigidbody == null)
            playerRigidbody = GetComponent<Rigidbody2D>();

        previousPosition = transform.position;
    }

    private void LateUpdate()
    {
        DetectDash();
        UpdateGhosts();

        if (!dashDetected || playerSprite == null)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            spawnTimer = Mathf.Max(0.005f, spawnInterval);

            SpawnGhostPair();
        }
    }

    private void DetectDash()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);

        Vector3 displacement = transform.position - previousPosition;
        displacement.z = 0f;

        Vector3 velocity = displacement / dt;

        if (playerRigidbody != null)
        {
            // Position-based velocity also supports dash scripts
            // that move the player using Transform.
            currentSpeed = velocity.magnitude;
        }
        else
        {
            currentSpeed = velocity.magnitude;
        }

        if (displacement.sqrMagnitude > 0.000001f)
            moveDirection = displacement.normalized;

        float speedIncrease = currentSpeed - previousSpeed;

        bool looksLikeDash =
            currentSpeed >= dashSpeedThreshold &&
            speedIncrease >= minimumSpeedIncrease;

        if (looksLikeDash)
            dashHoldTimer = dashDetectionHoldTime;

        if (dashHoldTimer > 0f)
            dashHoldTimer -= Time.deltaTime;

        dashDetected =
            dashHoldTimer > 0f &&
            currentSpeed >= dashSpeedThreshold * 0.5f;

        previousPosition = transform.position;
        previousSpeed = currentSpeed;

        if (!dashDetected)
            spawnTimer = 0f;
    }

    private void SpawnGhostPair()
    {
        Vector3 basePosition =
            playerSprite.transform.position -
            moveDirection * backDistance;

        SpawnGhost(basePosition, redGhostColor, ghostLifetime);

        SpawnGhost(
            basePosition - moveDirection * (backDistance * 0.35f),
            cyanGhostColor,
            ghostLifetime + cyanDelay
        );
    }

    private void SpawnGhost(Vector3 position, Color color, float lifetime)
    {
        GameObject ghostObject = new GameObject("CRT Dash Ghost 2D");

        ghostObject.transform.position = position;
        ghostObject.transform.rotation = playerSprite.transform.rotation;

        ghostObject.transform.localScale =
            Vector3.Scale(
                playerSprite.transform.lossyScale,
                Vector3.one * ghostScale
            );

        SpriteRenderer ghostRenderer =
            ghostObject.AddComponent<SpriteRenderer>();

        ghostRenderer.sprite = playerSprite.sprite;

        ghostRenderer.flipX = playerSprite.flipX;
        ghostRenderer.flipY = playerSprite.flipY;

        ghostRenderer.sortingLayerID = playerSprite.sortingLayerID;
        ghostRenderer.sortingOrder =
            playerSprite.sortingOrder + sortingOrderOffset;

        ghostRenderer.color = color;

        Ghost ghost = new Ghost
        {
            gameObject = ghostObject,
            renderer = ghostRenderer,
            baseColor = color,
            lifetime = Mathf.Max(0.01f, lifetime),
            remainingTime = Mathf.Max(0.01f, lifetime)
        };

        activeGhosts.Add(ghost);
    }

    private void UpdateGhosts()
    {
        float dt = Time.deltaTime;

        for (int i = activeGhosts.Count - 1; i >= 0; i--)
        {
            Ghost ghost = activeGhosts[i];

            if (ghost.gameObject == null)
            {
                activeGhosts.RemoveAt(i);
                continue;
            }

            ghost.remainingTime -= dt;

            if (ghost.remainingTime <= 0f)
            {
                Destroy(ghost.gameObject);
                activeGhosts.RemoveAt(i);
                continue;
            }

            float alpha = ghost.remainingTime / ghost.lifetime;

            Color color = ghost.baseColor;
            color.a *= alpha;

            ghost.renderer.color = color;
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < activeGhosts.Count; i++)
        {
            if (activeGhosts[i].gameObject != null)
                Destroy(activeGhosts[i].gameObject);
        }

        activeGhosts.Clear();
    }
}
