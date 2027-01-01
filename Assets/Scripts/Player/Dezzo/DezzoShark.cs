// Assets/Scripts/Player/Dezzo/DezzoShark.cs
using UnityEngine;
using System.Reflection;

[RequireComponent(typeof(Collider2D))]
public class DezzoShark : MonoBehaviour
{
    public enum State { Idle, Seek, BiteWindup, Retreat, Cooldown }

    public static System.Action<EnemyHealth, Transform, float> OnSharkHit;

    [Header("Owner wiring")]
    public DezzoSharkManager owner;
    [HideInInspector] public int index = 0;
    [HideInInspector] public Collider2D playerCollider;

    [Header("Bite / Attack")]
    public float biteRange = 0.75f;
    public float damageMultiplier = 1f;

    [Header("Post-bite Retreat")]
    public float retreatDuration = 0.6f;
    public float retreatDistance = 2.5f;

    [Header("Motion")]
    [Range(0f, 1f)] public float turnSmooth = 0.15f;

    [Header("Anti-Stack / Separation")]
    public float separationRadius = 0.7f;
    public float separationStrength = 3.5f;

    [Header("Avoid Player Core")]
    public float avoidPlayerRadius = 0.85f;
    public float avoidPlayerStrength = 3.0f;

    [Header("Idle Orbit / Leash")]
    public float orbitAngularSpeed = 110f;
    [Range(0f, 0.4f)] public float outerOrbitInsetFraction = 0.05f;
    public float leashBuffer = 0.10f;
    public float leashStrength = 6f;

    [Header("Collision")]
    public bool forceTriggerCollider = true;

    [Header("Rotation (toward enemy)")]
    public float maxAngularSpeed = 220f;
    public float minAngleDelta = 2f;

    [Header("Animation")]
    [Tooltip("Animator on this GameObject (auto-found if null).")]
    public Animator sharkAnimator;
    [Tooltip("SpriteRenderer on this GameObject (auto-found if null).")]
    public SpriteRenderer spriteRenderer;
    [Tooltip("Degrees from horizontal at which the sideways animation gives way to the turning animation.")]
    [Range(1f, 89f)] public float sidewaysMaxAngle = 35f;
    [Tooltip("Degrees from horizontal at which the turning animation gives way to the up/down animation.")]
    [Range(1f, 89f)] public float upDownMinAngle = 55f;

    private static readonly int DirectionParam = Animator.StringToHash("Direction");

    private Transform target;
    private State state = State.Idle;
    private float retreatTimer = 0f;
    private float attackCooldown = 0f;
    private Vector2 velocity;
    private Collider2D myCol;
    private float currentAngle;

    private float BaseOrbitAngleDeg => (Time.time * orbitAngularSpeed) % 360f;
    public bool IsBusy => state == State.BiteWindup || state == State.Retreat || state == State.Cooldown;

    private void Awake()
    {
        myCol = GetComponent<Collider2D>();
        if (owner == null) owner = GetComponentInParent<DezzoSharkManager>();
        if (sharkAnimator == null) sharkAnimator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    SandSharkVisual sand;
    Vector2 Plane(Vector3 p) => sand ? new Vector2(p.x,p.z) : new Vector2(p.x,p.y);
    void Move(Vector2 step) => transform.position += sand ? new Vector3(step.x,0,step.y) : (Vector3)step;
    public State CurrentState => state;

    private void Start()
    {
        if (owner && owner.Ground3D)
        {
            if (spriteRenderer) spriteRenderer.enabled=false;
            if (sharkAnimator) sharkAnimator.enabled=false;
            if (TryGetComponent<StayInCameraBounds2D>(out var clamp)) clamp.enabled=false;
            if (TryGetComponent<Rigidbody2D>(out var body)) body.simulated=false;
            if (myCol) myCol.enabled=false;
            transform.localScale=Vector3.one;
            sand=gameObject.AddComponent<SandSharkVisual>();
        }
        if (forceTriggerCollider && myCol != null) myCol.isTrigger = true;
        if (!sand && playerCollider != null && myCol != null)
            Physics2D.IgnoreCollision(myCol, playerCollider, true);
        currentAngle = transform.eulerAngles.z;
        // Sprites handle direction via selection + flip — no transform rotation needed.
        transform.localRotation = Quaternion.identity;
    }

    private void Update()
    {
        if (attackCooldown > 0f)
        {
            attackCooldown -= Time.deltaTime;
            if (attackCooldown < 0f) attackCooldown = 0f;
        }

        switch (state)
        {
            case State.Idle: TickIdle(); break;
            case State.Seek: TickSeek(); break;
            case State.BiteWindup: TickBite(); break;
            case State.Retreat: TickRetreat(); break;
            case State.Cooldown: TickCooldown(); break;
        }

        if (!sand) { FaceTowardTarget(); UpdateAnimation(); }
        HardLeashClamp();
        if (sand) sand.Swim(state, velocity, target, biteRange, index);
    }

    public void AssignTarget(Transform t)
    {
        target = t;
        if (t != null && state != State.Retreat && state != State.Cooldown) state = State.Seek;
        else if (t == null && state == State.Seek) state = State.Idle;
    }

    public Transform GetTarget() => target;

    private void TickIdle()
    {
        if (owner == null) return;

        float detectR = Mathf.Max(0.1f, owner.GetDetectionRadius());
        float targetR = detectR * (1f - Mathf.Clamp01(outerOrbitInsetFraction));

        float angle = BaseOrbitAngleDeg + (index * 180f);
        if (angle >= 360f) angle -= 360f;

        float rad = angle * Mathf.Deg2Rad;
        Vector2 center = Plane(owner.transform.position);
        Vector2 anchor = center + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * targetR;

        Vector2 toAnchor = (anchor - Plane(transform.position));
        Vector2 desiredVel = toAnchor.sqrMagnitude > 0.0001f
            ? toAnchor.normalized * owner.GetSharkMoveSpeed()
            : Vector2.zero;

        desiredVel += SeparationVector() + AvoidPlayerVector();

        velocity = Vector2.Lerp(velocity, desiredVel, 1f - turnSmooth);
        Move(velocity * Time.deltaTime);
    }

    private void TickSeek()
    {
        if (target == null) { state = State.Idle; return; }

        Vector2 toTarget = Plane(target.position - transform.position);
        float speed = owner != null ? owner.GetSharkMoveSpeed() : 12f;

        // Bite-mark frenzy move mul
        var eh = target.GetComponent<EnemyHealth>();
        var bm = eh ? eh.GetComponent<EnemyBiteMark>() : null;
        if (bm != null && bm.isActive)
            speed *= Mathf.Max(0.01f, bm.moveMul);

        Vector2 desired = toTarget.normalized * speed;
        desired += SeparationVector() + AvoidPlayerVector();

        velocity = Vector2.Lerp(velocity, desired, 1f - turnSmooth);
        Move(velocity * Time.deltaTime);

        if (toTarget.magnitude <= biteRange && attackCooldown <= 0f)
            state = State.BiteWindup;
    }

    private void TickBite()
    {
        if (target == null) { state = State.Idle; return; }

        var eh = target.GetComponent<EnemyHealth>();
        float dealt = 0f;

        if (eh != null && owner != null)
        {
            float dmg = owner.GetSharkDamage() * damageMultiplier;

            // Execute & damage mul vs bite-marked
            var bm = eh.GetComponent<EnemyBiteMark>();
            if (bm != null && bm.isActive && TryGetEnemyHP(eh, out float cur, out float max))
            {
                if (bm.ShouldExecute(cur, max))
                {
                    eh.TakeDamage(999999f);
                    OnSharkHit?.Invoke(eh, this.transform, 999999f);
                    BeginRetreat();
                    return;
                }
                dmg *= Mathf.Max(0.01f, bm.damageMul);
            }

            dealt = Mathf.Max(0f, dmg);
            eh.TakeDamage(dealt);
        }

        // notify listeners (increments hit counters)
        if (eh != null) OnSharkHit?.Invoke(eh, this.transform, dealt);

        BeginRetreat();
    }

    private void BeginRetreat()
    {
        if (sand) sand.Snap();
        retreatTimer = retreatDuration;
        state = State.Retreat;

        float cd = owner != null ? owner.GetAttackDelay() : 0.4f;

        // Faster re-bite vs bite-marked target
        if (target != null)
        {
            var eh = target.GetComponent<EnemyHealth>();
            var bm = eh ? eh.GetComponent<EnemyBiteMark>() : null;
            if (bm != null && bm.isActive)
                cd *= Mathf.Max(0.01f, bm.attackDelayMul);
        }

        attackCooldown = cd;

        Vector2 away;
        if (target != null) away = (Plane(transform.position) - Plane(target.position)).normalized;
        else if (owner != null) away = (Plane(transform.position) - Plane(owner.transform.position)).normalized;
        else away = Random.insideUnitCircle.normalized;

        Vector2 tangent = new Vector2(-away.y, away.x) * 0.7f;
        Vector2 retreatDir = (away + tangent).normalized;

        velocity = retreatDir * (owner != null ? owner.GetSharkMoveSpeed() : 12f);
    }

    private void TickRetreat()
    {
        retreatTimer -= Time.deltaTime;
        Vector2 desired = velocity + SeparationVector() + AvoidPlayerVector();
        Move(desired * Time.deltaTime);
        velocity = Vector2.Lerp(velocity, Vector2.zero, Time.deltaTime * 2f);
        if (retreatTimer <= 0f) state = State.Cooldown;
    }

    private void TickCooldown()
    {
        if (attackCooldown <= 0f)
            state = (target != null) ? State.Seek : State.Idle;
        else
            TickIdle();
    }

    private Vector2 SeparationVector()
    {
        if (owner == null || owner.sharks == null) return Vector2.zero;

        Vector2 repel = Vector2.zero;
        Vector2 myPos = Plane(transform.position);

        for (int i = 0; i < owner.sharks.Length; i++)
        {
            var other = owner.sharks[i];
            if (other == null || other == this) continue;

            Vector2 oPos = Plane(other.transform.position);
            Vector2 toMe = myPos - oPos;
            float d = toMe.magnitude;
            if (d < 0.0001f) continue;

            if (d < separationRadius)
            {
                float strength = (separationRadius - d) / separationRadius;
                repel += toMe.normalized * (strength * separationStrength);
            }
        }
        return repel;
    }

    private Vector2 AvoidPlayerVector()
    {
        if (owner == null) return Vector2.zero;
        Vector2 toPlayer = Plane(transform.position - owner.transform.position);
        float d = toPlayer.magnitude;
        if (d < avoidPlayerRadius && d > 0.0001f)
        {
            float strength = (avoidPlayerRadius - d) / avoidPlayerRadius;
            return toPlayer.normalized * (strength * avoidPlayerStrength);
        }
        return Vector2.zero;
    }

    private void HardLeashClamp()
    {
        if (owner == null) return;

        float detectR = Mathf.Max(0.1f, owner.GetDetectionRadius());
        float bufferEdge = detectR * (1f + Mathf.Max(0f, leashBuffer));
        float hardMax = detectR;

        Vector2 center = Plane(owner.transform.position);
        Vector2 pos = Plane(transform.position);
        Vector2 toMe = pos - center;
        float d = toMe.magnitude;

        if (d > bufferEdge)
        {
            float over = Mathf.Clamp01((d - bufferEdge) / (detectR * 0.5f + 0.001f));
            Vector2 pull = (-toMe.normalized) * (leashStrength * over);
            Move(pull * Time.deltaTime);
        }

        if (d > hardMax)
        {
            Vector2 clamped = center + toMe.normalized * hardMax;
            if (sand) Move(clamped-pos);
            else transform.position = clamped;
            velocity = Vector2.Lerp(
                velocity,
                (center - clamped).normalized * (owner != null ? owner.GetSharkMoveSpeed() : 12f) * 0.25f,
                0.5f
            );
        }
    }

    private void UpdateAnimation()
    {
        if (sharkAnimator == null && spriteRenderer == null) return;

        // Normalize currentAngle to [0, 360).
        float a = currentAngle % 360f;
        if (a < 0f) a += 360f;

        // absHoriz: deviation from horizontal axis (0 = horizontal, 90 = vertical).
        float absHoriz = Mathf.Abs(Mathf.DeltaAngle(a, 0f));
        if (absHoriz > 90f) absHoriz = 180f - absHoriz;

        int dir;
        bool flipX;
        bool flipY;

        if (absHoriz <= sidewaysMaxAngle)
        {
            // SharksFacingLeftIdle naturally faces LEFT (180°).
            // Flip X when pointing into the right half (cos > 0).
            dir = 0;
            flipX = Mathf.Cos(a * Mathf.Deg2Rad) > 0f;
            flipY = false;
        }
        else if (absHoriz >= upDownMinAngle)
        {
            // SharkIdleFacingDown naturally faces DOWN (270°).
            // Flip Y when pointing into the upper half (sin > 0).
            dir = 1;
            flipX = false;
            flipY = Mathf.Sin(a * Mathf.Deg2Rad) > 0f;
        }
        else
        {
            // SharksTurningAngle naturally faces upper-right (≈ 45°).
            // Flip X for the left half, flip Y for the lower half.
            dir = 2;
            flipX = a >= 90f && a <= 270f;
            flipY = a >= 180f;
        }

        if (sharkAnimator != null)
            sharkAnimator.SetInteger(DirectionParam, dir);

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = flipX;
            spriteRenderer.flipY = flipY;
        }
    }

    private void FaceTowardTarget()
    {
        // Use target direction when chasing, fall back to velocity while orbiting.
        Vector2 dir;
        if (target != null)
            dir = Plane(target.position - transform.position);
        else if (velocity.sqrMagnitude > 0.01f)
            dir = velocity;
        else
            return;

        if (dir.sqrMagnitude < 0.0001f) return;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float delta = Mathf.DeltaAngle(currentAngle, targetAngle);
        if (Mathf.Abs(delta) < minAngleDelta) return;

        float maxStep = maxAngularSpeed * Time.deltaTime;
        delta = Mathf.Clamp(delta, -maxStep, +maxStep);
        currentAngle += delta;
    }

    private static bool TryGetEnemyHP(EnemyHealth eh, out float current, out float max)
    {
        current = 0f; max = 0f;
        if (!eh) return false;

        var getCur = eh.GetType().GetMethod("GetCurrentHP", BindingFlags.Public | BindingFlags.Instance);
        var getMax = eh.GetType().GetMethod("GetMaxHP", BindingFlags.Public | BindingFlags.Instance);
        if (getCur != null && getMax != null)
        {
            current = (float)getCur.Invoke(eh, null);
            max = (float)getMax.Invoke(eh, null);
            return true;
        }

        var fCur = eh.GetType().GetField("currentHP", BindingFlags.NonPublic | BindingFlags.Instance);
        var fMax = eh.GetType().GetField("maxHP", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
        if (fCur != null && fMax != null)
        {
            current = (float)fCur.GetValue(eh);
            max = (float)fMax.GetValue(eh);
            return true;
        }

        return false;
    }
}
