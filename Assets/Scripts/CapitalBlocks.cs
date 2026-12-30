#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class CapitalBlocks
{
    const string Dir="Assets/Sprites/TileSet/TheBleedingCity/CapitalArchitecture/";
    const string Root="Capital - Apartments";
    [MenuItem("Tools/Bleeding City/Rebuild apartments %#F8")]
    public static void Bake()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/GameScene.unity" || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var grid=GameObject.Find("Grid").GetComponent<Grid>();
        var art=new Texture2D(2,2);
        art.LoadImage(File.ReadAllBytes(Dir+"CapitalArchitecture.png"));
        var group=new GameObject(Root);
        var old=grid.transform.Find(Root);
        if(old) Undo.DestroyObjectImmediate(old.gameObject);
        Undo.RegisterCreatedObjectUndo(group,"Build capital blocks");
        group.transform.SetParent(grid.transform,false);
        foreach(var layer in new[]{"Ruins","Back blocks","Front blocks"}){
            var obj=grid.transform.Find("Capital - "+layer);
            if(obj){Undo.RecordObject(obj.gameObject,"Retire overlapping tiles");obj.gameObject.SetActive(false);}
        }
        var mat=grid.transform.Find("Capital - Ground").GetComponent<TilemapRenderer>().sharedMaterial;
        string report="";
        void Block(string name,int x,int y,int w,int d,int style,int floors)
        {
            int W=32*(w+d),rise=floors*32,H=W/2+rise+24;
            var tex=new Texture2D(W,H,TextureFormat.RGBA32,false);
            tex.SetPixels32(new Color32[W*H]);
            void P(int u,int v,Color c){if(u>=0&&u<W&&v>=0&&v<H)tex.SetPixel(u,v,c);}
            Color C(string code){ColorUtility.TryParseHtmlString("#"+code,out Color col);return col;}
            var edge=C("101924");var stone=C("859295");var mid=C("455565");var rust=C("965239");
            // Only the two street elevations are visible. Draw each bay once.
            for(int side=0;side<2;side++)
            for(int bay=0;bay<(side==0?d:w);bay++)
            for(int floor=0;floor<floors;floor++){
                int variant=floor==0&&bay==(side==0?d:w)/2?11:
                    new[]{4,9,5,8,6,7,9,4}[(bay+style+3*floor+side)%8];
                int id=16*style+variant;
                for(int u=0;u<32;u++)for(int v=0;v<32;v++){
                    int sx=side==0?31-u:32+u;
                    Color c=art.GetPixel(id%16*64+sx,(15-id/16)*96+u/2+v);
                    int px=32*d+(side==0?-1:0)+(side==0?-1:1)*(bay*32+u);
                    int py=bay*16+u/2+v+floor*32;
                    if(u==0&&bay%3==0)c=v%10==0?rust:edge;
                    P(px,py,c);
                }
            }
            // One continuous pitched-perspective roof with a stepped parapet.
            for(int u=0;u<W;u++)for(int v=0;v<W/2;v++){
                float a=(u+.5f-d*32)*.5f+v+.5f,b=v+.5f-(u+.5f-d*32)*.5f;
                if(a<0||b<0||a>=w*32||b>=d*32)continue;
                int A=(int)a,B=(int)b;
                int rim=Mathf.Min(A,B,w*32-1-A,d*32-1-B);
                Color c=B%6==0?edge:B%6==1?mid:(A+(B/6%2)*6)%12<2?C("24303d"):C("303e4d");
                if(rim<5)c=rim==0?edge:rim==1?stone:rim==4?edge:mid;
                if(A<2||B<2)for(int j=1;j<=3;j++)P(u,v+rise-j,j==3?edge:mid);
                // Patchy slate, missing shingles and a torn opening over exposed rafters.
                int grit=(A*73+B*41+A*B*11)%29;
                int dx=A-(style==1?47:32*w-54),dy=B-(style==3?35:60);
                int damage=dx*dx+dy*dy*2+grit*6;
                if(rim>5 && damage<(style==0?270:520)){
                    c=damage<(style==0?150:330)?
                        (A%10<2?rust:C("090f18")):(grit%3==0?stone:mid);
                } else if(rim>5 && (B/6*13+(A+(B/6%2)*6)/12*7)%17==0) c*=new Color(.75f,.8f,.86f,1);
                P(u,v+rise,c);
            }
            void Vent(int a,int b,int height,int size){
                int cx=d*32+a-b,cy=rise+(a+b)/2;
                for(int i=-size;i<size;i++){
                    int slope=(int)(Mathf.Abs(i+.5f)/2);
                    for(int j=0;j<height;j++)P(cx+i,cy+slope+j,j==0?edge:j==height-2?rust:i<0?mid:edge);
                    for(int j=slope;j<size-slope;j++)P(cx+i,cy+height+j,j==slope||j==size-slope-1?stone:j%2==0?edge:mid);
                }
            }
            Vent(24,22,12,8);if(style!=1)Vent(39,22,10,6);Vent(w*32-30,d*32-24,7,14);
            if(w>4)Vent(82,40,5,10);
            string file=Dir+name+".png";
            tex.Apply();File.WriteAllBytes(file,tex.EncodeToPNG());Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(file);
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=32;importer.mipmapEnabled=false;
            importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
            settings.spriteAlignment=(int)SpriteAlignment.Custom;
            settings.spritePivot=new Vector2((float)d/(w+d),0);
            settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var go=new GameObject(name);go.transform.SetParent(group.transform,false);
            go.transform.localPosition=grid.CellToLocal(new Vector3Int(x,y,0));
            go.layer=LayerMask.NameToLayer("wall");go.tag="wall";
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(file);
            sr.sharedMaterial=mat;sr.sortingOrder=-1;
            // A low, offset pavement shadow. Only the base touches the street.
            var shade=new GameObject("Contact shadow");
            shade.transform.SetParent(go.transform,false);
            shade.transform.localPosition=new Vector3(.36f,-.21f,0);
            var shadowMap=shade.AddComponent<Tilemap>();
            shadowMap.color=new Color(.025f,.045f,.07f,.54f);
            var shadows=shade.AddComponent<TilemapRenderer>();
            shadows.sharedMaterial=mat;
            shadows.sortingOrder=-2;
            var paint=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Sprites/TileSet/TheBleedingCity/CapitalGround/Tiles/Asphalt_0.asset");
            for(int i=0;i<w;i++)for(int j=0;j<d;j++)
                shadowMap.SetTile(new Vector3Int(i,j,0),paint);
            var col=go.AddComponent<PolygonCollider2D>();
            Vector2 Corner(int i,int j)=>grid.CellToLocal(new Vector3Int(i,j,0))-grid.CellToLocal(Vector3Int.zero);
            col.points=new[]{Vector2.zero,Corner(w,0),Corner(w,d),Corner(0,d)};
            Physics2D.SyncTransforms();
            int checks=0;
            for(int i=-1;i<=w;i++)for(int j=-1;j<=d;j++){
                var point=grid.GetCellCenterWorld(new Vector3Int(x+i,y+j,0));
                if(col.OverlapPoint(point)!=(i>=0&&i<w&&j>=0&&j<d))throw new System.Exception("Footprint mismatch "+name);
                checks++;
            }
            if(!sr.sprite||Physics2D.GetIgnoreLayerCollision(0,go.layer))throw new System.Exception("Check sprite and wall layer");
            report+=name+" "+checks+" cells checked, "+col.bounds+"\n";
        }
        Block("FoundryCourt",-10,9,5,3,3,3);
        Block("ExchangeHouse",3,5,6,3,0,3);
        Block("BrickRow",6,-7,5,3,1,2);
        Object.DestroyImmediate(art);
        EditorSceneManager.MarkSceneDirty(scene);
        File.WriteAllText("Logs/CapitalCheck.txt",report);
        SceneView.RepaintAll();
    }
}
#endif
