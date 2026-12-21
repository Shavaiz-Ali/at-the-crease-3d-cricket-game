using UnityEngine;
using static UnityEngine.Mathf;

public static class BattingController {
    public const float Lead=.09f, Perfect=.055f, Good=.15f, Miss=.225f;
    public static float Turn(float angle,float degrees){
        float a=(angle+degrees)%360;
        return a>180?a-360:a< -180?a+360:a;
    }
    public static float Offset(float pressed,float duration)=>pressed+Lead-duration;
    public static float Quality(float offset,float aim,float line,bool loft,float landing){
        float gap=Abs(Turn(aim,-line*95));
        return Clamp01(1-Abs(offset)*3-gap*.002f-(loft&&landing<1?.24f:0));
    }
    public static float Meter(float elapsed,float ideal)=>Clamp01(.75f*elapsed/ideal);
}

public partial class QuickPlay {
    void HandleControls(float dt){
        bool left=Input.GetKey(KeyCode.LeftArrow)||(batting&&Input.GetKey(KeyCode.A));
        bool right=Input.GetKey(KeyCode.RightArrow)||(batting&&Input.GetKey(KeyCode.D));
        // Broadcast camera faces down -Z. Screen-right is negative world X.
        float delta=(left?1:0)-(right?1:0);
        if(phase==Phase.Ready){
            if(Input.GetKeyDown(KeyCode.Tab))overview=!overview;
            if(!batting){
                targetLine=Clamp(targetLine+delta*dt,-.65f,.65f);
                length=Clamp(length+dt*5*((Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.DownArrow)?1:0)),2,9);
                if(Input.GetKeyDown(KeyCode.D))kind=(kind+1)%3;
                if(Input.GetKeyDown(KeyCode.F)){field=1-field;Place();}
            }
        }
        if(batting&&(phase==Phase.Ready||phase==Phase.Runup||phase==Phase.Ball&&swing<0)){
            aim=BattingController.Turn(aim,delta*138*dt);
            if(Input.GetKeyDown(KeyCode.L))loft=!loft;
        }
        if(Input.GetKeyDown(KeyCode.Space)){
            if(phase==Phase.Ball&&batting&&swing<0)
                loft=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
            ActionKey();
        }
    }
}
