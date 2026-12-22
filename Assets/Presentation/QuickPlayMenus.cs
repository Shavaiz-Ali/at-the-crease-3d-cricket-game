using UnityEngine;
using static UnityEngine.Mathf;

// Stitch's 16:9 layouts use a common centre line and screen-anchored live panels.
public partial class QuickPlay {
    int cameraMode,cardSide;
    bool scoreOpen,helpOpen;
    void ResetOverlay(){scoreOpen=helpOpen=false;cardSide=0;}
    void Interface(float w,float h){
        if(background){Dim(w,h);Type(new Rect(0,h/2-24,w,48),"MATCH PAUSED",30,Color.white,true);return;}
        if(mixer){Settings(w,h);return;}
        if(scoreOpen){Scorecard(w,h);return;}
        if(paused){PauseMenu(w,h);return;}
        if(phase==Phase.End){ResultCard(w,h);return;}
        if((int)phase>=(int)Phase.Ready){DrawBroadcast(w,h);return;}
        bool setup=phase==Phase.Menu;
        if(phase!=Phase.Flip)Dim(w,h);
        float cx=w/2,y=h/2;
        if(setup)Type(new Rect(22,19,150,36),"AT THE CREASE",21,Mint,true);
        else if(Chip(new Rect(22,19,138,36),"<  QUICK PLAY")){
            ResetGame();return;
        }
        Type(new Rect(cx-170,15,340,44),setup?"QUICK PLAY  <color=#00E5FF>SETUP</color>":"PRE-MATCH  <color=#00E5FF>COIN TOSS</color>",25,Color.white,true);
        if(Chip(new Rect(w-134,19,112,36),"SETTINGS")){mixer=true;return;}
        if(setup){
            float x=cx-399;
            Card(x,y-142,474,284);
            Type(new Rect(x+16,y-129,442,32),"SELECT YOUR TEAM",19,Color.white,true);
            for(int i=0;i<2;i++){
                float a=x+17+i*226;
                bool picked=user==i;
                var r=new Rect(a,y-88,214,94);
                Panel(r,picked?Mint:Line,9);
                Panel(new Rect(a+1,y-87,212,92),picked?Hex(0x00363d):PanelSurface,8);
                Panel(new Rect(a+13,y-67,52,52),kit[i],26);
                Type(new Rect(a+13,y-67,52,52),Code(i),20,Color.white,true);
                Type(new Rect(a+68,y-74,140,36),names[i].ToUpperInvariant(),18,Color.white,true);
                Type(new Rect(a+68,y-39,140,21),picked?"YOUR XI":"CPU",12,picked?Mint:Ice,true);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))settings.Select(i,overs);
            }
            Type(new Rect(x,y+19,474,29),"OVERS PER SIDE",13,Ice,true);
            for(int i=0;i<3;i++){
                int n=i==0?2:i==1?5:10;
                if(Pill(new Rect(x+17+i*149,y+59,142,53),n+" OVERS",overs==n))settings.Select(user,n);
            }
            x=cx+91;
            Card(x,y-142,308,284);
            Type(new Rect(x,y-125,308,26),"MATCH VENUE",13,Mint,true);
            Type(new Rect(x,y-91,308,44),"RIVERBANK OVAL",30,Color.white,true);
            Type(new Rect(x,y-47,308,28),"DAY MATCH    /    CLAY PITCH",13,Ice,true);
            Fill(new Rect(x+22,y-4,264,1),Line);
            Type(new Rect(x,y+7,308,40),Code(user)+"  v  "+Code(1-user)+"    /    "+overs+" OVERS",18,Color.white,true);
            if(Chip(new Rect(x+18,y+59,272,53),"CONTINUE TO TOSS   >",true))NewToss();
        }else if(phase==Phase.Flip){
            Type(new Rect(0,h-95,w,53),"YOU CALLED  "+(caller==0?"HEADS":"TAILS"),25,Gold,true);
        }else{
            float x=cx-352;
            Card(x,y-126,302,252);
            Type(new Rect(x,y-109,302,36),"PITCH REPORT",21,Color.white,true);
            // Top-down pitch and crease marks.
            Panel(new Rect(x+22,y-55,70,147),Hex(0x226040),6);
            Fill(new Rect(x+45,y-39,24,114),Hex(0xc29b65));
            for(int i=0;i<2;i++)Fill(new Rect(x+38,y-30+i*94,38,2),Color.white);
            Type(new Rect(x+90,y-55,209,30),"RIVERBANK OVAL",18,Mint,true);
            Type(new Rect(x+90,y-20,209,30),"Worn clay  /  Day",14,Ice);
            Type(new Rect(x+90,y+22,209,30),overs+" OVERS PER SIDE",14,Color.white,true);
            Type(new Rect(x+90,y+59,209,30),Code(user)+"   VS   "+Code(1-user),18,lime,true);
            x=cx-34;
            Card(x,y-126,386,252);
            bool calling=phase==Phase.Toss;
            string face=(winner==user?caller:1-caller)==0?"HEADS":"TAILS";
            Type(new Rect(x,y-105,386,38),calling?"CALL THE TOSS":face,26,calling?Color.white:Gold,true);
            Type(new Rect(x,y-52,386,48),calling?names[user].ToUpperInvariant():names[winner]+" won the toss",21,Mint,true);
            if(calling||winner==user){
                for(int i=0;i<2;i++)if(Chip(new Rect(x+20+i*177,y+36,169,54),calling?(i==0?"HEADS":"TAILS"):(i==0?"BAT FIRST":"BOWL FIRST"),i==0)){
                    if(calling){
                        caller=i;phase=Phase.Flip;t=0;coin.gameObject.SetActive(true);
                        Cue(fx,toss);Say(tossCalls);
                    }else Choose(i==0);
                    return;
                }
            }else Type(new Rect(x,y+36,386,54),"CPU CHOOSING...",16,Ice,true);
        }
    }

    void Settings(float w,float h){
        Dim(w,h);
        float x=w/2-223,y=h/2-193;
        Card(x,y,446,386);
        if(Pill(new Rect(x+22,y+20,195,39),"AUDIO",!helpOpen))helpOpen=false;
        if(Pill(new Rect(x+229,y+20,195,39),"CONTROLS",helpOpen))helpOpen=true;
        if(helpOpen){
            Hint(0,"SPACE","Start delivery / release");
            Hint(1,"A / D","Aim shot");
            Hint(2,"SPACE","Ground shot");
            Hint(3,"SHIFT + SPACE","Lofted shot");
            Hint(4,"ARROWS","Line and length");
            Hint(5,"D / F / TAB","Delivery / field / overview");
        }else{
            effects=Slider(0,"On field",effects);
            audience=Slider(1,"Crowd",audience);
            speech=Slider(2,"Commentary",speech);
            tunes=Slider(3,"Music",tunes);
        }
        if(Chip(new Rect(x+22,y+320,402,44),"BACK",true))mixer=false;
        void Hint(int row,string key,string label){
            Type(new Rect(x+20,y+74+row*40,158,34),key,15,Mint,true);
            Type(new Rect(x+178,y+74+row*40,243,34),label,15,Color.white);
        }
        float Slider(int row,string label,float value){
            float top=y+80+row*59;
            Type(new Rect(x+14,top,122,42),label,15,Color.white);
            value=GUI.HorizontalSlider(new Rect(x+152,top+13,204,24),value,0,1);
            Type(new Rect(x+360,top,72,42),RoundToInt(value*100)+"%",15,Mint,true);
            return value;
        }
    }
    void PauseMenu(float w,float h){
        Dim(w,h);
        float x=w/2-190,y=h/2-201;
        Card(x,y,380,402);
        Type(new Rect(x,y+14,380,40),"MATCH PAUSED",28,Color.white,true);
        bool live=(int)phase>=(int)Phase.Ready&&phase!=Phase.End;
        Type(new Rect(x,y+54,380,24),live?Code(m.Bat)+"   "+m.Live.Score:"QUICK PLAY   /   "+overs+" OVERS",16,Mint,true);
        Type(new Rect(x,y+85,380,24),"CAMERA ANGLE",12,Ice,true);
        for(int i=0;i<3;i++)if(Pill(new Rect(x+17+i*117,y+114,112,36),i==0?"BROADCAST":i==1?"BATTING PRO":"ACTION",cameraMode==i))cameraMode=i;
        if(Chip(new Rect(x+20,y+169,340,47),"RESUME",true)){Resume();return;}
        if(live&&Chip(new Rect(x+20,y+225,340,44),"MATCH SCORECARD"))OpenCard();
        if(Chip(new Rect(x+20,y+278,340,44),"SETTINGS"))mixer=true;
        if(Chip(new Rect(x+20,y+331,340,44),"EXIT TO QUICK PLAY")){Resume();ResetGame();}
    }
}
