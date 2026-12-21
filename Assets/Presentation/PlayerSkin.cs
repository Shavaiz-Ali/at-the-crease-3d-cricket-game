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
    public PlayerSkin(Transform root){this.root=root;}
    public static Material Uniform(Material lit,Color main,Color dark){
        var colors=new[]{main,dark,Color.white,new Color(.57f,.315f,.19f),
            new Color(.07f,.095f,.14f),new Color(1,.8f,.32f),new Color(.72f,.8f,.88f),new Color(.13f,.78f,.78f)};
        var map=new Texture2D(8,1,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        map.SetPixels(colors);map.Apply(false,true);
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
        for(int j=0;j<profile.Length;j++){
            var section=profile[j];
            float blend=waist?Clamp01((.21f-section.x)*4):0;
            for(int i=0;i<sides;i++){
                float a=i*2*PI/sides;
                Vector3 offset=new Vector3(section.y*Sin(a),section.x,section.w+section.z*Cos(a));
                vertices.Add(local.MultiplyPoint3x4(center+offset));
                uv.Add(new Vector2((color+.5f)/8,.5f));
                weights.Add(new BoneWeight{boneIndex0=index,weight0=1-blend,boneIndex1=hips,weight1=blend});
                if(j==0)continue;
                int a0=baseIndex+(j-1)*sides+i,b=baseIndex+(j-1)*sides+(i+1)%sides;
                indices.Add(a0);indices.Add(b);indices.Add(a0+sides);
                indices.Add(b);indices.Add(b+sides);indices.Add(a0+sides);
            }
        }
        for(int i=1;i<sides-1;i++){
            int top=baseIndex+(profile.Length-1)*sides;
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
