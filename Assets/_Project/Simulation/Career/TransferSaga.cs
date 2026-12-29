using System;

namespace Touchline.Domain
{
    [Serializable]
    public struct TransferRules
    {
        public int bidSlots,bidPremium,renewalPremium,keptTrust,brokenTrust;
        public bool Valid => bidSlots>0 && bidPremium>0 && renewalPremium>0 && keptTrust>0 && brokenTrust>0;
    }

    [Serializable]
    public struct TransferSaga
    {
        public int version,season,deadline,tier,bonus;
        public bool midseason,loyal;
        public string bidder,news,coachKey;
        public TransferRules terms;
        public bool Valid => version==1 && season>=0 && (season==0 || terms.Valid && !string.IsNullOrEmpty(coachKey) &&
            (loyal || !string.IsNullOrEmpty(bidder) && deadline>0 && tier>=0 && bonus>=0));
    }

    public sealed partial class AcademyWeek
    {
        public TransferSaga saga=new() {version=1};
        public bool ManagerAnswered => saga.season==Season && saga.midseason==Midseason;
        public int WindowSlots => (5*3+1-slot%21+21)%21;
        public bool RivalLive => Window && !OpenTraining && ManagerAnswered && !saga.loyal && slot<saga.deadline;

        // The competing bidder must not replace an existing route or consume a match RNG draw.
        public Deal RivalPreview(TransferRules rules)
        {
            if(ManagerAnswered || !rules.Valid) return null;
            var routes=Choices();
            if(routes.Length==0) return null;
            int count=Count(division);
            int first=(int)(WorldDraw.Hash(Team(0)+"/"+Season+"/"+Round)%count);
            for(int n=0;n<count;n++)
            {
                string club=roster[Offset(division)+(first+n)%count];
                if(club==Team(0) || club==routes[1].club || club==routes[2].club) continue;
                var bid=new Deal {club=club,tier=division,title="Rival bid",bonus=routes[1].bonus+rules.bidPremium};
                Forecast(bid,Midseason ? Year+1 : Year);
                return bid;
            }
            return null;
        }

        public bool AnswerManager(int expected,int revision,bool loyal,TransferRules rules)
        {
            if(expected!=slot || revision!=lifeRevision || !CanManageLife || !Window || OpenTraining ||
                ManagerAnswered || !rules.Valid) return false;
            var bid=loyal ? null : RivalPreview(rules);
            if(!loyal && bid==null) return false;
            saga=new TransferSaga {version=1,season=Season,midseason=Midseason,loyal=loyal,terms=rules,
                coachKey=CoachKey(Team(0),Year),bidder=bid?.club,tier=bid?.tier??0,bonus=bid?.bonus??0,news=saga.news,
                deadline=slot+BidPeriods(rules)};
            room.requestExtension=0;
            lifeRevision++;
            return true;
        }

        void ApplyManagerResponse(ref Deal[] routes)
        {
            if(!ManagerAnswered) return;
            if(saga.loyal)
            {
                routes[0].bonus=Math.Min(routes[0].room,routes[0].bonus+saga.terms.renewalPremium);
                return;
            }
            if(!RivalLive) return;
            var bid=new Deal {title="Rival bid",club=saga.bidder,tier=saga.tier,bonus=saga.bonus};
            Forecast(bid,Midseason ? Year+1 : Year);
            Array.Resize(ref routes,4);
            routes[3]=bid;
        }

        string TerraceKey(string club)
        {
            string country=club==journey.firstClub ? national.country : ClubCountry;
            if(Signed && club!=journey.firstClub && Array.IndexOf(roster,club)<0)
                country=continuity.leagues.Find(h=>Array.IndexOf(h.clubs,club)>=0)?.country??country;
            return "supporters/"+country+"/"+club;
        }
        public int SupporterMemory(string club) => continuity.Recall(TerraceKey(club));

        // Called only after all registration checks, before swapping the player to the new club.
        void RecordTransfer(int kind,Deal deal,int season,int year)
        {
            string home=Team(0);
            bool promised=saga.loyal && saga.season==(saga.midseason ? season-1 : season);
            bool leaving=kind!=0 && !deal.loan;
            if(leaving) RememberMove(deal.club,year,promised);
            if(promised && leaving && string.IsNullOrEmpty(crises.transfer)) crises.transfer=home;
            if(promised && !deal.loan)
            {
                int change=leaving ? -saga.terms.brokenTrust : saga.terms.keptTrust;
                if(saga.coachKey==CoachKey(home,year)) trust+=change;
                else continuity.Remember(saga.coachKey,continuity.Recall(saga.coachKey)+change);
            }
            if(!deal.loan) continuity.Remember(TerraceKey(home),leaving ? (promised ? -2 : -1) : 1);
            media.Publish(FeedTopic.Transfer,slot,year,
                deal.loan ? deal.club+" take No. 7 on loan" : leaving ? deal.club+" sign No. 7" : home+" keep No. 7",
                deal.loan ? "Loan confirmed from "+home : !leaving ? "Renewal confirmed at "+home :
                    home+" → "+deal.club+(promised ? "   ·   A promise to stay, broken." : "   ·   Registration confirmed."),
                promised && leaving ? "I believed you when you said you’d stay. What do I do with this scarf now?" :
                    deal.loan ? "Get some minutes. We’ll be watching." : leaving ? "Hope the away end gives you a good send-off." :
                    "Finally! I can order the new shirt.",
                "malik",leaving || deal.loan ? "Different badge, same race. See you on the pitch." :
                    "So you’re staying. I’ll save you a lane at training.");
            saga.news=home+"   /   "+(deal.loan ? $"“Get minutes at {deal.club}. We’ll see you back here.”" :
                !leaving ? "“No. 7 stays! That’s a shirt worth keeping.”" :
                promised ? $"“You said you’d stay. Now you’re signing for {deal.club}?”" :
                kind==3 ? $"“We knew {deal.club} were asking. Still hurts to see you go.”" :
                $"“Thanks for the memories. Good luck at {deal.club}.”");
        }
    }
}
