
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[CreateAssetMenu(fileName = "RockElement", menuName = "Game/Elements/Rock")]
public class RockElementSO : BaseElementSO
{
    [Header("Rock - Max Health Damage")]
    [Tooltip("Extra damage based on target max HP. 0.05 = 5%.")]
    public float targetMaxHealthDamagePercent = 0.05f;

    [Tooltip("Minimum bonus damage added to a direct Rock hit.")]
    public float minimumMaxHealthDamage = 0f;

    [Header("Rock Passive - Stun")]
    public int hitsRequiredToStun = 3;
    public float stunDuration = 3f;
    public bool resetHitsAfterStun = true;

    [Header("Rock Active - Seismic Eruption")]
    public bool enableSeismicEruption = true;

    [Tooltip("Prefab with crack animation and explosion particles.")]
    public RockSeismicEruptionVFX2D eruptionPrefab;

    [Tooltip("Cooldown per enemy. Bosses can trigger multiple eruptions.")]
    [Min(0f)]
    public float eruptionCooldown = 12f;

    [Tooltip("Explosion damage radius in Unity world units.")]
    [Min(0.1f)]
    public float explosionRadius = 2.5f;

    [Tooltip("Layers containing enemy Collider2D components.")]
    public LayerMask explosionEnemyLayers = ~0;

    [Header("Explosion Damage")]
    [Tooltip("Base fraction of each victim's max HP.")]
    [Min(0f)]
    public float explosionBaseMaxHealthPercent = 0.02f;

    [Tooltip("Additional max-HP damage fraction per point of player DEF.")]
    [Min(0f)]
    public float explosionPercentPerDefense = 0.0005f;

    [Tooltip("Exact field or property name for DEF inside PlayerStats.")]
    public string defenseStatName = "playerPhysicalDefense";

    [Tooltip("Minimum explosion damage.")]
    [Min(0f)]
    public float minimumExplosionDamage = 0f;

    [Tooltip("Maximum fraction of enemy max HP dealt by the explosion.")]
    [Range(0f, 1f)]
    public float maximumExplosionHealthPercent = 0.25f;

    [Header("Explosion Propagation")]
    [Tooltip("Other enemies hit by the explosion gain one Rock hit.")]
    public bool explosionAddsRockHit = true;

    [Tooltip("Explosion-added Rock hits can trigger the existing stun.")]
    public bool explosionCanTriggerStun = true;

    [Header("Debug")]
    public bool showDebug = false;

    public override float ModifyDirectDamage(
        GameObject attacker,
        GameObject target,
        float damage
    )
    {
        if (damage <= 0f || target == null)
            return damage;

        GameObject targetRoot = GetTargetRoot(target);

        if (targetRoot == null)
            return damage;

        float targetMaxHealth = GetTargetMaxHealth(targetRoot);

        float bonusDamage =
            targetMaxHealth *
            Mathf.Max(0f, targetMaxHealthDamagePercent);

        bonusDamage = Mathf.Max(
            bonusDamage,
            minimumMaxHealthDamage
        );

        float finalDamage = damage + bonusDamage;

        ApplyDirectRockHit(attacker, targetRoot);

        if (showDebug)
        {
            Debug.Log(
                $"[RockElementSO] Hit {targetRoot.name}. " +
                $"Base: {damage:F1}, " +
                $"Max HP: {targetMaxHealth:F1}, " +
                $"Rock Bonus: {bonusDamage:F1}, " +
                $"Final: {finalDamage:F1}"
            );
        }

        return finalDamage;
    }

    private void ApplyDirectRockHit(
        GameObject attacker,
        GameObject targetRoot
    )
    {
        RockElementStatus status =
            GetOrCreateStatus(targetRoot);

        bool reachedThreshold = status.RegisterRockHit(
            hitsRequiredToStun,
            stunDuration,
            resetHitsAfterStun,
            showDebug
        );

        if (!reachedThreshold)
            return;

        // The normal Rock stun has already been applied.
        // The eruption is optional and has its own cooldown.
        if (!enableSeismicEruption || eruptionPrefab == null)
            return;

        EnemyHealth enemy =
            targetRoot.GetComponent<EnemyHealth>();

        if (enemy == null)
            return;

        if (!status.TryStartEruptionCooldown(eruptionCooldown))
        {
            if (showDebug)
            {
                Debug.Log(
                    $"[RockElementSO] Eruption on cooldown for " +
                    $"{enemy.name}: " +
                    $"{status.EruptionCooldownRemaining:F1}s"
                );
            }

            return;
        }

        Vector3 groundPosition = GetEnemyGroundPosition(enemy);

        RockSeismicEruptionVFX2D eruption = Instantiate(
            eruptionPrefab,
            groundPosition,
            Quaternion.identity
        );

        eruption.Initialize(
            this,
            attacker,
            enemy
        );

        if (showDebug)
        {
            Debug.Log(
                $"[RockElementSO] Seismic Eruption started " +
                $"under {enemy.name}"
            );
        }
    }

    public void ExecuteEruptionExplosion(
        GameObject attacker,
        EnemyHealth origin,
        Vector3 explosionPosition
    )
    {
        // Find all colliders in the explosion radius.
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            explosionPosition,
            explosionRadius,
            explosionEnemyLayers
        );

        // HashSet ensures enemies with multiple colliders
        // only receive explosion damage once.
        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        // IMPORTANT:
        // The enemy standing on the crack MUST take damage.
        // Include it even when the overlap search misses it.
        if (origin != null)
            damagedEnemies.Add(origin);

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
                continue;

            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            damagedEnemies.Add(enemy);
        }

        float playerDefense = GetAttackerDefense(attacker);

        float damagePercent =
            Mathf.Max(0f, explosionBaseMaxHealthPercent) +
            playerDefense *
            Mathf.Max(0f, explosionPercentPerDefense);

        damagePercent = Mathf.Clamp(
            damagePercent,
            0f,
            maximumExplosionHealthPercent
        );

        if (showDebug)
        {
            Debug.Log(
                $"[ROCK EXPLOSION] " +
                $"Origin: {(origin != null ? origin.name : "None")}, " +
                $"Colliders: {hits.Length}, " +
                $"Enemies: {damagedEnemies.Count}, " +
                $"Player DEF: {playerDefense:F1}, " +
                $"Damage: {damagePercent * 100f:F2}% max HP"
            );
        }

        foreach (EnemyHealth enemy in damagedEnemies)
        {
            if (enemy == null)
                continue;

            float damage = Mathf.Max(
                enemy.maxHP * damagePercent,
                minimumExplosionDamage
            );

            if (damage <= 0f)
            {
                if (showDebug)
                {
                    Debug.LogWarning(
                        $"[ROCK EXPLOSION] Calculated zero damage " +
                        $"against {enemy.name}. Check damage settings."
                    );
                }

                continue;
            }

            // Use the game's existing direct damage pipeline.
            // This should also produce the usual damage popup.
            //
            // IMPORTANT:
            // Passing null avoids applying the normal Rock
            // max-health bonus and hit counter a second time.
            enemy.TakeDamageDirectFromSource(null, damage);

            // Explosion propagation:
            // Other enemies gain one Rock hit.
            //
            // The original enemy does not gain another hit
            // because it already triggered the explosion.
            if (enemy != origin && explosionAddsRockHit)
            {
                RockElementStatus status =
                    GetOrCreateStatus(enemy.gameObject);

                status.RegisterRockHit(
                    hitsRequiredToStun,
                    stunDuration,
                    resetHitsAfterStun,
                    showDebug,
                    explosionCanTriggerStun
                );

                // We deliberately do NOT call
                // ApplyDirectRockHit() here.
                //
                // This means an explosion-generated third hit
                // can stun, but cannot cause another eruption.
            }

            if (showDebug)
            {
                Debug.Log(
                    $"[ROCK EXPLOSION] {enemy.name} received " +
                    $"{damage:F1} explosion damage."
                );
            }
        }
    }

    private RockElementStatus GetOrCreateStatus(
        GameObject targetRoot
    )
    {
        RockElementStatus status =
            targetRoot.GetComponent<RockElementStatus>();

        if (status == null)
        {
            status =
                targetRoot.AddComponent<RockElementStatus>();
        }

        return status;
    }

    private float GetAttackerDefense(GameObject attacker)
    {
        if (attacker == null)
        {
            if (showDebug)
            {
                Debug.LogWarning(
                    "[RockElementSO] Attacker is null. " +
                    "Explosion uses 0 DEF."
                );
            }

            return 0f;
        }

        PlayerStats stats =
            attacker.GetComponent<PlayerStats>();

        if (stats == null)
            stats = attacker.GetComponentInParent<PlayerStats>();

        if (stats == null)
            stats = attacker.GetComponentInChildren<PlayerStats>();

        if (stats == null)
        {
            if (showDebug)
            {
                Debug.LogWarning(
                    $"[RockElementSO] No PlayerStats found on " +
                    $"{attacker.name}. Explosion uses 0 DEF."
                );
            }

            return 0f;
        }

        System.Type type = stats.GetType();

        FieldInfo field = type.GetField(
            defenseStatName,
            BindingFlags.Public |
            BindingFlags.NonPublic |
            BindingFlags.Instance
        );

        if (field != null)
        {
            return Mathf.Max(
                0f,
                ToFloat(field.GetValue(stats))
            );
        }

        PropertyInfo property = type.GetProperty(
            defenseStatName,
            BindingFlags.Public |
            BindingFlags.NonPublic |
            BindingFlags.Instance
        );

        if (property != null && property.CanRead)
        {
            return Mathf.Max(
                0f,
                ToFloat(property.GetValue(stats))
            );
        }

        if (showDebug)
        {
            Debug.LogWarning(
                $"[RockElementSO] Could not find DEF stat " +
                $"'{defenseStatName}' in PlayerStats. " +
                "Check the Defense Stat Name field."
            );
        }

        return 0f;
    }

    private float ToFloat(object value)
    {
        if (value is float floatValue)
            return floatValue;

        if (value is int intValue)
            return intValue;

        if (value is double doubleValue)
            return (float)doubleValue;

        return 0f;
    }

    private Vector3 GetEnemyGroundPosition(
        EnemyHealth enemy
    )
    {
        Vector3 position = enemy.transform.position;

        Collider2D collider =
            enemy.GetComponentInChildren<Collider2D>();

        if (collider != null)
        {
            Bounds bounds = collider.bounds;

            position.x = bounds.center.x;
            position.y = bounds.min.y;
        }

        return position;
    }

    private GameObject GetTargetRoot(GameObject target)
    {
        EnemyHealth enemy =
            target.GetComponent<EnemyHealth>();

        if (enemy == null)
            enemy = target.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
            return enemy.gameObject;

        PlayerHealth player =
            target.GetComponent<PlayerHealth>();

        if (player == null)
            player = target.GetComponentInParent<PlayerHealth>();

        if (player != null)
            return player.gameObject;

        return target;
    }

    private float GetTargetMaxHealth(GameObject target)
    {
        if (target == null)
            return 0f;

        EnemyHealth enemy =
            target.GetComponent<EnemyHealth>();

        if (enemy == null)
            enemy = target.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
            return Mathf.Max(1f, enemy.maxHP);

        PlayerStats stats =
            target.GetComponent<PlayerStats>();

        if (stats == null)
            stats = target.GetComponentInParent<PlayerStats>();

        if (stats != null)
            return Mathf.Max(1f, stats.maxHealth);

        return 0f;
    }

    private void OnValidate()
    {
        hitsRequiredToStun = Mathf.Max(1, hitsRequiredToStun);
        stunDuration = Mathf.Max(0.01f, stunDuration);

        eruptionCooldown = Mathf.Max(0f, eruptionCooldown);
        explosionRadius = Mathf.Max(0.1f, explosionRadius);

        explosionBaseMaxHealthPercent =
            Mathf.Max(0f, explosionBaseMaxHealthPercent);

        explosionPercentPerDefense =
            Mathf.Max(0f, explosionPercentPerDefense);

        minimumExplosionDamage =
            Mathf.Max(0f, minimumExplosionDamage);
    }
}
