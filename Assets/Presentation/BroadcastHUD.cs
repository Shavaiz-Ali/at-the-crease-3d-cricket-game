using UnityEngine;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    static readonly Color Glass=new Color(.0392f,.0588f,.1137f,.91f),
        Ice=Hex(0xb1c0d8),Mint=Hex(0x00e5ff),PanelSurface=Hex(0x192236),
        Gold=Hex(0xf3bf26),Red=Hex(0xff6268),Line=new Color(.66f,.8f,1,.23f);
    Font displayFace,bodyFace;
    static string Code(int team)=>team==0?"HUN":"DEL";
    void Fill(Rect r,Color tint)=>Panel(r,tint,0);
    void Dim(float w,float h)=>Fill(new Rect(0,0,w,h),new Color(.018f,.031f,.08f,.74f));
    void Card(float x,float y,float width,float height){
        Panel(new Rect(x,y+5,width,height),new Color(0,0,0,.32f),13);
        Panel(new Rect(x,y,width,height),Line,12);
        Panel(new Rect(x+1,y+1,width-2,height-2),Glass,11);
        Fill(new Rect(x+20,y,width*.23f,2),Mint);
    }
    bool Pill(Rect r,string label,bool selected){
        Panel(r,selected?Mint:Line,7);
        Panel(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),selected?Hex(0x00363d):PanelSurface,6);
        Type(r,label,14,selected?Mint:Ice,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    GUIStyle caption;
    void Panel(Rect r,Color tint,float radius=9){
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,tint,0,radius);
    }
    void Type(Rect r,string value,int px,Color tint,bool bold=false){
        if(caption==null){
            displayFace=Resources.Load<Font>("Rajdhani-Bold");
            bodyFace=Resources.Load<Font>("Inter-SemiBold");
            caption=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,clipping=TextClipping.Clip,wordWrap=false,padding=new RectOffset()};
        }
        caption.richText=true;
        caption.font=bold?displayFace:bodyFace;
        caption.fontStyle=FontStyle.Normal;
        caption.fontSize=px;caption.normal.textColor=tint;GUI.Label(r,value,caption);
    }
    bool Chip(Rect r,string text,bool active=false){
        Panel(r,active?lime:Glass,7);
        Type(r,text,16,active?navy:Color.white,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void Radar(float w){
        float x=w-83,y=81;
        Panel(new Rect(x-69,y-69,138,164),Glass);
        Type(new Rect(x-65,y+65,130,26),"FIELD RADAR",13,Ice,true);
        GUI.DrawTexture(new Rect(x-65,y-65,130,130),radarDisc);
        Fill(new Rect(x-2,y-12,4,24),new Color(.91f,.73f,.49f));
        void Marker(Vector3 p,float size,Color color){
            Panel(new Rect(x-p.x*1.1f-size*.5f,y+(p.z-10)*1.1f-size*.5f,size,size),color,size*.5f);
        }
        foreach(var p in men)Marker(p.position,6,Mint);
        Marker(keeper.position,6,Ice);Marker(bowler.position,6,Ice);
        Marker(striker.position,6,lime);Marker(partner.position,6,lime);
        if(phase!=Phase.Ready)Marker(ball.position,7,Gold);
    }
    static readonly string[][] Squads={
        new[]{"","K. Mir","S. Abbas","R. Baig","H. Amin","Z. Shah","M. Wali","F. Karim","A. Khan","T. Ali","A. Noor","U. Haq"},
        new[]{"","J. Stone","D. Rhodes","R. Cole","A. Silva","K. Jones","M. Bell","T. Singh","J. Park","P. Roy","A. Hart","S. Wood"}
    };
    string Figure(Innings side,int team,int n)=>Squads[team][n]+"  "+side.BatRuns[n]+" ("+side.Faced[n]+")";
    void OpenCard(){
        cardSide=m.Chase?1:0;scoreOpen=true;
#if UNITY_WEBGL && !UNITY_EDITOR
        Debug.Log("ATC_SCORECARD "+(m.Done?"final":"live"));
#endif
    }
    void Scorecard(float w,float h){
        Dim(w,h);
        float x=w/2-412,y=h/2-220;
        Card(x,y,824,440);
        if(Pill(new Rect(x+19,y+18,211,42),Code(m.Opening)+"    "+m.First.Score,cardSide==0))cardSide=0;
        if(m.Chase&&Pill(new Rect(x+239,y+18,211,42),Code(1-m.Opening)+"    "+m.Second.Score,cardSide==1))cardSide=1;
        if(Chip(new Rect(x+669,y+18,136,42),"BACK",true)){scoreOpen=false;return;}
        var s=cardSide==0?m.First:m.Second;
        int team=cardSide==0?m.Opening:1-m.Opening;
        Row(0,"BATTER","STATUS","R","B","SR",Mint);
        for(int i=1;i<=11;i++){
            bool played=i<=Min(11,s.Wickets+2);
            bool dismissed=s.Dismissal[i]!=OutKind.None;
            string status=dismissed?s.Dismissal[i].ToString():played?"Not out":"-";
            Row(i,Squads[team][i],status,played?s.BatRuns[i].ToString():"-",played?s.Faced[i].ToString():"-",
                s.Faced[i]==0?"-":(100f*s.BatRuns[i]/s.Faced[i]).ToString("0.0"),s.BatRuns[i]>=50?Gold:played?Color.white:Ice);
        }
        void Row(int n,string player,string status,string runs,string balls,string sr,Color c){
            float top=y+77+n*26;
            if(n%2==0)Panel(new Rect(x+19,top,438,26),PanelSurface,3);
            Type(new Rect(x+20,top,121,26),player,13,c);
            Type(new Rect(x+141,top,116,26),status,13,c);
            Type(new Rect(x+257,top,56,26),runs,13,c);
            Type(new Rect(x+313,top,50,26),balls,13,c);
            Type(new Rect(x+363,top,90,26),sr,13,c);
        }
        float a=x+480;
        Panel(new Rect(a,y+77,324,113),PanelSurface);
        Type(new Rect(a,y+86,324,23),"TOP SCORER",12,Mint,true);
        Type(new Rect(a,y+109,324,39),Figure(s,team,s.Leader),25,Color.white,true);
        Type(new Rect(a,y+149,324,28),$"4s   {s.Fours}       6s   {s.Sixes}       Extras   {s.Extras}",14,Ice);
        Type(new Rect(a,y+203,324,32),"RUNS PER OVER",14,Mint,true);
        int max=6;
        foreach(int r in s.ByOver)max=Max(max,r);
        float step=320f/overs;
        for(int i=0;i<overs;i++){
            float centre=a+(i+.5f)*step;
            Type(new Rect(centre-16,y+360,32,25),(i+1).ToString(),12,Ice);
            if(i>=s.ByOver.Count)continue;
            int total=s.ByOver[i];
            float size=Max(1,95f*total/max),width=Min(42,step-9);
            Panel(new Rect(centre-width/2,y+357-size,width,size),total>=10?lime:Mint,3);
            Type(new Rect(centre-16,y+335-size,32,22),total.ToString(),13,Color.white,true);
        }
        Fill(new Rect(x+19,y+397,785,1),Line);
        Type(new Rect(x,y+399,824,38),names[team].ToUpperInvariant()+"     /     RUN RATE  "+s.Rate.ToString("0.00")+"     /     "+overs+" OVERS",15,Ice,true);
    }
    void ResultCard(float w,float h){
        Dim(w,h);
        float x=w/2-384,y=h/2-204;
        Card(x,y,768,408);
        bool tie=m.First.Runs==m.Second.Runs;
        bool won=(m.First.Runs>m.Second.Runs)==(m.Opening==user);
        Type(new Rect(x,y+12,768,25),"RIVERBANK OVAL     /     "+overs+" OVERS",13,Ice,true);
        Type(new Rect(x,y+36,768,64),tie?"MATCH TIED":won?"VICTORY":"DEFEAT",49,tie?Mint:won?lime:Gold,true);
        Type(new Rect(x,y+98,768,32),m.Verdict(names),20,Color.white,true);
        for(int i=0;i<2;i++){
            int team=i==0?m.Opening:1-m.Opening;
            var side=i==0?m.First:m.Second;
            float a=x+24+i*368;
            Panel(new Rect(a,y+147,352,166),PanelSurface);
            Fill(new Rect(a+15,y+161,4,32),kit[team]);
            Type(new Rect(a,y+157,352,35),names[team].ToUpperInvariant(),20,Ice,true);
            Type(new Rect(a,y+192,352,50),side.Score,35,Color.white,true);
            Type(new Rect(a,y+248,352,22),"TOP SCORER",12,Mint,true);
            Type(new Rect(a,y+271,352,27),Figure(side,team,side.Leader),17,Color.white,true);
        }
        if(Chip(new Rect(x+24,y+339,231,48),"REMATCH    /    "+overs+" OV",true))NewToss();
        else if(Chip(new Rect(x+268,y+339,231,48),"FULL SCORECARD"))OpenCard();
        else if(Chip(new Rect(x+512,y+339,232,48),"BACK TO QUICK PLAY"))ResetGame();
    }
    void ScoreBug(float y){
        var live=m.Live;
        Card(18,y,410,108);
        Type(new Rect(26,y+6,53,35),Code(m.Bat),19,Mint,true);
        Type(new Rect(79,y+6,63,35),"v  "+Code(1-m.Bat),13,Ice);
        Type(new Rect(142,y+4,82,37),live.Runs+"/"+live.Wickets,27,Color.white,true);
        Type(new Rect(224,y+6,100,35),$"OV  {live.Balls/6}.{live.Balls%6}/{overs}",15,Mint,true);
        Type(new Rect(324,y+6,96,35),"CRR  "+live.Rate.ToString("0.00"),14,Ice,true);
        Fill(new Rect(31,y+41,384,1),Line);
        Type(new Rect(25,y+42,196,31),Figure(live,m.Bat,live.Striker)+" *",14,Color.white);
        Type(new Rect(221,y+42,194,31),Figure(live,m.Bat,live.Partner),14,Ice);
        Type(new Rect(27,y+73,103,26),"THIS OVER",13,Ice,true);
        for(int i=0;i<6;i++){
            string s=live.Tracker[i];
            var r=new Rect(133+32*i,y+73,25,25);
            bool big=s=="4"||s=="6";
            Panel(r,s=="W"?Red:s=="6"?lime:s=="4"?Mint:PanelSurface,13);
            Type(r,s??"",14,big||s=="W"?navy:Color.white,true);
        }
        Type(new Rect(321,y+73,96,26),live.Free?"FREE HIT":m.Left+" left",14,live.Free?Gold:Ice,true);
        if(m.Chase){
            Panel(new Rect(18,y-35,274,31),Glass);
            Type(new Rect(18,y-35,274,31),m.ChaseText,14,lime,true);
        }
    }
    void Meter(float x,float y){
        float ideal=batting?travel-BattingController.Lead:1;
        bool locked=batting?swing>=0:released;
        float elapsed=locked?(batting?swing:error+1):t;
        float cursor=BattingController.Meter(elapsed,ideal);
        float delta=elapsed-ideal;
        string grade=Abs(delta)<=BattingController.Perfect?"PERFECT":Abs(delta)<=BattingController.Good?"GOOD":delta<0?"EARLY":"LATE";
        Card(x,y-21,288,81);
        if(batting){
            Type(new Rect(x+4,y-16,162,33),locked?grade:"SHOT TIMING",19,Mint,true);
            Type(new Rect(x+4,y+14,162,30),locked?(loft?"LOFT":"GROUND"):"Aim for green",13,Ice);
            GUI.DrawTexture(new Rect(x+167,y-12,108,54),shotGauge[kind==1?1:0]);
            float a=PI*cursor;
            Panel(new Rect(x+216-47*Cos(a),y+37-47*Sin(a),10,10),Color.white,5);
        }else{
            Type(new Rect(x,y-16,226,35),locked?grade:"RELEASE IN GREEN",19,Mint,true);
            Type(new Rect(x,y+16,226,29),kind==0?"PACE":kind==1?"SLOWER BALL":"YORKER",14,Ice,true);
            float bottom=y+42;
            void Zone(float radius,Color tint){
                Fill(new Rect(x+245,bottom-160*(.75f+radius),15,320*radius),tint);
            }
            Panel(new Rect(x+233,bottom-172,39,182),Glass);
            Panel(new Rect(x+245,bottom-160,15,160),Red,5);
            Zone(.75f*BattingController.Good,Gold);
            Zone(.75f*BattingController.Perfect,lime);
            Fill(new Rect(x+237,bottom-160*cursor-2,31,4),Color.white);
        }
    }
    void DrawBroadcast(float w,float h){
        float x=w-308,y=h-98;
        Radar(w);ScoreBug(h-126);
        if(Chip(new Rect(18,18,84,35),"II   PAUSE")){Suspend();return;}
        if(Chip(new Rect(109,18,105,35),"SCORECARD")){OpenCard();return;}
        if(Chip(new Rect(221,18,68,35),"Audio")){mixer=true;return;}
        Panel(new Rect(18,59,196,28),Glass);
        Type(new Rect(18,59,196,28),"LIVE   /   "+(m.Chase?"2ND":"1ST")+"   /   "+(batting?"BATTING":"BOWLING"),14,Mint,true);
        if(phase==Phase.Ready&&Chip(new Rect(296,18,88,35),overview?"Pitch":"Field"))overview=!overview;
        if(phase==Phase.Pause||phase==Phase.Ready&&note.Length>0){
            Panel(new Rect(w*.5f-185,67,370,39),Glass);
            Type(new Rect(w*.5f-185,67,370,39),note,16,Color.white,true);
        }
        if(phase==Phase.Hit||phase==Phase.Return){
            Panel(new Rect(x,y+30,288,48),Glass);
            Type(new Rect(x,y+30,288,48),stroke+"    /    "+runs+" completed",15,Color.white,true);return;
        }
        if(phase==Phase.Pause)return;
        bool ready=phase==Phase.Ready;
        bool timing=batting?phase==Phase.Ball:phase==Phase.Runup;
        if(timing)Meter(x,y-38);
        if(ready&&batting){
            Panel(new Rect(x,y-63,288,38),Glass);
            Type(new Rect(x,y-63,288,38),"SPACE  Ground     SHIFT + SPACE  Loft",14,Mint,true);
            if(Chip(new Rect(x,y-19,53,40),"<"))aim=BattingController.Turn(aim,15);
            if(Chip(new Rect(x+235,y-19,53,40),">"))aim=BattingController.Turn(aim,-15);
            if(Chip(new Rect(x+59,y-19,170,40),"A / D     "+Round(-aim)+"\u00b0"))aim=0;
        }else if(ready){
            Panel(new Rect(x,y-71,288,48),Glass);
            for(int i=0;i<3;i++)
                if(Pill(new Rect(x+98*i,y-114,92,38),i==0?"PACE":i==1?"SLOWER":"YORKER",kind==i))kind=i;
            Type(new Rect(x,y-67,139,39),"ARROWS / LINE",14,Color.white,true);
            if(Chip(new Rect(x+146,y-67,142,39),field==0?"Attack   F":"Deep   F")){field=1-field;Place();}
            if(Chip(new Rect(x,y-21,54,42),"<"))targetLine=Min(.65f,targetLine+.15f);
            if(Chip(new Rect(x+234,y-21,54,42),">"))targetLine=Max(-.65f,targetLine-.15f);
            if(Chip(new Rect(x+60,y-21,168,42),kind==2?"Yorker   0.65 m":"Length   "+length.ToString("0.0")+" m")&&kind!=2)
                length=length>=9?2:Min(9,length+1);
        }
        if(ready){
            if(Chip(new Rect(x,y+29,288,49),"PLAY BALL     SPACE",true))ActionKey();
        }else if(timing){
            if(batting){
                if(Chip(new Rect(x,y+29,139,49),"Ground",true)&&swing<0){loft=false;ActionKey();}
                if(Chip(new Rect(x+146,y+29,142,49),"Loft",true)&&swing<0){loft=true;ActionKey();}
            }else if(Chip(new Rect(x,y+29,288,49),released?"Released":"Release",!released))ActionKey();
        }
    }
}
