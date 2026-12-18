using UnityEngine;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;

public partial class QuickPlay : MonoBehaviour {
    enum Phase { Menu, Toss, Flip, Choice, Ready, Runup, Ball, Hit, Return, Pause, End }
    Phase phase;
    readonly QuickSettings settings=new QuickSettings();
    int user => settings.Team;
    int overs => settings.Overs;
    float targetLine,hold;
    bool mixer,paused,background;
    AudioClip[] chants;
    void OnApplicationFocus(bool focus){if(!focus)Suspend();}
    void OnApplicationPause(bool value){background=value;if(value)Suspend();}
    void Suspend(){paused=true;AudioListener.pause=true;}
    void Resume(){paused=false;AudioListener.pause=false;}
    void OnDisable(){AudioListener.pause=false;}
    public AudioClip crowd, crack, bounce, timber, toss, four, six, wicket, chant, victory, sting;
    public AudioClip[] tossCalls, fourCalls, sixCalls, wicketCalls, resultCalls;
    AudioSource fx, fans, voice, music, cheers;
    float effects=1, audience=.6f, speech=1, tunes=.4f;
    System.Collections.Generic.Dictionary<AudioClip[],int> last=new();
    void Say(AudioClip[] lines) {
        if(lines==null || lines.Length==0)return;
        int i=R.Range(0,lines.Length);
        if(last.TryGetValue(lines,out int j)&&i==j)i=(i+1)%lines.Length;
        last[lines]=i;
        voice.clip=lines[i]; voice.Play();
    }
    void Cue(AudioSource src,AudioClip clip,float level=1) {
        if(clip)src.PlayOneShot(clip,level);
    }
    AudioSource Channel()=>gameObject.AddComponent<AudioSource>();
    string[] names={"Hunza Hawks","Delta Foxes"};
    Color[] kit={new Color(.04f,.34f,.9f),new Color(1,.28f,.04f)};
    Match m;
    int caller,winner,id,kind,field;
    bool batting=>m.Bat==user;
    bool loft,released,bounced,edge;
    float t,aim,line,length=5,error,travel,landing,height,speed,vertical,groundTime,swing;
    Vector3 origin,velocity,from;
    Fault fault;
    string note="";
    Camera cam;
    Transform ball,bat,bowler,striker,partner,coin;
    Transform[] men=new Transform[9], stumps=new Transform[3];
    Vector3[] homes=new Vector3[9];
    Color grass=new Color(.09f,.41f,.2f);
    Transform Shape(PrimitiveType type,Vector3 pos,Vector3 scale,Color color) {
        var g=GameObject.CreatePrimitive(type);
        g.transform.position=pos; g.transform.localScale=scale;
        g.GetComponent<Renderer>().material.color=color;
        Destroy(g.GetComponent<Collider>());
        return g.transform;
    }
    Transform Box(float x,float y,float z,float a,float b,float c,Color color)=>
        Shape(PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(a,b,c),color);
    Transform Player(float x,float z) {
        var p=Shape(PrimitiveType.Capsule,new Vector3(x,.9f,z),new Vector3(.6f,.85f,.6f),Color.white);
        Shape(PrimitiveType.Sphere,p.position+Vector3.up*.85f,Vector3.one*.44f,new Color(.54f,.31f,.18f)).SetParent(p);
        return p;
    }
    void Start() {
        PlaceholderSound.Fill(this);
        chants=new[]{Resources.Load<AudioClip>("Chants/Hawks"),Resources.Load<AudioClip>("Chants/Foxes")};
        Input.simulateMouseWithTouches=true;
        fx=Channel(); fans=Channel(); voice=Channel(); music=Channel(); cheers=Channel();
        fans.loop=true; fans.clip=crowd;
        cam=Camera.main; cam.fieldOfView=52;
        Box(0,-.13f,10,150,.2f,150,grass);
        Box(0,0,10,3,.03f,23,new Color(.8f,.65f,.43f));
        for(int i=0;i<120;i++){
            float a=i*PI/60;
            Box(54*Sin(a),.05f,10+54*Cos(a),2.86f,.1f,.13f,Color.white).Rotate(0,a*Rad2Deg,0);
            Box(62*Sin(a),2,10+62*Cos(a),3.3f,4,4,kit[i%2]).Rotate(0,a*Rad2Deg,0);
        }
        for(int i=0;i<3;i++){
            stumps[i]=Box((i-1)*.14f,.43f,-.55f,.06f,.86f,.06f,Color.white);
            Box((i-1)*.14f,.43f,20,.06f,.86f,.06f,Color.white);
        }
        foreach(float z in new[]{.5f,19f})Box(0,.025f,z,3,.01f,.06f,Color.white);
        striker=Player(-.55f,0); partner=Player(-1.3f,19); bowler=Player(.6f,26);
        for(int i=0;i<9;i++) men[i]=Player(0,0);
        bat=Box(0,.65f,0,.25f,1.25f,.12f,new Color(1,.77f,.41f));
        ball=Shape(PrimitiveType.Sphere,Vector3.zero,Vector3.one*.24f,Color.yellow);
        coin=Shape(PrimitiveType.Cylinder,Vector3.zero,new Vector3(1,.06f,1),Color.yellow);
        ResetGame();
#if UNITY_WEBGL && !UNITY_EDITOR
        Debug.Log("ATC_READY Quick Play default=" + settings.Overs);
#endif
    }
    void ResetGame(){
        foreach(var s in new[]{fx,fans,voice,music,cheers})s.Stop();
        last.Clear(); runs=id=caller=winner=0; running=targetLine=hold=0; fault=Fault.None; note=""; field=kind=0; aim=line=0; length=5; loft=false; error=0;
        m=new Match(user,overs); Setup(); field=0; Place(); View(); phase=Phase.Menu;mixer=false;
    }
    void Place(){
        for(int i=0;i<9;i++){
            float a=(i*40+field*19)*Deg2Rad;
            float radius=field==0? (i%2==0?23:34):(i%3==0?19:48);
            homes[i]=men[i].position=new Vector3(radius*Sin(a),.9f,10+radius*Cos(a));
        }
    }
    void Paint(Transform p,int team)=>p.GetComponent<Renderer>().material.color=kit[team];
    void Setup(){
        if(m.Chase && m.Second.Balls==0 && m.Second.Runs==0){
            aim=line=targetLine=0; field=kind=0; length=5; loft=false;
        }
        phase=Phase.Ready; t=0; released=bounced=edge=false; swing=-10;
        coin.gameObject.SetActive(false);
        striker.position=new Vector3(-.55f,.9f,0); partner.position=new Vector3(-1.3f,.9f,19);
        bowler.position=new Vector3(.6f,.9f,26);
        ball.position=bowler.position+Vector3.up;
        bat.position=new Vector3(-.16f,.75f,0); bat.rotation=Quaternion.Euler(-35,0,0);
        Paint(striker,m.Bat); Paint(partner,m.Bat); Paint(bowler,1-m.Bat);
        foreach(var p in men)Paint(p,1-m.Bat);
        foreach(var p in stumps)p.rotation=Quaternion.identity;
        if(batting)field=R.Range(0,2);
        Place(); View(); if(!batting)PreviewField();
    }
    void View(){
        cam.transform.position=new Vector3(0,3.3f,-6);
        cam.transform.LookAt(new Vector3(0,.8f,6));
    }
    void PreviewField(){
        cam.transform.position=new Vector3(0,130,9);
        cam.transform.LookAt(new Vector3(-25,0,10),Vector3.forward);
    }
    void Begin(){
        View();
        line=targetLine; runs=0; running=0;
        id=m.Next; note=""; phase=Phase.Runup; t=0; error=0;
        if(batting){
            line=R.Range(-.48f,.48f); kind=R.Range(0,3); length=R.Range(3f,8f);
            released=true; error=R.Range(-.15f,.15f);
        }
    }
    void ActionKey(){
        if(mixer||paused||background)return;
        if(phase==Phase.Ready)Begin();
        else if(phase==Phase.Runup&&!released){error=t-1;released=true;}
        else if(phase==Phase.Ball&&batting&&swing<0)swing=t;
    }
    void Release(){
        if(!released)error=.5f;
        landing=kind==2?.65f:length;
        line=Clamp(line+error*R.Range(1.3f,2.4f),-1.6f,1.6f);
        fault=error>.33f?Fault.NoBall:Abs(line)>.86f?Fault.Wide:Fault.None;
        travel=kind==1?1.4f:1.04f;
        height=.12f+landing*.116f;
        if(!batting)Cpu();
        if(fault!=Fault.None && m.Chase && m.Live.Runs+1>=m.Target){
            Resolve(OutKind.None);return;
        }
        phase=Phase.Ball;t=0;
    }
    void Cpu(){
        loft=R.value<m.LoftChance(landing<1,field==1);
        float best=-100;
        for(int i=0;i<8;i++){
            float a=R.Range(-95f,95f);
            float gap=90;
            foreach(var h in homes)gap=Min(gap,Vector3.Angle(h,Dir(a)));
            float rank=gap*(loft?.8f:1.2f)-Abs(a-line*90)*.13f+R.value*10;
            if(rank>best){best=rank;aim=a;}
        }
        swing=travel-.09f+R.Range(-.21f,.21f)+(kind==1?-.055f:0);
    }
    Vector3 Dir(float degrees)=>Quaternion.Euler(0,degrees,0)*Vector3.forward;
    void Contact(){
        float miss=Abs(swing+.09f-travel);
        if(fault==Fault.Wide || miss>.225f || Abs(line)>.73f){
            ball.position=new Vector3(line,height,-.55f);
            bool hit=Abs(line)<.27f && height<.95f;
            if(hit){foreach(var p in stumps)p.rotation=Quaternion.Euler(-68,0,0);Cue(fx,timber);}
            Resolve(hit?OutKind.Bowled:OutKind.None); return;
        }
        edge=miss>.15f || Abs(line)>.58f;
        float quality=Clamp01(1-miss*3-Abs(aim-line*95)*.002f-(loft&&landing<1?.24f:0));
        origin=ball.position=new Vector3(line,height,0);
        bat.position=origin+Vector3.up*.25f; bat.rotation=Quaternion.identity;
        Cue(fx,crack); if(quality>.81f)Cue(music,sting,.32f);
        velocity=Dir(edge?(line>=0?127:-127):aim+(swing+.09f-travel)*135);
        speed=edge?13:11+quality*18;
        vertical=edge?6:loft?5+quality*10:-2;
        groundTime=(vertical+Sqrt(vertical*vertical+19.62f*(height-.12f)))/9.81f;
        phase=Phase.Hit;t=0;
    }
    int runs;
    void Field(float dt){
        float air=Min(t,groundTime), roll=Min(Max(0,t-air),speed/6);
        float dist=speed*air+speed*roll-3*roll*roll;
        ball.position=origin+velocity*dist+Vector3.up*(vertical*air-4.905f*air*air);
        
        if(Vector3.Distance(new Vector3(ball.position.x,0,ball.position.z),Vector3.forward*10)>=54){
            Vector3 firstBounce=origin+velocity*speed*groundTime;
            firstBounce.y=0;
            bounced=Vector3.Distance(firstBounce,Vector3.forward*10)<54;
            Resolve(OutKind.None,true);return;
        }
        if(!bounced && t>=groundTime){bounced=true;Cue(fx,bounce);}
        foreach(var p in men){
            var at=ball.position; at.y=.9f;
            p.position=Vector3.MoveTowards(p.position,at,dt*7);
            if(Vector3.Distance(p.position,at)<.62f && ball.position.y<2){
                if(!bounced && fault==Fault.None && !m.Live.Free){ball.position=p.position+Vector3.up*.35f;Resolve(OutKind.Caught);return;}
                from=ball.position; phase=Phase.Return; t=0;
                return;
            }
        }
    }
    void Run(){
        float progress=Min(3,running/2.35f);
        runs=FloorToInt(progress);
        float z=PingPong(progress,1)*19;
        striker.position=new Vector3(-.65f,.9f,z);
        partner.position=new Vector3(-1.3f,.9f,19-z);
        bat.position=striker.position+Vector3.right*.42f;
        if((bounced || phase==Phase.Return) && m.Chase && m.Live.Runs+runs+(fault==Fault.None?0:1)>=m.Target)
            Resolve(OutKind.None);
    }
    float running;
    void Resolve(OutKind how,bool boundary=false){
        int hitting=m.Bat;
        var r=m.Finish(id,fault,how,runs,boundary,bounced);
        if(r==null)return;
        note=(edge?"Edge   ":"")+r+(r.Closed&&!m.Done?"    Innings break":"");
        if(r.Boundary==4)Cue(cheers,four,.7f);
        if(r.Boundary==6){
            Cue(cheers,six);
            Cue(cheers,chants[hitting]?chants[hitting]:chant,.55f);
        }
        if(r.Out!=OutKind.None)Cue(cheers,wicket);
        switch(Broadcast.For(r,m.Done)){
            case Call.Result:
                Say(resultCalls);
                if(m.First.Runs!=m.Second.Runs){Cue(cheers,victory,.6f);Cue(music,sting);}
                break;
            case Call.Wicket: Say(wicketCalls); break;
            case Call.Four: Say(fourCalls); break;
            case Call.Six: Say(sixCalls); break;
        }
        hold=r.Closed?1.85f:r.Out!=OutKind.None||r.Boundary!=0?1.35f:.85f;
        phase=Phase.Pause;t=0;
    }
    void Update(){
        if(background||paused)return;
        float dt=Min(.05f,Time.deltaTime);
        fx.volume=effects; voice.volume=speech; music.volume=tunes*(voice.isPlaying?.2f:1);
        cheers.volume=audience; fans.volume=audience*(phase==Phase.Hit?.65f:.28f);
        if(mixer)return;
        t+=dt;
        if(phase==Phase.Ready){
            float move=(Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.LeftArrow)?1:0);
            if(batting){
                aim=Clamp(aim+move*100*dt,-100,100);
                if(Input.GetKeyDown(KeyCode.L))loft=!loft;
            } else {
                targetLine=Clamp(targetLine+move*dt,-.65f,.65f);
                length=Clamp(length+dt*5*((Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.DownArrow)?1:0)),2,9);
                if(Input.GetKeyDown(KeyCode.D))kind=(kind+1)%3;
                if(Input.GetKeyDown(KeyCode.F)){field=1-field;Place();}
            }
        }
        if(Input.GetKeyDown(KeyCode.Space)){ActionKey();return;}
        if(phase==Phase.Flip){
            coin.position=new Vector3(0,2+Sin(PI*Min(1,t)),0);
            coin.rotation=Quaternion.Euler(90+1080*t,0,0);
            if(t>1){winner=R.Range(0,2);phase=Phase.Choice;t=0;coin.gameObject.SetActive(false);}
        }else if(phase==Phase.Choice && winner!=user && t>2)Choose(R.value>.5f);
        else if(phase==Phase.Runup){
            runs=0; running=0;
            bowler.position=new Vector3(.6f,.9f+.08f*Abs(Sin(t*18)),26-t*5);
            ball.position=bowler.position+new Vector3(-.6f,1,0);
            if(t>=1.4f)Release();
        }else if(phase==Phase.Ball){
            bowler.position=new Vector3(.6f,.9f,19-Min(2,t*4));
            float u=Min(1,t/travel), b=1-landing/19;
            float y=u<b?Lerp(1.9f,.12f,Pow(u/b,2)):Lerp(.12f,height,(u-b)/(1-b));
            ball.position=new Vector3(line*Min(1,u/b),y,19*(1-u));
            if(u>=b&&!bounced){bounced=true;Cue(fx,bounce);}
            if(swing>=0&&t>=swing){
                bat.position=new Vector3(Clamp(line,-.73f,.73f),height+.25f,0);
                bat.rotation=Quaternion.Euler(Clamp((t-swing-.09f)*600,-55,75),0,0);
            }
            if(u>=1){bounced=false;Contact();}
        }else if(phase==Phase.Hit || phase==Phase.Return){
            running+=dt;
            if(phase==Phase.Hit){
                runs=Min(3,FloorToInt(running/2.35f));
                // Sample the flight in short intervals so a slow frame cannot skip a catch.
                float end=t; t-=dt;
                while(t<end && phase==Phase.Hit){
                    float next=Min(end,t+.008f);
                    float step=next-t; t=next; Field(step);
                }
            }
            else {
                float u=Min(1,t*26/Max(1,from.magnitude));
                ball.position=Vector3.Lerp(from,Vector3.up*.6f,u)+Vector3.up*Sin(u*PI)*3;
                if(u>=1){runs=Min(3,FloorToInt(running/2.35f)); Resolve(OutKind.None);}
            }
            if(phase!=Phase.Pause)Run();
            cam.transform.position=ball.position*.68f+new Vector3(0,12,-14);
            cam.transform.LookAt(ball.position);
        }else if(phase==Phase.Pause && t>hold){
            if(m.Done)phase=Phase.End;
            else Setup();
        }
    }
    void Choose(bool batFirst){
        m=settings.AfterToss(winner,batFirst);note=names[winner]+(batFirst?" chose to bat":" chose to bowl");Setup();
    }
    GUIStyle title,copy,action;
    readonly Color navy=new Color(.025f,.085f,.17f,.94f);
    readonly Color lime=new Color(.78f,.97f,.30f);
    void Fill(Rect box,Color tint){
        GUI.color=tint; GUI.DrawTexture(box,Texture2D.whiteTexture); GUI.color=Color.white;
    }
    void Label(float x,float y,string text,bool large=false){
        GUI.Label(new Rect(x,y,760,large?38:28),text,large?title:copy);
    }
    bool Button(float x,float y,float width,string text,bool active=false){
        var rect=new Rect(x,y,width,48);
        Fill(rect,active?lime:new Color(.12f,.27f,.43f));
        var clicked=GUI.Button(rect,GUIContent.none,GUIStyle.none);
        action.normal.textColor=active?navy:Color.white;
        GUI.Label(rect,text,action);
        return clicked;
    }
    float Range(float y,string label,float value,float low,float high){
        Label(32,y,label);
        var rect=new Rect(32,y+26,280,36);
        int key=GUIUtility.GetControlID(FocusType.Passive,rect);
        var e=Event.current;
        if(e.type==EventType.MouseDown && rect.Contains(e.mousePosition)){
            GUIUtility.hotControl=key;
        }
        if(GUIUtility.hotControl==key && (e.type==EventType.MouseDown||e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){
            value=Lerp(low,high,InverseLerp(rect.x+10,rect.xMax-10,e.mousePosition.x));
            if(e.type==EventType.MouseUp)GUIUtility.hotControl=0;
            e.Use();
        }
        Fill(new Rect(42,y+42,260,5),Color.gray);
        Fill(new Rect(32+260*InverseLerp(low,high,value),y+31,20,26),lime);
        return value;
    }
    void OnGUI(){
        if(m==null)return;
        if(copy==null){
            copy=new GUIStyle(GUI.skin.label){fontSize=17};
            copy.normal.textColor=Color.white;
            title=new GUIStyle(copy){fontSize=23,fontStyle=FontStyle.Bold};
            action=new GUIStyle(copy){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
        }
        float scale=Min(Screen.width/930f,Screen.height/540f);
        GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
        float W=Screen.width/scale;
        Fill(new Rect(12,10,W-24,84),navy);
        Label(30,14,"AT THE CREASE     /     QUICK PLAY     /     "+overs+" OVERS",true);
        if((int)phase>=(int)Phase.Ready)
            Label(30,55,names[m.Bat]+"   "+m.Live.Score+"    #"+m.Live.Striker+"*  #"+m.Live.Partner+
                "    "+m.ChaseText+(m.Live.Free?"    FREE HIT":""));
        else Label(30,55,phase==Phase.Menu?"Two teams   /   One innings each":names[user]+"  vs  "+names[1-user]);
        Fill(new Rect(12,106,320,418),navy);
        if(paused || background){
            Label(32,126,"Match paused",true);
            if(Button(32,190,280,"Resume",true)&&!background)Resume();
            return;
        }
        if(Button(W-154,28,122,mixer?"Close":"Audio")){
            mixer=!mixer;return;
        }
        if(mixer){
            Label(32,122,"Audio",true);
            effects=Range(170,"On field",effects,0,1);
            audience=Range(244,"Crowd",audience,0,1);
            speech=Range(318,"Commentary",speech,0,1);
            tunes=Range(392,"Music",tunes,0,1);
            return;
        }
        if(phase==Phase.Menu){
            Label(32,126,"Match length",true);
            for(int i=0;i<3;i++){
                int n=i==0?2:i==1?5:10;
                if(Button(32+i*96,178,88,n+" ov",overs==n))settings.Select(user,n);
            }
            Label(32,260,"Choose your team",true);
            for(int i=0;i<2;i++){
                Fill(new Rect(32,318+i*62,8,48),kit[i]);
                if(Button(44,318+i*62,268,names[i])){
                    settings.Select(i,overs);NewToss();return;
                }
            }
        }else if(phase==Phase.Toss){
            Label(32,136,"Call the toss",true);
            for(int i=0;i<2;i++)if(Button(32,208+60*i,280,i==0?"Heads":"Tails")){
                caller=i;phase=Phase.Flip;t=0;coin.gameObject.SetActive(true);
                Cue(fx,toss);Say(tossCalls);return;
            }
        }else if(phase==Phase.Flip)Label(32,136,"Coin in the air",true);
        else if(phase==Phase.Choice){
            Label(32,126,(winner==user?caller:1-caller)==0?"Heads":"Tails",true);
            Label(32,178,names[winner]+" won the toss");
            if(winner==user){
                if(Button(32,236,280,"Bat first"))Choose(true);
                else if(Button(32,296,280,"Bowl first"))Choose(false);
            }else Label(32,226,"CPU choosing...");
        }else if(phase==Phase.End){
            Label(32,122,"Scorecard",true);
            Label(32,183,names[m.Opening]+"   "+m.First.Score);
            Label(32,224,names[1-m.Opening]+"   "+m.Second.Score);
            GUI.Label(new Rect(32,274,280,72),m.Verdict(names),new GUIStyle(copy){wordWrap=true,fontStyle=FontStyle.Bold});
            if(Button(32,364,280,"Rematch   /   "+overs+" overs",true))NewToss();
            else if(Button(32,426,280,"Back to Quick Play"))ResetGame();
        }else{
            Label(32,118,batting?"You bat":"You bowl",true);
            Label(32,160,note);
            if(phase==Phase.Ready){
                if(batting){
                    aim=Range(202,"Aim   "+Round(aim)+" degrees   [Left / Right]",aim,-100,100);
                    if(Button(32,285,280,loft?"Lofted   [L]":"Grounded   [L]"))loft=!loft;
                    Label(32,352,field==0?"Attacking field":"Deep field");
                }else{
                    targetLine=Range(194,"Line   "+targetLine.ToString("F2")+"   [Left / Right]",targetLine,-.65f,.65f);
                    if(kind!=2)length=Range(260,"Length   "+length.ToString("F1")+" m   [Up / Down]",length,2,9);
                    else Label(32,276,"Yorker   0.65 m");
                    if(Button(32,332,280,(kind==0?"Pace":kind==1?"Slower":"Yorker")+"   [D]"))kind=(kind+1)%3;
                    if(Button(32,390,280,field==0?"Attacking field   [F]":"Deep field   [F]")){field=1-field;Place();}
                }
                if(Button(32,452,280,"Start   [Space]",true))ActionKey();
            }else if((phase==Phase.Runup&&!batting)||(phase==Phase.Ball&&batting)){
                bool locked=batting?swing>=0:released;
                float u=batting?(locked?swing:t)/(travel-.09f):(locked?error+1:t);
                Label(32,234,"Time it in green");
                Fill(new Rect(32,288,280,18),Color.gray);
                Fill(new Rect(216,288,32,18),lime);
                Fill(new Rect(29+200*Clamp(u,0,1.4f),281,6,32),Color.white);
                if(Button(32,412,280,locked?"Locked":batting?"Swing   [Space]":"Release   [Space]",!locked))ActionKey();
            }else if(phase==Phase.Hit||phase==Phase.Return)Label(32,228,"Completed runs   "+runs);
            else if(phase!=Phase.Pause)Label(32,230,batting?"Watch the release":"CPU batting");
        }
    }
    void NewToss(){
        ResetGame(); phase=Phase.Toss;
        if(crowd)fans.Play();
    }
}

