using UnityEngine;

[DisallowMultipleComponent]
public sealed class CapitalAtmosphere : MonoBehaviour
{
    public enum Motion { Mist, Cinder, Suspended, Pulse, Train }
    public Motion motion;
    public float phase;
    public float range=1;
    public float period=8;
    Vector3 origin;
    Color ink;
    SpriteRenderer image;

    static Transform observer;
    static Camera view;
    static int sampled=-1;
    static float density;
    static float Fog()
    {
        if(sampled==Time.frameCount)return density;
        sampled=Time.frameCount;
        if(!view)view=Camera.main;
        if(!observer && Time.frameCount%30==0)observer=GameObject.FindWithTag("Player")?.transform;
        Vector2 pos=observer?observer.position:view?view.transform.position:Vector3.zero;
        float proximity=Mathf.Clamp01(1-Vector2.Distance(pos,new Vector2(0,5.85f))/42);
        density=Mathf.SmoothStep(.35f,2.25f,proximity);
        return density;
    }

    void Awake()
    {
        origin=transform.localPosition;
        image=GetComponent<SpriteRenderer>();
        ink=image.color;
    }

    void Update()
    {
        float t=Mathf.Repeat(Time.time/Mathf.Max(period,.1f)+phase,1);
        float wave=Mathf.Sin(t*Mathf.PI*2);
        var c=ink;
        var pos=origin;
        switch(motion)
        {
            case Motion.Mist:
                pos+=new Vector3((t-.5f)*range,.14f*wave,0);
                c.a*=Mathf.Sin(t*Mathf.PI)*Fog()*Mathf.Lerp(1,.32f,Mathf.Clamp01(Vector3.Distance(origin,new Vector3(0,1.95f,0))/13));
                break;
            case Motion.Cinder:
                pos+=new Vector3(.38f*wave,t*range,0);
                c.a*=Mathf.Sin(t*Mathf.PI)*Fog()*Mathf.Lerp(1,.32f,Mathf.Clamp01(Vector3.Distance(origin,new Vector3(0,1.95f,0))/13));
                break;
            case Motion.Suspended:
                pos.y+=range*wave;
                transform.localRotation=Quaternion.Euler(0,0,9*wave);
                break;
            case Motion.Pulse:
                c.a*=.94f+.055f*wave;
                pos.x+=.035f*wave;
                break;
            case Motion.Train:
                // All carriages pass through the same masked trench in lockstep.
                float travel=Mathf.Repeat(Time.time+3f,period);
                image.enabled=travel<8;
                if(!image.enabled)return;
                float x=(travel-4)*2.65f+phase;
                pos+=new Vector3(x,x*.5f,0);
                break;
        }
        transform.localPosition=pos;
        image.color=c;
    }
}

