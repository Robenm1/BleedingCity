using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public sealed class CapitalPixels : MonoBehaviour {
    Camera lens, display;
    RenderTexture buffer;
    RawImage view;
    Material print;
    Vector4 pulse;
    float pulseStart,pulseTravel,pulseLife;
    public void BeginPulse(Vector3 center,float radius,float push,float duration){
        pulse=new Vector4(center.x,center.y,center.z,radius);
        pulseStart=Time.time;
        pulseTravel=Mathf.Max(.01f,push);
        pulseLife=Mathf.Max(pulseTravel+.05f,duration);
    }
    SlowZone storm;
    public void BeginStorm(SlowZone zone){ storm=zone; }
    void LateUpdate(){
        if(!print)return;
        float age=Time.time-pulseStart;
        bool active=storm && storm.isActive;
        bool pushing=age<pulseLife && pulse.w>0;
        print.SetVector("_Pulse",pushing?pulse:Vector4.zero);
        print.SetVector("_PulseTime",new Vector4(age,pulseTravel,pulseLife,0));
        var p=active?storm.transform.position:Vector3.zero;
        print.SetVector("_Storm",active?new Vector4(p.x,p.y,p.z,storm.radius):Vector4.zero);
        if(!active&&!pushing)return;
        var frame=lens.transform;
        print.SetVector("_StormTime",new Vector4(active?storm.duration-storm.Remaining:0,active?storm.Remaining:0,lens.nearClipPlane,lens.farClipPlane));
        print.SetVector("_Eye",frame.position);
        print.SetVector("_CamRight",frame.right*lens.orthographicSize*lens.aspect);
        print.SetVector("_CamUp",frame.up*lens.orthographicSize);
        print.SetVector("_Ray",frame.forward);
        print.SetTexture("_WorldDepth",buffer,UnityEngine.Rendering.RenderTextureSubElement.Depth);
    }
    void OnEnable(){
        lens=GetComponent<Camera>();
        var shader=Resources.Load<Shader>("CapitalDither");
        if(!shader||lens.targetTexture){enabled=false;return;}
        // The scene renders offscreen. Clear Display 1 before the pixel overlay without drawing the city twice.
        display=new GameObject("Capital output",typeof(Camera),typeof(UnityEngine.Rendering.Universal.UniversalAdditionalCameraData)).GetComponent<Camera>();
        display.transform.SetParent(transform,false);
        display.targetDisplay=lens.targetDisplay;
        display.cullingMask=0;
        display.clearFlags=CameraClearFlags.SolidColor;
        display.backgroundColor=Color.black;
        display.depth=lens.depth+1;
        display.allowHDR=false;
        display.allowMSAA=false;
        display.useOcclusionCulling=false;
        print=new Material(shader);
        var canvas=new GameObject("Capital display",typeof(Canvas)).GetComponent<Canvas>();
        canvas.transform.SetParent(transform,false);
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.targetDisplay=lens.targetDisplay;
        canvas.sortingOrder=-200;
        view=new GameObject("Low resolution",typeof(RawImage)).GetComponent<RawImage>();
        view.transform.SetParent(canvas.transform,false);
        view.raycastTarget=false;
        view.material=print;
        var r=view.rectTransform;
        r.anchorMin=r.offsetMin=r.offsetMax=Vector2.zero;
        r.anchorMax=Vector2.one;
        r.sizeDelta=r.anchoredPosition=Vector2.zero;
        Update();
    }
    void Update(){
        int h=Mathf.Clamp(Screen.height,1,360);
        int w=Mathf.Max(1,Mathf.RoundToInt(Screen.width*(float)h/Mathf.Max(1,Screen.height)));
        if(buffer&&buffer.width==w&&buffer.height==h)return;
        Release();
        buffer=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){filterMode=FilterMode.Point};
        lens.targetTexture=buffer;
        view.texture=buffer;
    }
    void Release(){
        if(!buffer)return;
        if(lens&&lens.targetTexture==buffer)lens.targetTexture=null;
        buffer.Release();Destroy(buffer);
    }
    void OnDisable(){
        Release();
        if(display){display.enabled=false;Destroy(display.gameObject);}
        if(view)Destroy(view.transform.parent.gameObject);
        if(print)Destroy(print);
    }
}
