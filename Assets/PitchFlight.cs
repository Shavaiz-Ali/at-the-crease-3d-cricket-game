using UnityEngine;
using static UnityEngine.Mathf;

// Explicit split at impact, so a long frame cannot move the bounce past the target.
public partial class QuickPlay {
    float bounceAt,sideSpin;
    Vector3 pitchVelocity;
    const float Gravity=9.81f,FloorHeight=.12f;
    void PlanFlight(){
        bounceAt=travel*(1-landing/releasePoint.z);
        float air=travel-bounceAt;
        float seam=kind==1?1f:.46f;
        float worn=Clamp01(1-Abs(landing-5.4f)/1.7f);
        sideSpin=seam*(.34f+.53f*worn)*(line<0?-1:1);
        float into=(FloorHeight-releasePoint.y)/bounceAt-Gravity*bounceAt*.5f;
        float kick=-into*(.59f-.085f*worn+(kind==2?.045f:0));
        // Taller short balls and skidding yorkers share one continuous arc.
        height=Max(FloorHeight,FloorHeight+kick*air-.5f*Gravity*air*air);
        pitchVelocity=new Vector3((line-releasePoint.x)/bounceAt,into+Gravity*bounceAt,-releasePoint.z/travel);
        StartFlight(releasePoint,sideSpin);
    }
    void Fly(float seconds){
        float end=Min(travel,t),start=Max(0,t-seconds);
        if(!bounced){
            Integrate(Min(end,bounceAt)-start);
            if(end>=bounceAt){
                bounced=true;
                Cue(fx,bounce);
                float remaining=travel-bounceAt;
                pitchVelocity.x=sideSpin;
                pitchVelocity.y=(height-FloorHeight)/remaining+Gravity*remaining*.5f;
                line+=sideSpin*remaining;
                start=bounceAt;
            }else return;
        }
        Integrate(end-start);
    }
    void Integrate(float dt){
        if(dt<=0)return;
        var v=pitchVelocity;
        v.y-=Gravity*dt*.5f;
        StepBody(v,dt);
        pitchVelocity.y-=Gravity*dt;
    }
}
