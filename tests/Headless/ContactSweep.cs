using Touchline.Domain;

static class ContactSweep
{
    // Match the open 10 m lab fixture. Vary keeper reflexes independently
    // of finishing and vary release time across the whole planning cadence.
    public static void Run(int first)
    {
        Console.WriteLine("reflex,finishing,goals,catches,parries,misses,firstStepMin,firstStepMax");
        foreach(int reflex in new[]{35,65,90})
        foreach(int finishing in new[]{35,65,90})
        {
            int goals=0,catches=0,parries=0,misses=0,min=int.MaxValue,max=0;
            for(int seed=first;seed<first+200;seed++)
            foreach(int side in new[]{-800,800})
            {
                var g=FullMatch.Start(seed,Situation.Finish);
                g.scenario=Situation.League;
                g.tick=(seed-first)%6;
                int start=g.tick;
                for(int i=12;i<22;i++) { g.squad[i].x=30000; g.recovery[i]=360; }
                g.squad[FullMatch.User].x=g.x=0;
                g.squad[FullMatch.User].y=g.y=42111;
                g.finishing=finishing;
                var profile=Enumerable.Repeat(65,24).ToArray();
                profile[21]=reflex;
                g.SetProfile(12,profile);
                if(!g.Choose(MatchAction.Shoot,side,900,100)) throw new Exception("Rejected strike");
                int moved=0;
                while(g.shot && g.tick<start+300)
                {
                    g.Step();
                    if(moved==0 && g.squad[11].x!=0) moved=g.tick-start;
                }
                if(g.shot || g.goals[0]+g.catches+g.parries>1) throw new Exception($"Shot resolution {seed}");
                if(moved>0) { min=Math.Min(min,moved); max=Math.Max(max,moved); }
                goals+=g.goals[0]; catches+=g.catches; parries+=g.parries;
                if(g.keeperOutcome==KeeperOutcome.Wide) misses++;
            }
            if(goals+catches+parries+misses!=400) throw new Exception("Unclassified shot");
            Console.WriteLine($"{reflex},{finishing},{goals},{catches},{parries},{misses},{min},{max}");
        }
    }
}
