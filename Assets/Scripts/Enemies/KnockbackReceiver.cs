using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Transform))]
public class KnockbackReceiver : MonoBehaviour
{
    [Tooltip("Reduce incoming knockback (0 = none, 1 = immune).")]
    [Range(0f, 1f)] public float resistance = 0f;

    private Coroutine kbRoutine;

    private EnemyFollow pausedFollow;

    public void ApplyGroundKnockback(Vector3 direction, float distance, float duration)
    {
        float travel=distance*Mathf.Clamp01(1f-resistance);
        if(travel<=0 || duration<=0)return;
        if(kbRoutine!=null)StopCoroutine(kbRoutine);
        kbRoutine=StartCoroutine(PushGround(direction*travel,duration));
    }

    private IEnumerator PushGround(Vector3 delta,float duration)
    {
        if(TryGetComponent<EnemyFollow>(out var follow) && follow.enabled){
            pausedFollow=follow;
            follow.enabled=false;
        }
        TryGetComponent<CharacterController>(out var controller);
        TryGetComponent<Rigidbody>(out var body);
        float elapsed=0,previous=0;
        var fixedTick=new WaitForFixedUpdate();
        while(elapsed<duration){
            bool physics=body && !controller;
            elapsed+=physics?Time.fixedDeltaTime:Time.deltaTime;
            float fraction=Mathf.SmoothStep(0,1,elapsed/duration);
            Vector3 step=delta*(fraction-previous);
            if(controller && controller.enabled)controller.Move(step);
            else if(physics)body.MovePosition(body.position+step);
            else transform.position+=step;
            previous=fraction;
            if(physics)yield return fixedTick;
            else yield return null;
        }
        ResumeGroundFollow();
        kbRoutine=null;
    }

    private void ResumeGroundFollow(){
        if(pausedFollow)pausedFollow.enabled=true;
        pausedFollow=null;
    }
    private void OnDisable(){ ResumeGroundFollow(); }

    public void ApplyKnockback(Vector2 dir, float distance, float duration)
    {
        if (kbRoutine != null) StopCoroutine(kbRoutine);
        ResumeGroundFollow();
        kbRoutine = StartCoroutine(DoKnockback(dir.normalized, distance * (1f - resistance), duration));
    }

    private IEnumerator DoKnockback(Vector2 dir, float dist, float dur)
    {
        if (dist <= 0f || dur <= 0f) yield break;

        var follow = GetComponent<EnemyFollow>();
        bool reenableFollow = false;
        if (follow != null && follow.enabled)
        {
            follow.enabled = false;
            reenableFollow = true;
        }

        var rb = GetComponent<Rigidbody2D>();
        Vector2 start = transform.position;
        Vector2 end = start + dir * dist;

        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / dur);
            Vector2 pos = Vector2.Lerp(start, end, k);
            if (rb != null)
                rb.MovePosition(pos);
            else
                transform.position = pos;
            yield return null;
        }

        if (reenableFollow && follow != null) follow.enabled = true;
        kbRoutine = null;
    }
}
