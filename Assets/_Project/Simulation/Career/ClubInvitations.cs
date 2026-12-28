using System;

namespace Touchline.Domain
{
    public sealed class ClubInvitation
    {
        public string contact,speaker,title,line,history;
        public int first,second;
    }

    public sealed partial class AcademyWeek
    {
        // Store the week plus one so a new or migrated save can use week zero.
        public int closedClubWeek;
        public string courtMentor,curlMentor,chipMentor;
        public string clubNote;
        int ClubWeek => slot/21+1;
        string MentorKey(bool coach) => coach ? CoachKey(Team(0),Year) : PartnerAt(Team(0),Year);

        void MeetMentor(string story)
        {
            if(!Signed) return;
            if(story==TechniqueBook.MentorStory(Technique.Stepover)) courtMentor=MentorKey(true);
            if(story==TechniqueBook.MentorStory(Technique.Curl)) curlMentor=MentorKey(false);
            if(story==TechniqueBook.MentorStory(Technique.Chip)) chipMentor=MentorKey(false);
        }

        public bool MentorLetter(Technique id)
        {
            string origin=id switch {
                Technique.Stepover=>courtMentor, Technique.Curl=>curlMentor, Technique.Chip=>chipMentor, _=>null
            };
            return Signed && !string.IsNullOrEmpty(origin) && origin!=MentorKey(id==Technique.Stepover);
        }

        public string MentorBrief(Technique id) => MentorLetter(id) ? id switch {
            Technique.Stepover=>"A note from your former coach. Watch the planted foot. Circle the ball, then burst past the opposite shoulder.",
            Technique.Curl=>"Your old striker left a diagram. Let the new No. 9 screen the defender. Choose Finesse and bend it around the block.",
            _=>"A note from your old strike partner. Let the new No. 9 bring the keeper out. Choose Chip before the keeper reaches you."
        } : TechniqueBook.CoachCue(id);

        public ClubInvitation WeeklyInvite()
        {
            if(!Signed || Choosing || PassingShirt || Assessing || Resting || ReturnDue || Matchday ||
                closedClubWeek==ClubWeek || skillBook.activeSlot>=0) return null;
            int scene=(ClubWeek-1)%4;
            bool coach=scene%2!=0;
            var offer=new ClubInvitation {
                contact=MentorKey(coach), speaker=coach ? "Head coach" : "No. 9",
                history=coach ? $"Coach since {LeagueHistory.CoachSince(Team(0),Year)}" :
                    "Academy intake   /   "+LeagueHistory.Member(Team(0),Year,9)
            };
            int prior=continuity.Recall("invite/"+offer.contact);
            void Set(string title,string line,int first,int second)
            {
                offer.title=title; offer.line=line;
                offer.first=first; offer.second=second;
            }
            switch(scene)
            {
                case 0:
                    Set("Two cones",prior==9 ? "You held me off last time. Now pin the defender and lay it off, or break wide for an early cross." :
                        prior==4 ? "Try that turn you showed me. I’ll check short for a one-two or sprint for the cross." :
                        "I’ve put two cones where their centre backs stand. Do you want me to check short or run behind?",
                        13,3);
                    break;
                case 1:
                    Set(Reserve ? "Back in the XI" : "A different shape",Reserve ? "You’re out of the side. Show me you can do the job or work on the link with our nine." :
                        "I want you ready for a change of shape. Show me your role or work on linking the front line.",
                        CoachDrill(Team(0),Year),13);
                    break;
                case 2:
                    if(prior==3)
                    {
                        Set("Far post","I’ve been thinking about your cross. This time I’ll send it in. Finish it first time or bring it down?",2,4);
                        break;
                    }
                    Set("One spare bib",prior==13 ? "We’ve got the return pass. This time I’ll press you. Can you turn away or hold me off?" :
                        "You take the bib. I’ll play the centre back. Will you turn on the first touch or shield it?",
                        4,9);
                    break;
                default:
                    Set("The blind side",prior>0 ? "You’ve shown me the drill. Now watch the runner on your blind side. Spot him early or chase him down?" :
                        "Our fullback needs cover. Read the runner before the pass or race back after it?",5,7);
                    break;
            }
            if(prior>0) offer.history+="\nLast time together   /   "+Sessions[prior].name;
            return offer;
        }

        public bool AnswerClub(int expected,string contact,int drill)
        {
            var offer=WeeklyInvite();
            if(expected!=slot || offer==null || offer.contact!=contact) return false;
            int week=ClubWeek;
            if(drill!=0)
            {
                if(Period!=1 || (drill!=offer.first && drill!=offer.second) || !Book(slot,drill)) return false;
                continuity.Remember("invite/"+contact,drill);
                clubNote=Team(0)+"   /   "+offer.speaker+"   ·   "+offer.title+"\n"+Sessions[drill].name;
            }
            closedClubWeek=week;
            return true;
        }
    }
}
