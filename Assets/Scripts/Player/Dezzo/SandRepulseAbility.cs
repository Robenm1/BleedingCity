using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerStats))]
public class SandRepulseAbility : MonoBehaviour
{
    [Header("Input (Optional)")]
    [Tooltip("If assigned, pressing this action triggers the ability. Otherwise, call Activate() from your code.")]
    public InputActionReference abilityAction;

    [Header("Effect")]
    [Tooltip("Radius around Dezzo that gets pushed/marked.")]
    public float radius = 3f;

    [Tooltip("How far enemies are pushed back.")]
    public float knockbackDistance = 2.5f;

    [Tooltip("How long the push lasts (seconds).")]
    public float knockbackDuration = 0.15f;

    [Tooltip("How long enemies are marked for sharks to prioritize.")]
    public float markDuration = 3f;

    [Tooltip("Which layers count as enemies.")]
    public LayerMask enemyLayers;

    [Header("Cooldown")]
    [Tooltip("Seconds the player must wait before casting again. Scaled by PlayerStats.cooldownMultiplier.")]
    public float cooldown = 5f;

    [Header("Animation")]
    [Tooltip("Duration of the cast VFX animation in seconds. Set this to match the animation clip length.")]
    public float vfxDuration = 0.9167f;

    [Header("FX (optional)")]
    public GameObject castVfxPrefab;

    [Header("UI / Debug")]
    [Tooltip("If ON, shows a brief circle pulse for the push radius.")]
    public bool showCircle = true;

    /// <summary>Remaining cooldown in seconds. Use this to drive a UI fill or icon grey-out.</summary>
    public float CooldownRemaining => cooldownTimer;

    /// <summary>Normalised cooldown progress from 1 (just cast) to 0 (ready).</summary>
    public float CooldownFraction => effectiveCooldown > 0f ? cooldownTimer / effectiveCooldown : 0f;

    /// <summary>True while the ability is unavailable.</summary>
    public bool IsOnCooldown => cooldownTimer > 0f;

    private PlayerStats stats;
    private float cooldownTimer = 0f;
    private float effectiveCooldown = 0f;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    private void OnEnable()
    {
        if (abilityAction != null && abilityAction.action != null)
            abilityAction.action.performed += OnAbilityPerformed;
    }

    private void OnDisable()
    {
        if (abilityAction != null && abilityAction.action != null)
            abilityAction.action.performed -= OnAbilityPerformed;
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer < 0f)
                cooldownTimer = 0f;
        }
    }

    private void OnAbilityPerformed(InputAction.CallbackContext ctx)
    {
        Activate();
    }

    /// <summary>Triggers the Sand Repulse. Called automatically via InputActionReference or manually from PlayerControls.</summary>
    public void Activate()
    {
        if (cooldownTimer > 0f)
            return;

        // Cooldown scales with PlayerStats.cooldownMultiplier (e.g., 0.8 = 20% faster cooldowns).
        effectiveCooldown = cooldown * Mathf.Max(0.05f, stats.GetCooldownMultiplier());
        cooldownTimer = effectiveCooldown;

        var motor=GetComponent<CapitalOwlMotor>();
        if(motor){
            RepulseGround(motor);
            return;
        }

        Vector2 center = transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, enemyLayers);

        if (castVfxPrefab != null)
        {
            var vfxObj = Instantiate(castVfxPrefab, transform.position, Quaternion.identity);

            // Sync VFX lifetime with the configured animation duration.
            var autoDestroy = vfxObj.GetComponent<VfxAutoDestroy>();
            if (autoDestroy != null)
                autoDestroy.lifetime = vfxDuration;
        }

        for (int i = 0; i < hits.Length; i++)
        {
            var col = hits[i];

            if (col == null)
                continue;

            EnemyHealth eh = col.GetComponent<EnemyHealth>();

            if (eh == null)
                continue;

            // Push away from Dezzo.
            Vector2 toEnemy = (Vector2)col.transform.position - center;
            Vector2 dir = toEnemy.sqrMagnitude > 0.0001f
                ? toEnemy.normalized
                : Random.insideUnitCircle.normalized;

            var kb = col.GetComponent<KnockbackReceiver>();

            if (kb == null)
                kb = col.gameObject.AddComponent<KnockbackReceiver>();

            kb.ApplyKnockback(dir, knockbackDistance, knockbackDuration);

            // Mark enemy so sharks prioritise it.
            var mark = col.GetComponent<EnemyMark>();

            if (mark == null)
                mark = col.gameObject.AddComponent<EnemyMark>();

            mark.SetMarked(markDuration);
        }

        if (showCircle)
            GetComponent<RangeCircles>()?.ShowRepulsePulse(radius);
    }

    // ─────────────────────────────────────────────
    // Cooldown UI helpers
    // ─────────────────────────────────────────────

    private void RepulseGround(CapitalOwlMotor motor)
    {
        Vector3 center=transform.position;
        if(motor.view && motor.view.TryGetComponent<CapitalPixels>(out var pixels))
            pixels.BeginPulse(center,radius,knockbackDuration,vfxDuration);
        var hitOnce=new System.Collections.Generic.HashSet<EnemyHealth>();
        var hits=Physics.OverlapCapsule(center-Vector3.up,center+Vector3.up*3f,
            radius,enemyLayers,QueryTriggerInteraction.Collide);
        foreach(var hit in hits){
            var enemy=hit.GetComponentInParent<EnemyHealth>();
            if(!enemy || !enemy.isActiveAndEnabled || !hitOnce.Add(enemy))continue;
            Vector3 direction=enemy.transform.position-center;
            direction.y=0;
            if(direction.sqrMagnitude<.0001f)
                direction=Quaternion.Euler(0,Random.Range(0f,360f),0)*Vector3.forward;
            if(!enemy.TryGetComponent<KnockbackReceiver>(out var kb))
                kb=enemy.gameObject.AddComponent<KnockbackReceiver>();
            kb.ApplyGroundKnockback(direction.normalized,knockbackDistance,knockbackDuration);
            if(!enemy.TryGetComponent<EnemyMark>(out var mark))
                mark=enemy.gameObject.AddComponent<EnemyMark>();
            mark.SetMarkedBy(transform,markDuration);
        }
    }

    public float GetCooldownRemaining()
    {
        return Mathf.Max(0f, cooldownTimer);
    }

    public float GetCurrentCooldownDuration()
    {
        return effectiveCooldown > 0f ? effectiveCooldown : cooldown;
    }

    public float GetCooldownNormalized()
    {
        float duration = GetCurrentCooldownDuration();
        return duration > 0f ? Mathf.Clamp01(cooldownTimer / duration) : 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.9f, 0.8f, 0.3f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
