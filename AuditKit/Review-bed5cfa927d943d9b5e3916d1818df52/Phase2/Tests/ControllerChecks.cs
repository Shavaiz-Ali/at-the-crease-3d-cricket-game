using UnityEngine;
using System;
public partial class QuickPlay {
    static void Require(bool ok,string what){if(!ok)throw new Exception(what);}
    public static void Simulate(){
        var q=new QuickPlay();
        q.Start();
        foreach(int overs in new[]{2,5,10})foreach(bool opening in new[]{true,false})
            q.PlayThrough(overs,opening);
        q.AudioCheck();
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
        NewToss();
        Require(phase==Phase.Toss && settings.Team==1 && overs==format && m.Limit==format*6 &&
                m.Next==1&&m.Live.Striker==1&&m.Live.Partner==2&&!m.Live.Free&&m.Live.Runs==0&&
                field==0&&!loft&&aim==0&&targetLine==0&&!released&&swing<0&&!voice.isPlaying&&cheers.calls.Count==0,"reset");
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
