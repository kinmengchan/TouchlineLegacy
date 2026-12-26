using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    public enum OfferReason { Unseen, Late, Covered, Better, Comparable, Delivery, Defect, Received, Pending }

    // Write-only from the perspective of the decision engine. Never use actual geometry in ranking.
    public sealed class Offer
    {
        public int Possession=1, Id, Seed, From, To, Start, End, BestTick, Strike, Contact = -1;
        public int FirstSight = -1, LastSight = -1, Recognised = -1;
        public bool Offside, Closed;
        public Meeting Actual, Perceived;
        public Option? Pass, Alternative;
        public Option Chosen;
        public PlayResult Outcome;
        public OfferReason Reason
        {
            get
            {
                if (Chosen.Action == BreakAction.Pass)
                {
                    if (Offside) return OfferReason.Covered;
                    if (Outcome == PlayResult.Live) return OfferReason.Pending;
                    return Outcome == PlayResult.Received ? OfferReason.Received : OfferReason.Delivery;
                }
                if (FirstSight < 0) return OfferReason.Unseen;
                if (Recognised < 0 || Strike > End) return OfferReason.Late;
                if (!Pass.HasValue || Perceived.Margin < 0 || Offside) return OfferReason.Covered;
                int lead = Pass.Value.Score - (Alternative?.Score ?? 0);
                if (lead > 800) return OfferReason.Defect;
                return lead < -800 ? OfferReason.Better : OfferReason.Comparable;
            }
        }
    }

    public sealed class OfferLog
    {
        readonly List<Offer> history = new List<Offer>();
        public IReadOnlyList<Offer> History => history;
        public Offer Latest => history.Count == 0 ? null : history[history.Count-1];
        public void Sample(int tick,BreakState state,int preparation,Sighting runner,bool recognised,
            Meeting lane,ReadOnlySpan<Option> candidates,Option chosen)
        {
            var actual = new Meeting(state.Ball,state.Winger,preparation,state.Defender);
            bool legal = !state.InOffsidePositionAtRelease(state.Winger.id);
            bool open = legal && actual.Margin >= 0 && actual.Target.Y <= 52000 &&
                actual.Target.Y >= 0 && Math.Abs(actual.Target.X) <= 34000;
            var entry = Latest;
            if (!open && chosen.Action != BreakAction.Pass)
            {
                if (entry != null && !entry.Closed) { entry.Closed = true; entry.End=tick-1; }
                return;
            }
            if (entry == null || entry.Closed)
            {
                entry = new Offer { Id=history.Count+1, Seed=state.Seed, From=state.Carrier.id,
                    To=state.Winger.id, Start=tick, BestTick=tick, Actual=actual };
                history.Add(entry);
            }
            entry.End=tick;
            if (runner.Estimate(tick).HasValue)
            {
                if (entry.FirstSight<0) entry.FirstSight=runner.Tick;
                entry.LastSight=runner.Tick;
            }
            bool first = recognised && entry.Recognised<0;
            if (first)
            {
                entry.Recognised=tick;
                entry.Strike=tick+preparation;
            }
            if (actual.Margin > entry.Actual.Margin)
            {
                entry.BestTick=tick;
                entry.Actual=actual;
            }
            if (first || lane.Margin > entry.Perceived.Margin || chosen.Action==BreakAction.Pass ||
                chosen.Action==BreakAction.Shot || entry.Chosen.Action==BreakAction.Settle || chosen.Action==BreakAction.Carry && !entry.Pass.HasValue)
            {
                entry.Perceived=lane;
                entry.Chosen=chosen;
                entry.Pass=entry.Alternative=null;
                foreach (var option in candidates)
                    if (option.Action==BreakAction.Pass) entry.Pass=option;
                    else if (!entry.Alternative.HasValue || entry.Alternative.Value.Score<option.Score)
                        entry.Alternative=option;
            }
        }

        public void Release(int tick,bool offside)
        {
            if (Latest==null || Latest.Closed) return;
            Latest.Offside=offside;
            Latest.End=tick;
            Latest.Closed=true;
        }

        public void Finish(int tick,PlayResult result)
        {
            if (Latest==null) return;
            Latest.Outcome=result;
            Latest.Contact=tick;
            Latest.Closed=true;
        }
    }
}

