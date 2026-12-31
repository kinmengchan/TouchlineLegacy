using System;

namespace Touchline.Domain
{
    [Serializable]
    public sealed partial class AcademyWeek
    {
        // Unset careers retain the original academy winger's left foot.
        public string preferredFootV1;
        public string PreferredFoot => preferredFootV1=="R" ? "R" : "L";

        void ApplyPlayerProfile(FullMatch match)
        {
            match.SetProfile(FullMatch.User+1,ratings);
            match.squad[FullMatch.User].foot=PreferredFoot;
        }

        // GDD §§05 and 12. Practice is stored in half points, distances and match
        // simulation stay in FullMatch. No real-world time advances this calendar.
        public sealed class Activity
        {
            public readonly string name;
            public readonly int cost,load,skill,points;
            public int EnergyAfter(int current) => Clamp(current-cost);
            public int FatigueAfter(int current) => Clamp(current+load);
            public Activity(string name,int cost,int load,int skill=-1,int points=0)
            {
                this.name=name; this.cost=cost; this.load=load; this.skill=skill; this.points=points;
            }
        }
        public static readonly Activity[] Sessions={
            new("Full rest",-20,-12), new("Active recovery",-12,-18),
            new("Finishing",18,10,4,2), new("Partner crossing",12,6,3,1),
            new("Receive across body",12,6,0,2), new("Shoulder check",10,5,17,2),
            new("Weak foot gates",12,5,8,2), new("Recovery runs",16,9,16,2),
            new("Short sprints",22,16,9,2), new("Shield and pivot",16,10,12,2),
            new("Keeper distribution",10,4,22,2), new("Film review",4,0,15,1),
            new("Family dinner",0,0), new("Combination play",12,0)
        };
        public const int CurrentVersion=3;
        public int version=CurrentVersion, slot, energy=80, fatigue, sharpness=70, credits=150;
        public int chemistry, family, goals, wins, draws, played, repeated, inactive;
        public bool trained,recovered;
        public int[] ratings, practice=new int[24];
        public string last="",result="";
        public int Week => Math.Max(1,slot/21+1-pastGames);
        public int Day => slot/3%7;
        public int Period => slot%3;
        public bool Matchday => International || CupToday!=null || Day==5 && Period==1;
        public int Readiness => (60*energy+25*(100-fatigue)+15*sharpness+50)/100;
        // Sunday assessment after the first four club appearances, once per player.
        const int AssessmentGame=4, RecoveryDays=2, AcademyEndAge=18;
        public int returnSlot,focusWeek;
        public bool managedReturn,reducedSetbacks;
        public bool Resting => returnSlot>slot;
        public bool ReturnDue => returnSlot>0 && !Resting;
        public bool FocusAvailable => Signed && Age<AcademyEndAge && focusWeek!=slot/21+1;
        public bool Upgrade()
        {
            if(homeLife.version==0) homeLife=new FamilyLife {version=1};
            if(!homeLife.Valid || homeLife.Pending && homeLife.due<slot ||
                homeLife.otherYear>0 && childYear==0) return false;
            if(room.version==0) ChangeSquad();
            if(!room.Valid || room.answered>played) return false;
            if(lifestyle.version==0) lifestyle=new Lifestyle {version=1};
            if(!lifestyle.Valid) return false;
            if(agent.version==0) agent=new PersonalAgent {version=1};
            if(!agent.Valid) return false;
            if(saga.version==0) saga=new TransferSaga {version=1};
            if(!saga.Valid || saga.season>0 && (!Signed || !saga.loyal && saga.season==Season && dealSeason!=saga.season && saga.tier>=(Variable ? sizes.Length : roster.Length/8))) return false;
            if(media==null || media.version==0) media=new FootballMedia();
            breakthrough??=new();
            if(!breakthrough.Valid || !UpgradeRotation() || !UpgradeWorld() || !UpgradeCups() || !UpgradeJourney() || !personality.Upgrade(Season)) return false;
            if(!media.Upgrade()) return false;
            if(locals.version==0) locals=new LocalHistory {version=1};
            if(locals.version!=1) return false;
            if(neighbours.version==0) neighbours=new NeighbourHistory {version=1};
            if(!neighbours.Valid(slot)) return false;
            ledger??=new System.Collections.Generic.List<string>();
            lifeHistory??=new System.Collections.Generic.List<string>();
            lifeSeen??=new System.Collections.Generic.List<string>();
            missedOnce??=new System.Collections.Generic.List<string>();
            locationHints??=new System.Collections.Generic.List<string>();
            if(storyVersion==0) storyVersion=1;
            if(storyVersion!=1) return false;
            callbacks??=new System.Collections.Generic.List<StoryCallback>();
            talks??=new System.Collections.Generic.List<TeamTalk>();
            if(!UpgradeLetters()) return false;
            if(crises.version==0) crises=new CareerCrises {version=1};
            if(crises.version!=1) return false;
            if(continuity==null || continuity.version==0) continuity=new SeasonContinuity();
            if(continuity.version!=1 || continuity.leagues==null || continuity.digest==null ||
                continuity.formerPartners==null || continuity.timing==null ||
                continuity.formerPartners.Count!=continuity.timing.Count ||
                PassingShirt && (continuity.checkpoint<Year || continuity.checkpoint>NextYear)) return false;
            if(!UpgradeMarket()) return false;
            foreach(var h in continuity.leagues)
                if(h==null || string.IsNullOrEmpty(h.country) || h.clubs==null || h.clubs.Length<8 ||
                    h.budgets?.Length!=h.clubs.Length || h.champions==null) return false;
            if(version==1 || version==2) version=CurrentVersion;
            if(skillBook==null || skillBook.version==0) skillBook=new TechniqueBook();
            if(skillBook.version==1 || skillBook.version==2) skillBook.version=3;
            films??=new System.Collections.Generic.List<TechniqueFilm>();
            if(skillBook.version!=3 || skillBook.sessions?.Length!=14 ||
                skillBook.best?.Length!=TechniqueBook.Count || skillBook.credits==null) return false;
            chapters??=new System.Collections.Generic.List<CareerChapter>();
            if(intakeVersion<0 || intakeVersion>1 || intakeStep<0 || intakeStep>3 ||
                intakeMask<0 || intakeMask>7 || Assessing && (intakeSlot!=slot || !Signed)) return false;
            return knocksV1>=0 && mentorSeasonV1>=0 && mentorSeasonV1<=Season &&
                (mentorSeasonV1==0 || !string.IsNullOrEmpty(mentorIdV1)) &&
                version==CurrentVersion && UpgradeSelection();
        }
        public int Seed => 872101+(startYear-2026)*14+slot/21;
        public int Duty => Day switch { 1=>3, 2=>4, 3=>5, _=>1 };
        public bool Offered(int id)
        {
            if(Assessing || Choosing || Matchday || id<0 || id>=Sessions.Length) return false;
            if(ReturnDue) return id==1;
            if(Resting) return id==0 || id==11 && Period!=0 || id==12 && Period==2;
            if(Period==0 && Day!=6) return id==Duty || id==1;
            return id<=1 || (Day==4 && Period==2 && id==2) || (Period==2 ? id==11 || id==12 : id!=12);
        }
        public bool Available(int id) => Offered(id) && energy>=Sessions[id].cost &&
            (fatigue<70 || Sessions[id].cost<16);
        static int Clamp(int n) => Math.Clamp(n,0,100);
        public AcademyWeek Preview(int id)
        {
            var copy=PreviewCopy();
            return copy.Book(slot,id) ? copy : null;
        }
        AcademyWeek PreviewCopy()
        {
            var copy=(AcademyWeek)MemberwiseClone();
            copy.domesticCup=domesticCup?.Copy();
            copy.continentalCup=continentalCup?.Copy();
            copy.invitations=null;
            copy.ledger=new(ledger);
            copy.lifeHistory=new(lifeHistory);
            copy.lifeSeen=new(lifeSeen);
            if(Registered) copy.national=national.PreviewCopy();
            copy.ratings=(int[])ratings.Clone();
            if(callbacks.Count>0) copy.callbacks=callbacks.ConvertAll(t=>t.Copy());
            if(talks.Count>0) copy.talks=talks.ConvertAll(t=>t.Copy());
            copy.practice=(int[])practice.Clone();
            return copy;
        }
        public bool Book(int expected,int id)
        {
            if(slot!=expected || !Available(id)) return false;
            var local=LocalNow;
            MissInvitations();
            TrackBooking(id);
            RecordTeamTraining(id);
            if(room.plan==SquadPlan.Train && room.drill==id) room.trained=true;
            foreach(var t in callbacks)
                if(!t.Resolved && t.drill==id) t.trained=true;
            TrainForSelection(id);
            var a=Sessions[id];
            energy=a.EnergyAfter(energy);
            fatigue=a.FatigueAfter(fatigue);
            if(id==12) family+=3;
            if(id==3 || id==13) chemistry+=2;
            bool clearance=ReturnDue;
            if(clearance)
            {
                returnSlot=0; managedReturn=true;
                if(Signed && string.IsNullOrEmpty(crises.comeback)) crises.comeback=Team(0);
            }
            if(id==1 || Resting && id==0) recovered=true;
            if(a.skill>=0 && ratings[a.skill]<99)
            {
                int i=a.skill;
                int bonus=FocusAvailable && Period==1 && ratings[i]<80 ? 1 : 0;
                if(bonus!=0) focusWeek=slot/21+1;
                PracticePoints(i,(a.points+bonus)*((repeated&(1<<id))==0 ? 2 : 1));
            }
            repeated|=1<<id;
            if(id>=2 && id!=12)
            {
                if(Period==0 && Day!=6) sharpness=Clamp(sharpness+4);
                trained=true;
            }
            Advance(clearance ? "Return session complete   /   30 min next game" : a.name,true,local,id);
            return true;
        }
        void Advance(string title,bool countedVisits=false,LocalEvent bookedWindow=null,int session=-1)
        {
            // Booking may already have spent energy or cleared medical restrictions.
            var local=session<0 ? LocalNow : bookedWindow;
            if(local!=null) locals.Resolve(local,slot,session);
            if(!countedVisits) MissInvitations();
            last=title;
            MissPersonal();
            RemoteCups();
            slot++;
            ReviewSelection();
            if(Period!=0) return;
            if(Signed && !reducedSetbacks && played==AssessmentGame && Day==6)
                RegisterKnock("Training knock");
            energy=Clamp(energy+25); fatigue=Clamp(fatigue-15);
            if(trained) inactive=0;
            else if(!recovered && ++inactive>2) sharpness=Clamp(sharpness-3);
            repeated=0; recovered=trained=false;
            if(Day==0)
            {
                room.morale+=Math.Sign(NeutralMood-room.morale);
                if(lifestyle.bookedWeek!=0)
                {
                    last+="   /   "+lifestyle.agreement.name+" expired unpaid";
                    lifestyle.bookedWeek=0;
                    lifestyle.agreement=null;
                }
                PostCredits(Allowance+weeklyBonus,"Weekly income");
                if(apartment) PostCredits(-WeeklyRent,"Rent");
                usedCommute=false;
                last+=$"  /  +{WeeklyNet} weekly net";
            }
        }
        public FullMatch Kickoff(bool simulate,Nation[] nations=null,bool shortShift=false)
        {
            if(!Matchday || MustWatch) throw new InvalidOperationException("No fixture scheduled");
            var cup=CupToday;
            var g=FullMatch.Start(FixtureSeed,awayFixture:cup?.Away??(Signed && !International && Away));
            if(cup!=null) SetCupTeams(g,cup);
            else if(International)
            {
                g.knockout=true;
                for(int i=0;i<22;i++) g.squad[i].team=i<11 ? national.country : national.Rival;
            }
            else if(Signed)
                for(int i=0;i<22;i++) g.squad[i].team=Team(i<11 ? 0 : Opponent);
            if(Signed || International || cup!=null)
            {
                g.usV1=ClubPlan.Generated(g.squad[0].team,CoachPlan.None);
                g.themV1=ClubPlan.Generated(g.squad[11].team,CoachPlan.None);
            }
            if(Signed && !International)
            {
                g.homeSupportV1=Support;
                RegisterSquads(g,nations);
            }
            if(International) InternationalSquads(g,nations);
            PrepareLineup(g);
            if(Signed && !International)
            {
                g.partnerReadV1=Rehearsal.Advance(20+chemistry,pairPractice);
                for(int shirt=2;shirt<=16;shirt++)
                    if(SquadRival(shirt)) g.rivalShirtsV1|=1<<shirt;
            }
            ApplyPlayerProfile(g);
            g.minuteLimit=shortShift && Congested ? Math.Min(30,Recommended) : Recommended;
            g.lowEnergy=energy<35;
            g.heavyLegs=fatigue>=70;
            g.widePlaymakerV1=playmakerV1;
            g.keyMoments=true;
            g.delegated=simulate;
            g.careerLoadout=true;
            g.cyanBoots=lifestyle.Wears(LifestyleItem.Boots);
            g.equippedMoves=skillBook.equipped&skillBook.learned;
            return g;
        }
        int ApplyMatchLoad(FullMatch g)
        {
            int minutes=g.offMinute>0 ? Math.Min(90,g.offMinute) : 90;
            if(managedReturn) medicalNoteV1+=$"   /   Return completed   /   {minutes} minutes.";
            RecordLoad(g,minutes);
            energy=Clamp(energy-(minutes+1)/2);
            fatigue=Clamp(fatigue+(minutes+2)/3+g.SprintLoad);
            managedReturn=false;
            if(minutes>=30) sharpness=Clamp(sharpness+6);
            return minutes;
        }

        int FixtureSeed => CupToday is CupDraw cup ?
            unchecked((int)WorldDraw.Hash(cup.title+"/"+slot+"/"+cup.Rival)) : International ? -Seed : Seed;
        public bool Complete(FullMatch g,Nation[] nations=null)
        {
            if(g.testimonialV1 || PassingShirt) return false;
            if(CupToday!=null) return !CupBench && g.clubCup && FinishCup(g,false);
            if(g.clubCup || !Matchday || MustWatch || g.seed!=FixtureSeed || !g.finished || g.Practice || g.knockout!=International ||
                International && (g.squad[0].team!=national.country || g.squad[11].team!=national.Rival ||
                    g.goals[0]==g.goals[1] && (!g.penalties || g.penGoals[0]==g.penGoals[1]))) return false;
            if(Signed && !International && (g.squad[0].team!=Team(0) || g.squad[11].team!=Team(Opponent))) return false;
            if(Signed) media.Record(this,g,false);
            if(Signed && !International)
            {
                AfterClubAppearance(g);
                ResolveWingChance(g);
                RecordClub(g,false);
                ResolvePledge(g);
                CreditSponsor(g);
            }
            if(g.careerLoadout) skillBook.Credit(slot,g.successfulMoves&g.equippedMoves);
            AwardExperience(g);
            Performance(g,International);
            int minutes=ApplyMatchLoad(g);
            if(International)
            {
                string competition=national.Title+"   ·   "+national.Stage;
                int trophies=national.trophies;
                cupNight=slot/3+1;
                national.Resolve(g,startYear);
                bool champion=national.trophies>trophies;
                if(champion) campaign.cup=true;
                if(champion || national.caps==1)
                    media.Publish(FeedTopic.International,slot,Year,champion ? national.country+" lift the trophy" :
                        "First cap for No. 7",competition+"   /   "+national.lastScore,
                        champion ? "Every window on our street has a flag!" : "I remember that first club game. Now look where you are.",
                        "owen",champion ? "Save that medal for a day when you need a reminder." : "That first shirt belongs in a frame.");
                trained=true;
                Advance(national.lastScore);
                return true;
            }
            lastTrip=Away;
            lastResult=Math.Sign(g.goals[0]-g.goals[1]);
            lastScored=g.scored;
            ReviewStories(g,false);
            RememberOpponents(g);
            RememberReunion();
            DressingRoom(g,false);
            LeagueRound(g,nations);
            trained=true; played++; goals+=g.scored;
            if(g.goals[0]>g.goals[1]) wins++;
            else if(g.goals[0]==g.goals[1]) draws++;
            result=g.awayFixture ? $"{g.TeamCode(1)}  {g.goals[1]} – {g.goals[0]}  {g.TeamCode(0)}    /    {minutes} min" :
                $"{g.TeamCode(0)}  {g.goals[0]} – {g.goals[1]}  {g.TeamCode(1)}    /    {minutes} min";
            Advance(result);
            return true;
        }
    }
}
