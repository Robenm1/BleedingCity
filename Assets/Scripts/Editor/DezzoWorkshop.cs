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
  if(col==glow)rgb.a=.35f;
  if(Vector3.Cross(b-a,d-a).sqrMagnitude<1e-14f)return;
  for(int j=0;j<3;j++)uv.Add(UV(510,0));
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
  // Share coincident vertices within each flat face, retaining hard edges and UV seams.
  var points=new List<Vector3>();var colors=new List<Color>();var coords=new List<Vector2>();var ids=new List<int>();
  var lookup=new Dictionary<(Vector3,Vector3,Vector2,Color),int>();
  Vector3 Shape(Vector3 p){
   float width=name=="Mantle"?.94f:name=="Hood"?1:.89f;
   return P(p.x*width,p.y+.098f*Clamp01(p.y/.88f),p.z*.96f)-pivot;
  }
  for(int i=0;i<v.Count;i+=3){
   var normal=Vector3.Cross(v[i+1]-v[i],v[i+2]-v[i]).normalized;
   for(int j=i;j<i+3;j++){
    var key=(v[j],normal,uv[j],c[j]);
    if(!lookup.TryGetValue(key,out int index)){
     index=points.Count;lookup.Add(key,index);points.Add(Shape(v[j]));coords.Add(uv[j]);colors.Add(c[j]);
    }
    ids.Add(index);
   }
  }
  mesh.Clear();mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetUVs(0,coords);mesh.SetTriangles(ids,0);
  mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);AssetDatabase.SaveAssetIfDirty(mesh);
  var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
  go.transform.SetParent(rig.transform,false);go.transform.localPosition=pivot;
  go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=mat;
  v.Clear();c.Clear();uv.Clear();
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
   Rod(L(.005f,.042f),L(.053f,.042f),.084f,.087f,0x36252b,8,1.57f);
   Rod(L(.053f,.042f),L(.143f,.012f),.087f,.068f,leather,8,1.55f);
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
   Rod(a,b,.086f,.067f,cloth);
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

 List<Vector2> uv=new List<Vector2>();
 Vector2 UV(float x,float y)=>new Vector2((x+.5f)/512,(255.5f-y)/256);
 void Surface(Vector3 a,Vector3 b,Vector3 d,Vector3 e,float x,float y,float end,float bottom,int shade=0xffffff){
  Q(a,b,d,e,shade);
  int i=uv.Count-6;
  uv[i]=uv[i+3]=UV(x,y);uv[i+1]=UV(end,y);
  uv[i+2]=uv[i+4]=UV(end,bottom);uv[i+5]=UV(x,bottom);
 }
 void Paint(){
  var img=new Texture2D(512,256,TextureFormat.RGBA32,false);
  Color RGB(int n)=>new Color((n>>16)/255f,((n>>8)&255)/255f,(n&255)/255f);
  void Dab(int x,int y,int n){if(x>=0&&y>=0&&x<512&&y<256)img.SetPixel(x,255-y,RGB(n));}
  void Poly(int n,params int[] pts){
   int top=256,bot=0;
   for(int j=1;j<pts.Length;j+=2){top=Min(top,pts[j]);bot=Max(bot,pts[j]);}
   for(int y=top;y<bot;y++){
    var hits=new List<float>();
    for(int k=0;k<pts.Length;k+=2){
     int l=(k+2)%pts.Length;
     if((pts[k+1]>y)!=(pts[l+1]>y))hits.Add(pts[k]+(pts[l]-pts[k])*(y-pts[k+1])/(float)(pts[l+1]-pts[k+1]));
    }
    hits.Sort();
    for(int k=1;k<hits.Count;k+=2)for(int x=CeilToInt(hits[k-1]);x<hits[k];x++)Dab(x,y,n);
   }
  }
  for(int y=0;y<256;y++)for(int x=0;x<512;x++)Dab(x,y,x<256?0xc99c7e:x<507?0xf2bc87:0xffffff);
  // Sandstone folds, sunlit ridges and the dark underside of the scarf.
  Poly(0x986955,0,0,256,0,256,78,221,47,197,72,165,52,136,68,85,46,49,81,0,50);
  Poly(0xb38269,40,38,77,32,55,167,61,126,37,235,44,114,31,136);
  Poly(0x906055,69,55,74,46,54,170,57,122);
  Poly(0xedc195,74,53,85,50,67,117,73,74,52,210);
  Poly(0xf5cda0,14,52,31,80,23,176,19,116,10,212);
  Poly(0x956451,175,44,208,169,190,135,205,225,171,126);
  Poly(0xe4b78e,182,52,206,93,215,201,197,122);
  Poly(0x996c5d,218,49,242,178,225,134,228,199,211,85);
  Poly(0xac7962,88,81,125,94,119,215,109,170,94,243);
  Poly(0xedbf91,132,90,165,68,151,134,164,203,144,177,139,227);
  Poly(0x926151,83,39,133,61,174,42,164,143,128,176,92,139);
  Poly(0x795048,88,46,128,68,166,51,149,139,128,161,103,140);
  for(int y=62;y<148;y++)for(int x=94;x<=162;x++){
   float dx=(x-128)*1.25f,dy=y-105,r=Sqrt(dx*dx+dy*dy);
   if(Abs(r-32)<1.4f||(r>28&&r<37&&Abs(Sin(6*Atan2(dy,dx)))<.15f))Dab(x,y,0xe8b669);
   if(Abs(dy)<=20&&(Abs(Abs(dx)-Abs(dy)*.73f)<1.8f||Abs(dy)>=18&&Abs(dx)<17))Dab(x,y,0xffcf78);
  }
  Poly(0xffdf83,121,91,136,91,128,102);
  Poly(0xffdf83,121,120,128,113,135,120);
  for(int x=0;x<256;x++){
   int h=215+(int)(4*Sin(x*.13f));
   for(int y=h;y<256;y++){
    int t=y-h, m=Abs(x%16-8);
    if(t<3||t>=19&&t<22||t>=5&&t<17&&m<(t-4)*.55f)Dab(x,y,0x76504a);
    else Dab(x,y,0xecc298);
   }
  }
  for(int i=0;i<15;i++)for(int side=0;side<2;side++){
   int u=side==0?4:251,s=side==0?1:-1,y=12+i*14;
   Poly(0x744945,u,y,u+7*s,y+7,u,y+14);
   Poly(0xffdaae,u+9*s,y,u+11*s,y,u+11*s,y+14,u+9*s,y+14);
  }
  // Focused eyes painted on a shallow curved face strip.
  Poly(0xb0674a,256,0,506,0,506,77,456,46,387,80,329,56,256,82);
  for(int side=-1;side<=1;side+=2){
   int X(int k)=>380+side*k;
   Poly(0x693633,X(12),77,X(93),51,X(72),88,X(40),92);
   Poly(0xffecd4,X(15),76,X(89),57,X(71),84,X(43),88);
   for(int y=60;y<88;y++)for(int x=34;x<=70;x++){
    int r=(x-52)*(x-52)+(y-69)*(y-69);
    if(r<307)Dab(X(x),y,r>230||r<52?0x17162e:y>73?0x61bfff:0x2348ab);
    if((x-46)*(x-46)+(y-69)*(y-69)<13)Dab(X(x),y,0xffffff);
   }
   Poly(0x241925,X(9),79,X(41),61,X(102),44,X(88),60,X(46),69);
   Poly(0x442329,X(8),64,X(15),50,X(99),24,X(70),44);
  }
  // Hood textile, folded border and seam.
  Poly(0xdcb490,256,128,506,128,506,256,256,256);
  Poly(0xaf7963,256,136,506,136,506,164,457,147,414,163,352,147,296,181,256,154);
  Poly(0x916155,256,131,506,131,506,138,256,138);
  Poly(0xffdfab,256,139,506,139,506,143,256,143);
  Poly(0xab7661,299,150,317,187,337,232,316,214,309,246);
  Poly(0xf5cba3,350,146,375,164,387,232,364,203,366,216);
  Poly(0xb07c64,420,147,458,198,466,251,432,201,453,213);
  for(int i=258;i<500;i+=7)Poly(0xf8c693,i,134,i+4,134,i+4,136,i,136);
  img.Apply();
  string path=D+"DesertPaint.png";
  File.WriteAllBytes(path,img.EncodeToPNG());Object.DestroyImmediate(img);
  AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
  var importer=(TextureImporter)AssetImporter.GetAtPath(path);
  importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
  var paint=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
  if(paint)mat.SetTexture("_Paint",paint);EditorUtility.SetDirty(mat);AssetDatabase.SaveAssetIfDirty(mat);
 }
 void Head(){
  Rod(P(0,1.42f,0),P(0,1.665f,0),.117f,.129f,ink,10);
  for(int j=0;j<4;j++){
   Vector3 Face(int k,float y)=>P((k-2)*.059f,y,.149f-.009f*(k-2)*(k-2));
   Surface(Face(j,1.652f),Face(j+1,1.652f),Face(j+1,1.513f),Face(j,1.513f),260+60*j,1,320+60*j,124);
  }
  for(int s=-1;s<=1;s+=2){
   // Follow the face strip at a constant offset so the cheeks cannot cut through.
   Vector3 Mask(int k,float y){
    float x=k==3?.137f:k*.059f;
    float z=k==3?.069f:.157f-.009f*k*k;
    return P(x*s,y,z);
   }
   for(int k=0;k<3;k++){
    Q(Mask(k,1.54f),Mask(k+1,1.54f),Mask(k+1,1.534f),Mask(k,1.534f),0x55404a);
    Q(Mask(k,1.534f),Mask(k+1,1.534f),Mask(k+1,1.414f),Mask(k,1.414f),k==0?0x302330:ink);
   }
   var cheek=Mask(2,1.54f);
   T(cheek,P(.134f*s,1.646f,.087f),P(.105f*s,1.606f,.15f),brass);
  }
  void Lock(float x,float h,float tx,float ty,float z,float width){
   var a=P(x-width,h,z-.04f);var b=P(x+width,h-.008f,z-.035f);
   var m=P((x+tx)*.5f+.009f,(h+ty)*.5f+.01f,z+.011f);var tip=P(tx,ty,z);
   T(a,b,m,0xffcf53);T(a,m,tip,0xffe185);T(b,m,tip,0xd78221);
  }
  Lock(-.069f,1.666f,-.135f,1.548f,.143f,.053f);
  Lock(.042f,1.676f,-.102f,1.536f,.17f,.065f);
  Lock(.064f,1.68f,-.046f,1.565f,.18f,.049f);
  Lock(.087f,1.653f,.013f,1.587f,.167f,.038f);
  Lock(.088f,1.655f,.12f,1.553f,.135f,.036f);
  const int count=16;
  Vector3 Hood(int i,int j){
   float a=2*PI*i/count;float x=Sin(a),y=Cos(a);
   float rx=j==0?.176f:j==1?.203f:j==2?.2f:j==3?.158f:.086f;
   float z=j==0?.167f:j==1?.116f:j==2?-.009f:j==3?-.116f:-.179f;
   float h=1.565f+y*rx*.91f-.033f*x*x+.014f*x+.025f*Max(0,y)*Pow(Abs(y),10);
   return P(rx*x+.014f*y,h,z+(j<2?.04f*y:0));
  }
  for(int i=0;i<count;i++){
   for(int j=0;j<4;j++)Surface(Hood(i,j),Hood(i+1,j),Hood(i+1,j+1),Hood(i,j+1),258+15*i,129+j*30,273+15*i,159+j*30,j==0?0xffefde:j==3?0xbfa499:0xffffff);
   var a=Hood(i,0);var b=Hood(i+1,0);
   Vector3 Inside(Vector3 t)=>Vector3.Lerp(t,P(0,1.56f,-.08f),.21f);
   Q(a,b,Inside(b),Inside(a),wine);
   T(Inside(a),Inside(b),P(0,1.56f,-.011f),ink);
   T(Hood(i,4),Hood(i+1,4),P(0,1.566f,-.20f),fold);
  }
  Part("Hood",P(0,1.43f,0));
  for(int row=0;row<3;row++){
   Vector3 Wrap(int i,int j){
    float a=2*PI*i/16f;float r=.276f-row*.029f+(j==1?.018f:j==2?-.018f:0);
    float h=1.278f+.059f*row+.048f*j+.035f*Sin(a+row*2.7f)-.048f*Cos(a);
    return P(r*Sin(a),h,r*Cos(a)*.84f);
   }
   for(int i=0;i<16;i++){
    Q(Wrap(i,0),Wrap(i+1,0),Wrap(i+1,1),Wrap(i,1),row==1?0x89584b:fold);
    Q(Wrap(i,1),Wrap(i+1,1),Wrap(i+1,2),Wrap(i,2),row==1?sand:0xe9bf99);
    Trim(Wrap(i,1),Wrap(i+1,1),.005f,light);
   }
  }
  Part("Cowl",P(0,1.31f,0));
 }
 void Cape(){
  float[] tears={.61f,.69f,.48f,.54f,.34f,.44f,.31f,.29f,.39f,.21f,.31f,.276f,.185f,.29f,.327f,.24f,.365f,.41f,.275f,.48f,.37f,.54f,.6f,.49f,.65f};
  Vector3 F(int i,int j){
   float u=(i-12)/12f,t=j/7f;
   float angle=u*(j==0?2.99f:j==1?2.87f:j==2?2.54f:j==3?2.14f:1.75f+.16f*t);
   float r=j==0?.205f:j==1?.283f:j==2?.334f:.341f+.12f*t*t;
   float y=j==0?1.374f:j==1?1.329f:j==2?1.23f:j==3?1.102f:j==4?.904f:j==5?.74f:j==6?.617f:tears[i];
   float wave=.021f*Sin(17*u+2*t)+.014f*Sin(33*u-t);
   r+=wave*t+.014f*Sin(6*u);
   float edge=Pow(Abs(u),3);
   if(j>1&&j<7)y+=edge*(j==6?.15f:.05f)+.024f*Sin(5*u+3*t);
   return P(Sin(angle)*r+.05f*t*t,y,-Cos(angle)*r*.7f-.105f*t*t+.06f*edge);
  }
  int[] rows={1,19,45,77,132,174,205,254};
  for(int i=0;i<24;i++)for(int j=0;j<7;j++){
   var a=F(i,j);var b=F(i+1,j);var d=F(i+1,j+1);var e=F(i,j+1);
   Surface(a,b,d,e,2+10.5f*i,rows[j],2+10.5f*(i+1),rows[j+1]);
   if(j==6&&(i==1||i==4||i==9||i==16||i==20||i==22)){
    var p=Vector3.Lerp(e,d,.35f)+P(-.024f,-.071f,-.01f);
    T(d,e,p,fold);
   }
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
 static void Start(){
  if(File.Exists("Logs/DuneArt.once"))EditorApplication.delayCall+=Build;
 }
 [MenuItem("Tools/Bleeding City/Rebuild Dezzo")]
 static void Build(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)return;
  var builder=new DezzoWorkshop();
  try{
   builder.mat=AssetDatabase.LoadAssetAtPath<Material>(D+"Dune.mat");
   builder.Paint();builder.Body();builder.Head();builder.Cape();
   int tris=builder.rig.GetComponentsInChildren<MeshFilter>().Sum(f=>f.sharedMesh.triangles.Length/3);
   File.WriteAllText("Logs/DuneArt.txt","Triangles "+tris+" shader error "+ShaderUtil.ShaderHasError(builder.mat.shader));
   if(File.Exists("Logs/DuneArt.once"))File.Delete("Logs/DuneArt.once");
  }catch(System.Exception ex){File.WriteAllText("Logs/DuneArt.txt",ex.ToString());throw;}
  finally{Object.DestroyImmediate(builder.rig);}
 }
}
