
using System.Collections;
using UnityEngine;

public class RockSeismicEruptionVFX2D : MonoBehaviour
{
    [Header("Crack Animation")]
    public SpriteRenderer crackRenderer;

    [Tooltip("Assign the 3 opening frames in order.")]
    public Sprite[] crackOpeningFrames = new Sprite[3];

    [Tooltip("Time between each animation frame.")]
    [Min(0.01f)]
    public float frameDuration = 0.08f;

    [Header("Explosion")]
    public ParticleSystem explosionParticles;

    [Tooltip("How long the crack stays open after the explosion.")]
    [Min(0f)]
    public float holdOpenDuration = 0.2f;

    [Header("Closing")]
    public bool closeCrackAfterExplosion = true;

    [Tooltip("Multiplier for closing speed. 1 = same speed.")]
    [Min(0.1f)]
    public float closingSpeedMultiplier = 1.25f;

    [Header("Cleanup")]
    [Min(0f)]
    public float extraCleanupDelay = 0.1f;

    private RockElementSO rockElement;
    private GameObject attacker;
    private EnemyHealth origin;

    private bool initialized;

    public void Initialize(
        RockElementSO element,
        GameObject sourceAttacker,
        EnemyHealth sourceEnemy
    )
    {
        if (initialized)
            return;

        initialized = true;

        rockElement = element;
        attacker = sourceAttacker;
        origin = sourceEnemy;

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        if (crackRenderer == null ||
            crackOpeningFrames == null ||
            crackOpeningFrames.Length == 0)
        {
            Debug.LogWarning(
                "[RockSeismicEruptionVFX2D] Missing crack frames."
            );

            Destroy(gameObject);
            yield break;
        }

        if (explosionParticles != null)
        {
            explosionParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        // Step 1: Open the crack.
        for (int i = 0; i < crackOpeningFrames.Length; i++)
        {
            crackRenderer.sprite = crackOpeningFrames[i];

            yield return new WaitForSeconds(frameDuration);
        }

        // Step 2: Explosion at the fully opened crack.
        if (explosionParticles != null)
            explosionParticles.Play(true);

        if (rockElement != null)
        {
            rockElement.ExecuteEruptionExplosion(
                attacker,
                origin,
                transform.position
            );
        }

        // Step 3: Hold the crack open.
        if (holdOpenDuration > 0f)
            yield return new WaitForSeconds(holdOpenDuration);

        // Step 4: Reverse the same frames to close.
        if (closeCrackAfterExplosion)
        {
            float closeFrameDuration =
                frameDuration / closingSpeedMultiplier;

            for (int i = crackOpeningFrames.Length - 1; i >= 0; i--)
            {
                crackRenderer.sprite = crackOpeningFrames[i];

                yield return new WaitForSeconds(closeFrameDuration);
            }
        }

        crackRenderer.enabled = false;

        // Step 5: Let remaining particles disappear naturally.
        if (explosionParticles != null)
        {
            while (explosionParticles.IsAlive(true))
                yield return null;
        }

        if (extraCleanupDelay > 0f)
            yield return new WaitForSeconds(extraCleanupDelay);

        Destroy(gameObject);
    }
}
