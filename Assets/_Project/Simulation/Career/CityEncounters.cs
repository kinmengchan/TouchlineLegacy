using System;

namespace Touchline.Domain
{
    public sealed partial class AcademyWeek
    {
        public int lastResult,lastScored,cupNight;
        public bool lastTrip;

        public bool Attend(CityPack pack,int expected,string id,int revision,Connection choice)
        {
            if(slot!=expected || Period!=2 || Matchday || Choosing) return false;
            var evening=new CityEvening(pack,city,this);
            if(!evening.Answer(id,revision,choice)) return false;
            Advance(city.lastScene);
            return true;
        }
    }

    public enum CityBeat { Opening, Outing, Plan, Callback, Invite, Dilemma, Couple, Home, Proposal, Reunion }

    // One deterministic offer per evening. Reading the offer never advances the calendar or match RNG.
    public sealed class CityEvening
    {
        readonly CityPack pack;
        readonly CitySession session;
        readonly AcademyWeek career;
        readonly int night,year,age,day;
        public readonly CityPerson person;
        public readonly CityBeat beat;
        public readonly int revision;
        public CityStory Story => session.Find(person.id);
        public int Night => night;
        public string Title => beat switch {
            CityBeat.Opening=>person.headline, CityBeat.Outing=>"An invitation",
            CityBeat.Plan=>"A clash of plans", CityBeat.Callback=>"A promise remembered",
            CityBeat.Invite=>"Just the two of us", CityBeat.Dilemma=>"Making time",
            CityBeat.Couple=>"Where we stand", CityBeat.Home=>"A day of our own",
            CityBeat.Proposal=>"A future together", _=>"Back in touch"
        };

        public CityEvening(CityPack pack,CitySession session,AcademyWeek career=null)
        {
            this.pack=pack; this.session=session; this.career=career;
            revision=session.revision;
            night=career==null ? session.previewDay+1 : career.slot/3+1;
            day=(night-1)%7;
            year=career?.Year ?? 2026+(night-1)/98;
            age=career?.Age ?? 25;
            if(session.declinedNight==night || career!=null && (career.Period!=2 || career.Choosing)) return;
            int best=0;
            int ties=0;
            uint draw=unchecked((uint)(career?.offerSeed ?? 872101)+(uint)night*2654435761u);
            foreach(var p in pack.people)
            {
                var story=session.Find(p.id);
                var candidate=Eligible(p,story);
                if(!candidate.HasValue) continue;
                int priority=candidate==CityBeat.Opening ? p.trigger=="goal" ? 5 : Urgent(p.trigger) ? 4 : 2 :
                    candidate==CityBeat.Reunion ? 1 : 3;
                // A big social circle should not starve a quieter friend of an evening.
                if(candidate==CityBeat.Reunion)
                    priority=Math.Min(8,1+(night-story.lastNight)/pack.rules.checkInDays);
                else priority*=10;
                // Reservoir sampling gives each equal-priority event the same chance.
                if(priority<best) continue;
                if(priority>best) ties=0;
                if(WorldDraw.Roll(ref draw,++ties)!=0) continue;
                best=priority; person=p; beat=candidate.Value;
            }
        }

        static bool Urgent(string trigger) => trigger=="goal" || trigger=="win" || trigger=="loss" ||
            trigger=="cup" || trigger=="awaySoon";

        bool Opening(string trigger)
        {
            // The standalone preview supplies a fictional weekly fixture context.
            int played=career?.played ?? 6+(night-1)/7;
            int result=career?.lastResult ?? (played%3==0 ? 1 : -1);
            bool trip=career?.lastTrip ?? played%2==1;
            bool saturday=day==5 && played>0;
            return trigger switch {
                "goal"=>saturday && (career?.lastScored ?? (played%3==0 ? 1 : 0))>0,
                "win"=>saturday && result>0,
                "loss"=>saturday && result<0,
                "home"=>saturday && !trip,
                "away"=>saturday && trip,
                "awaySoon"=>day==4 && (career?.Away ?? !trip),
                "cup"=>day==2 && (career==null ? played%4==0 : career.cupNight==night),
                "history"=>day==6 && played>=3,
                "court"=>day==2 && (career?.energy ?? 80)>=35,
                "shirt"=>day==1 && (career==null || career.journal.Contains("shirt0") || career.attention>0),
                "rest"=>day==6 && (career==null || career.recovered || career.Resting),
                "training"=>day==3 && (career?.trained ?? true),
                "review"=>day==0 && played>=4,
                "finishing"=>day==4 && (career==null || (career.repeated&(1<<2))!=0),
                "passing"=>day==1 && (career?.chemistry ?? 2)>0,
                "competition"=>day==3 && played>=2,
                "neighbourhood"=>day==0 && (career==null || career.journal.Count>0 || played>=1),
                _=>false
            };
        }

        CityBeat? Eligible(CityPerson p,CityStory s)
        {
            if(s.Stage==0) return Opening(p.trigger) ? CityBeat.Opening : (CityBeat?)null;
            if(day!=p.freeDay) return null;
            var r=pack.rules;
            int gap=night-s.lastNight;
            bool adult=age>=18 && p.age>=18 && p.romance;
            if(!s.Complete)
            {
                // Includes old saves already dating or committed before event scheduling.
                if(s.Stage==1 && gap>=r.followUpDays) return CityBeat.Outing;
                if(s.Stage==2 && gap>=r.planDays) return CityBeat.Plan;
                if(s.Stage==3 && (!s.Dating || adult) && gap>=r.callbackDays) return CityBeat.Callback;
                if(s.Stage==4 && adult && gap>=r.commitmentDays && year>s.partnerYear) return CityBeat.Proposal;
                return null;
            }
            if(s.Chapters==0 && !s.Dating && adult && session.Single && s.adultConnectionNight>0 &&
                gap>=r.invitationDays &&
                s.Bond(r)>=r.friendAt && s.Trust(r)>r.startTrust && s.Rivalry(r)==0)
                return CityBeat.Invite;
            if(s.Together && adult && s.Chapters>0)
            {
                if(s.Chapters==1 && gap>=r.planDays) return CityBeat.Dilemma;
                if(s.Chapters==2 && night-s.datingNight>=r.datingDays && gap>=r.planDays) return CityBeat.Couple;
                if(s.Chapters==3 && gap>=r.callbackDays) return CityBeat.Home;
                if(s.Chapters==4 && night-s.partnerNight>=r.commitmentDays && year>s.partnerYear &&
                    gap>=r.callbackDays) return CityBeat.Proposal;
            }
            // Reserve quiet evenings across the whole social circle. A new chapter
            // (or a live football story) can always interrupt a routine catch-up.
            if(session.lastReunionNight>0 && night-session.lastReunionNight<r.quietDays) return null;
            if(s.reunions>0 && gap<r.repeatDays) return null;
            return gap>=r.checkInDays ? CityBeat.Reunion : (CityBeat?)null;
        }

        public bool Allows(Connection action)
        {
            if(person==null || session.revision!=revision || session.declinedNight==night) return false;
            if(!Story.Complete) return action!=Connection.Date && Story.CanChoose(person,age,session.Single,action);
            return beat switch {
                CityBeat.Invite=>action==Connection.Friends || action==Connection.Date && session.Single,
                CityBeat.Couple=>action==Connection.Couple || action==Connection.Part,
                CityBeat.Proposal=>action==Connection.Marry || action==Connection.Wait,
                CityBeat.Dilemma or CityBeat.Home or CityBeat.Reunion=>action==Connection.Cooperate || action==Connection.Meet,
                _=>false
            };
        }

        public bool Decline()
        {
            if(person==null || revision!=session.revision || session.declinedNight==night ||
                (career!=null && career.slot!=night*3-1)) return false;
            session.declinedNight=night;
            session.revision++;
            return true;
        }

        public bool Answer(string id,int expected,Connection action)
        {
            if(person==null || person.id!=id || revision!=expected || !Allows(action) ||
                (career!=null && career.slot!=night*3-1)) return false;
            var s=Story;
            if(!s.Complete)
            {
                if(!session.Commit(person,age,expected,action)) return false;
                s=Story;
            }
            else
            {
                if(beat!=CityBeat.Reunion)
                {
                    Array.Resize(ref s.personal,s.Chapters+1);
                    s.personal[s.Chapters-1]=action;
                }
                session.revision++;
            }
            if(age>=18 && person.romance && person.age>=18 && action==Connection.Cooperate &&
                (beat==CityBeat.Plan || beat==CityBeat.Reunion)) s.adultConnectionNight=night;
            if(action==Connection.Marry) s.reunions=0;
            if(action==Connection.Date) s.datingNight=night;
            if(action==Connection.Couple) { s.partnerNight=night; s.partnerYear=year; }
            if(beat==CityBeat.Reunion)
            {
                session.lastReunionNight=night;
                s.reunions++;
            }
            s.lastNight=night; s.visits++;
            string note=action switch {
                Connection.Date=>"You both want to see each other again.",
                Connection.Couple=>"You leave hand in hand.",
                Connection.Marry=>"You decide to plan your wedding together.",
                Connection.Wait=>"You agree to stay together without a wedding.",
                Connection.Part=>"You decide to stay friends.",
                Connection.Friends when beat==CityBeat.Invite=>"You stay friends. The invitation still stands.",
                Connection.Resolve=>"You shake hands and call a truce.",
                Connection.Challenge=>"The rematch is on.",
                Connection.Meet when beat==CityBeat.Home=>"The family stays long after dinner.",
                Connection.Cooperate when beat==CityBeat.Home=>"You save the day for just the two of you.",
                Connection.Meet when beat==CityBeat.Reunion=>"Everyone crowds around one table.",
                Connection.Cooperate when beat==CityBeat.Reunion=>"A short catch-up turns into hours.",
                _=>Title
            };
            session.lastScene=person.name+"   ·   "+note;
            if(career==null) session.previewDay++;
            return true;
        }
    }
}
