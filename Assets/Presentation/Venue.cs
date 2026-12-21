using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    const float FarEnd=20.1168f-.55f;
    Material ribbon;
    void LightOval(){
        Application.targetFrameRate=60;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=Hex(0xb2d4e4);
        cam.nearClipPlane=.1f;cam.farClipPlane=215;
        var data=cam.GetUniversalAdditionalCameraData();
        bool hdr=SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf);
        cam.allowHDR=hdr;
        data.renderPostProcessing=hdr;
        var volume=Object.FindAnyObjectByType<Volume>();
        if(!volume)volume=Node("Afternoon grade").gameObject.AddComponent<Volume>();
        volume.isGlobal=true;
        volume.sharedProfile=Resources.Load<VolumeProfile>("Afternoon");
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=Hex(0xc5d6e5);
        RenderSettings.ambientEquatorColor=Hex(0xabc1ca);
        RenderSettings.ambientGroundColor=Hex(0x918779);
        var sun=Object.FindAnyObjectByType<Light>();
        if(!sun)sun=Node("West sun").gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(31,-52,0);
        sun.color=Hex(0xffe1b1);sun.intensity=1.28f;
        sun.shadows=LightShadows.Soft;sun.shadowStrength=.54f;
        sun.shadowBias=.045f;sun.shadowNormalBias=.28f;
        RenderSettings.sun=sun;
        Debug.Log("ATC_GRADE HDR="+hdr+" ACES/Bloom="+data.renderPostProcessing);
    }
    void Surface(Transform parent,string label,Vector3 pos,float width,float depth,Vector2 repeats){
        var floor=Block(parent,pos,V(width,.015f,depth),Color.white);
        floor.name=label;
        var mat=new Material(lit);
        mat.SetTexture("_BaseMap",Resources.Load<Texture2D>(label));
        mat.SetTextureScale("_BaseMap",repeats);
        mat.SetColor("_BaseColor",label=="Outfield"?new Color(.96f,.89f,.96f):Color.white);
        var display=floor.GetComponent<Renderer>();
        display.sharedMaterial=mat;display.shadowCastingMode=ShadowCastingMode.Off;
    }
    void Advertising(Transform parent){
        // One continuous inward-facing band, one draw, no per-frame texture uploads.
        var band=Node("Boundary LED",parent);
        var verts=new Vector3[242];var uv=new Vector2[242];var triangles=new int[720];
        for(int i=0;i<=120;i++){
            int k=i*2;
            verts[k]=V(0,.11f,10)+Dir(i*3)*55.81f;
            verts[k+1]=verts[k]+Vector3.up*1.14f;
            uv[k]=new Vector2(i/6f,0);uv[k+1]=uv[k]+Vector2.up;
            if(i==120)break;
            int n=i*6;
            triangles[n]=k;triangles[n+1]=k+1;triangles[n+2]=k+2;
            triangles[n+3]=k+2;triangles[n+4]=k+1;triangles[n+5]=k+3;
        }
        var mesh=new Mesh{vertices=verts,uv=uv,triangles=triangles};
        mesh.RecalculateNormals();
        band.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var display=band.gameObject.AddComponent<MeshRenderer>();
        display.shadowCastingMode=ShadowCastingMode.Off;
        ribbon=new Material(flat);display.sharedMaterial=ribbon;
        var tex=new Texture2D(512,32,TextureFormat.RGBA32,true);
        string letters="ATHECRS";
        int[][] glyphs={
            new[]{14,17,17,31,17,17,17},new[]{31,4,4,4,4,4,4},
            new[]{17,17,17,31,17,17,17},new[]{31,16,16,30,16,16,31},
            new[]{15,16,16,16,16,16,15},new[]{30,17,17,30,20,18,17},new[]{15,16,16,14,1,1,30}
        };
        string slogan="AT THE CREASE";
        for(int y=0;y<32;y++)for(int x=0;x<512;x++){
            int col=x%256,idx=(col-10)/18,row=(25-y)/3;
            int letter=idx>=0&&idx<slogan.Length?letters.IndexOf(slogan[idx]):-1;
            int bit=(col-10)%18/3;
            bool ink=col>=10&&y>=5&&y<=25&&letter>=0&&bit<5&&(glyphs[letter][row]&(16>>bit))!=0;
            bool slash=col>233&&col<254&&((col+y/2)%10)<5;
            Color color=ink?Color.white:slash?lime:Hex(x<256?0x0e2849:0x095a69);
            tex.SetPixel(x,y,color*(y%3==0?.82f:1));
        }
        tex.Apply(true,true);ribbon.SetTexture("_BaseMap",tex);
    }
}
