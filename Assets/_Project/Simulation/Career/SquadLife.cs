using System;

namespace Touchline.Domain
{
    public enum SquadTopic { None, Partnership, ShirtRace, Dispute, Armband, TeamTalk }
    public enum OfficeChoice { TrainTogether, CutInside, RequestMove }
    public enum SquadPlan { None, Train, Compete }

    [Serializable]
    public struct SquadRules
    {
        public int friendAt,bondGain,bondLoss,captainGames,captainPromises,captainMisses,passTarget,coachGain,officeTrust,requestCost,requestSlots;
        public bool Valid => friendAt>0 && friendAt<=100 && bondGain>0 && bondLoss>0 && captainGames>0 &&
            captainPromises>0 && captainMisses>0 && passTarget>0 && coachGain>0;
    }

    [Serializable]
    public struct SquadRoom
    {
        public int version,morale,appearances,kept,misses,answered,shirt,drill;
        public bool captain,trained;
        public string member,report;
        // Optional in earlier saves. A zero window means no meeting has taken place.
        public int officeWindowV1,requestExtension;
        public bool officePlan;
        public SquadPlan plan;
        public SquadRules terms;
        public bool Valid => version==1 && morale>=0 && morale<=100 && appearances>=0 && kept>=0 && misses>=0 &&
            officeWindowV1>=0 && requestExtension>=0 && (requestExtension==0 || officeWindowV1>0 && !officePlan) &&
            (!officePlan || officeWindowV1>0 && plan!=SquadPlan.None && shirt==14 && terms.officeTrust>0) &&
            answered>=0 && (plan==SquadPlan.None || (plan==SquadPlan.Train || plan==SquadPlan.Compete) &&
            terms.Valid && !string.IsNullOrEmpty(member) && (shirt==9 || shirt==14 || shirt==6) &&
            drill>=0 && drill<AcademyWeek.Sessions.Length);
    }

    public sealed partial class AcademyWeek
    {
        // GDD §12 mood rules. These affect conversations, never match decisions.
        public const int NeutralMood=50,WinMood=2,BrokenWord=4;
        public SquadRoom room=new() {version=1,morale=NeutralMood};
        void ChangeSquad()
        {
            room=new SquadRoom {version=1,morale=NeutralMood};
            breakthrough=new();
            clubShifts=new(); injuredMember=null; fitDay=0; wingReport=null;
        }
        void BreakWord() => room.morale=Clamp(room.morale-BrokenWord);
        public string SquadMember(int shirt) => ActiveSquads?.Player(Team(0),shirt).id ?? ClubCountry+"/"+LeagueHistory.Member(Team(0),Year,shirt);
        public int SquadBond(int shirt) => continuity.Recall("bond/"+SquadMember(shirt));
        public bool SquadRival(int shirt) => continuity.Recall("race/"+SquadMember(shirt))>0;

        public SquadTopic RoomTopic(SquadRules rules)
        {
            if(!CanManageLife || Round==0 || room.answered==played || room.plan!=SquadPlan.None ||
                Resting || ReturnDue || !rules.Valid) return SquadTopic.None;
            if(!room.captain && !Reserve && room.appearances>=rules.captainGames &&
                room.kept>=rules.captainPromises && room.morale>=NeutralMood) return SquadTopic.Armband;
            if(Reserve) return SquadTopic.ShirtRace;
            if(room.captain && Round%3==0) return SquadTopic.TeamTalk;
            return (Round%3) switch {1=>SquadTopic.Partnership,2=>SquadTopic.ShirtRace,_=>SquadTopic.Dispute};
        }

        public static int RoomShirt(SquadTopic topic) => topic==SquadTopic.Partnership ? 9 :
            topic==SquadTopic.ShirtRace ? 14 : 6;
        public int RoomDrill(SquadTopic topic) => topic==SquadTopic.Partnership ? 13 :
            topic==SquadTopic.ShirtRace ? CoachDrill(Team(0),Year) : 3;

        int NextWindowRound => played+(Round<SeasonGames/2 ? SeasonGames/2 : SeasonGames)-Round;
        public bool RequestedMove => room.requestExtension>0 && played<=room.officeWindowV1 && !Reserved;
        public int BidPeriods(TransferRules terms) => Math.Min(WindowSlots,terms.bidSlots+
            (RequestedMove && room.officeWindowV1==played ? room.requestExtension : 0));

        public bool OfficeOpen(SquadRules rules)
        {
            if(!Signed || Window || Midseason || Reserved || International || room.officeWindowV1>=NextWindowRound ||
                rules.officeTrust<=0 || rules.requestCost<=0 || rules.requestSlots<=0) return false;
            var topic=RoomTopic(rules);
            return topic!=SquadTopic.None && topic!=SquadTopic.Armband &&
                (Round==1 || newManagerYear==Year || topic==SquadTopic.ShirtRace || topic==SquadTopic.Dispute);
        }

        public bool MeetCoach(int expected,int revision,OfficeChoice choice,SquadRules rules)
        {
            if(slot!=expected || lifeRevision!=revision || !OfficeOpen(rules) ||
                choice<OfficeChoice.TrainTogether || choice>OfficeChoice.RequestMove) return false;
            if(choice==OfficeChoice.RequestMove)
            {
                if(!string.IsNullOrEmpty(loanParent)) return false;
                room.answered=played;
                room.requestExtension=rules.requestSlots;
                trust-=rules.requestCost;
                room.report="You asked for a transfer. Your agent will seek longer terms on the next rival bid.";
                journey.Add(Year,Team(0)+"   /   "+room.report);
                lifeRevision++;
            }
            else
            {
                StartRoomPlan(SquadTopic.ShirtRace,rules,choice==OfficeChoice.TrainTogether);
                room.officePlan=true;
                room.requestExtension=0;
            }
            room.officeWindowV1=NextWindowRound;
            return true;
        }

        public bool AnswerRoom(int expected,int revision,SquadTopic topic,SquadRules rules,bool together)
        {
            if(slot!=expected || lifeRevision!=revision || topic==SquadTopic.None || RoomTopic(rules)!=topic) return false;
            if(topic==SquadTopic.Armband)
            {
                room.answered=played;
                lifeRevision++;
                room.captain=together;
                if(together) media.Publish(FeedTopic.Honours,slot,Year,"No. 7 takes the armband",
                    Team(0)+" name a new captain.","Lead us out, skipper!","adi","First team talk is yours. I’ve got your back.");
                room.misses=0;
                room.report=together ? "The coach hands you the armband. The next team talk is yours." :
                    "You asked the skipper to stay on. The coach will ask again.";
                return true;
            }
            StartRoomPlan(topic,rules,together);
            return true;
        }

        void StartRoomPlan(SquadTopic topic,SquadRules rules,bool together)
        {
            room.answered=played;
            lifeRevision++;
            personality.Record(together ? 'T' : 'R',"Squad decision");
            room.terms=rules;
            room.shirt=RoomShirt(topic);
            room.member=SquadMember(room.shirt);
            room.drill=RoomDrill(topic);
            room.trained=false;
            room.plan=together ? SquadPlan.Train : SquadPlan.Compete;
            if(!together) continuity.Remember("race/"+room.member,1);
            room.report="";
        }

        void ResolveRoom(FullMatch game,bool bench)
        {
            if(game.goals[0]>game.goals[1]) room.morale=Clamp(room.morale+WinMood);
            if(!bench) room.appearances++;
            if(room.plan==SquadPlan.None || bench && room.plan==SquadPlan.Compete) return;
            var r=room.terms;
            bool shared=room.plan==SquadPlan.Train;
            bool success=shared ? room.trained : room.officePlan ? game.scored>0 : game.completed>=r.passTarget;
            string bond="bond/"+room.member;
            string who="No. "+room.shirt;
            if(success && shared)
            {
                room.kept++;
                continuity.Remember(bond,Clamp(continuity.Recall(bond)+r.bondGain));
                continuity.Remember("race/"+room.member,0);
                room.report=who+" stayed after the session to practise with you. Your bond grew.";
            }
            else if(success && !room.officePlan)
            {
                trust+=r.coachGain;
                room.report=$"{game.completed} passes. Coach trust +{r.coachGain}. {who} wants a rematch.";
            }
            else if(!success)
            {
                if(string.IsNullOrEmpty(crises.room)) crises.room=Team(0)+"   /   "+who+(shared ? " waited at training" : " won the challenge");
                BreakWord();
                continuity.Remember(bond,Clamp(continuity.Recall(bond)-r.bondLoss));
                room.report=shared ? who+" waited for you at training." : $"{game.completed} of {r.passTarget} passes. {who} won the challenge.";
                room.report+=$" Morale −{BrokenWord}.";
                if(room.captain && ++room.misses>=r.captainMisses)
                {
                    room.captain=false;
                    room.kept=room.misses=0;
                    room.report+=" The coach takes back the armband.";
                }
            }
            if(room.officePlan)
            {
                int change=success ? (shared ? r.coachGain : r.officeTrust) : -r.coachGain;
                trust+=change;
                if(!shared) room.report=success ? "You scored. The manager backs your inside runs. No. 14 wants a rematch." :
                    "No goal. The manager wants you back out wide. Morale −"+BrokenWord+".";
                room.report+=$" Coach trust {change:+0;-0;0}.";
                journey.Add(Year,Team(0)+"   /   "+room.report);
                room.officePlan=false;
            }
            room.plan=SquadPlan.None;
            room.trained=false;
        }
    }
}
