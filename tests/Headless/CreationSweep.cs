using Touchline.Domain;

static class CreationSweep
{
    // Count open-play balls aimed into the final third. Follow only the first recipient.
    public static void Run(int first)
    {
        Console.WriteLine("seed,pace,delivery,attempts,offsideTarget,reached,shots,intercepted,otherTeammate");
        foreach(int pace in new[]{55,70,85})
        for(int seed=first;seed<first+20;seed++)
        {
            var g=FullMatch.Start(seed,awayFixture:seed%2==0);
            g.delegated=true;
            // Contrast each side with a neutral opponent. Vary both movement and keeper skills.
            g.keeperRatings=new[]{pace,pace,pace,pace,65,65,65,65};
            for(int id=1;id<=32;id++)
                if(id<=11 || id>=23 && id<=27) g.SetRunner(id,pace,pace);
            var counts=new Dictionary<MatchAction,int[]>();
            int to=-1,held=-1;
            MatchAction delivery=default;
            for(int step=0;!g.finished;step++)
            {
                if(step>FullMatch.Half*3) throw new Exception($"Stalled {seed}");
                if(g.interval) { g.NextHalf(); to=held=-1; continue; }
                int owner=g.owner;
                var restart=g.restart;
                g.Step();
                if(g.restart!=Restart.None || g.loose || g.interval || g.finished)
                { to=held=-1; continue; }
                if(held>=0 && g.owner!=held)
                {
                    if(g.shot && g.lastKicker==held) counts[delivery][3]++;
                    held=-1;
                }
                if(to>=0 && g.owner>=0)
                {
                    if(g.owner==to) { counts[delivery][2]++; held=to; }
                    else counts[delivery][g.owner/11==to/11 ? 5 : 4]++;
                    to=-1;
                }
                if(owner<0 || restart!=Restart.None || g.owner>=0 || g.shot || g.receiver<0 ||
                    g.targetY*g.Direction(g.team)<17500) continue;
                to=g.receiver;
                delivery=g.lastMove;
                if(!counts.TryGetValue(delivery,out var row)) counts[delivery]=row=new int[6];
                row[0]++;
                if((g.offside&(1<<to))!=0) row[1]++;
            }
            foreach(var entry in counts.OrderBy(c=>c.Key))
                Console.WriteLine($"{seed},{pace},{entry.Key},{string.Join(",",entry.Value)}");
        }
    }
}
