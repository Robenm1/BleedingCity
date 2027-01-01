using UnityEngine;
using UnityEngine.Rendering;

// Independent of the clone's legacy 2D transform (its Z scale is zero).
public sealed class OwlIceVisual : MonoBehaviour
{
    Material water,ice;
    Transform pool,figure,anchor;
    bool released,ground;
    float elapsed;
    static Mesh patch;
    public static OwlIceVisual Create(bool ground, Vector3 position){
        var v=new GameObject("Owl - meltwater").AddComponent<OwlIceVisual>();
        v.ground=ground;
        v.transform.position=position;
        if(!patch){
            patch=new Mesh{name="Water surface"};
            patch.vertices=new[]{new Vector3(-1,0,-1),new Vector3(-1,0,1),new Vector3(1,0,1),new Vector3(1,0,-1)};
            patch.triangles=new[]{0,1,2,0,2,3};
        }
        v.water=new Material(Resources.Load<Shader>("OwlWater"));
        v.pool=v.Part("Ripples",patch,v.water,8);
        if(!ground){
            v.pool.localRotation=Quaternion.Euler(-60,0,0);
            v.pool.localPosition=new Vector3(0,0,.2f);
        }
        return v;
    }
    Transform Part(string label,Mesh mesh,Material mat,int order){
        var obj=new GameObject(label);
        obj.transform.SetParent(transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=obj.AddComponent<MeshRenderer>();
        r.sharedMaterial=mat;r.sortingOrder=order;r.shadowCastingMode=ShadowCastingMode.Off;
        return obj.transform;
    }
    public void Freeze(Transform target,Quaternion facing){
        anchor=target;released=true;elapsed=0;
        var source=Resources.Load<GameObject>("OwlIce");
        var mesh=source.GetComponentInChildren<MeshFilter>().sharedMesh;
        ice=new Material(Resources.Load<Shader>("OwlFrost"));
        figure=Part("Faceless Owl",mesh,ice,10);
        figure.localRotation=ground?facing:Quaternion.Euler(-25,0,0)*facing;
        if(!ground)figure.localPosition=new Vector3(0,-.8f,-.5f);
        ice.SetFloat("_Rise",0);
        target.GetComponent<SpriteRenderer>().enabled=false;
        transform.position=target.position;
    }
    void LateUpdate(){
        if(released){
            if(!anchor){Destroy(gameObject);return;}
            transform.position=anchor.position;
            elapsed+=Time.deltaTime;
            if(elapsed>.84f)return;
            float t=Mathf.Clamp01(elapsed/.4f);
            ice.SetFloat("_Rise",1-(1-t)*(1-t));
            water.SetFloat("_Freeze",Mathf.Min(1,elapsed/.8f));
            pool.localScale=Vector3.one*(1+.26f*Mathf.Sin(t*Mathf.PI)-.34f*t);
            if(elapsed>=.8f)pool.gameObject.SetActive(false);
        }
        if(ground&&pool.gameObject.activeSelf){
            var p=transform.position;
            float h=p.y+.055f;
            if(Physics.Raycast(p+Vector3.up*.42f,Vector3.down,out var hit,1.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.normal.y>.65f)
                h=Mathf.Max(h,hit.point.y+.035f);
            pool.position=new Vector3(p.x,h,p.z);
        }
    }
    Texture2D pointer;
    void OnGUI(){
        if(!released||!anchor||Event.current.type!=EventType.Repaint)return;
        var cam=Camera.main;
        if(!cam)return;
        if(!pointer){
            pointer=new Texture2D(21,17,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            for(int y=0;y<17;y++)for(int x=0;x<21;x++){
                int dx=Mathf.Abs(x-10);
                float low=dx*1.25f, high=11+dx*.5f;
                Color c=Color.clear;
                if(y>=low&&y<=high)c=(y<low+3||y>high-2||dx>=9)?new Color(.02f,.08f,.16f):new Color(.45f,.97f,1);
                pointer.SetPixel(x,y,c);
            }
            pointer.Apply();
        }
        var p=cam.WorldToViewportPoint(anchor.position+Vector3.up*(ground?2.16f:1.55f));
        Vector2 center=new Vector2(Screen.width,Screen.height)*.5f;
        Vector2 delta=new Vector2((p.x-.5f)*Screen.width,(.5f-p.y)*Screen.height);
        if(p.z<0)delta=-delta;
        float size=Mathf.Clamp(Screen.height*.025f,16,36);
        float ratio=Mathf.Max(Mathf.Abs(delta.x)/Mathf.Max(1,center.x-size),Mathf.Abs(delta.y)/Mathf.Max(1,center.y-size));
        Vector2 at=center+delta/Mathf.Max(1,ratio);
        var before=GUI.matrix;
        if(ratio>1)GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg-90,at);
        GUI.DrawTexture(new Rect(at.x-size*.5f,at.y-size*.4f,size,size*.8f),pointer);
        GUI.matrix=before;
    }
    void OnDestroy(){
        if(pointer)Destroy(pointer);
        if(water)Destroy(water);
        if(ice)Destroy(ice);
    }
}

