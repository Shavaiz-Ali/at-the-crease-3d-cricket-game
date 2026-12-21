using UnityEngine;
using static UnityEngine.Mathf;

public partial class QuickPlay {
    static readonly Color Glass=new Color(.028f,.076f,.146f,.86f),
        Ice=new Color(.67f,.82f,.91f),Mint=new Color(.22f,.96f,.76f),
        Gold=new Color(1,.76f,.24f),Red=new Color(.97f,.3f,.28f);
    GUIStyle caption;
    Texture2D radarDisc;
    Transform ring,arrow;
    void BuildRing(){
        ring=Node("Shot compass");ring.position=V(0,.054f,0);
        var points=new Vector3[144];var triangles=new int[216];
        for(int i=0;i<36;i++){
            int n=i*4,k=i*6;
            var a=Dir(i*10);var b=Dir(i*10+8);
            float inner=i%9==0?1.21f:1.34f;
            points[n]=a*inner;points[n+1]=a*1.4f;points[n+2]=b*inner;points[n+3]=b*1.4f;
            triangles[k]=n;triangles[k+1]=n+1;triangles[k+2]=n+2;
            triangles[k+3]=n+2;triangles[k+4]=n+1;triangles[k+5]=n+3;
        }
        var mesh=new Mesh{vertices=points,triangles=triangles};mesh.RecalculateNormals();
        ring.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        ring.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Ink(Color.white,true);
        arrow=Node("Shot bearing",ring);
        Block(arrow,V(0,.021f,1.64f),V(.135f,.025f,1.28f),Mint,true);
        foreach(float s in new[]{-1f,1f})
            Block(arrow,V(s*.19f,.021f,2.01f),V(.144f,.028f,.73f),Mint,true).localRotation=Quaternion.Euler(0,-s*34,0);
        radarDisc=new Texture2D(160,160,TextureFormat.RGBA32,false);
        for(int y=0;y<160;y++)for(int x=0;x<160;x++){
            float radius=Vector2.Distance(new Vector2(x,y),new Vector2(79.5f,79.5f));
            Color c=radius>79?Color.clear:radius>77||Abs(radius-39)<.65f?new Color(.75f,.93f,1,.55f):Glass;
            radarDisc.SetPixel(x,y,c);
        }
        radarDisc.Apply(false,true);
    }
    void ShowRing(){
        ring.gameObject.SetActive(batting&&(phase==Phase.Ready||phase==Phase.Runup||phase==Phase.Ball&&swing<0));
        arrow.localRotation=Quaternion.Euler(0,aim,0);
    }
    void Panel(Rect r,Color tint,float radius=9){
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,tint,0,radius);
    }
    void Type(Rect r,string value,int px,Color tint,bool bold=false){
        if(caption==null)caption=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,clipping=TextClipping.Clip,wordWrap=false,padding=new RectOffset()};
        caption.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        caption.fontSize=px;caption.normal.textColor=tint;GUI.Label(r,value,caption);
    }
    bool Chip(Rect r,string text,bool active=false){
        Panel(r,active?Mint:Glass,8);
        Type(r,text,14,active?navy:Color.white,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void Radar(float w){
        float x=w-83,y=81;
        GUI.DrawTexture(new Rect(x-65,y-65,130,130),radarDisc);
        Fill(new Rect(x-2,y-12,4,24),new Color(.91f,.73f,.49f));
        void Marker(Vector3 p,float size,Color color){
            Panel(new Rect(x-p.x*1.1f-size*.5f,y+(p.z-10)*1.1f-size*.5f,size,size),color,size*.5f);
        }
        foreach(var p in men)Marker(p.position,6,Ice);
        Marker(keeper.position,6,Ice);Marker(bowler.position,6,Ice);
        Marker(striker.position,6,Mint);Marker(partner.position,6,Mint);
        if(phase!=Phase.Ready)Marker(ball.position,7,Gold);
    }
    static readonly string[][] Squads={
        new[]{"","K. Mir","S. Abbas","R. Baig","H. Amin","Z. Shah","M. Wali","F. Karim","A. Khan","T. Ali","A. Noor","U. Haq"},
        new[]{"","J. Stone","D. Rhodes","R. Cole","A. Silva","K. Jones","M. Bell","T. Singh","J. Park","P. Roy","A. Hart","S. Wood"}
    };
    string Figure(Innings side,int team,int n)=>Squads[team][n]+"  "+side.BatRuns[n]+" ("+side.Faced[n]+")";
    bool PauseCard(float w,float h){
        Fill(new Rect(0,0,w,h),new Color(0,.035f,.085f,.34f));
        if((int)phase>=(int)Phase.Ready&&phase!=Phase.End)ScoreBug(h-98);
        float x=w*.5f-162,y=h*.5f-108;
        Panel(new Rect(x,y,324,171),navy,15);
        Type(new Rect(x,y+12,324,28),"RIVERBANK OVAL     /     "+overs+" OVERS",13,Mint,true);
        Type(new Rect(x,y+40,324,48),"Match paused",26,Color.white,true);
        return Chip(new Rect(x+24,y+101,276,48),"Resume match",true);
    }
    int ResultCard(float w,float h){
        Fill(new Rect(0,0,w,h),new Color(0,.035f,.085f,.5f));
        float x=w*.5f-384,y=h*.5f-204;
        Panel(new Rect(x,y,768,408),navy,18);
        Type(new Rect(x,y+13,768,26),"FULL TIME     /     RIVERBANK OVAL     /     "+overs+" OVERS",13,Mint,true);
        Type(new Rect(x,y+39,768,48),m.Verdict(names),28,Color.white,true);
        for(int i=0;i<2;i++){
            int team=i==0?m.Opening:1-m.Opening;
            var side=i==0?m.First:m.Second;
            float a=x+24+i*368;
            Panel(new Rect(a,y+104,352,214),new Color(.08f,.16f,.26f),12);
            Panel(new Rect(a+12,y+116,328,34),kit[team],7);
            Type(new Rect(a,y+116,352,34),names[team],18,Color.white,true);
            Type(new Rect(a,y+154,352,53),side.Score,33,Color.white,true);
            Type(new Rect(a,y+209,352,28),"RR  "+side.Rate.ToString("0.00")+"     4s  "+side.Fours+"     6s  "+side.Sixes+"     Extras  "+side.Extras,14,Ice);
            Fill(new Rect(a+24,y+246,304,1),new Color(1,1,1,.18f));
            Type(new Rect(a,y+253,352,22),"TOP SCORER",11,Mint,true);
            Type(new Rect(a,y+274,352,31),Figure(side,team,side.Leader),18,Color.white,true);
        }
        if(Chip(new Rect(x+24,y+339,352,48),"Rematch     /     "+overs+" overs",true))return 1;
        if(Chip(new Rect(x+392,y+339,352,48),"Back to Quick Play"))return 2;
        return 0;
    }
    void ScoreBug(float y){
        var live=m.Live;
        Panel(new Rect(20,y,528,78),Glass,12);
        Fill(new Rect(32,y+1,495,1),new Color(.8f,.95f,1,.36f));
        Panel(new Rect(26,y+6,88,38),kit[m.Bat],7);
        Type(new Rect(26,y+6,88,38),m.Bat==0?"HUN":"DEL",20,Color.white,true);
        Type(new Rect(115,y,95,46),live.Runs+" / "+live.Wickets,23,Color.white,true);
        Type(new Rect(208,y,100,46),$"{live.Balls/6}.{live.Balls%6}  /  {overs} OV",14,Ice,true);
        Type(new Rect(309,y,83,46),"RR "+live.Rate.ToString("0.00"),14,Color.white);
        for(int i=0;i<6;i++){
            string s=live.Tracker[i];
            var r=new Rect(393+24*i,y+13,20,21);
            Panel(r,s=="W"?Red:s=="6"||s=="4"?Mint:new Color(1,1,1,.13f),10);
            Type(r,s??"",13,s=="6"||s=="4"?navy:Color.white,true);
        }
        Fill(new Rect(32,y+47,502,1),new Color(1,1,1,.15f));
        Type(new Rect(26,y+48,138,27),Figure(live,m.Bat,live.Striker)+"*",13,Mint,true);
        Type(new Rect(164,y+48,133,27),Figure(live,m.Bat,live.Partner),13,Ice);
        Type(new Rect(297,y+48,245,27),m.ChaseText,13,Color.white,true);
        if(live.Free)Type(new Rect(30,y-34,110,30),"FREE HIT",15,Gold,true);
    }
    void Meter(float x,float y){
        float ideal=batting?travel-BattingController.Lead:1;
        bool locked=batting?swing>=0:released;
        float elapsed=locked?(batting?swing:error+1):t;
        float cursor=BattingController.Meter(elapsed,ideal);
        Panel(new Rect(x,y,288,59),Glass);
        Type(new Rect(x+10,y+2,268,25),locked?(Abs(elapsed-ideal)<=BattingController.Perfect?"PERFECT":Abs(elapsed-ideal)<=BattingController.Good?"GOOD":elapsed<ideal?"EARLY":"LATE"):
            batting?"Space Ground   Shift+Space Loft":"SPACE    Release in green",13,Color.white,true);
        void Band(float width,Color c){
            Fill(new Rect(x+12+(0.75f-width)*264,y+33,width*528,10),c);
        }
        Panel(new Rect(x+12,y+33,264,10),Red,4);
        Band(.75f*BattingController.Good/ideal,Gold);
        Band(.75f*BattingController.Perfect/ideal,Mint);
        Fill(new Rect(x+10+cursor*264,y+28,4,21),Color.white);
    }
    void DrawBroadcast(float w,float h){
        float x=w-308,y=h-98;
        Radar(w);ScoreBug(y);
        Panel(new Rect(20,18,185,35),Glass);
        Type(new Rect(20,18,185,35),(batting?"BATTING":"BOWLING")+"   /   "+(m.Chase?"2ND INN":"1ST INN"),14,Mint,true);
        if(Chip(new Rect(212,18,76,35),"Audio")){mixer=true;return;}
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
            if(Chip(new Rect(x,y-19,53,40),"<"))aim=BattingController.Turn(aim,15);
            if(Chip(new Rect(x+235,y-19,53,40),">"))aim=BattingController.Turn(aim,-15);
            if(Chip(new Rect(x+59,y-19,170,40),"A / D     "+Round(-aim)+"°"))aim=0;
        }else if(ready){
            if(Chip(new Rect(x,y-67,139,39),kind==0?"Pace   D":kind==1?"Slower   D":"Yorker   D"))kind=(kind+1)%3;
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
