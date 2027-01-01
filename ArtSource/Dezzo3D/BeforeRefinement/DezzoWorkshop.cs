using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;

internal class DezzoWorkshop {
 const string D="Assets/Capital3D/Dezzo/";
 List<Vector3> v=new List<Vector3>();
 List<Color> c=new List<Color>();
 Material mat;
 GameObject rig=new GameObject("Dezzo | Sand and Time");
 const int ink=0x251d2b, cloth=0x423543, leather=0x613e35, brass=0xcb8742, gold=0xffc356, glow=0xffea87, wine=0x732538, sand=0xd6ac8b, light=0xffdbac, umber=0x896052, fold=0xb38570;
 static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
 void T(Vector3 a,Vector3 b,Vector3 d,int col){
  var rgb=new Color(((col>>16)&255)/255f,((col>>8)&255)/255f,(col&255)/255f);
  if(QualitySettings.activeColorSpace==ColorSpace.Linear)rgb=rgb.linear;
  if(col==glow)rgb*=3;
  v.Add(a);v.Add(b);v.Add(d);c.Add(rgb);c.Add(rgb);c.Add(rgb);
 }
 void Q(Vector3 a,Vector3 b,Vector3 d,Vector3 e,int col){T(a,b,d,col);T(a,d,e,col);}
 void Rod(Vector3 a,Vector3 b,float r,float end,int col,int n=6,float depth=1){
  var axis=(b-a).normalized;
  var u=Vector3.Cross(axis,Abs(axis.z)>.94f?Vector3.up:Vector3.forward).normalized;
  var w=Vector3.Cross(axis,u)*depth;
  Vector3 Ring(int i)=>u*Cos((i+.5f)*2*PI/n)+w*Sin((i+.5f)*2*PI/n);
  for(int i=0;i<n;i++){
   var x=Ring(i);var y=Ring(i+1);
   Q(a+x*r,a+y*r,b+y*end,b+x*end,col);
   if(r>0)T(a,a+y*r,a+x*r,col);
   if(end>0)T(b,b+x*end,b+y*end,col);
  }
 }
 void Line(Vector3 a,Vector3 b,float r,int col)=>Rod(a,b,r,r,col,4);
 void Part(string name,Vector3 pivot){
  string path=D+name+".asset";
  var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
  if(!mesh){mesh=new Mesh{name=name};AssetDatabase.CreateAsset(mesh,path);}
  mesh.Clear();mesh.SetVertices(v.Select(x=>x-pivot).ToArray());mesh.SetColors(c);mesh.SetTriangles(Enumerable.Range(0,v.Count).ToArray(),0);
  mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);AssetDatabase.SaveAssetIfDirty(mesh);
  var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
  go.transform.SetParent(rig.transform,false);go.transform.localPosition=pivot;
  go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=mat;
  v.Clear();c.Clear();
 }
 // Shallow relief on belts, bindings and woven hems.
 void Trim(Vector3 a,Vector3 b,float w,int col){
  var tangent=(b-a).normalized;
  var side=Vector3.Cross(tangent,Abs(tangent.z)>.92f?Vector3.right:Vector3.forward).normalized*w;
  Q(a-side,b-side,b+side,a+side,col);
 }
 void Stud(Vector3 p,float r,int col){
  var x=P(r,0,0);var y=P(0,r,0);
  T(p-x,p+y,p+x,col);T(p-x,p+x,p-y,brass);
 }
 void Body(){
  Rod(P(0,.82f,0),P(0,1.31f,0),.175f,.226f,ink,8,.72f);
  Rod(P(0,.91f,0),P(0,1,0),.204f,.20f,leather,10,.82f);
  for(int s=-1;s<=1;s+=2){
   float x=s*.104f;
   Q(P(0,.9f,.143f),P(s*.17f,.9f,.1f),P(s*.208f,.62f,.127f),P(s*.04f,.707f,.18f),cloth);
   Line(P(s*.208f,.62f,.127f),P(s*.04f,.707f,.18f),.011f,fold);
   Line(P(s*.05f,.927f,.17f),P(s*.05f,.99f,.17f),.009f,brass);
   Line(P(-.05f,.959f+s*.031f,.17f),P(.05f,.959f+s*.031f,.17f),.009f,brass);
  }
  Line(P(.15f,1.29f,.126f),P(-.15f,1,.135f),.033f,leather);
  Rod(P(.167f,.812f,.112f),P(.167f,.93f,.112f),.078f,.081f,leather,4);
  Line(P(.16f,.86f,.18f),P(.16f,.89f,.18f),.016f,brass);
  // Leather bandolier, fastenings and hanging chain.
  Trim(P(.155f,1.297f,.162f),P(-.14f,1.005f,.172f),.03f,0x513039);
  Trim(P(.176f,1.28f,.164f),P(-.119f,.99f,.174f),.004f,fold);
  for(int j=0;j<4;j++)Stud(P(.068f-j*.05f,1.209f-j*.05f,.177f),.008f,light);
  Trim(P(-.018f,.957f,.18f),P(.055f,.957f,.18f),.005f,gold);
  for(int s=-1;s<=1;s+=2){
   Trim(P(s*.08f,.918f,.166f),P(s*.08f,.996f,.166f),.013f,ink);
   Stud(P(s*.08f,.971f,.169f),.007f,gold);
   for(int i=0;i<3;i++){
    var p=P(s*(.071f+.048f*i),.729f-.025f*i,.188f-.012f*i);
    T(p,p+P(s*.035f,-.017f,-.007f),p+P(s*.008f,.034f,0),sand);
   }
  }
  Q(P(.107f,.924f,.178f),P(.22f,.924f,.178f),P(.22f,.873f,.185f),P(.107f,.873f,.185f),0x804d3e);
  Stud(P(.161f,.888f,.191f),.014f,gold);
  Vector3 Chain(float t)=>P(-.149f+.297f*t,.933f-.11f*Sin(t*PI),.195f+.022f*Sin(t*PI));
  for(int j=0;j<14;j++)Trim(Chain(j/14f),Chain((j+.91f)/14f),j%2==0?.006f:.003f,j%2==0?gold:brass);
  Part("Harness",Vector3.zero);
  for(int s=-1;s<=1;s+=2){
   float x=s*.106f;
   Vector3 L(float y,float z=0)=>P(x+s*(.85f-y)*.036f,y,z);
   Rod(L(.42f),L(.84f),.086f,.11f,cloth,7);
   Rod(L(.39f),L(.51f),.066f,.103f,ink);
   Rod(L(.07f),L(.41f),.069f,.073f,leather);
   for(int i=0;i<3;i++){float h=.154f+i*.105f;Rod(L(h),L(h+.042f),.081f,.082f,i==1?fold:sand,7);}
   Rod(L(.016f,.042f),L(.057f,.042f),.087f,.09f,umber,8,1.57f);
   Rod(L(.055f,.042f),L(.131f,.011f),.091f,.074f,cloth,8,1.55f);
   Line(L(.082f,.157f)+P(-.06f,0,0),L(.082f,.157f)+P(.06f,0,0),.013f,brass);
   for(int j=0;j<3;j++){
    float y=.176f+.105f*j;
    var p=L(y,.082f);
    Trim(p+P(-.056f,-.019f*s,0),p+P(.056f,.019f*s,0),.009f,0x68423a);
    Stud(p+P(.034f*s,0,.002f),.012f,gold);
   }
   T(L(.409f,.088f),L(.555f,.1f)+P(-.07f,0,0),L(.507f,.106f)+P(.058f,0,0),0x55404a);
   Trim(L(.12f,.1f)+P(-.065f,0,0),L(.089f,.15f)+P(.065f,0,0),.014f,sand);
   Part(s<0?"LegL":"LegR",L(.83f));
   var a=P(s*.206f,1.32f,0);var b=P(s*.299f,1.086f,.016f);var hnd=P(s*.317f,.923f,.115f);
   Rod(a,b,.095f,.074f,cloth);
   Rod(b,hnd,.064f,.047f,ink);
   for(int j=0;j<3;j++)Rod(Vector3.Lerp(b,hnd,.31f*j),Vector3.Lerp(b,hnd,.31f*j+.15f),.069f-j*.005f,.068f-j*.005f,j==1?brass:fold);
   Rod(hnd,hnd+P(0,-.077f,.03f),.056f,.044f,cloth);
   Rod(hnd+P(-s*.037f,-.015f,.013f),hnd+P(-s*.046f,-.05f,.043f),.022f,.015f,fold);
   for(int j=-1;j<=1;j++){
    var p=hnd+P(j*.023f,-.045f,.066f);
    Trim(p,p+P(0,-.031f,.002f),.008f,leather);
   }
   Stud(b+P(0,-.073f,.095f),.015f,gold);
   Part(s<0?"ArmL":"ArmR",a);
  }
 }

 void Head(){
  Rod(P(0,1.42f,0),P(0,1.695f,0),.121f,.167f,ink,8);
  Q(P(-.128f,1.522f,.144f),P(.128f,1.522f,.144f),P(.122f,1.66f,.15f),P(-.12f,1.66f,.15f),0xeab07a);
  for(int s=-1;s<=1;s+=2){
   Vector3 E(float x,float y,float z)=>P(s*x,y,z);
   T(E(.015f,1.57f,.157f),E(.107f,1.593f,.157f),E(.068f,1.546f,.157f),0xffead5);
   Rod(E(.062f,1.553f,.16f),E(.062f,1.579f,.16f),.017f,.018f,0x3461ce);
   Line(E(.055f,1.569f,.178f),E(.06f,1.576f,.178f),.005f,0xddfaff);
   Line(E(.014f,1.57f,.18f),E(.11f,1.597f,.18f),.009f,ink);
   T(E(.01f,1.588f,.182f),E(.11f,1.632f,.182f),E(.105f,1.615f,.182f),leather);
   T(E(.15f,1.645f,.121f),E(.096f,1.67f,.154f),E(.132f,1.531f,.151f),brass);
  }
  Rod(P(0,1.414f,.044f),P(0,1.545f,.05f),.122f,.157f,cloth,8);
  T(P(-.138f,1.538f,.153f),P(.13f,1.533f,.157f),P(0,1.463f,.215f),ink);
  for(int i=0;i<4;i++){
   float x=-.09f+.063f*i;
   var tip=P(x-.079f,1.556f+.022f*i,.198f);
   var a=P(x,1.708f,.123f);var b=P(x+.071f,1.685f,.145f);var m=P(x,1.65f,.189f);
   T(a,m,tip,gold);T(m,b,tip,0xe68c1c);T(a,b,m,light);
  }
  // Faceted hood with a projecting peaked opening and a dark inner rim.
  Vector3 Rim(int i,int row){
   float a=i*PI/6;float x=Sin(a),y=Cos(a);
   float h=1.575f+y*.218f-.061f*Abs(x)+.027f*x+(i%12==0?.033f:0);
   if(row==0)return P(.23f*x,h,.207f+.055f*y);
   if(row==1)return P(.239f*x,h+.015f,-.046f);
   return P(.147f*x,1.56f+.16f*y,-.178f);
  }
  for(int i=0;i<12;i++){
   var a=Rim(i,0);var b=Rim(i+1,0);var d=Rim(i,1);var e=Rim(i+1,1);
   Vector3 In(Vector3 z)=>Vector3.Lerp(z,P(0,1.54f,-.08f),.22f);
   Q(a,b,In(b),In(a),i%3==0?wine:ink);
   Q(In(a),In(b),P(0,1.575f,-.02f),P(0,1.55f,-.02f),ink);
   T(a,b,d,i%3==0?light:sand);T(b,d,e,i%2==0?fold:sand);
   Q(d,e,Rim(i+1,2),Rim(i,2),i%3==1?umber:fold);
   T(Rim(i,2),Rim(i+1,2),P(0,1.56f,-.212f),fold);
   var n=P(0,0,.004f);
   var low=Vector3.Lerp(a,In(a),.58f)+n;var high=Vector3.Lerp(b,In(b),.58f)+n;
   Q(a+n,b+n,high,low,umber);
   Trim(a+n,b+n,.009f,light);
   for(int k=0;k<3;k++){
    var start=Vector3.Lerp(a,low,.68f)+n;
    var end=Vector3.Lerp(b,high,.68f)+n;
    Trim(Vector3.Lerp(start,end,k/3f),Vector3.Lerp(start,end,(k+.52f)/3f),.0025f,sand);
   }
   var lift=P(Sin((i+.5f)*PI/6),Cos((i+.5f)*PI/6),0)*.004f;
   T(Vector3.Lerp(a,b,.17f)+lift,Vector3.Lerp(a,b,.51f)+lift,Vector3.Lerp(a,d,.71f)+lift,i%2==0?fold:light);
   Line(d,e,.006f,umber);
  }
  // Swept bangs at different depths and a folded cloth mask.
  for(int j=0;j<4;j++){
   var root=P(.048f+j*.018f,1.722f-j*.014f,.197f);
   var end=P(-.149f+.056f*j,1.53f+.034f*j,.216f);
   var ridge=Vector3.Lerp(root,end,.5f)+P(.014f,.018f,.014f);
   T(root,ridge,end,0xffde74);T(root+P(.025f,-.023f,0),end,ridge,0xe89c21);
  }
  for(int s=-1;s<=1;s+=2){
   var edge=P(s*.125f,1.536f,.17f);
   T(edge,P(0,1.545f,.21f),P(0,1.488f,.224f),s<0?0x483442:0x362633);
   Trim(edge,P(0,1.545f,.213f),.004f,0x75505a);
   T(P(s*.104f,1.523f,.18f),P(0,1.502f,.225f),P(s*.04f,1.487f,.219f),ink);
  }
  Part("Hood",P(0,1.43f,0));
  for(int i=0;i<3;i++){
   float h=1.255f+i*.056f;
   Vector3 Scarf(int k,float y,float r){
    float a=k*PI/5;
    return P(Sin(a)*r,h+y+.036f*Sin(a+i*2)-.042f*Cos(a),Cos(a)*r*.85f);
   }
   for(int k=0;k<10;k++){
    float r=.318f-i*.031f;
    var a=Scarf(k,0,r);var b=Scarf(k+1,0,r);
    T(a,b,Scarf(k,.092f,r-.032f),i==1?fold:sand);
    T(Scarf(k,.092f,r-.032f),Scarf(k+1,.092f,r-.032f),b,i==1?umber:fold);
    Line(a,b,.01f,light);
    var outwards=P(Sin((k+.5f)*PI/5),0,Cos((k+.5f)*PI/5))*.006f;
    T(a+outwards,b+outwards,Vector3.Lerp(a,Scarf(k,.092f,r-.032f),.48f)+outwards,i==1?leather:fold);
   }
  }
  Part("Cowl",P(0,1.31f,0));
 }
 void Cape(){
  Vector3 F(int i,int row){
   float a=(i-8)*.313f;
   float gap=Abs(i-8)/8f;
   float r=row==0?.263f:row==1?.347f:.46f;
   float h=row==0?1.365f:row==1?1.01f+.045f*Sin(i*3):.24f+.51f*gap+((i%2)*.131f)+.063f*Sin(4*i);
   return P(r*Sin(a),h,-r*Cos(a)*.71f-.049f*row+(i%2)*.035f);
  }
  for(int i=0;i<16;i++){
   var a=F(i,0);var b=F(i+1,0);var d=F(i,1);var e=F(i+1,1);var f=F(i,2);var g=F(i+1,2);
   T(a,b,d,i%2==0?fold:sand);T(b,d,e,i%2==1?light:umber);
   T(d,e,f,i%2==0?umber:sand);T(e,g,f,i%2==0?fold:light);
   var lift=P(Sin((i-7.5f)*.313f),0,-Cos((i-7.5f)*.313f))*.006f;
   var k=Vector3.Lerp(f,g,.55f)+P(.012f,-.048f-.067f*Abs(Sin(i*2)),0);
   T(f,g,k,i%2==0?fold:sand);
   var low=Vector3.Lerp(f,d,.17f)+lift;
   var high=Vector3.Lerp(g,e,.17f)+lift;
   Q(f+lift,g+lift,high,low,i%3==0?umber:fold);
   T(low,high,Vector3.Lerp(k,(d+e)*.5f,.135f)+lift*2,light);
   T(f+lift*2,Vector3.Lerp(low,high,.29f)+lift,Vector3.Lerp(f,d,.52f)+lift*2,i%2==1?fold:light);
   if(i<5||i>10){
    var inner=P(0,0,.03f);
    var tip=k+P(-.025f,-.124f,.032f);
    T(d+inner,e+inner,tip,wine);
    T(f+inner,g+inner,tip,0x972d3c);
   }
   if(i<4||i>11)T(d,e,(f+g)*.5f+P(0,-.165f,.016f),wine);
   T(a,b,(d+e)*.5f+P(0,-.12f,.018f),i%2==0?sand:fold);
  }
  Vector3 Mark(float x,float y)=>P(x,.997f+y,-.316f+.19f*y+.52f*x*x);
  for(int j=0;j<12;j++){
   float x=(j-6)*.031f, x1=x+.031f;
   Vector3 Panel(float u,float h)=>Mark(u,h)+P(0,0,.009f);
   float Low(float u)=>-.316f+Abs(u)*.91f;
   var top=P(x,1.3f,-.176f+.62f*x*x);
   var next=P(x1,1.3f,-.176f+.62f*x1*x1);
   Q(top,next,Panel(x1,.16f),Panel(x,.16f),j%4==0?fold:umber);
   Q(Panel(x,.16f),Panel(x1,.16f),Panel(x1,Low(x1)),Panel(x,Low(x)),j<6?umber:0x80594f);
  }
  for(int i=0;i<20;i++)Line(Mark(.155f*Cos(i*PI/10),.155f*Sin(i*PI/10)),Mark(.155f*Cos((i+1)*PI/10),.155f*Sin((i+1)*PI/10)),.007f,brass);
  for(int s=-1;s<=1;s+=2){
   Line(Mark(-.073f,s*.103f),Mark(.073f,s*.103f),.011f,gold);
   Line(Mark(-.073f,s*.103f),Mark(.073f,-s*.103f),.01f,gold);
  }
  for(int j=0;j<12;j++){
   float a=PI*j/6;
   var r=j%3==0?.186f:.151f;
   Trim(Mark(Cos(a)*.134f,Sin(a)*.134f),Mark(Cos(a)*r,Sin(a)*r),.005f,light);
  }
  for(int j=-1;j<=1;j+=2){
   Trim(Mark(.174f*j,-.146f),Mark(0,-.303f),.006f,sand);
   T(Mark(-.049f,.082f*j),Mark(.049f,.082f*j),Mark(0,.026f*j),gold);
   T(Mark(-.022f,.215f*j),Mark(.022f,.215f*j),Mark(0,.254f*j),sand);
  }
  Part("Mantle",P(0,1.33f,0));
  Vector3 H(float y)=>P(-.201f,.81f+y,.197f);
  Line(H(.101f),P(-.142f,.973f,.14f),.013f,brass);
  for(int s=-1;s<=1;s+=2){
   Rod(H(s*.086f),H(s*.113f),.079f,.082f,brass,8);
   Rod(H(s*.084f),H(s*.069f),.075f,.079f,ink,8);
   Rod(H(s*.112f),H(s*.12f),.077f,.065f,gold,8);
   Rod(H(s*.069f),H(0),.052f,.007f,0xe27517,8);
   Rod(H(s*.049f),H(0),.043f,.006f,glow,8);
   Line(H(s*.061f)+P(.026f,0,.041f),H(s*.02f)+P(.009f,0,.018f),.004f,0xfffee4);
   Rod(H(-.032f)+P(.067f*s,0,0),H(.032f)+P(.067f*s,0,0),.016f,.016f,leather,5);
   Line(H(-.09f)+P(s*.067f,0,0),H(.09f)+P(s*.067f,0,0),.011f,gold);
  }
  for(int j=0;j<8;j++){
   float a=j*PI/4;
   Line(H(.141f)+P(.029f*Cos(a),.029f*Sin(a),0),H(.141f)+P(.029f*Cos(a+PI/4),.029f*Sin(a+PI/4),0),.006f,gold);
  }
  Part("Hourglass",P(-.142f,.973f,.14f));
 }

 [InitializeOnLoadMethod]
 static void Start(){if(File.Exists("Logs/DuneDetail.once"))EditorApplication.delayCall+=()=>{if(Object.FindFirstObjectByType<DezzoMotion>())Build();};}
 [MenuItem("Tools/Bleeding City/Rebuild Dezzo")]
 static void Build(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)return;
  try{new DezzoWorkshop().Run();}catch(System.Exception ex){File.WriteAllText("Logs/DZ.txt",ex.ToString());throw;}
 }
 void Run(){
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  if(scene.name!="Capital3D"){Object.DestroyImmediate(rig);return;}
  mat=AssetDatabase.LoadAssetAtPath<Material>(D+"Dune.mat");
  if(!mat){mat=new Material(Shader.Find("BleedingCity/Dune"));AssetDatabase.CreateAsset(mat,D+"Dune.mat");}
  Body();Head();Cape();
  if(Object.FindFirstObjectByType<DezzoMotion>()){
   Object.DestroyImmediate(rig);
   File.WriteAllText("Logs/DuneDetail.txt","Updated mesh assets");
   if(File.Exists("Logs/DuneDetail.once"))File.Delete("Logs/DuneDetail.once");
   return;
  }
  rig.transform.rotation=Quaternion.Euler(0,225,0);
  rig.AddComponent<DezzoMotion>();
  var model=PrefabUtility.SaveAsPrefabAsset(rig,D+"DezzoModel.prefab");
  Object.DestroyImmediate(rig);
  var origin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Dezzo/Dezzo.prefab");
  var temp=(GameObject)PrefabUtility.InstantiatePrefab(origin);
  temp.name="Dezzo3D";
  PrefabUtility.InstantiatePrefab(model,temp.transform);
  foreach(var sprite in temp.GetComponentsInChildren<SpriteRenderer>(true))sprite.enabled=false;
  foreach(var anim in temp.GetComponentsInChildren<Animator>(true))anim.enabled=false;
  var ghost=temp.GetComponent<CRTDashGhost2D>();if(ghost)ghost.enabled=false;
  temp.GetComponent<Rigidbody2D>().simulated=false;
  var variant=PrefabUtility.SaveAsPrefabAsset(temp,D+"Dezzo3D.prefab");
  Object.DestroyImmediate(temp);
  if(!variant)throw new System.Exception("Failed to save Dezzo");
  var old=Object.FindFirstObjectByType<CapitalOwlMotor>();
  if(!old||!old.view||!old.transform.parent||!old.GetComponentInChildren<OwlGameplayVisual>()){
   File.WriteAllText("Logs/DZ.txt","Built model only. Player "+old);return;
  }
  string backup="ArtSource/Dezzo3D/BeforeDezzo/Live.unity";
  if(!File.Exists(backup))File.Copy(scene.path,backup);
  var parent=old.transform.parent;
  var actor=(GameObject)PrefabUtility.InstantiatePrefab(variant,parent);
  actor.transform.localPosition=Vector3.zero;actor.transform.localRotation=Quaternion.identity;
  var motor=actor.AddComponent<CapitalOwlMotor>();motor.view=old.view;
  var sight=motor.view.GetComponent<CapitalSightlines>();
  if(sight&&sight.walker==old.transform){sight.walker=actor.transform;EditorUtility.SetDirty(sight);}
  PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);
  Object.DestroyImmediate(old.gameObject);
  parent.name="Dezzo street collision";
  EditorSceneManager.MarkSceneDirty(scene);
  bool ok=EditorSceneManager.SaveScene(scene);
  File.WriteAllText("Logs/DZ.txt","Saved "+ok+" Owl "+Object.FindObjectsByType<OwlGameplayVisual>(FindObjectsSortMode.None).Length+" Dezzo "+actor.GetComponentInChildren<DezzoMotion>()+" camera "+motor.view+" collision "+parent.GetComponent<CharacterController>()+" shader error "+ShaderUtil.ShaderHasError(mat.shader));
  if(ok&&File.Exists("Logs/DuneDetail.once"))File.Move("Logs/DuneDetail.once","Logs/DZ.done");
 }
}
