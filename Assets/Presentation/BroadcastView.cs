using UnityEngine;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    void View(){
        if(phase==Phase.Menu){
            cam.fieldOfView=37;cam.transform.position=V(-6,3.4f,-6);
            cam.transform.LookAt(V(-.85f,1.04f,2.6f));return;
        }
        bool behind=batting||phase==Phase.Toss;
        cam.fieldOfView=behind?37:36;
        cam.transform.position=behind?V(-1.06f,2.38f,-5.35f):V(1.95f,4.35f,34);
        cam.transform.LookAt(behind?V(-.7f,1.02f,2.05f):V(.7f,.78f,17.5f));
    }
    void ChaseCamera(){
        Vector3 end=ball.position;
        var target=end-velocity*10+V(-3,6,-3);
        float blend=SmoothStep(0,1,running*2.9f);
        View();
        cam.transform.position=Vector3.Lerp(cam.transform.position,target,blend);
        cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,
            Quaternion.LookRotation(end-cam.transform.position),blend);
        cam.fieldOfView=Lerp(cam.fieldOfView,49,blend);
    }
    Phase previous=(Phase)(-1);
    bool inputCue;
    void LateUpdate(){
        if(paused||background||mixer)return;
        if(previous!=phase){
            previous=phase;inputCue=false;
            Debug.Log($"ATC_PHASE {phase} {(batting?"bat":"bowl")} {overs} {m.Next} {m.First.Score} {m.Second.Score}");
            if(phase==Phase.Choice)Debug.Log(winner==user?"ATC_CHOOSE":"ATC_CPU");
            if(phase==Phase.End)Debug.Log("ATC_RESULT "+m.Verdict(names));
        }
        if(!inputCue && ((phase==Phase.Runup&&!batting&&t>=.96f)||(phase==Phase.Ball&&batting&&t>=travel-.14f))){
            inputCue=true;Debug.Log("ATC_TIMING "+id);
        }
        spot.gameObject.SetActive(!batting&&(phase==Phase.Ready||phase==Phase.Runup));
        spot.position=V(targetLine,.043f,kind==2?.65f:length);
        shadow.position=V(ball.position.x,.038f,ball.position.z);
        float diameter=Clamp(Vector3.Distance(ball.position,cam.transform.position)*.011f,.157f,.29f);
        ball.localScale=Vector3.one*diameter;
        if(phase==Phase.Ready){
            for(int i=0;i<men.Length;i++){
                var p=men[i];p.rotation=Quaternion.LookRotation(V(-p.position.x,0,-p.position.z));
            }
        }
        if(phase==Phase.Ball && !batting){
            float f=SmoothStep(0,1,t/travel);
            cam.transform.position=V(1.95f-f,4.35f-f,34-f*20);
            cam.transform.LookAt(V(.66f,1,10-9*f));
            cam.fieldOfView=36-11*f;
        }
        if(phase==Phase.Hit||phase==Phase.Return){
            if(running<.19f)PlayStroke(running);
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
                Pose(p,phase==Phase.Hit?Sin(running*17+i):0);
            }
        }
    }
}
