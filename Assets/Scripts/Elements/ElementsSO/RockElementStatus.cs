
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class RockElementStatus : MonoBehaviour
{
    [Header("Runtime")]
    [SerializeField] private int hitCount;
    [SerializeField] private bool isStunned;
    [SerializeField] private float nextEruptionTime;

    private Rigidbody2D _rb;
    private Coroutine _stunRoutine;

    private readonly List<MonoBehaviour> _disabledBehaviours = new();

    public int HitCount => hitCount;
    public bool IsStunned => isStunned;

    public float EruptionCooldownRemaining =>
        Mathf.Max(0f, nextEruptionTime - Time.time);

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Returns true whenever the hit threshold is reached,
    // even if the eruption itself is on cooldown.
    public bool RegisterRockHit(
    int hitsRequiredToStun,
    float stunDuration,
    bool resetHitsAfterStun,
    bool showDebug,
    bool applyStun = true
)
    {
        hitsRequiredToStun = Mathf.Max(1, hitsRequiredToStun);
        stunDuration = Mathf.Max(0.01f, stunDuration);

        hitCount++;

        if (showDebug)
        {
            Debug.Log(
                $"[RockElementStatus] {name} Rock hits: " +
                $"{hitCount}/{hitsRequiredToStun}"
            );
        }

        if (hitCount < hitsRequiredToStun)
            return false;

        ApplyStun(stunDuration, showDebug);

        if (resetHitsAfterStun)
            hitCount = 0;

        return true;
    }

    // Cooldown belongs to this enemy, not the player.
    public bool TryStartEruptionCooldown(float cooldown)
    {
        if (Time.time < nextEruptionTime)
            return false;

        nextEruptionTime = Time.time + Mathf.Max(0f, cooldown);
        return true;
    }

    private void ApplyStun(float duration, bool showDebug)
    {
        if (_stunRoutine != null)
        {
            StopCoroutine(_stunRoutine);
            _stunRoutine = null;
        }

        // Important when a second stun happens during an existing stun:
        // do not clear the list of scripts that need restoring.
        _stunRoutine = StartCoroutine(
            StunRoutine(duration, showDebug)
        );
    }

    private IEnumerator StunRoutine(float duration, bool showDebug)
    {
        isStunned = true;

        if (showDebug)
        {
            Debug.Log(
                $"[RockElementStatus] {name} STUN START " +
                $"for {duration:F1}s."
            );
        }

        StopRigidbody();
        DisableEnemyControlScripts();

        float timer = duration;

        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            StopRigidbody();
            yield return null;
        }

        StopRigidbody();
        EnableEnemyControlScripts();

        isStunned = false;
        _stunRoutine = null;

        if (showDebug)
            Debug.Log($"[RockElementStatus] {name} STUN END.");
    }

    private void StopRigidbody()
    {
        if (_rb == null)
            _rb = GetComponent<Rigidbody2D>();

        if (_rb == null)
            return;

        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0f;
    }

    private void DisableEnemyControlScripts()
    {
        MonoBehaviour[] behaviours = GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour == null ||
                behaviour == this ||
                !behaviour.enabled ||
                !ShouldDisableForStun(behaviour))
            {
                continue;
            }

            if (_disabledBehaviours.Contains(behaviour))
                continue;

            behaviour.enabled = false;
            _disabledBehaviours.Add(behaviour);
        }
    }

    private void EnableEnemyControlScripts()
    {
        foreach (MonoBehaviour behaviour in _disabledBehaviours)
        {
            if (behaviour != null)
                behaviour.enabled = true;
        }

        _disabledBehaviours.Clear();
    }

    private bool ShouldDisableForStun(MonoBehaviour behaviour)
    {
        string scriptName =
            behaviour.GetType().Name.ToLowerInvariant();

        if (scriptName.Contains("health")) return false;
        if (scriptName.Contains("status")) return false;
        if (scriptName.Contains("element")) return false;
        if (scriptName.Contains("mark")) return false;
        if (scriptName.Contains("damagepopup")) return false;

        if (scriptName.Contains("movement")) return true;
        if (scriptName.Contains("move")) return true;
        if (scriptName.Contains("ai")) return true;
        if (scriptName.Contains("chase")) return true;
        if (scriptName.Contains("follow")) return true;
        if (scriptName.Contains("attack")) return true;
        if (scriptName.Contains("shooter")) return true;
        if (scriptName.Contains("melee")) return true;
        if (scriptName.Contains("enemy")) return true;

        return false;
    }

    private void OnDisable()
    {
        if (_stunRoutine != null)
        {
            StopCoroutine(_stunRoutine);
            _stunRoutine = null;
        }

        EnableEnemyControlScripts();
        isStunned = false;
    }
}
