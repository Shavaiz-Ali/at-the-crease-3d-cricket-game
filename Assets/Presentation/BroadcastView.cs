using UnityEngine;
using static UnityEngine.Mathf;

// One continuous lens from the field overview through the bowler's arm to the bounce.
public partial class QuickPlay {
    Texture2D radarDisc;
    readonly Texture2D[] shotGauge=new Texture2D[2];
    // Bake the timing windows once per ball speed. The marker follows the same clock as contact.
    Texture2D Arc(float ideal){
        var texture=new Texture2D(200,100,TextureFormat.RGBA32,false);
        for(int y=0;y<100;y++)for(int x=0;x<200;x++){
            float dx=x-99.5f,dy=y+.5f;
            float radius=Sqrt(dx*dx+dy*dy);
            float u=Atan2(dy,-dx)/PI;
            float miss=Abs((u/.75f-1)*ideal);
            var tint=miss<=BattingController.Perfect?lime:miss<=BattingController.Good?Gold:Red;
            texture.SetPixel(x,y,radius<76||radius>98?Color.clear:tint);
        }
        texture.Apply(false,true);
        return texture;
    }
    Transform ring,arrow;
    void BuildRing(){
        ring=Node("Shot compass");ring.position=V(0,.054f,0);
        var points=new Vector3[144];var triangles=new int[216];
        for(int i=0;i<36;i++){
            int n=i*4,k=i*6;
            var a=Dir(i*10);var b=Dir(i*10+8);
            float inner=i%9==0?1.21f:1.34f;
            points[n]=a*inner;points[n+1]=a*1.4f;points[n+2]=b*inner;points[n+3]=b*1.4f;
            triangles[k]=n;triangles[k+1]=n+1;triangles[k+2]=n+2;
            triangles[k+3]=n+2;triangles[k+4]=n+1;triangles[k+5]=n+3;
        }
        var mesh=new Mesh{vertices=points,triangles=triangles};mesh.RecalculateNormals();
        ring.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        ring.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Ink(Color.white,true);
        arrow=Node("Shot bearing",ring);
        Block(arrow,V(0,.021f,1.64f),V(.135f,.025f,1.28f),Mint,true);
        foreach(float s in new[]{-1f,1f})
            Block(arrow,V(s*.19f,.021f,2.01f),V(.144f,.028f,.73f),Mint,true).localRotation=Quaternion.Euler(0,-s*34,0);
        radarDisc=new Texture2D(160,160,TextureFormat.RGBA32,false);
        for(int y=0;y<160;y++)for(int x=0;x<160;x++){
            float radius=Vector2.Distance(new Vector2(x,y),new Vector2(79.5f,79.5f));
            Color c=radius>79?Color.clear:radius>77||Abs(radius-39)<.65f?new Color(.75f,.93f,1,.55f):Glass;
            radarDisc.SetPixel(x,y,c);
        }
        radarDisc.Apply(false,true);
        shotGauge[0]=Arc(PaceTime-BattingController.Lead);
        shotGauge[1]=Arc(SlowerTime-BattingController.Lead);
    }
    void ShowRing(){
        ring.gameObject.SetActive(batting&&(phase==Phase.Ready||phase==Phase.Runup||phase==Phase.Ball&&swing<0));
        arrow.localRotation=Quaternion.Euler(0,aim,0);
    }
    Vector3 followStart;
    Quaternion followRotation;
    float followLens;
    void Frame(Vector3 eye,Vector3 focus,float lens){
        cam.transform.position=eye;cam.transform.LookAt(focus);cam.fieldOfView=lens;
    }
    void View(){
        if(phase==Phase.Menu){
            Frame(V(-24,32,59),V(0,4,9),56);return;
        }
        if(phase==Phase.Toss||phase==Phase.Flip||phase==Phase.Choice){
            Frame(V(-1.3f,2.7f,-5),V(-.5f,2.22f,0),39);return;
        }
        if(phase==Phase.Ready&&overview){
            Frame(V(.01f,110,39),V(0,0,12),60);return;
        }
        // Long lens, outside the bowling arm. Keep the horizon stable through the bounce.
        float push=phase==Phase.Ready?0:phase==Phase.Runup?SmoothStep(0,1,t/1.4f):1;
        float flight=phase==Phase.Ball?SmoothStep(0,1,Clamp01(t/(travel*.74f))):0;
        var eye=Vector3.Lerp(V(3.15f,4.75f,38),V(2.5f,4.95f,35),push);
        if(cameraMode==1){
            Frame(V(1.95f,3.8f,35),V(0,1.05f,10-8*flight),22-11*flight);return;
        }
        if(cameraMode==2)eye+=V(-6,-1.25f,-1);
        Frame(eye,V(0,.86f,Lerp(16,8,push)-6.9f*flight),31-10*push-10*flight);
    }
    void ChaseCamera(){
        if(running<=Time.deltaTime+.001f){
            followStart=cam.transform.position;followRotation=cam.transform.rotation;followLens=cam.fieldOfView;
        }
        float span=Clamp01((ball.position.z*ball.position.z+ball.position.x*ball.position.x)/2304f);
        float blend=SmoothStep(0,1,(running-.08f)/.36f);
        var end=ball.position;
        var eye=end-velocity*(12+span*11)+V(-3,5.8f+span*6,0);
        if(phase==Phase.Return)eye=Vector3.Lerp(eye,V(6,8,16),SmoothStep(0,1,t*1.35f));
        var p=Vector3.Lerp(followStart,eye,blend);
        cam.transform.position=p;
        cam.transform.rotation=Quaternion.Slerp(followRotation,Quaternion.LookRotation(end-p),blend);
        cam.fieldOfView=Lerp(followLens,34+span*12,blend);
    }
    void Cutaway(){
        if(lastPlay==null)return;
        bool wicket=lastPlay.Out!=OutKind.None;
        if(!wicket&&lastPlay.Boundary==0)return;
        float kick=.04f*Exp(-8*t);
        if(wicket){
            var focus=lastPlay.Out==OutKind.Caught?ball.position:V(0,.68f,-.55f);
            Frame(focus+V(2.85f,1.09f,3.45f),focus,33-t*1.4f);
        }else if(t>.48f){
            Frame(striker.position+V(2.2f,.52f,3.21f),striker.position+Vector3.up*.21f,34-2*t);
        }
        cam.transform.position+=V(Sin(89*t)*kick,Cos(108*t)*kick,0);
    }
    Phase previous=(Phase)(-1);
    bool inputCue;
    void LateUpdate(){
        if(paused||background||mixer||scoreOpen){
            foreach(var rig in rigs.Values)rig.motion.Cue("",true);
            return;
        }
        MeasureFrames();
        if(previous!=phase){
            previous=phase;inputCue=false;
            Debug.Log($"ATC_PHASE {phase} {(batting?"bat":"bowl")} {overs} {m.Next} {m.First.Score} {m.Second.Score}");
            if(phase==Phase.Choice)Debug.Log(winner==user?"ATC_CHOOSE":"ATC_CPU");
            if(phase==Phase.End)Debug.Log("ATC_RESULT "+m.Verdict(names));
        }
        if(!inputCue && ((phase==Phase.Runup&&!batting&&t>=.96f)||(phase==Phase.Ball&&batting&&t>=travel-.14f))){
            inputCue=true;Debug.Log("ATC_TIMING "+id);
        }
        if(phase==Phase.Ready||phase==Phase.Runup||phase==Phase.Ball)View();
        if(phase==Phase.Pause)Cutaway();
        AnimateEquipment();
        AnimatePlayers();
        spot.gameObject.SetActive(!batting&&(phase==Phase.Ready||phase==Phase.Runup));
        spot.position=V(targetLine,.043f,kind==2?.65f:length);
        shadow.position=V(ball.position.x,.038f,ball.position.z);
        float diameter=Clamp(Vector3.Distance(ball.position,cam.transform.position)*cam.fieldOfView*.00037f,.135f,.34f);
        ball.localScale=Vector3.one*diameter;
        if(phase==Phase.Ready){
            Approach(0);
            for(int i=0;i<men.Length;i++){
                Pose(men[i],0,.055f);
                var p=men[i];p.rotation=Quaternion.LookRotation(V(-p.position.x,0,-p.position.z));
            }
        }
        if(phase==Phase.Hit||phase==Phase.Return){
            if(running<.38f)PlayStroke(running);
            else {
                float dir=(runs%2==0?1:-1);
                striker.rotation=Quaternion.LookRotation(Vector3.forward*dir);
                partner.rotation=Quaternion.LookRotation(Vector3.forward*(-dir));
                Pose(striker,Sin(running*18));Pose(partner,-Sin(running*18));
            }
            for(int i=0;i<men.Length;i++){
                if(i==collector)continue;
                var p=men[i];var delta=ball.position-p.position;delta.y=0;
                if(delta.sqrMagnitude>.001f)p.rotation=Quaternion.LookRotation(delta);
                if(phase==Phase.Hit){
                    float dive=Clamp01(1-delta.magnitude/2.6f)*Clamp01(1.5f-ball.position.y);
                    Pose(p,Sin(running*17+i)*(1-dive),dive*.18f);
                    if(dive>.01f){
                        var r=rigs[p];
                        var contact=p.InverseTransformPoint(ball.position);
                        contact.z=Min(.93f,contact.z);
                        for(int k=0;k<2;k++)Reach(r,k,Vector3.Lerp(r.hand[k].localPosition,contact+Vector3.right*(k==0?-.08f:.08f),dive));
                    }
                }
            }
        }
    }
}
