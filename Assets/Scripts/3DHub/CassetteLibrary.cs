using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

[DefaultExecutionOrder(100)]
public class CassetteLibrary : MonoBehaviour
{
    [System.Serializable] public class Ability
    {
        public string title;
        public Sprite icon;
        [TextArea(2,4)] public string description;
    }
    [System.Serializable] public class Tape
    {
        public CharacterData character;
        public string characterName, element;
        public Sprite portrait, elementIcon;
        public Color shell;
        public Ability first, second;
    }
    public Tape[] tapes;
    public Material plastic;
    public float range=1.85f;
    readonly List<Transform> models=new();
    readonly List<Material> materials=new();
    DetectiveFirstPersonController player;
    Camera viewer;
    RenderTexture film;
    Font font;
    bool open,near;
    int focus=-1,hover=-1;
    float flip;
    readonly Color ink=new Color32(32,35,37,255);
    readonly Color paper=new Color32(235,222,188,255);

    const string SaveKey="BleedingCity.Cassette";
    int committed=-1;
    public CharacterData Choice => committed>=0 ? tapes[committed].character : null;
    public event System.Action<CharacterData> Changed;
    Image badge;
    void Remember(int index,bool save)
    {
        if(index<0||!tapes[index].character)return;
        committed=selected=index;
        if(save){
            PlayerPrefs.SetString(SaveKey,Choice.characterId);
            PlayerPrefs.Save();
        }
        if(!badge){
            var hud=new GameObject("Equipped cassette",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
            hud.transform.SetParent(transform,false);
            var canvas=hud.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=200;
            var scaler=hud.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);
            scaler.matchWidthOrHeight=1;
            var frame=Print<Image>((RectTransform)hud.transform,0,66,100,100);
            frame.rectTransform.anchorMin=frame.rectTransform.anchorMax=new Vector2(.5f,0);
            frame.color=ink;
            Print<Image>(frame.rectTransform,0,0,92,92).color=paper;
            badge=Print<Image>(frame.rectTransform,0,0,84,84);
            badge.preserveAspect=true;
        }
        badge.sprite=tapes[index].portrait ? tapes[index].portrait : Choice.buttonIcon;
        Changed?.Invoke(Choice);
    }
    void Confirm()
    {
        if(!tapes[selected].character)return;
        Remember(selected,true);
        Close();
    }
    Rect ActionRect(bool confirm)
    {
        float h=Mathf.Clamp(Screen.height*.063f,34,72);
        float w=Mathf.Min(Screen.width*.28f,h*3.65f);
        return new Rect(confirm?Screen.width-w-h*.5f:h*.5f,confirm?Screen.height-h*1.5f:h*.5f,w,h);
    }
    void ActionLabel(bool confirm,GUIStyle style)
    {
        var rect=ActionRect(confirm);
        bool hot=rect.Contains(Event.current.mousePosition);
        GUI.color=hot?Color.white:confirm?new Color(.52f,.91f,.76f):paper;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color=ink;
        GUI.DrawTexture(new Rect(rect.x+3,rect.y+3,rect.width-6,rect.height-6),Texture2D.whiteTexture);
        GUI.color=Color.white;
        var label=new GUIStyle(style){fontSize=(int)Mathf.Min(rect.height*.39f,rect.width*.105f)};
        GUI.Label(rect,confirm?"SELECT   [Space]":"BACK   [Esc]",label);
    }

    void Start()
    {
        player=FindFirstObjectByType<DetectiveFirstPersonController>();
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        for(int i=0;i<tapes.Length;i++) Build(tapes[i],i);
        selected=models.Count/2;
        string saved=PlayerPrefs.GetString(SaveKey,"");
        if(saved.Length>0) Remember(System.Array.FindIndex(tapes,t=>t.character&&t.character.characterId==saved),false);
        Store();
    }

    readonly List<Texture2D> stock=new();
    Texture2D Wear(int w,int h,int seed,bool label)
    {
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var rng=new System.Random(seed);
        var pixels=new Color32[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int edge=Mathf.Min(Mathf.Min(x,w-1-x),Mathf.Min(y,h-1-y));
            float n=Mathf.PerlinNoise(x*.13f+seed,y*.1f);
            float shade=.86f+.12f*n+.04f*rng.Next(-1,2);
            if(edge<2)shade-=.14f;
            if(n<.3f)shade-=.18f;
            if(rng.Next(100)<(edge<3?17:2))shade-=.25f;
            if(label&&w>50&&edge>5)shade=Mathf.Lerp(shade,.97f,.61f);
            pixels[y*w+x]=label?new Color(shade,shade*.95f,shade*.86f):new Color(shade,shade,shade);
        }
        for(int i=0;i<w*h/95;i++){
            int x=rng.Next(w),y=rng.Next(h);
            Color scar=rng.Next(3)==0?Color.white:new Color(.46f,.4f,.33f);
            for(int j=0;j<rng.Next(1,7)&&y+j<h;j++)pixels[(y+j)*w+x]=label&&w>50?Color.Lerp(scar,Color.white,.65f):scar;
        }
        tex.SetPixels32(pixels);tex.Apply(false,true);stock.Add(tex);
        return tex;
    }

    void Wheel(Transform root,Material mat,float x,float y,float z,float diameter,float depth)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name="Reel";
        g.GetComponent<Collider>().enabled=false;
        g.transform.SetParent(root,false);
        g.transform.localRotation=Quaternion.Euler(0,0,90);
        g.transform.localPosition=new Vector3(x,y,z);
        g.transform.localScale=new Vector3(diameter,depth*.5f,diameter);
        g.GetComponent<Renderer>().sharedMaterial=mat;
    }

    void Mechanism(Transform t,Material dark,Material rim,Material shell)
    {
        var metal=Tint(new Color32(169,162,136,255));
        var tape=Tint(new Color32(62,45,38,255));
        Part(t,"Inset",dark,new Vector3(-.155f,0,0),new Vector3(.016f,1.02f,.68f));
        Part(t,"Moulding",shell,new Vector3(-.17f,0,0),new Vector3(.018f,.99f,.65f));
        Part(t,"Reel window",dark,new Vector3(-.185f,0,0),new Vector3(.018f,.78f,.36f));
        Part(t,"Gauge",metal,new Vector3(-.197f,0,0),new Vector3(.01f,.095f,.11f));
        for(int i=-2;i<=2;i++)
            Part(t,"Tick",dark,new Vector3(-.204f,i*.017f,0),new Vector3(.006f,.006f,i==0?.09f:.048f));
        for(int s=-1;s<=1;s+=2){
            float y=.219f*s;
            Wheel(t,tape,-.2f,y,0,s==1?.321f:.282f,.016f);
            Wheel(t,metal,-.212f,y,0,.209f,.014f);
            Wheel(t,dark,-.223f,y,0,.155f,.012f);
            for(int j=0;j<6;j++){
                float a=j*Mathf.PI/3;
                Part(t,"Spindle",metal,new Vector3(-.232f,y+.066f*Mathf.Cos(a),.066f*Mathf.Sin(a)),new Vector3(.012f,.032f,.032f));
            }
            for(int b=-1;b<=1;b+=2){
                Wheel(t,dark,-.184f,.452f*s,.273f*b,.054f,.014f);
                Part(t,"Slot",metal,new Vector3(-.193f,.452f*s,.273f*b),new Vector3(.006f,.008f,.034f));
            }
            Part(t,"Track",rim,new Vector3(-.185f,0,.252f*s),new Vector3(.016f,.78f,.042f));
            for(int j=-4;j<=4;j++)
                Part(t,"Grip",dark,new Vector3(-.184f,s*.445f,j*.039f),new Vector3(.01f,.045f,.014f));
        }
    }

    Material Tint(Color c)
    {
        var m=new Material(plastic){shader=Shader.Find("Universal Render Pipeline/Lit")};
        var grain=Wear(54,80,materials.Count+5,false);
        m.SetTexture("_BaseMap",grain);
        m.SetFloat("_Smoothness",.27f);
        m.EnableKeyword("_EMISSION");
        m.SetTexture("_EmissionMap",grain);
        m.SetColor("_EmissionColor",c.linear*.24f);
        m.SetColor("_BaseColor",c);
        materials.Add(m);
        return m;
    }

    void Part(Transform root,string label,Material m,Vector3 position,Vector3 size)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name=label;
        g.transform.SetParent(root,false);
        g.transform.localPosition=position;
        g.transform.localScale=size;
        g.GetComponent<Collider>().enabled=false;
        g.GetComponent<Renderer>().sharedMaterial=m;
    }

    RectTransform Sheet(Transform root,bool side)
    {
        var g=new GameObject("Printed insert",typeof(RectTransform),typeof(Canvas));
        var t=(RectTransform)g.transform;
        t.SetParent(root,false);
        g.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        t.localPosition=side?new Vector3(.153f,0,0):new Vector3(0,0,-.383f);
        t.localRotation=Quaternion.Euler(0,side?-90:0,0);
        t.localScale=Vector3.one*.002f;
        t.sizeDelta=new Vector2(side?346:122,518);
        var paperStock=g.AddComponent<RawImage>();
        paperStock.texture=Wear(side?96:36,144,stock.Count+17,true);
        paperStock.color=paper;
        return t;
    }

    T Print<T>(RectTransform parent,float x,float y,float w,float h) where T:Graphic
    {
        var g=new GameObject(typeof(T).Name,typeof(RectTransform));
        var t=(RectTransform)g.transform;
        t.SetParent(parent,false);
        t.anchoredPosition=new Vector2(x,y);
        t.sizeDelta=new Vector2(w,h);
        return g.AddComponent<T>();
    }
    Text TextAt(RectTransform p,string value,float x,float y,int size,float w,float h,Color color)
    {
        var text=Print<Text>(p,x,y,w,h);
        text.font=font;
        text.text=value;
        text.fontSize=size;
        text.color=color;
        text.alignment=TextAnchor.MiddleCenter;
        text.fontStyle=FontStyle.Bold;
        text.resizeTextForBestFit=true;
        text.resizeTextMinSize=9;
        text.resizeTextMaxSize=size;
        return text;
    }
    void Icon(RectTransform p,Sprite sprite,float x,float y,float size)
    {
        if(!sprite)return;
        var img=Print<Image>(p,x,y,size,size);
        img.sprite=sprite;
        img.preserveAspect=true;
    }
    [Header("Pyro / first ability by summon stage")]
    [SerializeField] string[] summonNames={"Fire Spirit","Fire Eagle","Fire Dog","Fire Golem"};
    [SerializeField,TextArea(2,4)] string[] stageBriefs={
        "Rush through enemies at 2.5x speed for 3 seconds.",
        "Your eagle fires two fireballs per shot for 5 seconds.",
        "Your dog strikes nearby enemies with five rapid slashes.",
        "Your golem creates a fiery circle that shields you and burns enemies."
    };
    AbilityHUDData.AbilityHUDVariant[] stages;
    int pyro=-1,stage;
    Image stageIcon,previous,next;
    Text stageTitle,stageName,stageDescription;

    Image StageArrow(RectTransform sheet,int direction,Color color)
    {
        var arrow=Print<Image>(sheet,direction*129,78,40,40);
        arrow.color=color;
        arrow.name=direction<0?"Previous stage":"Next stage";
        for(int i=-3;i<=3;i++)
            Print<Image>(arrow.rectTransform,direction*(5-Mathf.Abs(i)*3),i*3,7,3).color=paper;
        return arrow;
    }

    void ShowStage(int index)
    {
        stage=Mathf.Clamp(index,0,stages.Length-1);
        var variant=stages[stage];
        stageIcon.sprite=variant.icon;
        stageTitle.text=variant.variantName;
        stageName.text=(stage+1)+" / "+stages.Length+"   "+summonNames[stage].ToUpperInvariant();
        stageDescription.text=stageBriefs[stage];
        previous.gameObject.SetActive(stage>0);
        next.gameObject.SetActive(stage<stages.Length-1);
    }

    void FirstPower(RectTransform sheet,Tape data,int index)
    {
        var hud=data.character && data.character.characterPrefab ?
            data.character.characterPrefab.GetComponentInChildren<AbilityHUDData>(true) : null;
        if(!hud || data.character.characterId!="FireDetective" || hud.ability1Variants==null ||
            hud.ability1Variants.Length!=4 || summonNames.Length<4 || stageBriefs.Length<4){
            Power(sheet,data.first,76,data.shell);
            return;
        }
        pyro=index;
        stages=hud.ability1Variants;
        Print<Image>(sheet,0,115,304,3).color=data.shell;
        previous=StageArrow(sheet,-1,data.shell);
        next=StageArrow(sheet,1,data.shell);
        stageName=TextAt(sheet,"",0,95,16,210,22,data.shell);
        stageTitle=TextAt(sheet,"",0,66,23,212,34,ink);
        stageIcon=Print<Image>(sheet,-116,-1,68,68);
        stageIcon.preserveAspect=true;
        stageDescription=TextAt(sheet,"",39,-1,18,216,88,ink);
        ShowStage(0);
    }

    bool StageInput(Vector2 mouse,bool click,bool left,bool right)
    {
        if(pyro<0||focus!=pyro||flip<1||returning)return false;
        int direction=left?-1:right?1:0;
        foreach(var arrow in new[]{previous,next}){
            if(!arrow.gameObject.activeSelf)continue;
            Vector3 center=viewer.WorldToViewportPoint(arrow.transform.position);
            float radius=24f*arrow.rectTransform.lossyScale.y*Screen.height/(2*viewer.orthographicSize);
            bool over=Mathf.Abs(mouse.x-center.x*Screen.width)<=radius &&
                      Mathf.Abs(mouse.y-center.y*Screen.height)<=radius;
            arrow.color=over?ink:tapes[pyro].shell;
            if(over&&click) direction=arrow==previous?-1:1;
        }
        if(direction==0)return false;
        ShowStage(stage+direction);
        return true;
    }

    void Power(RectTransform p,Ability a,float y,Color accent)
    {
        Print<Image>(p,0,y+35,304,3).color=accent;
        Icon(p,a.icon,-116,y-34,68);
        TextAt(p,a.title,36,y+8,22,218,36,ink);
        TextAt(p,a.description,36,y-52,18,218,88,ink);
    }
    void Build(Tape data,int index)
    {
        var t=new GameObject(data.characterName).transform;
        models.Add(t);
        var shell=Tint(data.shell);
        var black=Tint(ink);
        var rim=Tint(Color.Lerp(data.shell,Color.white,.18f));
        Part(t,"Case",shell,Vector3.zero,new Vector3(.3f,1.12f,.76f));
        Part(t,"Seam",black,new Vector3(-.111f,0,0),new Vector3(.016f,1.125f,.764f));
        foreach(int sign in new[]{-1,1})
            Part(t,"Lip",rim,new Vector3(0,sign*.55f,0),new Vector3(.306f,.026f,.766f));
        Mechanism(t,black,rim,shell);
        var spine=Sheet(t,false);
        Print<Image>(spine,0,189,106,108).color=ink;
        Icon(spine,data.portrait,0,189,100);
        string name=data.characterName.ToUpperInvariant();
        for(int j=0;j<name.Length;j++)
            TextAt(spine,name[j].ToString(),0,99-(j+.5f)*255/name.Length,52,105,250/name.Length,ink);
        Print<Image>(spine,0,-177,98,6).color=data.shell;
        TextAt(spine,"B1 / "+(index+1).ToString("00"),0,-213,24,112,48,ink);
        var side=Sheet(t,true);
        Print<Image>(side,0,197,345,124).color=ink;
        Icon(side,data.portrait,-110,196,98);
        TextAt(side,name,51,215,34,202,54,paper);
        Icon(side,data.elementIcon,-21,165,36);
        TextAt(side,data.element,66,165,22,126,37,paper);
        FirstPower(side,data,index);
        Power(side,data.second,-87,data.shell);
        TextAt(side,"WARD  07    /    FIELD  RECORDS",0,-232,14,310,28,ink);
        var hitbox=t.gameObject.AddComponent<BoxCollider>();
        hitbox.size=new Vector3(.4f,1.13f,.77f);
        hitbox.center=new Vector3(-.04f,0,0);
        BatchParts(t);
    }

    readonly List<Mesh> batches=new();
    void BatchParts(Transform root)
    {
        var groups=new Dictionary<Material,List<CombineInstance>>();
        foreach(var part in root.GetComponentsInChildren<MeshFilter>()){
            var mat=part.GetComponent<Renderer>().sharedMaterial;
            if(!groups.TryGetValue(mat,out var group))groups[mat]=group=new List<CombineInstance>();
            group.Add(new CombineInstance{mesh=part.sharedMesh,transform=root.worldToLocalMatrix*part.transform.localToWorldMatrix});
            part.gameObject.SetActive(false);
            Destroy(part.gameObject);
        }
        foreach(var pair in groups){
            var mesh=new Mesh{name="Cassette hardware"};
            mesh.CombineMeshes(pair.Value.ToArray());
            batches.Add(mesh);
            var part=new GameObject(mesh.name);
            part.transform.SetParent(root,false);
            part.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
    }

    void Store()
    {
        for(int i=0;i<models.Count;i++){
            Transform t=models[i];
            t.SetParent(transform,false);
            t.localPosition=new Vector3((i-(models.Count-1)*.5f)*.225f,1.35f,-.044f);
            t.localScale=Vector3.one*.38f;
            t.localRotation=Quaternion.identity;
            t.GetComponent<BoxCollider>().enabled=false;
            t.gameObject.SetActive(true);
        }
    }

    void Open()
    {
        if(!viewer){
            viewer=new GameObject("Archive camera").AddComponent<Camera>();
            viewer.transform.position=new Vector3(0,0,-600);
            viewer.GetUniversalAdditionalCameraData().SetRenderer(0);
            viewer.orthographic=true;
            viewer.nearClipPlane=.1f;
            viewer.farClipPlane=8;
            viewer.clearFlags=CameraClearFlags.SolidColor;
            viewer.backgroundColor=Color.clear;
            viewer.allowHDR=false;
            viewer.allowMSAA=false;
            film=new RenderTexture(1440,900,24,RenderTextureFormat.ARGB32);
            viewer.targetTexture=film;
            var key=new GameObject("Inspection lamp").AddComponent<Light>();
            key.transform.SetParent(viewer.transform,false);
            key.transform.localPosition=new Vector3(-1.3f,1.8f,.3f);
            key.type=LightType.Point;
            key.range=9;
            key.intensity=10;
            key.color=new Color(1f,.91f,.8f);
        }
        viewer.gameObject.SetActive(true);
        if(committed>=0)selected=committed;
        open=true;
        player.enabled=false;
        foreach(var t in models){
            t.SetParent(viewer.transform,false);
            t.GetComponent<BoxCollider>().enabled=true;
        }
        Layout();
    }

    void Close()
    {
        open=false;
        focus=hover=-1;
        flip=0;
        Store();
        viewer.gameObject.SetActive(false);
        offset=0;
        player.ResumeFromArchive();
    }

    int selected;
    float offset;
    int Wrap(int i)=>(i%models.Count+models.Count)%models.Count;
    void Step(int direction)
    {
        if(Mathf.Abs(offset)>.02f||flip>0)return;
        selected=Wrap(selected+direction);
        offset=direction;
        hover=-1;
    }
    void Pick(int index)
    {
        if(index<0||Mathf.Abs(offset)>.02f)return;
        if(index!=selected){Step(Wrap(index-selected)==1?1:-1);return;}
        if(focus<0){focus=selected;returning=false;}
        else returning=true;
    }
    Rect Arrow(int sign)
    {
        float a=Mathf.Clamp(Screen.width*.064f,40,Screen.height*.105f);
        return new Rect(sign<0?Screen.width*.028f:Screen.width*.972f-a,(Screen.height-a)/2,a,a);
    }
    void Layout()
    {
        float aspect=(float)Screen.width/Screen.height;
        viewer.aspect=aspect;
        viewer.orthographicSize=Mathf.Max(1f,1.45f/aspect);
        offset=Mathf.MoveTowards(offset,0,Time.unscaledDeltaTime*2.7f);
        float spacing=viewer.orthographicSize*aspect*.59f;
        for(int i=0;i<models.Count;i++){
            var t=models[i];
            float f=i==focus?Mathf.SmoothStep(0,1,flip):0;
            float slot=Mathf.Repeat(i-selected+Mathf.SmoothStep(0,1,Mathf.Abs(offset))*Mathf.Sign(offset)+1.5f,models.Count)-1.5f;
            float center=1-Mathf.Clamp01(Mathf.Abs(slot));
            float wrap=Mathf.Clamp01((1.5f-Mathf.Abs(slot))*2);
            float scale=Mathf.Lerp(i==hover?.87f:.77f,1.32f,center);
            t.localPosition=new Vector3(slot*spacing,.045f*center-.035f,5-2*center-.55f*f);
            t.localScale=Vector3.one*Mathf.Lerp(scale,1.37f,f)*Mathf.Max(.001f,wrap);
            t.localRotation=Quaternion.Euler(0,Mathf.Lerp(-42+slot*5,90,f),Mathf.Lerp(-6+slot*3,0,f));
            t.gameObject.SetActive(focus<0||focus==i||flip<.15f);
        }
        Physics.SyncTransforms();
    }
    void Update()
    {
        if(!player||Keyboard.current==null)return;
        var kb=Keyboard.current;
        if(!open){
            var eye=player.GetComponentInChildren<Camera>().transform;
            Vector3 delta=transform.TransformPoint(new Vector3(0,1.35f,-.16f))-eye.position;
            near=player.enabled && Cursor.lockState==CursorLockMode.Locked && delta.sqrMagnitude<range*range &&
                Vector3.Dot(eye.forward,delta.normalized)>.1f;
            if(near&&kb.fKey.wasPressedThisFrame)Open();
            return;
        }
        var mouse=Mouse.current;
        if(kb.escapeKey.wasPressedThisFrame||kb.fKey.wasPressedThisFrame){Close();return;}
        if(kb.spaceKey.wasPressedThisFrame){Confirm();return;}
        if(mouse==null)return;
        hover=-1;
        var pos=mouse.position.ReadValue();
        var ray=viewer.ViewportPointToRay(new Vector3(pos.x/Screen.width,pos.y/Screen.height,0));
        if(Physics.Raycast(ray,out var hit,8))hover=models.IndexOf(hit.transform);
        if(mouse.rightButton.wasPressedThisFrame){if(focus<0){Close();return;} returning=true;}
        var point=new Vector2(pos.x,Screen.height-pos.y);
        bool click=mouse.leftButton.wasPressedThisFrame;
        if(click&&ActionRect(false).Contains(point)){Close();return;}
        if(click&&ActionRect(true).Contains(point)){Confirm();return;}
        if(StageInput(pos,click,kb.leftArrowKey.wasPressedThisFrame,kb.rightArrowKey.wasPressedThisFrame))return;
        if(kb.leftArrowKey.wasPressedThisFrame||(click&&Arrow(-1).Contains(point)))Step(-1);
        else if(kb.rightArrowKey.wasPressedThisFrame||(click&&Arrow(1).Contains(point)))Step(1);
        else if(click)Pick(hover);
        if(focus>=0){
            flip=Mathf.MoveTowards(flip,returning?0:1,Time.unscaledDeltaTime*2.35f);
            if(returning&&flip<=0)focus=-1;
        }
        Layout();
    }
    bool returning;
    void OnGUI()
    {
        if(!open&&!near)return;
        if(Event.current.type!=EventType.Repaint)return;
        var old=GUI.color;
        GUI.depth=-200;
        float w=Screen.width,h=Screen.height;
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,fontSize=Mathf.Max(15,(int)(h*.026f))};
        style.normal.textColor=paper;
        if(open){
            GUI.color=new Color(.01f,.018f,.023f,.86f);
            GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(0,0,w,h),film,ScaleMode.StretchToFill,true);
            GUI.Label(new Rect(0,h*.025f,w,h*.07f),"B1    /    CASSETTE ARCHIVE",style);
            ActionLabel(false,style);
            ActionLabel(true,style);
            if(focus<0){
                for(int sign=-1;sign<=1;sign+=2){
                    Rect rect=Arrow(sign);
                    bool hot=rect.Contains(Event.current.mousePosition);
                    GUI.color=hot?paper:new Color(.15f,.2f,.21f,.95f);
                    GUI.DrawTexture(rect,Texture2D.whiteTexture);
                    GUI.color=hot?ink:paper;
                    float unit=Mathf.Max(2,Mathf.Floor(rect.width/16));
                    for(int j=-4;j<=4;j++)
                        GUI.DrawTexture(new Rect(rect.center.x+sign*(2-Mathf.Abs(j))*unit-unit,rect.center.y+(j-.5f)*unit,unit*2,unit),Texture2D.whiteTexture);
                }
                GUI.color=Color.white;
            }
            style.fontSize=Mathf.Max(13,(int)(h*.021f));
            GUI.Label(new Rect(0,h*.91f,w,h*.07f),(focus<0?"Arrows to browse     /     Click center to inspect":"Click to flip back"),style);
        }else{
            GUI.color=new Color(.02f,.04f,.05f,.91f);
            GUI.DrawTexture(new Rect(w*.5f-175,h*.72f,350,48),Texture2D.whiteTexture);
            GUI.color=Color.white;
            style.fontSize=Mathf.Min(21,style.fontSize);
            GUI.Label(new Rect(0,h*.72f,w,48),"[F]  Select your character",style);
        }
        GUI.color=old;
    }
    void OnDestroy()
    {
        if(viewer)Destroy(viewer.gameObject);
        if(film){film.Release();Destroy(film);}
        foreach(var mesh in batches)Destroy(mesh);
        foreach(var tex in stock)Destroy(tex);
        foreach(var m in materials)Destroy(m);
    }
}