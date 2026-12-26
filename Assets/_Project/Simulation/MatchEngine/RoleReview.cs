using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    public enum Contribution { Offer, Width, Decoy }

    public readonly struct Grade
    {
        public readonly Contribution Kind;
        public readonly int Process, Impact;
        public Grade(Contribution kind,int timing,int availability,int space,int role,int outcome)
        {
            Kind=kind;
            int Percent(int n) => Math.Clamp(n,0,100);
            Process=(20*Percent(timing)+20*Percent(availability)+25*Percent(space)+20*Percent(role)+50)/100;
            Impact=(15*Percent(outcome)+50)/100;
        }
    }

    public sealed class RoleReview
    {
        readonly Dictionary<(int,BreakPhase,int,WingerDuty),Grade> entries = new();
        public int Count => entries.Count;
        public int Initial { get; private set; }
        public int Peak { get; private set; }
        public int Final { get; private set; }
        public Grade? Best { get; private set; }
        int frames, positioned, startX, startY, previousX, previousY;
        bool responded, moved, occupied;
        public void Observe(BreakState s,bool follows,bool inPosition)
        {
            int sign=s.Mirrored ? -1 : 1;
            var defender=s.Defender;
            Final=sign*defender.x;
            if (frames++==0)
            {
                Initial=Peak=Final;
                startX=s.Winger.x;
                startY=s.Winger.y;
                previousX=defender.vx;
                previousY=defender.vy;
            }
            if (inPosition) positioned++;
            occupied |= follows && inPosition;
            Peak=Math.Max(Peak,Final);
            bool turned=previousX*defender.vy != previousY*defender.vx;
            if (moved && follows && turned && defender.vx*(s.Winger.x-defender.x)>0)
                responded=true;
            moved |= s.Winger.x!=startX || s.Winger.y!=startY;
            previousX=defender.vx;
            previousY=defender.vy;
        }

        public void Record(int possession,BreakPhase phase,int lane,WingerDuty duty,Grade grade)
        {
            var key=(possession,phase,lane,duty);
            if (entries.TryGetValue(key,out var old) && old.Process>=grade.Process) return;
            entries[key]=grade;
            if (!Best.HasValue || Best.Value.Process<grade.Process) Best=grade;
        }

        public void Assess(BreakState s,OfferLog log,Option action,PlayResult outcome,int threshold)
        {
            if (frames==0) return;
            int fit=100*positioned/frames;
            int flank=s.Mirrored ? -1 : 1;
            bool useful=action.Action==BreakAction.Shot && action.C>0;
            if (responded && useful && Final-Initial>=threshold)
            {
                Record(1,BreakPhase.Attack,flank,WingerDuty.HoldWidth,
                    new Grade(Contribution.Decoy,100,100,100,fit,outcome==PlayResult.Goal ? 100 : 0));
                return;
            }
            foreach (var o in log.History)
            {
                if (o.Offside || !o.Actual.Margin.HasValue || o.Actual.Margin.Value<0) continue;
                Record(o.Possession,BreakPhase.Attack,flank,WingerDuty.HoldWidth,
                    new Grade(Contribution.Offer,100,100,o.Actual.Margin.Value*100/PassDrill.Reaction,fit,
                        o.Outcome==PlayResult.Received ? 100 : 0));
            }
            if (occupied && useful && fit>0 && Peak>Initial && Final>Initial)
                Record(1,BreakPhase.Attack,flank,WingerDuty.HoldWidth,
                    new Grade(Contribution.Width,fit,fit,Math.Min(100,(Peak-Initial)*100/threshold),fit,0));
        }
    }
}

