using Touchline.Domain;

static class ChaseSweep
{
    // Hold the opponent at 70/70. Vary only one winger rating or input at a time.
    public static void Run(int seed)
    {
        Console.WriteLine("seed,acceleration,pace,control,stick,gap40mm,gap80mm,gap120mm,runnerStride,markerStride");
        foreach(int acceleration in new[]{55,70,85})
        foreach(int pace in new[]{55,70,85})
        foreach(int pull in new[]{850,1000})
        {
            string queued=null;
            foreach(bool steering in new[]{false,true})
            {
                var first=Race(seed,1,acceleration,pace,steering,pull);
                var second=Race(seed,2,acceleration,pace,steering,pull);
                if(first!=second)
                    throw new Exception($"End-dependent chase {acceleration}/{pace}/{steering}/{pull}: {first} vs {second}");
                Console.WriteLine($"{seed},{acceleration},{pace},{(steering?"live":"queued")},{pull},{first}");
                if(steering && queued!=first)
                    throw new Exception($"Input-dependent chase {acceleration}/{pace}/{pull}: {queued} vs {first}");
                queued=first;
            }
        }
    }

    static string Race(int seed,int period,int acceleration,int pace,bool steering,int pull)
    {
        var g=FullMatch.Start(seed,Situation.Escape);
        g.scenario=Situation.League;
        g.period=period;
        int d=g.Direction(0);
        const int marker=14;
        for(int i=0;i<22;i++)
        {
            if(i!=FullMatch.User && i!=marker) g.cards[i]=2;
        }
        ref var a=ref g.squad[FullMatch.User];
        ref var b=ref g.squad[marker];
        a.x=b.x=g.x=0;
        a.y=g.y=-15000*d;
        b.y=a.y-4500*d;
        a.faceX=b.faceX=0;
        a.faceY=b.faceY=100*d;
        g.SetRunner(a.id,acceleration,pace);
        g.SetRunner(b.id,70,70);
        var gaps=new List<int>();
        for(int t=1;t<=120;t++)
        {
            if(g.pending && !g.Choose(MatchAction.Carry,0,pull))
                throw new Exception($"Rejected carry at {t}");
            g.steerY=steering ? pull*d : 0;
            g.Step();
            if(g.owner!=FullMatch.User || g.tick!=t)
                throw new Exception($"Chase interrupted at {t} in half {period}");
            if(t%40==0) gaps.Add((a.y-b.y)*d);
        }
        return $"{string.Join(",",gaps)},{a.vy*d},{b.vy*d}";
    }
}
