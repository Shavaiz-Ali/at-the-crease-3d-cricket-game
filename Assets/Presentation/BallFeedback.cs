using UnityEngine;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    Rigidbody body;
    TrailRenderer trail;
    SimulationMode savedMode;
    bool broken;
    void PrepareBall(){
        pipeline=(UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
        startScale=pipeline.renderScale;
        savedMode=Physics.simulationMode;
        // One ball, no other dynamic actors. Advance only from the match clock.
        Physics.simulationMode=SimulationMode.Script;
        body=ball.gameObject.AddComponent<Rigidbody>();
        body.mass=.156f;body.isKinematic=true;
        body.useGravity=false;body.detectCollisions=false;
        body.maxAngularVelocity=65;
        trail=ball.gameObject.AddComponent<TrailRenderer>();
        trail.sharedMaterial=Ink(Hex(0xffbc68),true);
        trail.time=.106f;trail.minVertexDistance=.07f;
        trail.startWidth=.051f;trail.endWidth=.002f;trail.emitting=false;
    }
    void OnDestroy(){
        if(pipeline){pipeline.renderScale=startScale;Physics.simulationMode=savedMode;}
    }
    void ResetEquipment(){
        broken=false;
        foreach(var b in bails)b.rotation=Quaternion.identity;
        trail.emitting=false;trail.Clear();body.isKinematic=true;
    }
    void StartFlight(Vector3 pos,float spin){
        body.position=pos;body.isKinematic=false;
        body.angularVelocity=V(26,spin*24,5);
        trail.Clear();trail.emitting=true;
    }
    void StepBody(Vector3 v,float dt){
        body.linearVelocity=v;
        Physics.Simulate(dt);
    }
    void StopFlight(){
        body.isKinematic=true;trail.emitting=false;
    }
    void AnimateEquipment(){
        if(broken&&phase==Phase.Pause){
            for(int i=0;i<2;i++){
                float s=Min(t,.74f+i*.08f);
                float d=i*2-1;
                float rise=.88f+(2.4f+.45f*i)*s-4.905f*s*s;
                bails[i].position=V(d*(.07f+s*1.21f),Max(.05f,rise),-.55f-1.93f*s);
                bails[i].rotation=Quaternion.Euler(s*610,d*s*455,s*77);
            }
        }
        if(ribbon)ribbon.SetTextureOffset("_BaseMap",new Vector2(Time.time*.027f,0));
        ShowRing();
    }
}
