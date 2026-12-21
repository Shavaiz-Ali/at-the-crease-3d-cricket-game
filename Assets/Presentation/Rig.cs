using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    // Rigid segments use local joint coordinates, with a common grip for both hands.
    sealed class Rig {
        public Transform root,body,head,blade;
        public Transform[] thigh=new Transform[2],shin=new Transform[2],foot=new Transform[2],
            sleeve=new Transform[2],arm=new Transform[2],hand=new Transform[2];
        public SkinnedMeshRenderer display;
        public CricketMotion motion;
        public bool padded,gloves;
    }
    readonly Dictionary<Transform,Rig> rigs=new();
    readonly Material[] uniforms=new Material[2];
    RuntimeAnimatorController motions;
    Transform Cricketer(string label,bool batter=false,bool gloves=false){
        if(!motions){
            motions=Resources.Load<RuntimeAnimatorController>("Cricket");
            if(!motions)throw new System.Exception("Rebuild cricket animation resources");
            uniforms[0]=PlayerSkin.Uniform(lit,kit[0],Hex(0x102966));
            uniforms[1]=PlayerSkin.Uniform(lit,kit[1],Hex(0x7a1929));
        }
        var p=Node(label);var r=rigs[p]=new Rig{root=p,padded=batter||gloves,gloves=gloves};
        var skin=new PlayerSkin(p);
        Transform Joint(string name,Vector3 scale){
            var joint=Node(name,p);joint.localScale=scale;return joint;
        }
        r.body=Node("Spine",p);
        var spine=r.body;
        skin.Form(spine,0,Vector3.zero,16,new(-.055f,.177f,.128f,0),new(.05f,.192f,.136f,0),
            new(.12f,.178f,.122f,0),new(.19f,.189f,.131f,0),new(.36f,.217f,.145f,.009f),
            new(.455f,.25f,.154f,.011f),new(.51f,.245f,.125f,0),new(.565f,.106f,.089f,0));
        skin.Form(spine,1,Vector3.zero,12,new(-.093f,.163f,.134f,-.012f),new(.014f,.201f,.143f,0),new(.054f,.19f,.14f,0));
        skin.Detail(spine,5,V(.105f,.409f,.15f),V(.061f,.072f,.019f),true);
        skin.Detail(spine,1,V(0,.549f,0),V(.266f,.067f,.237f));
        skin.Detail(spine,2,V(0,.299f,-.142f),V(.045f,.166f,.024f),true);
        skin.Detail(spine,2,V(-.04f,.382f,-.142f),V(.127f,.041f,.026f),true);
        r.head=Node("Neck",spine);r.head.localPosition=V(0,.585f,.018f);
        var head=r.head;
        skin.Detail(head,3,V(0,.008f,0),V(.153f,.193f,.161f));
        skin.Form(head,3,Vector3.zero,14,new(.026f,.057f,.071f,.049f),new(.067f,.1f,.102f,.029f),
            new(.143f,.129f,.13f,.024f),new(.209f,.126f,.139f,.01f),new(.275f,.103f,.112f,0));
        skin.Detail(head,3,V(0,.137f,.15f),V(.041f,.067f,.048f));
        skin.Detail(head,4,V(0,.084f,.134f),V(.072f,.009f,.012f),true);
        skin.Form(head,1,Vector3.zero,16,new(.198f,.15f,.173f,0),new(.261f,.148f,.158f,0),
            new(.32f,.106f,.124f,0),new(.348f,.04f,.054f,0));
        skin.Detail(head,0,V(0,.218f,.156f),V(.275f,.023f,.193f),true);
        skin.Detail(head,5,V(0,.265f,.159f),V(.051f,.052f,.012f),true);
        if(r.padded)for(int i=0;i<3;i++)
            skin.Detail(head,4,V(0,.035f+i*.042f,.192f),V(.292f,.013f,.022f),true);
        for(int i=0;i<2;i++){
            float d=i*2-1;
            string side=i==0?"Left ":"Right ";
            skin.Detail(head,4,V(.052f*d,.168f,.148f),V(.038f,.016f,.013f),true);
            skin.Detail(head,3,V(.126f*d,.132f,.009f),V(.038f,.071f,.04f));
            skin.Detail(spine,1,V(.178f*d,.49f,0),V(.18f,.082f,.272f));
            skin.Detail(spine,7,V(.188f*d,.224f,0),V(.034f,.337f,.1f),true);
            if(r.padded){
                skin.Detail(head,1,V(.129f*d,.158f,0),V(.067f,.198f,.201f));
                skin.Detail(head,4,V(.137f*d,.089f,.108f),V(.02f,.024f,.2f),true);
                skin.Detail(head,4,V(.127f*d,.077f,.189f),V(.013f,.123f,.017f),true);
            }
            var thigh=r.thigh[i]=Joint(side+"thigh",V(.204f,.5f,.219f));
            skin.Form(thigh,1,Vector3.zero,10,new(-.5f,.39f,.385f,0),new(-.34f,.436f,.45f,0),
                new(.12f,.503f,.503f,0),new(.42f,.516f,.55f,0),new(.5f,.469f,.52f,0));
            skin.Detail(thigh,0,V(.452f*d,.018f,0),V(.099f,.897f,.171f),true);
            var shin=r.shin[i]=Joint(side+"calf",V(.163f,.48f,.173f));
            skin.Form(shin,1,Vector3.zero,10,new(-.5f,.35f,.38f,0),new(-.34f,.399f,.391f,0),
                new(.171f,.51f,.546f,-.05f),new(.5f,.462f,.46f,0));
            if(r.padded){
                skin.Detail(shin,6,V(0,.025f,.4f),V(1.13f,1.02f,.54f),true);
                for(int j=-2;j<=2;j++)skin.Detail(shin,2,V(j*.193f,.008f,.674f-.035f*j*j),V(.191f,.96f,.193f),true);
                skin.Detail(shin,1,V(0,.26f,.751f),V(.99f,.069f,.085f),true);
                skin.Detail(shin,2,V(0,.44f,.58f),V(1.015f,.21f,.433f));
            }
            var boot=r.foot[i]=Node(side+"boot",p);
            skin.Detail(boot,2,V(0,.006f,.059f),V(.165f,.135f,.321f));
            skin.Detail(boot,4,V(0,-.042f,.057f),V(.17f,.032f,.311f),true);
            skin.Detail(boot,0,V(0,.046f,.108f),V(.164f,.032f,.042f),true);
            var sleeve=r.sleeve[i]=Joint(side+"upper arm",V(.163f,.32f,.17f));
            skin.Detail(sleeve,0,Vector3.zero,Vector3.one);
            skin.Detail(sleeve,1,V(0,-.329f,0),V(.942f,.15f,.94f),true);
            var arm=r.arm[i]=Joint(side+"forearm",V(.128f,.32f,.126f));
            skin.Form(arm,3,Vector3.zero,10,new(-.5f,.34f,.33f,0),new(.219f,.5f,.52f,0),new(.5f,.43f,.46f,0));
            skin.Detail(arm,1,V(0,-.323f,0),V(.89f,.18f,.89f),true);
            var hand=r.hand[i]=Joint(side+"hand",Vector3.one*(gloves?.218f:batter?.149f:.104f));
            skin.Detail(hand,r.padded?2:3,Vector3.zero,V(.94f,1,.91f));
            if(r.padded)for(int j=0;j<4;j++)
                skin.Detail(hand,j==0?0:6,V(.372f*d,j*.188f-.287f,.131f),V(.263f,.167f,.626f),true);
        }
        if(batter){
            r.blade=Node("Willow",p);
            skin.Detail(r.blade,4,V(0,-.075f,0),V(.054f,.39f,.055f),true);
            skin.Form(r.blade,5,Vector3.zero,8,new(-.94f,.074f,.032f,0),new(-.92f,.093f,.04f,0),
                new(-.37f,.091f,.041f,0),new(-.281f,.089f,.038f,0),new(-.229f,.036f,.03f,0));
            foreach(float sign in new[]{-1f,1f}){
                skin.Detail(r.blade,1,V(0,-.412f,sign*.041f),V(.14f,.214f,.018f),true);
                skin.Detail(r.blade,7,V(0,-.467f,sign*.052f),V(.135f,.044f,.014f),true);
            }
        }
        r.display=skin.Finish(uniforms[0]);
        r.motion=p.gameObject.AddComponent<CricketMotion>();r.motion.Connect(motions);
        return p;
    }
    static void Bone(Transform part,Vector3 a,Vector3 b){
        part.localPosition=(a+b)*.5f;
        part.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
        var size=part.localScale;size.y=(b-a).magnitude+.065f;part.localScale=size;
    }
    void Pose(Transform p,float stride=0,float crouch=0){
        var r=rigs[p];
        r.body.localPosition=V(0,-crouch+r.motion.lift,.03f);
        r.body.localRotation=Quaternion.Euler(9+50*crouch+Abs(stride)*8+r.motion.lean,r.motion.twist,0);
        r.head.localRotation=Quaternion.Euler(-8-42*crouch,0,0);
        for(int i=0;i<2;i++){
            float d=i*2-1,k=stride*d;
            var hip=V(.096f*d,-crouch,0);
            var knee=V(.153f*d,-.414f-crouch*.6f+Max(0,k)*.19f,.095f+crouch*.54f+k*.26f);
            var ankle=V((.177f+crouch*.34f)*d,-.815f+Max(0,-k)*.235f,k*.39f-.04f);
            Bone(r.thigh[i],knee,hip);Bone(r.shin[i],ankle,knee);
            r.foot[i].localPosition=ankle;
            Reach(r,i,V(.283f*d,-.03f-crouch+.23f*Abs(k),.23f-k*.44f+crouch*.6f));
        }
        if(r.blade){
            r.blade.localPosition=V(.31f,.095f,.26f);
            r.blade.localRotation=Quaternion.Euler(30,0,12);
            Grip(r);
        }
    }
    void Reach(Rig r,int i,Vector3 hand){
        float side=i*2-1;
        Vector3 shoulder=r.root.InverseTransformPoint(r.body.TransformPoint(V(side*.21f,.49f,0)));
        var elbow=(shoulder+hand)*.5f+V(.112f*side,-.08f,-.112f)*Clamp01(2.5f-3.6f*Vector3.Distance(hand,shoulder));
        Bone(r.sleeve[i],elbow,shoulder);Bone(r.arm[i],hand,elbow);r.hand[i].localPosition=hand;
    }
    void Grip(Rig r){
        for(int i=0;i<2;i++)Reach(r,i,r.root.InverseTransformPoint(r.blade.TransformPoint(V(0,-i*.126f,0))));
    }
    void ResetPlayers(){
        foreach(var pair in rigs){
            var p=pair.Key;var r=pair.Value;
            int side=p==striker||p==partner?m.Bat:1-m.Bat;
            r.display.sharedMaterial=uniforms[side];
            p.rotation=Quaternion.identity;Pose(p);
        }
        keeper.position=V(0,.9f,-3.25f);Pose(keeper,0,.33f);
        bowler.rotation=partner.rotation=Quaternion.Euler(0,180,0);
        striker.rotation=Quaternion.Euler(0,53,0);
        rigs[striker].head.localRotation=Quaternion.Euler(-8,-50,0);
        ResetEquipment();
        foreach(var p in sticks)p.localRotation=Quaternion.identity;
        for(int i=0;i<2;i++)bails[i].position=V(.14f*i-.07f,.88f,-.55f);
        ball.position=rigs[bowler].hand[1].position;
    }
    void Approach(float s){
        float load=Clamp01((s-.91f)/.49f);
        bowler.position=V(.65f,.9f+.16f*Sin(load*PI)+.04f*Abs(Sin(s*16)),26-5*s);
        Pose(bowler,Sin(s*16));
        if(load>0){
            float arc=load*PI;
            Reach(rigs[bowler],1,V(.27f,.45f-.84f*Cos(arc),-.8f*Sin(arc)));
            Reach(rigs[bowler],0,V(-.24f,.98f-.96f*load,.33f));
        }
        ball.position=rigs[bowler].hand[1].position;
    }
    void FollowThrough(float s){
        float f=Clamp01(s*3);
        bowler.position=V(.65f+s*.48f,.9f,19-Min(2,s*4));
        Pose(bowler,Sin(22.4f+s*14)*(1-Clamp01(s*1.8f)),.18f*Sin(f*PI));
        Reach(rigs[bowler],1,V(.27f-f*.37f,.65f+.64f*Cos(f*PI),.72f*Sin(f*PI)+.18f*f));
    }
    void PlayStroke(float elapsed){
        float u=Clamp(elapsed/.23f,-1,1);
        float reach=Abs(aim)>55&&!loft?55:0;
        float step=Clamp01(1+elapsed/.09f);
        striker.position=V(Lerp(-.55f,Clamp(line,-.73f,.73f)-.41f,step),.9f,-.17f);
        striker.rotation=Quaternion.Euler(0,58-38*u,0);
        Pose(striker,0,Clamp01(.65f-height)*.39f);
        rigs[striker].head.localRotation=Quaternion.Euler(-4,-48+30*u,0);
        bat.rotation=Quaternion.Euler(-u*(loft?147:95),aim*.55f,10+reach*u);
        Vector3 point=V(Clamp(line,-.73f,.73f),height,0);
        float grip=Clamp(1.07f-height,.34f,.82f);
        bat.position=point+Quaternion.Euler(0,aim*.55f,10)*Vector3.up*grip+
            V(-.1f,Max(0,u)*.31f,.12f)*Abs(u);
        Grip(rigs[striker]);
    }
    void Gather(int index){
        var p=men[index];p.rotation=Quaternion.LookRotation(-velocity);
        var r=rigs[p];Pose(p,0,Clamp01(.95f-ball.position.y)*.48f);
        var grab=p.InverseTransformPoint(ball.position);
        Reach(r,0,grab-Vector3.right*.064f);Reach(r,1,grab+Vector3.right*.064f);
    }
    void ReceiveMiss(){
        keeper.position=V(line,.9f,-3.25f);
        ball.position=keeper.TransformPoint(V(0,-.46f,.51f));
        for(int i=0;i<2;i++)Reach(rigs[keeper],i,V(i*.17f-.085f,-.46f,.51f));
    }
    Vector3 Windup(int index,float f,Vector3 start){
        var p=men[index];
        p.rotation=Quaternion.LookRotation(V(-p.position.x,0,-p.position.z));
        var launch=p.TransformPoint(V(.19f,.82f,.41f));
        return Vector3.Lerp(start,launch,f)+p.TransformDirection(V(.15f,.48f,-.58f))*Sin(f*PI);
    }
    void AnimatePlayers(){
        foreach(var pair in rigs){
            var p=pair.Key;var r=pair.Value;
            string state="Idle Stance";
            if(p==striker){
                if(phase==Phase.Ball && (swing<0||t<swing))state="Backlift";
                if((phase==Phase.Ball&&swing>=0&&t>=swing)||(phase==Phase.Hit&&running<.5f))
                    state=loft?"Lofted Shot":Abs(aim)>55?"Pull Shot":Abs(aim)>18?"Cover Drive":"Straight Drive";
            }
            if(p==bowler){
                if(phase==Phase.Runup)state=t<1.1f?"Bowling Run-up":"Release";
                if(phase==Phase.Ball&&t<.32f)state="Release";
            }
            if(collector>=0 && p==men[collector] &&
                (phase==Phase.Return || (phase==Phase.Pause && lastPlay.Out==OutKind.Caught)))
                state=phase==Phase.Return?"Throw":"Fielding Dive";
            else if(phase==Phase.Hit&&p!=striker&&p!=partner&&p!=bowler&&p!=keeper
                    && Vector3.Distance(p.position,ball.position)<2.6f)state="Fielding Dive";
            r.motion.Cue(state,false);
            if(state=="Fielding Dive"&&phase==Phase.Pause&&collector>=0&&p==men[collector]){
                Pose(p,0,.08f);
                var contact=p.InverseTransformPoint(ball.position);
                Reach(r,0,contact-Vector3.right*.064f);
                Reach(r,1,contact+Vector3.right*.064f);
            }
        }
        if(phase==Phase.Ready||phase==Phase.Runup||phase==Phase.Ball&& (swing<0||t<swing)){
            var r=rigs[striker];
            Pose(striker,0,.055f);
            r.head.localRotation=Quaternion.Euler(-7,-53,0);
            float f=phase==Phase.Ball?SmoothStep(0,1,t/(travel*.58f)):0;
            bat.localRotation=Quaternion.Euler(34+78*f,0,15);
            bat.localPosition=V(.316f,.095f+.17f*f,.245f);
            Grip(r);
        }
        if(phase==Phase.Return && collector>=0){
            var p=men[collector];
            p.rotation=Quaternion.LookRotation(V(-p.position.x,0,-p.position.z));
            Pose(p);
            float u=Clamp01((t-.26f)/.24f);
            var hand=t<.26f?p.InverseTransformPoint(ball.position):Vector3.Lerp(V(.19f,.82f,.41f),V(-.14f,-.04f,.48f),u);
            Reach(rigs[p],1,hand);
        }
    }
    void BreakWicket(){
        for(int i=0;i<3;i++)sticks[i].rotation=Quaternion.Euler(-68+20*i,0,(i-1)*33);
        broken=true;
    }
}
