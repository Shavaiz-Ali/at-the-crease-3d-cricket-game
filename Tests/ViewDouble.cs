using UnityEngine;
// Transform-only stand-in for the Unity rendering layer.
public partial class QuickPlay {
    void BuildOval(){
        striker=new();partner=new();bowler=new();bat=new();ball=new();coin=new();
        for(int i=0;i<men.Length;i++)men[i]=new();
    }
    bool PauseCard(float w,float h)=>false;
    int ResultCard(float w,float h)=>0;
    void DrawBroadcast(float w,float h){}
    void StartFlight(Vector3 pos,float spin){ball.position=pos;}
    void StepBody(Vector3 v,float dt){ball.position=ball.position+v*dt;}
    void StopFlight(){}
    void View(){}
    void ResetPlayers(){}
    void BreakWicket(){}
    void ReceiveMiss(){}
    Vector3 Windup(int index,float f,Vector3 start)=>start;
    void Gather(int k){}
    void PlayStroke(float elapsed){}
    void Approach(float seconds){ball.position=new Vector3(0,2.2f,19);}
    void FollowThrough(float seconds){}
    void ChaseCamera(){}
}
