using UnityEngine;
using static UnityEngine.Mathf;

// One continuous lens from the field overview through the bowler's arm to the bounce.
public partial class QuickPlay {
    Vector3 followStart;
    Quaternion followRotation;
    float followLens;
    void Frame(Vector3 eye,Vector3 focus,float lens){
        cam.transform.position=eye;cam.transform.LookAt(focus);cam.fieldOfView=lens;
    }
    void View(){
        if(phase==Phase.Menu){
            Frame(V(-6,3.4f,-6),V(-.85f,1.04f,2.6f),37);return;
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
        if(paused||background||mixer){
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
