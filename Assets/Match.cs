using System;

public enum Fault { None, Wide, NoBall }
public enum OutKind { None, Bowled, Caught }

public sealed class Innings {
    public int Runs, Balls, Wickets, Striker=1, Partner=2;
    public readonly string[] Tracker=new string[6];
    public float Rate=>Balls==0?0:Runs*6f/Balls;
    public readonly int[] BatRuns=new int[12], Faced=new int[12];
    public readonly System.Collections.Generic.List<int> ByOver=new();
    public readonly OutKind[] Dismissal=new OutKind[12];
    public int Extras,Fours,Sixes;
    public int Leader {
        get {
            int best=1;
            for(int i=2;i<=11;i++)if(BatRuns[i]>BatRuns[best])best=i;
            return best;
        }
    }
    public bool Free;
    public string Score => $"{Runs}/{Wickets}  ({Balls/6}.{Balls%6})";
    public void Swap() => (Striker, Partner)=(Partner, Striker);
}

public sealed class Result {
    public int Runs, Completed, Boundary;
    public Fault Fault;
    public OutKind Out;
    public bool Won, Closed;
    public override string ToString() =>
        (Fault==Fault.None ? "" : Fault+"  ") +
        (Out!=OutKind.None ? Out.ToString() : Boundary>0 ? Boundary+"!" : Runs+" runs");
}

public sealed class QuickSettings {
    public int Overs {get; private set;}=5;
    public int Team {get; private set;}
    public void Select(int team,int overs) {
        if(team<0 || team>1 || (overs!=2 && overs!=5 && overs!=10))
            throw new ArgumentOutOfRangeException();
        Team=team; Overs=overs;
    }
    public Match AfterToss(int winner,bool batFirst) =>
        new Match(batFirst ? winner : 1-winner,Overs);
}

public enum Call { Quiet, Four, Six, Wicket, Result }

public static class Broadcast {
    public static Call For(Result r,bool done) =>
        r==null ? Call.Quiet : done ? Call.Result :
        r.Out!=OutKind.None ? Call.Wicket : r.Boundary==6 ? Call.Six :
        r.Boundary==4 ? Call.Four : Call.Quiet;
}

public sealed class Match {
    public readonly Innings First=new Innings(), Second=new Innings();
    public readonly int Limit;
    public readonly int Opening;
    public bool Chase {get;private set;}
    public bool Done {get;private set;}
    public int Next {get;private set;}=1;
    public Innings Live => Chase ? Second : First;
    public int Bat => Chase ? 1-Opening : Opening;
    public int Target => First.Runs+1;
    public int Left => Limit-Live.Balls;
    public int Needed => Chase ? Math.Max(0,Target-Second.Runs) : 0;
    public string ChaseText => Chase ? $"Target {Target}    Need {Needed} from {Left}" : $"{Left} balls left";
    public float LoftChance(bool yorker,bool deep) {
        float rate=Chase ? Needed/(float)Math.Max(1,Left) : 1.5f;
        float risk=.08f+rate*.24f+(Left<=6?.12f:0)-(deep?.09f:0)-(yorker?.16f:0);
        if(Live.Wickets>=7 && Left>12)risk-=.13f;
        return Math.Max(.04f,Math.Min(.94f,risk));
    }
    public Match(int opening,int overs=2) {
        if(overs<1) throw new ArgumentOutOfRangeException();
        Opening=opening; Limit=6*overs;
    }
    public Result Finish(int id, Fault fault=Fault.None, OutKind dismissal=OutKind.None,
                         int completed=0, bool crossed=false, bool grounded=false) {
        if(Done || id!=Next) return null;
        if(completed<0) throw new ArgumentOutOfRangeException();
        Next++;
        var s=Live;
        int facing=s.Striker;
        bool legal=fault==Fault.None;
        var r=new Result {Fault=fault, Runs=legal?0:1};
        if(!Chase || s.Runs+r.Runs<Target) {
            if(legal && !s.Free) r.Out=dismissal;
            if(r.Out!=OutKind.None) {
                if(++s.Wickets<10) s.Striker=s.Wickets+2;
            } else if(crossed) {
                r.Boundary=grounded?4:6;
                r.Runs+=r.Boundary;
            } else {
                r.Completed=Chase?Math.Min(completed,Target-s.Runs-r.Runs):completed;
                if(r.Completed%2==1) s.Swap();
                r.Runs+=r.Completed;
            }
        }
        // Snapshot the batter before a single, dismissal or change of ends.
        if(!legal)s.Extras++;
        if(fault!=Fault.Wide)s.Faced[facing]++;
        s.BatRuns[facing]+=r.Runs-(legal?0:1);
        if(r.Boundary==4)s.Fours++;
        if(r.Boundary==6)s.Sixes++;
        if(r.Out!=OutKind.None)s.Dismissal[facing]=r.Out;
        int over=s.Balls/6;
        if(s.ByOver.Count==over)s.ByOver.Add(0);
        s.ByOver[over]+=r.Runs;
        s.Runs+=r.Runs;
        s.Free=fault==Fault.NoBall || (!legal && s.Free);
        if(legal){
            if(s.Balls%6==0)Array.Clear(s.Tracker,0,6);
            s.Tracker[s.Balls%6]=r.Out!=OutKind.None?"W":r.Runs==0?"·":r.Runs.ToString();
            if(++s.Balls%6==0)s.Swap();
        }
        r.Won=Chase && s.Runs>=Target;
        r.Closed=r.Won || s.Wickets==10 || s.Balls==Limit;
        if(r.Closed) {
            if(Chase) Done=true;
            else Chase=true;
        }
        return r;
    }
    public string Verdict(string[] names) {
        int diff=First.Runs-Second.Runs;
        return diff==0?"Tie":diff>0?names[Opening]+" win by "+diff+" runs":
            names[1-Opening]+" win by "+(10-Second.Wickets)+" wickets";
    }
}
