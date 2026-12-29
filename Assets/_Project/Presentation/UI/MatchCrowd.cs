using System;
using Touchline.Domain;
using UnityEngine;

namespace Touchline.Presentation
{
    [Serializable]
    internal struct CrowdProfile
    {
        public int capacity,attendance;
        public bool derby,hostile;
        public float Fill => capacity>0 ? (float)attendance/capacity : 0;
        public float Volume => (.055f+.09f*Fill)*(derby ? 1.35f : 1);

        public static CrowdProfile For(AcademyWeek week,FullMatch game)
        {
            if(game.Practice || game.knockout && !game.clubCup) return default;
            string ours=game.squad[0].team,other=game.squad[11].team;
            if(string.IsNullOrEmpty(ours) || string.IsNullOrEmpty(other)) return default;
            string host=game.awayFixture ? other : ours;
            int seats=12000+ClubStrip.Home(host).motif*4000;
            bool derby=LeaguePyramid.Derby(ours,other);
            bool hostile=game.awayFixture && week.Signed && week.SupporterMemory(other)<0;
            int turnout=54+week.Reputation*37/100+(derby ? 18 : 0)+(game.clubCup ? 6 : 0)+(hostile ? 5 : 0);
            if(!game.awayFixture && week.Signed && ours==week.Team(0)) turnout+=week.LocalFanLift;
            return new CrowdProfile { capacity=seats,attendance=seats*Math.Min(100,turnout)/100,
                derby=derby,hostile=hostile };
        }
    }

    internal enum CrowdCue { Quiet, HomeGoal, AwayGoal, Welcome, Boos, HomeAttack, AwayAttack, HomeSave, Relief, Groan }

    // Compare score changes, not rendered frames. A resumed goal hold is already counted.
    internal sealed class MatchCrowd
    {
        readonly int host;
        int home,away;
        float pulse;
        public CrowdProfile Profile { get; }
        public CrowdCue Reaction { get; private set; }

        public MatchCrowd(CrowdProfile profile,FullMatch match)
        {
            Profile=profile;
            host=match.awayFixture ? 1 : 0;
            home=match.goals[host];
            away=match.goals[1-host];
        }

        public CrowdCue Observe(FullMatch match)
        {
            var cue=match.goals[host]>home ? CrowdCue.HomeGoal :
                match.goals[1-host]>away ? CrowdCue.AwayGoal : CrowdCue.Quiet;
            home=match.goals[host];
            away=match.goals[1-host];
            if(match.delegated) return CrowdCue.Quiet;
            if(cue!=CrowdCue.Quiet) { pulse=1; Reaction=cue; }
            return cue;
        }

        public void Lift(CrowdCue cue)
        {
            if(cue==CrowdCue.Quiet) return;
            Reaction=cue;
            pulse=cue==CrowdCue.HomeSave ? .8f : cue==CrowdCue.Groan ? .23f : .48f;
        }

        public Vector4 Frame(float dt)
        {
            pulse=Mathf.Max(0,pulse-dt/2.6f);
            float rest=Profile.derby ? .33f : .07f;
            float homeLift=Mathf.Lerp(rest,Reaction==CrowdCue.HomeGoal || Reaction==CrowdCue.HomeAttack || Reaction==CrowdCue.HomeSave || Reaction==CrowdCue.Relief ? 1 : 0,pulse);
            float awayLift=Mathf.Lerp(rest,Reaction==CrowdCue.AwayGoal || Reaction==CrowdCue.AwayAttack ? 1 : 0,pulse);
            return new Vector4(Profile.Fill,homeLift,awayLift,Profile.derby ? 1 : 0);
        }
    }
}
