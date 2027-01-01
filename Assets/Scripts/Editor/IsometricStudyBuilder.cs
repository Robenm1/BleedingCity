using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Collections.Generic;

internal static class IsometricStudyBuilder
{
    const string ScenePath="Assets/Scenes/IsometricStudy.unity";
    const string Dir="Assets/IsometricStudy/";
    static Dictionary<string,Material> materials=new Dictionary<string,Material>();
    static Transform group;
    [MenuItem("Tools/Bleeding City/Create isometric study")]
    static void CreateStudy()=>Build();
    [MenuItem("Tools/Bleeding City/Check isometric study %#F11")]
    static void Check(){
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=ScenePath||Application.isPlaying||scene.isDirty)return;
        foreach(var o in scene.GetRootGameObjects())
            if(o.name=="Empty shopfront"&&o.transform.position.x>0)o.transform.rotation=Quaternion.Euler(0,90,0);
        Physics.SyncTransforms();
        var cc=GameObject.Find("Walker").GetComponent<CharacterController>();
        var start=cc.transform.position;
        for(int i=0;i<40;i++)cc.Move(new Vector3(0,-.05f,.1f));
        float distance=cc.transform.position.z;
        cc.enabled=false;cc.transform.position=start;cc.enabled=true;
        for(int i=0;i<40;i++)cc.Move(new Vector3(-.1f,-.05f,0));
        float blocked=cc.transform.position.x;
        cc.enabled=false;cc.transform.position=start;cc.enabled=true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        File.WriteAllText("Logs/IsometricStudy.txt","Travel "+distance+" car stop "+blocked);
        var cam=Camera.main;
        
            var rt=RenderTexture.GetTemporary(1152,648,24);
            var active=RenderTexture.active;var image=new Texture2D(1152,648,TextureFormat.RGB24,false);
            try{
                cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,1152,648),0,0);image.Apply();
                Directory.CreateDirectory("ArtSource/IsometricStudy");
                File.WriteAllBytes("ArtSource/IsometricStudy/Street.png",image.EncodeToPNG());
            }finally{
                cam.targetTexture=null;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);
            }

    }
    static Material Paint(string hex){
        if(materials.TryGetValue(hex,out var m)&&m)return m;
        string path=Dir+hex+".mat";
        m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            ColorUtility.TryParseHtmlString("#"+hex,out var c);
            m.SetColor("_BaseColor",c);m.SetFloat("_Smoothness",.04f);
            if(hex=="FF3451"||hex=="98F1FF"){
                m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*1.35f);
            }
            AssetDatabase.CreateAsset(m,path);
        }
        materials[hex]=m;return m;
    }
    static Transform Node(string name,Transform parent=null){
        var t=new GameObject(name).transform;t.SetParent(parent,false);return t;
    }
    static Transform Box(string name,float x,float y,float z,float w,float h,float d,string col,bool solid=false,float yaw=0){
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;
        o.transform.SetParent(group,false);o.transform.localPosition=new Vector3(x,y,z);
        o.transform.localScale=new Vector3(w,h,d);o.transform.localRotation=Quaternion.Euler(0,yaw,0);
        o.GetComponent<Renderer>().sharedMaterial=Paint(col);
        if(!solid)Object.DestroyImmediate(o.GetComponent<BoxCollider>());
        return o.transform;
    }
    static void Build(){
        if(File.Exists(ScenePath)||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var prior=SceneManager.GetActiveScene();
        bool solo=SceneManager.sceneCount==1&&!prior.isDirty&&!string.IsNullOrEmpty(prior.path);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        try{
            if(!AssetDatabase.IsValidFolder("Assets/IsometricStudy"))AssetDatabase.CreateFolder("Assets","IsometricStudy");
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.68f,.75f,.84f);
            RenderSettings.skybox=null;
            var sun=Node("Late afternoon").gameObject.AddComponent<Light>();
            sun.type=LightType.Directional;sun.intensity=1.65f;sun.color=new Color(1,.93f,.81f);
            sun.transform.rotation=Quaternion.Euler(47,118,0);sun.shadows=LightShadows.Hard;sun.shadowStrength=.78f;
            RenderSettings.sun=sun;
            var cam=Node("Isometric camera").gameObject.AddComponent<Camera>();
            cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=7.1f;
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.53f,.63f,.67f);
            cam.GetUniversalAdditionalCameraData().SetRenderer(0);
            cam.transform.rotation=Quaternion.Euler(36,45,0);
            cam.transform.position=Vector3.up*.7f-cam.transform.forward*28;
            cam.gameObject.AddComponent<AudioListener>();
            group=Node("Street");
            Box("Foundation",0,-.25f,0,66,.4f,66,"687975",true);
            Box("Asphalt",0,-.058f,0,9,.12f,64,"485962",true);
            Box("Cross street",0,-.06f,0,64,.12f,7,"485962",true);
            for(int i=-10;i<=10;i++){
                if(Mathf.Abs(i)>1)Box("Faded lane",0,.009f,2.4f*i,.095f,.01f,1.14f,"C5B998");
                if(Mathf.Abs(i)>2)Box("Lane",2.4f*i,.009f,0,1.2f,.01f,.09f,"C5B998");
            }
            for(int i=-4;i<=4;i++)Box("Crossing",i*.86f,.012f,3.98f,.48f,.012f,1.45f,"C0C2AC");
            var rng=new System.Random(35);
            float R(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
            foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1}){
                for(int i=0;i<11;i++)for(int j=0;j<11;j++){
                    Box("Slab",x*(5.5f+i*2),.021f,z*(4.5f+j*2),1.98f,.16f,1.98f,rng.Next(3)==0?"9CA49F":"ABB0A6",true);
                }
                for(int i=0;i<13;i++){
                    Box("Curb",4.55f*x,.108f,z*(4.25f+1.5f*i),.18f,.15f,1.47f,"C7C8B6");
                    Box("Curb",x*(5.25f+1.5f*i),.11f,3.55f*z,1.47f,.15f,.18f,"C7C8B6");
                }
            }
            group=Node("Study perimeter");
            for(int k=0;k<4;k++){
                var edge=Box("Limit",0,1,0,29,3,.4f,"485962",true);
                edge.localRotation=Quaternion.Euler(0,90*k,0);
                edge.position=edge.forward*13+Vector3.up;edge.GetComponent<Renderer>().enabled=false;
            }
            void Ruin(float x,float z,float rotation){
                group=Node("Empty shopfront");group.position=new Vector3(x,.1f,z);group.rotation=Quaternion.Euler(0,rotation,0);
                Box("Floor",0,.09f,1.65f,7,.18f,3.4f,"768383",true);
                Box("Rear",-1,1.6f,3.2f,5,3.2f,.32f,"798684",true);
                Box("Return",-3.3f,1.65f,1.6f,.37f,3.3f,3.4f,"A3AAA1",true);
                for(int i=0;i<5;i++){
                    float a=-3.3f+i*1.63f;
                    float h=i<3?3.5f:i==3?2.45f:1.2f;
                    Box("Column",a,h/2,0,.35f,h,.46f,"B9B8A7",true);
                    if(i==2||i==4)continue;
                    Box("Sill",a+.8f,.52f,0,1.45f,1,.33f,"909C94",true);
                    Box("Window recess",a+.8f,1.74f,.22f,1.33f,1.55f,.13f,"26383F",true);
                    Box("Mullion",a+.8f,1.77f,0,.075f,1.56f,.12f,"526261");
                    Box("Lintel",a+.8f,2.64f,0,1.6f,.22f,.52f,"B9B8A7");
                }
                Box("Cornice",-1.56f,3.38f,0,4,.32f,.75f,"CBD0BF");
                for(int j=0;j<9;j++){
                    float h=R(.35f,1.65f);
                    Box("Ivy",-3.2f+j*.19f,3.5f-h/2,-.44f,.24f,h,.19f,j%2==0?"546A46":"667D53");
                }
            }
            Ruin(-8.1f,6.6f,0);Ruin(6.6f,7.8f,90);Ruin(7.5f,-7.8f,90);
            group=Node("Overgrowth");
            foreach(var pos in new[]{new Vector3(-5.6f,0,4.7f),new Vector3(5.5f,0,9),new Vector3(8.7f,0,-4.5f),new Vector3(-10,0,-6)}){
                Box("Trunk",pos.x,1.6f,pos.z,.39f,3.2f,.4f,"51483F",true,22);
                for(int j=0;j<7;j++)Box("Canopy",pos.x+R(-1,1),R(2.6f,3.9f),pos.z+R(-1,1),R(1.2f,2.2f),1.25f,1.6f,new[]{"506744","6D8455","87995F"}[j%3],false,R(0,60));
            }
            for(int j=0;j<90;j++){
                float x=R(4.7f,11)*(j%2==0?1:-1),z=R(3.9f,12)*(j%3==0?-1:1);
                for(int a=0;a<4;a++){
                    float h=R(.1f,.52f);
                    Box("Weeds",x+R(-.38f,.38f),.1f+h/2,z+R(-.3f,.3f),.29f,h,.27f,a%2==0?"87995F":"64784F",false,R(0,90));
                }
            }
            group=Node("Abandoned car");group.position=new Vector3(-3.2f,0,.4f);group.rotation=Quaternion.Euler(0,-14,0);
            Box("Body",0,.57f,0,1.7f,.63f,3.74f,"728B82",true);
            Box("Glass",0,1.13f,-.21f,1.48f,.57f,2.1f,"283D46",true);
            Box("Roof",0,1.46f,-.21f,1.55f,.15f,2.18f,"91A499");
            for(int i=-1;i<=1;i+=2){
                Box("Door frame",.75f*i,1.14f,-.28f,.1f,.6f,.13f,"728B82");
                Box("Tail light",.6f*i,.61f,-1.89f,.33f,.18f,.06f,"883D38");
                for(int j=-1;j<=1;j+=2)Box("Wheel",.79f*i,.33f,1.12f*j,.26f,.64f,.65f,"232C30",true);
            }
            group=Node("Rupture");
            var cracks=new[]{new Vector2(1.7f,6),new Vector2(2.2f,4.1f),new Vector2(1.7f,3),new Vector2(3.6f,2.7f),new Vector2(4,1.6f),new Vector2(6.4f,1.1f),new Vector2(7.6f,-.7f)};
            for(int j=1;j<cracks.Length;j++){
                var mid=(cracks[j-1]+cracks[j])/2;var delta=cracks[j]-cracks[j-1];
                float yaw=Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg;
                Box("Split",mid.x,.027f,mid.y,.42f,.012f,delta.magnitude+.14f,"351E2D",false,yaw);
                Box("Ember",mid.x,.043f,mid.y,.096f,.01f,delta.magnitude+.05f,"FF3451",false,yaw);
                for(int k=0;k<5;k++)Box("Fragment",mid.x+R(-.66f,.66f),.1f,mid.y+R(-.66f,.66f),R(.15f,.42f),R(.15f,.4f),.29f,"39373F",false,R(0,90));
            }
            var player=Node("Walker");
            var cc=player.gameObject.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.3f;cc.center=Vector3.up*.91f;cc.stepOffset=.28f;
            var w=player.gameObject.AddComponent<IsometricStudyWalker>();w.view=cam;
            var body=Node("Figure",player);w.body=body;group=body;body.rotation=Quaternion.Euler(0,200,0);
            Box("Coat",0,1.04f,0,.54f,.72f,.37f,"263650");
            Box("Belt",0,.92f,0,.56f,.085f,.4f,"342C34");
            Box("Fur",0,1.39f,0,.69f,.18f,.48f,"E9EADC");
            Box("Head",0,1.63f,0,.41f,.42f,.39f,"CCA584");
            Box("Hair",0,1.83f,-.04f,.46f,.19f,.48f,"B9C9E1");
            Box("Ponytail",.21f,1.63f,-.25f,.2f,.58f,.2f,"849AB8");
            Box("Visor",0,1.67f,.208f,.42f,.073f,.05f,"98F1FF");
            for(int j=-1;j<=1;j+=2){
                group=Node("Boot",body);group.localPosition=new Vector3(.15f*j,.75f,0);
                if(j<0)w.leftLeg=group;else w.rightLeg=group;
                Box("Leg",0,-.355f,0,.21f,.69f,.24f,"222936");
                Box("Toe",0,-.64f,.04f,.23f,.16f,.34f,"362D32");
                group=Node("Sleeve",body);group.localPosition=new Vector3(.36f*j,1.32f,0);
                if(j<0)w.leftArm=group;else w.rightArm=group;
                Box("Arm",0,-.26f,0,.18f,.57f,.24f,"3F5274");
                Box("Glove",0,-.56f,.02f,.18f,.16f,.22f,"171D28");
            }
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException(ScenePath);
            if(solo)EditorSceneManager.CloseScene(prior,true);
            Physics.SyncTransforms();
            var rt=RenderTexture.GetTemporary(1152,648,24);
            var active=RenderTexture.active;var image=new Texture2D(1152,648,TextureFormat.RGB24,false);
            try{
                cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,1152,648),0,0);image.Apply();
                Directory.CreateDirectory("ArtSource/IsometricStudy");
                File.WriteAllBytes("ArtSource/IsometricStudy/Street.png",image.EncodeToPNG());
            }finally{
                cam.targetTexture=null;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);
            }
            if(!solo){EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(prior);}
            File.WriteAllText("Logs/IsometricStudy.txt","Scene saved");
        }catch(System.Exception e){File.WriteAllText("Logs/IsometricStudy.txt",e.ToString());throw;}
    }
}
