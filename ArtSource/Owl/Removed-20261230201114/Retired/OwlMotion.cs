using UnityEngine;

[RequireComponent(typeof(SpriteRenderer),typeof(Animator))]
public sealed class OwlMotion : MonoBehaviour
{
    Animator animator;
    SpriteRenderer art;
    Transform actor;
    PlayerMovement movement;
    OwlCloneAbility ability;
    Vector2 previous, facing=Vector2.down, aim;
    float until, stride, movingUntil;
    string action, last;
    bool restart;

    void Awake()
    {
        animator=GetComponent<Animator>();
        art=GetComponent<SpriteRenderer>();
        movement=GetComponentInParent<PlayerMovement>();
        ability=GetComponentInParent<OwlCloneAbility>();
        actor=movement ? movement.transform : transform;
    }

    void OnEnable()
    {
        previous=actor.position;
        last=action=null;
        movingUntil=until=0;
    }

    public void Cue(string pose,float duration,Vector2 direction=default)
    {
        if(pose=="Throw" && Time.time<until && action!="Throw")return;
        action=pose;
        aim=direction;
        until=Time.time+duration;
        restart=true;
    }

    void Update()
    {
        if(Time.deltaTime<=0)return;
        Vector2 now=actor.position;
        var delta=now-previous;
        previous=now;
        if(delta.sqrMagnitude>.000001f && delta.sqrMagnitude<4f)
        {
            facing=delta.normalized;
            movingUntil=Time.time+.06f;
        }
        bool moving=Time.time<movingUntil;
        if(moving)stride=Mathf.Repeat(stride+Time.deltaTime*1.5f,1);
        var dir=facing;
        string pose=moving?"Run":"Idle";
        if(movement && movement.IsDashing())pose="Dash";
        else if(ability && ability.IsPreviewing)pose="Clone";
        else if(Time.time<until)
        {
            pose=action;
            if(aim.sqrMagnitude>.001f)dir=aim;
        }
        bool side=Mathf.Abs(dir.x)>.75f*Mathf.Abs(dir.y);
        art.flipX=side && dir.x<0;
        var state=pose+(side?"Side":dir.y>0?"Back":"Front");
        if(state!=last || (restart && pose==action))
        {
            animator.Play(state,0,pose=="Run"?stride:0f);
            last=state;
        }
        restart=false;
    }
}
