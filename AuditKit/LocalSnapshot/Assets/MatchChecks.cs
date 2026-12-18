using System;
public static class MatchChecks {
    static void Check(bool ok,string label) { if(!ok) throw new Exception(label); }
    static Match Chase(int runs) {
        var m=new Match(0,1);
        m.Finish(1,completed:runs);
        for(int i=2;i<=6;i++) m.Finish(i);
        Check(m.Chase && m.Target==runs+1 && m.First.Striker==(runs%2==1?1:2),"ends");
        return m;
    }
    static void Format(int overs,int team) {
        var settings=new QuickSettings();
        Check(settings.Overs==5,"default");
        settings.Select(team,overs);
        int limit=overs*6;
        var m=settings.AfterToss(team,true);
        Check(m.Limit==limit && m.Bat==team,"toss");
        for(int innings=0;innings<2;innings++){
            var s=m.Live;
            Check(m.Bat==(team^innings) && s.Striker==1 && s.Partner==2,"role");
            m.Finish(m.Next,Fault.NoBall,OutKind.Caught);
            m.Finish(m.Next,Fault.Wide);
            m.Finish(m.Next,Fault.NoBall,OutKind.Bowled);
            Check(s.Free && s.Runs==3 && s.Balls==0 && s.Wickets==0,"carried");
            for(int n=1;n<=limit;n++){
                int id=m.Next;
                var r=m.Finish(id,dismissal:n==1?OutKind.Bowled:OutKind.None);
                Check(r.Closed==(n==limit) && s.Balls==n && !s.Free,"limit");
                Check(s.Score==$"3/0  ({n/6}.{n%6})","notation");
                Check(m.Finish(id)==null && s.Runs==3,"reentry");
                Check(m.Done==(innings==1 && n==limit),"finish");
                if(n<limit)Check(m.Left==limit-n,"left");
            }
        }
        Check(m.Verdict(new[]{"A","B"})=="Tie" && m.Needed==1,"full tie");
        m=settings.AfterToss(team,false);
        Check(settings.Team==team && m.Limit==limit && m.Bat!=team && m.Next==1 &&
              !m.Chase && !m.Done && !m.Live.Free && m.Live.Score=="0/0  (0.0)" &&
              m.Live.Striker==1 && m.Live.Partner==2 && m.Second.Balls==0,"rematch");
        System.Console.WriteLine($"PASS {overs} overs, team {team}, both innings {limit} legal balls, rematch");
    }
    public static void Run() {
        foreach(int overs in new[]{2,5,10})for(int team=0;team<2;team++)Format(overs,team);
        var defend=Chase(1);
        var attack=Chase(14);
        Check(attack.LoftChance(false,false)>defend.LoftChance(false,false)+.4f,"pressure");
        Check(attack.LoftChance(false,true)<attack.LoftChance(false,false),"field");
        var win=defend.Finish(7,crossed:true,grounded:true);
        Check(win.Boundary==4 && win.Won && Broadcast.For(win,defend.Done)==Call.Result &&
              Broadcast.For(defend.Finish(7),true)==Call.Quiet,"winning audio");
        Check(defend.Verdict(new[]{"A","B"})=="B win by 10 wickets","margin");
        Check(Broadcast.For(attack.Finish(7,crossed:true),false)==Call.Six,"six call");
        Check(Broadcast.For(attack.Finish(8,crossed:true,grounded:true),false)==Call.Four,"four call");
        Check(Broadcast.For(attack.Finish(9,dismissal:OutKind.Caught),false)==Call.Wicket,"wicket call");
        for(int i=10;i<=12;i++)attack.Finish(i);
        Check(attack.Verdict(new[]{"A","B"})=="A win by 4 runs","defence");
        var extra=Chase(0);
        Check(extra.Finish(7,Fault.NoBall,OutKind.Bowled,crossed:true).Won &&
              extra.Second.Runs==1 && extra.Second.Balls==0,"winning no ball");
        var early=Chase(1);
        Check(early.Finish(7,completed:3).Completed==2 && early.Done,"stop on winning run");
        var odd=Chase(3);
        for(int i=7;i<12;i++)odd.Finish(i);
        odd.Finish(12,completed:1);
        Check(odd.Second.Striker==1,"odd at over end");

        var m=new Match(0);
        m.Finish(1,completed:3);
        Check(m.Live.Striker==2 && m.Finish(1)==null && m.Live.Balls==1,"odd and duplicate");
        m.Finish(2,Fault.NoBall,OutKind.Bowled);
        m.Finish(3,Fault.Wide);
        Check(m.Live.Free && m.Live.Runs==5 && m.Live.Balls==1,"extras");
        m.Finish(4,dismissal:OutKind.Caught);
        Check(!m.Live.Free && m.Live.Wickets==0,"free");
        for(int i=5;i<15;i++) m.Finish(i,dismissal:OutKind.Caught);
        Check(m.Chase && m.First.Wickets==10 && m.First.Balls==12,"ten");
        m=new Match(1);
        for(int i=1;i<=10;i++) m.Finish(i,dismissal:OutKind.Bowled);
        Check(m.Chase && m.First.Balls==10,"early all out");
        Check(m.Finish(11,Fault.Wide).Won && m.Second.Balls==0,"winning wide");
        m=Chase(9);
        Check(m.Finish(7,crossed:true,grounded:true).Boundary==4,"four");
        Check(m.Finish(8,crossed:true).Won && m.Second.Runs==10 && m.Finish(8)==null,"six");
        m=Chase(0);
        for(int i=7;i<=12;i++) m.Finish(i);
        Check(m.Done && m.Verdict(new[]{"A","B"})=="Tie","tie");
    }
}
