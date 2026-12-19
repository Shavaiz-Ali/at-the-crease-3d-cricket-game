using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    readonly Dictionary<(Color,bool),Material> palette=new();
    Material lit,flat;
    Material Ink(Color c,bool glow=false){
        if(!palette.TryGetValue((c,glow),out var mat)){
            mat=new Material(glow?flat:lit);
            mat.SetColor("_BaseColor",c);
            palette.Add((c,glow),mat);
        }
        return mat;
    }
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static Color Hex(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    static Transform Node(string label,Transform parent=null){
        var n=new GameObject(label).transform;
        n.SetParent(parent,false);return n;
    }
    Transform Part(Transform root,PrimitiveType type,Vector3 pos,Vector3 size,Color c,bool glow=false){
        var o=GameObject.CreatePrimitive(type);
        Destroy(o.GetComponent<Collider>());
        o.GetComponent<Renderer>().sharedMaterial=Ink(c,glow);
        var p=o.transform;p.SetParent(root,false);p.localPosition=pos;p.localScale=size;
        return p;
    }
    Transform Block(Transform root,Vector3 pos,Vector3 size,Color c,bool glow=false)=>
        Part(root,PrimitiveType.Cube,pos,size,c,glow);
    Transform Oval(Transform root,Vector3 pos,Vector3 size,Color c,bool glow=false)=>
        Part(root,PrimitiveType.Sphere,pos,size,c,glow);
    readonly Transform[] sticks=new Transform[3],bails=new Transform[2];
    Transform spot,shadow,keeper;
    void BuildOval(){
        lit=Resources.Load<Material>("CreaseLit");flat=Resources.Load<Material>("CreaseUnlit");
        if(!lit||!flat||!GraphicsSettings.currentRenderPipeline || !lit.shader.isSupported || !flat.shader.isSupported)
            throw new System.Exception("Missing URP or stadium shaders. Run Crease/Create ground.");
        Debug.Log($"ATC_URP {GraphicsSettings.currentRenderPipeline.name} {lit.shader.name} {flat.shader.name}");
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Hex(0x90d6ff);
        cam.nearClipPlane=.08f;cam.farClipPlane=230;
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=Hex(0xb7c5d6);
        var sun=Object.FindAnyObjectByType<Light>();
        if(sun){sun.transform.rotation=Quaternion.Euler(48,-35,0);sun.intensity=1.08f;sun.shadows=LightShadows.Soft;}
        Stadium();
        for(int end=0;end<2;end++){
            float z=end==0?-.55f:20;
            var wicketRoot=Node("Wicket");
            for(int i=0;i<3;i++){
                var pivot=Node("Stump",wicketRoot);pivot.position=V((i-1)*.14f,.026f,z);
                Part(pivot,PrimitiveType.Cylinder,V(0,.418f,0),V(.054f,.418f,.054f),Hex(0xffe2a2));
                Block(pivot,V(0,.58f,0),V(.058f,.2f,.058f),Hex(0x103979));
                if(end==0)sticks[i]=pivot;
            }
            for(int i=0;i<2;i++){
                var bail=Block(wicketRoot,V(i*.14f-.07f,.88f,z),V(.135f,.037f,.04f),Hex(0xffce45));
                if(end==0)bails[i]=bail;
            }
        }
        ball=Oval(null,Vector3.zero,Vector3.one*.18f,Hex(0xff3427),true);
        Part(ball,PrimitiveType.Cylinder,Vector3.zero,V(1.012f,.032f,1.012f),Color.white,true);
        shadow=Oval(null,Vector3.zero,V(.24f,.009f,.18f),Hex(0x514732));
        coin=Part(null,PrimitiveType.Cylinder,Vector3.zero,V(.85f,.05f,.85f),Hex(0xffbe26));
        spot=Node("Landing target");
        for(int i=0;i<20;i++){
            float a=i*18;
            Block(spot,Dir(a)*.31f,V(.088f,.009f,.038f),lime,true).localRotation=Quaternion.Euler(0,a,0);
        }
        striker=Cricketer("Striker",true);partner=Cricketer("Non-striker",true);
        bowler=Cricketer("Bowler");keeper=Cricketer("Keeper",false,true);
        for(int i=0;i<men.Length;i++)men[i]=Cricketer("Fielder "+i);
        bat=rigs[striker].blade;
    }

    // Combine fixed geometry by finish. No per-seat GameObjects or colliders.
    void Stadium(){
        var bowl=Node("Riverbank Oval");
        var template=GameObject.CreatePrimitive(PrimitiveType.Cube);
        var cube=template.GetComponent<MeshFilter>().sharedMesh;
        Destroy(template);
        var groups=new Dictionary<Material,List<CombineInstance>>();
        void Tile(Vector3 center,Vector3 size,int rgb,float yaw=0,float tilt=0,bool glow=false){
            var mat=Ink(Hex(rgb),glow);
            if(!groups.TryGetValue(mat,out var list))groups[mat]=list=new List<CombineInstance>();
            list.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(center,Quaternion.Euler(tilt,yaw,0),size)});
        }
        for(int i=-12;i<=12;i++)
            Tile(V(0,-.101f,10+5*i),V(132,.2f,5.005f),i%2==0?0x338447:0x40974e);
        Tile(V(0,.002f,9.72f),V(4.7f,.008f,24.5f),0x87a356);
        Tile(V(0,.012f,9.72f),V(3.08f,.014f,23.7f),0xdab474);
        var rng=new System.Random(812);
        for(int i=0;i<750;i++){
            float z=(float)rng.NextDouble()*23-1.8f;
            Tile(V((float)rng.NextDouble()*2.98f-1.49f,.020f,z),V(.012f,.001f,i%5*.025f+.023f),i%2==0?0xc49e62:0xe1c28c);
        }
        foreach(float end in new[]{-.55f,20f}){
            float d=end<0?1:-1;
            Tile(V(0,.024f,end),V(2.7f,.006f,.05f),0xffffff);
            Tile(V(0,.024f,end+d*1.22f),V(3.65f,.006f,.065f),0xffffff);
            foreach(float x in new[]{-1.32f,1.32f})Tile(V(x,.024f,end),V(.048f,.006f,2.5f),0xffffff);
        }
        int[] crowdColors={0xf0ac46,0xd7eff8,0x166ba3,0xff6254,0x324675,0x19aaa2};
        for(int i=0;i<120;i++){
            float a=i*3;
            Vector3 At(float r,float y)=>V(0,y,10)+Dir(a)*r;
            Tile(At(54,.065f),V(2.85f,.13f,.16f),i%4==0?0xffbf25:0xffffff,a);
            Tile(At(27,.009f),V(.56f,.015f,.095f),0xf2fff1,a);
            Tile(At(56,.64f),V(2.95f,1.28f,.24f),i%8<4?0x102c58:0x107e90,a);
            Tile(At(56,1.32f),V(2.96f,.08f,.26f),0xeaff61,a);
            for(int j=0;j<10;j++){
                float r=59+j*.95f,y=1.1f+j*.63f;
                Tile(At(r,y),V(r*.053f,1,1.12f),i%10==0?0xafb6bb:0x314b67,a);
                if(i%10==0)continue;
                for(int k=-1;k<=1;k++){
                    Vector3 seat=At(r,y+.78f)+Dir(a+90)*k*.91f;
                    Tile(seat,V(.43f,.55f,.42f),crowdColors[rng.Next(6)],a);
                    Tile(seat+Vector3.up*.38f,V(.26f,.27f,.26f),i%2==0?0xb17653:0x644433,a);
                }
            }
            Tile(At(68,8),V(3.62f,2,.42f),0x132947,a);
            if(i%20<17){
                Tile(At(65,11.2f),V(3.65f,.29f,9),0xe2edf3,a,9);
                Tile(At(60.6f,11.83f),V(3.24f,.42f,.24f),0x174d80,a);
                if(i%4==0)Tile(At(67,9),V(.24f,4,.24f),0x909fab,a);
            }
            if(i%20==10){
                Tile(At(68,10),V(.4f,19,.4f),0x667f93,a);
                Tile(At(68,19),V(7,3,.35f),0x243c56,a);
                for(int b=-4;b<=4;b++)for(int j=-1;j<=1;j++)
                    Tile(At(67.75f,19+j*.84f)+Dir(a+90)*b*.74f,V(.61f,.62f,.2f),0xfff8dc,a,0,true);
            }
        }
        foreach(var pair in groups){
            var part=Node("Terrace",bowl);
            var mesh=new Mesh {indexFormat=IndexFormat.UInt32};
            mesh.CombineMeshes(pair.Value.ToArray());
            part.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
    }
}
