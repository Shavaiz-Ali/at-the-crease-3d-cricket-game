using UnityEngine;
using System;
public partial class QuickPlay {
    static void Require(bool ok,string what){if(!ok)throw new Exception(what);}
    public static void Simulate(){
        var q=new QuickPlay();
        q.Start();
        q.MenuChecks();
        foreach(int overs in new[]{2,5,10})foreach(bool opening in new[]{true,false})
            q.PlayThrough(overs,opening);
        q.AudioCheck();
        q.BroadcastChecks();
    }
    void MenuChecks(){
        foreach(int width in new[]{930,960,1170}){
            int cx=width/2,cy=270;
            void Tap(int x,int y){
                GUI.tapX=x;GUI.tapY=y;
                Interface(width,540);
                Require(GUI.tapX==-1,"missing control "+x+","+y);
            }
            ResetGame();
            Tap(cx-90,cy-40);Tap(cx-310,cy+85);
            Require(phase==Phase.Menu&&user==1&&overs==2,"team and overs before toss");
            Tap(cx+245,cy+85);Require(phase==Phase.Toss,"toss");
            Tap(cx+70,cy+61);Require(phase==Phase.Flip,"coin");
            while(phase==Phase.Flip)Update();
            if(winner==user)Tap(cx+70,cy+61);
            while(phase==Phase.Choice)Update();
            Tap(160,34);Update();ActionKey();
            Require(scoreOpen&&phase==Phase.Ready&&t==0,"scorecard blocks field input");
            Tap(cx+325,cy-181);
            Tap(58,34);Tap(cx+110,cy-70);
            Require(paused&&cameraMode==2,"pause camera");
            Tap(cx,cy-10);Require(!paused,"resume");
            Tap(width-164,495);Require(phase==Phase.Runup,"play ball");
            Interface(width,540);
        }
        Console.WriteLine("PASS Quick Play, toss, scorecard, pause and delivery controls at three widths");
    }
    void PlayThrough(int format,bool opening){
        settings.Select(1,format); NewToss();
        phase=Phase.Flip; t=0;
        while(phase==Phase.Flip)Update();
        Choose((winner==user)==opening);
        Require(batting==opening,"role");
        int count=0;
        bool switched=false;
        for(int frame=0;frame<150000 && phase!=Phase.End;frame++){
            if(phase==Phase.Ready){
                Require(batting==(opening!=m.Chase),"role switch");
                switched|=m.Chase;
                if(batting){aim=48;loft=m.Next%3!=0;}
                else{kind=m.Next%3;field=m.Next%2;Place();}
                ActionKey();count++;
                if(count==1){
                    OnApplicationFocus(false);Update();ActionKey();
                    Require(t==0 && m.Next==1,"blur");
                    Resume();mixer=true;Update();ActionKey();
                    Require(t==0 && m.Next==1,"mixer");mixer=false;
                }
            }
            if(phase==Phase.Runup&&!released&&t>=1)ActionKey();
            if(phase==Phase.Ball&&batting&&t>=travel-.09f)ActionKey();
            Update();
        }
        Require(switched&&m.Done&&phase==Phase.End&&count==m.Next-1,"finalization");
        Require(Array.IndexOf(resultCalls,voice.clip)>=0,"result call");
        Console.WriteLine($"PASS {format} ov battingFirst={opening} {m.First.Score} vs {m.Second.Score} deliveries={count}");
        if(format==10&&opening)Require(m.First.Balls>=54,"late overs");
        GUI.tapX=480;GUI.tapY=429;Interface(960,540);
        Require(scoreOpen,"open final scorecard");
        GUI.tapX=805;GUI.tapY=89;Interface(960,540);
        GUI.tapX=296;GUI.tapY=429;Interface(960,540);
        Require(!scoreOpen&&phase==Phase.Toss && settings.Team==1 && overs==format && m.Limit==format*6 &&
                m.Next==1&&m.Live.Striker==1&&m.Live.Partner==2&&!m.Live.Free&&m.Live.Runs==0&&
                field==0&&!loft&&aim==0&&targetLine==0&&!released&&swing<0&&!voice.isPlaying&&cheers.calls.Count==0,"reset");
    }
    void BroadcastChecks(){
        Require(BattingController.Turn(176,15)==-169 && BattingController.Turn(-170,-20)==170,"360 wrapping");
        Require(BattingController.Quality(0,10,0,false,4)>BattingController.Quality(.16f,10,0,false,4),"timing quality");
        Require(BattingController.Quality(0,10,0,true,.65f)<BattingController.Quality(0,10,0,false,.65f),"yorker penalty");
        Require(Math.Abs(BattingController.Meter(.95f,.95f)-.75f)<.0001,"timing meter");
        var score=new Match(0,2);
        score.Finish(1,completed:1);score.Finish(2,crossed:true,grounded:true);
        score.Finish(3,Fault.Wide);score.Finish(4);score.Finish(5,dismissal:OutKind.Caught);
        score.Finish(6,completed:2);score.Finish(7,crossed:true);
        Require(string.Join("",score.Live.Tracker)=="14·W26"&&score.Live.Rate==14,"legal ball tracker and rate");
        Require(score.Live.BatRuns[1]==1&&score.Live.BatRuns[2]==4&&score.Live.BatRuns[3]==8&&
            score.Live.Faced[2]==3&&score.Live.Extras==1&&score.Live.Fours==1&&score.Live.Sixes==1,"batting ledger");
        score.Finish(8,Fault.NoBall);
        Require(score.Live.Extras==2&&score.Live.Faced[1]==2&&score.Live.Leader==3,"extras and leader");
        Require(score.Live.Tracker[5]=="6","illegal delivery between overs");
        Require(score.Live.ByOver.Count==2&&score.Live.ByOver[0]==14&&score.Live.ByOver[1]==1,"over chart with extras");
        Require(score.Live.Dismissal[2]==OutKind.Caught,"scorecard dismissal");
        score.Finish(9);
        Require(score.Live.Tracker[0]=="·"&&score.Live.Tracker[1]==null,"new over");
        foreach(float depth in new[]{.65f,3f,5f,8.9f})foreach(float duration in new[]{1.04f,1.4f}){
            Vector3 reference=Vector3.zero;
            foreach(int hz in new[]{20,30,60,120}){
                line=.2f;landing=depth;travel=duration;kind=duration>1.1f?1:0;
                releasePoint=new Vector3(.38f,2.19f,19);
                t=0;bounced=false;PlanFlight();
                while(t<travel){
                    float dt=1f/hz;t+=dt;Fly(dt);
                    Require(ball.position.y>=.119f,"underground");
                }
                if(hz==20)reference=ball.position;
                Require(bounced&&Math.Abs(ball.position.z)<.001f&&Math.Abs(ball.position.y-height)<.001f&&
                    Math.Abs(ball.position.x-line)<.001f&&Vector3.Distance(reference,ball.position)<.001f,"delivery split");
            }
        }
        Console.WriteLine("PASS 360 aim, timing, tracker, rate and 32 pitch trajectories at 20/30/60/120 Hz");
    }
    void AudioCheck(){
        NewToss(); winner=user;Choose(true);id=1;
        Resolve(OutKind.None,true);Resolve(OutKind.None,true);
        Require(voice.calls.Count==1&&cheers.calls.Count==2&&cheers.calls[0]==six&&cheers.calls[1]==chants[user],"six");
        id++;bounced=true;Resolve(OutKind.None,true);
        Require(voice.calls.Count==2&&cheers.calls[2]==four,"four");
        id++;Resolve(OutKind.Bowled);
        Require(voice.calls.Count==3&&cheers.calls[3]==wicket,"wicket");
        while(!m.Chase)m.Finish(m.Next);
        m.Finish(m.Next,crossed:true);m.Finish(m.Next,crossed:true,grounded:true);
        id=m.Next;Resolve(OutKind.None,true);Resolve(OutKind.None,true);
        Require(m.Done&&voice.calls.Count==4&&Array.IndexOf(resultCalls,voice.clip)>=0&&
                cheers.calls[4]==four&&cheers.calls[5]==victory&&music.calls.Count==1,"winning four");
        Console.WriteLine("PASS cue routing, winning boundary priority, duplicate guard");
    }
}
