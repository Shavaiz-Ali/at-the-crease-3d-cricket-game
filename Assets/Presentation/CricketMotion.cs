using UnityEngine;

// Animator curves drive the torso and weight transfer. Hand targets are solved after sampling.
public sealed class CricketMotion : MonoBehaviour {
    public float lean,twist,lift;
    public static readonly (string name,float seconds,float lean,float twist,float lift,bool loop)[] Clips={
        ("Idle Stance",2.15f,2,-3,.012f,true),
        ("Backlift",.45f,7,18,.035f,false),
        ("Cover Drive",.41f,14,-46,-.105f,false),
        ("Straight Drive",.42f,12,-19,-.08f,false),
        ("Pull Shot",.36f,-4,-61,.035f,false),
        ("Lofted Shot",.48f,-13,-36,.08f,false),
        ("Bowling Run-up",.39f,7,13,.045f,true),
        ("Release",.54f,24,-34,-.13f,false),
        ("Fielding Dive",.45f,54,14,-.41f,false),
        ("Throw",.42f,19,-45,.05f,false)
    };
    Animator player;
    string current;
    public void Connect(RuntimeAnimatorController controller){
        player=gameObject.AddComponent<Animator>();
        player.applyRootMotion=false;player.runtimeAnimatorController=controller;
        player.cullingMode=AnimatorCullingMode.AlwaysAnimate;
    }
    public void Cue(string next,bool stop){
        player.speed=stop?0:1;
        if(stop||current==next)return;
        current=next;
        player.CrossFadeInFixedTime("Base Layer."+next,.085f,0,0);
    }
}
