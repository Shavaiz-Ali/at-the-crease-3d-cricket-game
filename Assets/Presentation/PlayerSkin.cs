using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Original lofted cross sections. Bake one palette-mapped skinned mesh per athlete.
// The first UV column is the jersey, the second is the trim. One material per kit.
internal sealed class PlayerSkin {
    readonly Transform root;
    readonly List<Transform> bones=new();
    readonly List<Matrix4x4> binds=new();
    readonly List<Vector3> vertices=new();
    readonly List<Vector2> uv=new();
    readonly List<int> indices=new();
    readonly List<BoneWeight> weights=new();
    readonly int number;
    public PlayerSkin(Transform root,int number){this.root=root;this.number=number;}
    // Shared atlas. Palette at the bottom, front panel and 13 numbered backs above.
    static Color Shirt(Color main,Color dark,int n,int x,int y){
        float u=(x-63.5f)/64f,v=y/127f;
        float seam=Abs(u);
        var c=Color.Lerp(dark,main,Clamp01(v*1.3f+.05f));
        if(seam>.78f)c=dark;
        else if(seam>.735f)c=Color.Lerp(main,Color.white,.52f);
        else if(y<87 && ((y+(int)(seam*24))%17)<5)c=Color.Lerp(c,dark,.21f);
        if(y>=100&&y<104)c=Color.Lerp(main,Color.white,.45f);
        if(n==0){
            if(y>94+seam*36)c=dark;
            if(y>=67&&y<=72)c=Color.white;
            if(y>=60&&y<=63)c=new Color(1,.79f,.22f);
        }else{
            // Raised block numerals, mirrored in UV because the back faces -Z.
            int pen=127-x-(n<10?47:26);
            int row=(87-y)/11;
            if(y>=33&&y<=87&&pen>=0&&pen<(n<10?33:75)&&pen%42<33){
                int digit=n<10?n:pen<42?n/10:n%10;
                if(Digits[digit][row*3+(pen%42)/11]=='1')c=Color.white;
            }
        }
        return c;
    }
    static readonly string[] Digits={"111101101101111","010110010010111","111001111100111","111001111001111",
        "101101111001001","111100111001111","111100111101111","111001010010010","111101111101111","111101111001111"};
    public static Material Uniform(Material lit,Color main,Color dark){
        var colors=new[]{main,dark,Color.white,new Color(.57f,.315f,.19f),
            new Color(.07f,.095f,.14f),new Color(1,.8f,.32f),new Color(.72f,.8f,.88f),new Color(.13f,.78f,.78f)};
        var map=new Texture2D(512,512,TextureFormat.RGBA32,true){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        var paint=new Color32[512*512];
        for(int y=0;y<512;y++)for(int x=0;x<512;x++){
            int tile=x/128+4*(y/128);
            paint[x+512*y]=tile<14?Shirt(main,dark,tile,x%128,y%128):colors[(x%256)/32];
        }
        map.SetPixels32(paint);map.Apply(true,true);
        var m=new Material(lit);m.SetTexture("_BaseMap",map);m.SetColor("_BaseColor",Color.white);
        return m;
    }
    int Bind(Transform bone){
        int i=bones.IndexOf(bone);if(i>=0)return i;
        bones.Add(bone);binds.Add(bone.worldToLocalMatrix*root.localToWorldMatrix);return bones.Count-1;
    }
    // Rings are (height, half width, half depth, forward offset), in ascending order.
    public void Form(Transform bone,int color,Vector3 center,int sides,params Vector4[] profile){
        int index=Bind(bone),baseIndex=vertices.Count;
        var local=root.worldToLocalMatrix*bone.localToWorldMatrix;
        bool waist=bone.name=="Spine"&&profile.Length>5;
        int hips=waist?Bind(root):index;
        // Split both side seams so a triangle never samples across adjacent atlas cells.
        int columns=waist?sides+2:sides;
        for(int j=0;j<profile.Length;j++){
            var section=profile[j];
            float blend=waist?Clamp01((.21f-section.x)*4):0;
            for(int i=0;i<columns;i++){
                bool back=waist&&i>sides/2;
                float a=waist?((back?i-1:i)*2*PI/sides-PI*.5f):i*2*PI/sides;
                Vector3 offset=new Vector3(section.y*Sin(a),section.x,section.w+section.z*Cos(a));
                vertices.Add(local.MultiplyPoint3x4(center+offset));
                if(waist){
                    int tile=back?number:0;
                    uv.Add(new Vector2((tile%4*128+64+Sin(a)*60)/512f,
                        (tile/4*128+5+Clamp01((section.x+.055f)/.62f)*118)/512f));
                }else uv.Add(new Vector2((272+color*32)/512f,448/512f));
                weights.Add(new BoneWeight{boneIndex0=index,weight0=1-blend,boneIndex1=hips,weight1=blend});
                if(j==0||waist&&(i==sides/2||i==columns-1))continue;
                int a0=baseIndex+(j-1)*columns+i,b=baseIndex+(j-1)*columns+(i+1)%columns;
                indices.Add(a0);indices.Add(b);indices.Add(a0+columns);
                indices.Add(b);indices.Add(b+columns);indices.Add(a0+columns);
            }
        }
        for(int i=1;i<columns-1;i++){
            int top=baseIndex+(profile.Length-1)*columns;
            indices.Add(baseIndex);indices.Add(baseIndex+i+1);indices.Add(baseIndex+i);
            indices.Add(top);indices.Add(top+i);indices.Add(top+i+1);
        }
    }
    public void Detail(Transform joint,int color,Vector3 position,Vector3 size,bool squared=false){
        float x=size.x*.5f,y=size.y*.5f,z=size.z*.5f;
        if(squared){
            // An eight-sided bevel keeps the edge highlights on guards, boot soles and grille bars.
            Form(joint,color,position,8,new(-y,x*.88f,z*.86f,0),new(-y*.84f,x,z,0),
                new(y*.84f,x,z,0),new(y,x*.88f,z*.86f,0));
        }else Form(joint,color,position,10,new(-y,.42f*x,.44f*z,0),
            new(-.45f*y,.9f*x,.85f*z,0),new(.23f*y,x,z,0),new(.75f*y,.78f*x,.77f*z,0),new(y,.38f*x,.41f*z,0));
    }
    public SkinnedMeshRenderer Finish(Material kit){
        var mesh=new Mesh{name="Riverbank XI"};
        mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);
        mesh.boneWeights=weights.ToArray();mesh.bindposes=binds.ToArray();
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var renderer=root.gameObject.AddComponent<SkinnedMeshRenderer>();
        renderer.sharedMesh=mesh;renderer.bones=bones.ToArray();renderer.rootBone=root;
        renderer.sharedMaterial=kit;
        renderer.localBounds=new Bounds(Vector3.zero,new Vector3(3.4f,3.8f,3.4f));
        renderer.updateWhenOffscreen=false;
        return renderer;
    }
}
