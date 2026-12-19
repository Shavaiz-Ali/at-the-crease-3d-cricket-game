using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    // Rigid segments use local joint coordinates, with a common grip for both hands.
    sealed class Rig {
        public Transform root,body,head,blade;
        public Transform[] thigh=new Transform[2],shin=new Transform[2],foot=new Transform[2],
            sleeve=new Transform[2],arm=new Transform[2],hand=new Transform[2];
        public List<Renderer> shirt=new(),trim=new();
        public bool padded,gloves;
    }
    readonly Dictionary<Transform,Rig> rigs=new();
    Transform Cricketer(string label,bool batter=false,bool gloves=false){
        var p=Node(label);var r=rigs[p]=new Rig{root=p,padded=batter||gloves,gloves=gloves};
        Color skin=Hex(rigs.Count%2==0?0x9b563a:0xbb7650),dark=Hex(0x102441),snow=Hex(0xf4f6f0);
        Transform Garment(Transform parent,Vector3 pos,Vector3 size,bool trim=false){
            var part=Oval(parent,pos,size,dark);
            (trim?r.trim:r.shirt).Add(part.GetComponent<Renderer>());return part;
        }
        r.body=Node("Spine",p);
        Garment(r.body,V(0,.27f,0),V(.49f,.65f,.32f));
        Garment(r.body,V(0,.47f,0),V(.56f,.29f,.34f),true);
        Garment(r.body,V(0,.14f,0),V(.42f,.36f,.31f));
        Oval(r.body,V(0,.018f,0),V(.4f,.19f,.29f),dark);
        Block(r.body,V(.11f,.412f,.16f),V(.071f,.076f,.018f),Hex(0xffdb59));
        Block(r.body,V(0,.32f,-.163f),V(.047f,.175f,.012f),snow);
        Block(r.body,V(.047f,.395f,-.163f),V(.097f,.033f,.014f),snow);
        r.head=Node("Neck",r.body);r.head.localPosition=V(0,.59f,.018f);
        Oval(r.head,V(0,.015f,0),V(.17f,.21f,.16f),skin);
        Oval(r.head,V(0,.167f,.018f),V(.273f,.325f,.28f),skin);
        Oval(r.head,V(0,.135f,.152f),V(.042f,.065f,.046f),skin);
        Garment(r.head,V(0,.27f,0),V(.316f,.214f,.336f),true);
        Block(r.head,V(0,.229f,.155f),V(.267f,.034f,.191f),dark);
        if(r.padded){
            for(int i=0;i<3;i++)Block(r.head,V(0,.035f+i*.043f,.187f),V(.284f,.012f,.014f),dark);
        }
        for(int i=0;i<2;i++){
            float d=i*2-1;
            Block(r.head,V(.057f*d,.172f,.148f),V(.037f,.018f,.014f),dark);
            if(r.padded){
                Oval(r.head,V(.13f*d,.166f,0),V(.07f,.193f,.209f),dark);
                Block(r.head,V(.137f*d,.087f,.104f),V(.014f,.023f,.204f),dark);
            }
            r.thigh[i]=Garment(p,Vector3.zero,V(.209f,.5f,.226f),true);
            r.shin[i]=Garment(p,Vector3.zero,V(.168f,.48f,.183f),true);
            if(r.padded){
                Block(r.shin[i],V(0,0,.4f),V(.98f,.97f,.49f),snow);
                for(int j=-1;j<=1;j++)Oval(r.shin[i],V(j*.30f,0,.63f),V(.26f,1,.19f),Hex(0xd5dfe9));
                Block(r.shin[i],V(0,.28f,.74f),V(.87f,.092f,.041f),dark);
            }
            r.foot[i]=Node("Boot",p);
            Oval(r.foot[i],V(0,.006f,.052f),V(.175f,.149f,.326f),snow);
            Block(r.foot[i],V(0,-.042f,.055f),V(.158f,.037f,.295f),dark);
            r.sleeve[i]=Garment(p,Vector3.zero,V(.165f,.32f,.173f));
            r.arm[i]=Oval(p,Vector3.zero,V(.123f,.32f,.13f),skin);
            r.hand[i]=Oval(p,Vector3.zero,Vector3.one*(gloves?.224f:batter?.153f:.11f),r.padded?snow:skin);
        }
        if(batter){
            r.blade=Node("Willow",p);
            Block(r.blade,V(0,-.075f,0),V(.054f,.39f,.055f),dark);
            Block(r.blade,V(0,-.588f,0),V(.172f,.69f,.086f),Hex(0xffdc95));
            foreach(float side in new[]{-.046f,.046f}){
                Block(r.blade,V(0,-.415f,side),V(.136f,.22f,.012f),Hex(0x113875));
                Block(r.blade,V(0,-.462f,side*1.15f),V(.139f,.046f,.01f),lime);
            }
        }
        return p;
    }
    static void Bone(Transform part,Vector3 a,Vector3 b){
        part.localPosition=(a+b)*.5f;
        part.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
        var size=part.localScale;size.y=(b-a).magnitude+.065f;part.localScale=size;
    }
    void Pose(Transform p,float stride=0,float crouch=0){
        var r=rigs[p];
        r.body.localPosition=V(0,-crouch,.03f);
        r.body.localRotation=Quaternion.Euler(9+50*crouch+Abs(stride)*8,0,0);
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
            foreach(var o in r.shirt)o.sharedMaterial=Ink(kit[side]);
            foreach(var o in r.trim)o.sharedMaterial=Ink(Hex(side==0?0x122e70:0x842130));
            p.rotation=Quaternion.identity;Pose(p);
        }
        keeper.position=V(0,.9f,-3.25f);Pose(keeper,0,.33f);
        bowler.rotation=partner.rotation=Quaternion.Euler(0,180,0);
        striker.rotation=Quaternion.Euler(0,53,0);
        rigs[striker].head.localRotation=Quaternion.Euler(-8,-50,0);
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
        float u=Clamp(elapsed/.18f,-1,1);
        float step=Clamp01(1+elapsed/.09f);
        striker.position=V(Lerp(-.55f,Clamp(line,-.73f,.73f)-.41f,step),.9f,-.17f);
        striker.rotation=Quaternion.Euler(0,58-38*u,0);
        Pose(striker,0,Clamp01(.65f-height)*.39f);
        rigs[striker].head.localRotation=Quaternion.Euler(-4,-48+30*u,0);
        bat.rotation=Quaternion.Euler(-u*(loft?143:95),aim*.55f,10);
        Vector3 point=V(Clamp(line,-.73f,.73f),height,0);
        float grip=Clamp(1.07f-height,.34f,.82f);
        bat.position=point+Quaternion.Euler(0,aim*.55f,10)*Vector3.up*grip+
            V(-.1f,Max(0,u)*.31f,.12f)*Abs(u);
        Grip(rigs[striker]);
    }
    void Gather(int index){
        var p=men[index];p.rotation=Quaternion.LookRotation(-velocity);
        var r=rigs[p];Pose(p,0,Clamp01(.95f-ball.position.y)*.48f);
        var grab=V(0,Clamp(ball.position.y,.22f,1.95f)-.9f,.42f);
        ball.position=p.TransformPoint(grab);
        Reach(r,0,grab-Vector3.right*.064f);Reach(r,1,grab+Vector3.right*.064f);
    }
    void ReceiveMiss(){
        keeper.position=V(line,.9f,-3.25f);
        ball.position=keeper.TransformPoint(V(0,-.46f,.51f));
        for(int i=0;i<2;i++)Reach(rigs[keeper],i,V(i*.17f-.085f,-.46f,.51f));
    }
    void BreakWicket(){
        for(int i=0;i<3;i++)sticks[i].rotation=Quaternion.Euler(-68+20*i,0,(i-1)*33);
        for(int i=0;i<2;i++)bails[i].position=V(i-.5f,.054f,-1.3f);
    }
}
