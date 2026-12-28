using System;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class Breakthrough
    {
        public int slot,year,rating,passes,goals,target,gain;
        public string club,member,name,score,reply;
        public bool open;
        public bool Valid => year==0 ? !open && target==0 :
            slot>=0 && rating>=10 && rating<=100 && passes>=0 && goals>=0 &&
            !string.IsNullOrEmpty(member) && !string.IsNullOrEmpty(club) && !string.IsNullOrEmpty(name) &&
            (target==0 || target>0 && !open && gain>0);
    }

    public sealed partial class AcademyWeek
    {
        public Breakthrough breakthrough=new();
        public bool CoachWaiting => CanManageLife && breakthrough.open && breakthrough.year==Year &&
            breakthrough.club==Team(0) && breakthrough.member==SquadMember(14);

        public bool AnswerBreakthrough(int expected,int revision,bool accept,SquadRules terms)
        {
            if(expected!=slot || revision!=lifeRevision || !CoachWaiting || !terms.Valid) return false;
            var b=breakthrough;
            b.open=false;
            lifeRevision++;
            if(accept)
            {
                b.target=terms.passTarget;
                b.gain=terms.coachGain;
                b.reply=$"Coach   /   Give me {b.target} completed passes next time you play for us.";
            }
            else
            {
                string key="bond/"+b.member;
                continuity.Remember(key,Clamp(continuity.Recall(key)+terms.bondGain));
                b.reply=b.name+"   /   Thanks for giving me credit. I still want that shirt, though.";
            }
            last=b.reply;
            return true;
        }

        void AfterClubAppearance(FullMatch game)
        {
            if(!TrackClub || International) return;
            var b=breakthrough;
            if(b.target>0 && b.club==Team(0))
            {
                bool kept=game.completed>=b.target;
                if(kept) trust+=b.gain;
                b.reply=$"Coach   /   {game.completed} of {b.target} passes. "+
                    (kept ? $"You kept your word. Trust +{b.gain}." : "Next time, look inside before you turn.");
                b.target=0;
                media.Publish(FeedTopic.Squad,slot,Year,"A word after the whistle",b.reply,null,"owen",b.reply);
                return;
            }

            // Offer one conversation per club season. Preserve normal match reports.
            if(b.year==Year && b.club==Team(0) || game.Rating<rotation.spotlightRating &&
                !(WingChance && game.Rating>=WingTarget)) return;
            breakthrough=new Breakthrough {slot=slot,year=Year,club=Team(0),member=SquadMember(14),name=WingName,
                rating=game.Rating,passes=game.completed,goals=game.scored,score=media.Latest.score,open=true};
            string headline=game.scored>1 ? "No. 7 takes the spotlight with "+game.scored+" goals" :
                WingChance ? "A chance on the right, taken" : Team(0)+" find a spark on the wing";
            string fan=game.scored>0 ? "I was behind the goal. The whole row jumped!" :
                "Every time the ball went right, we were on our feet. Give No. 7 another start!";
            media.Publish(FeedTopic.Spotlight,slot,Year,headline,
                $"{media.Latest.score}   /   No. 7 rated {game.Rating/10}.{game.Rating%10} with {game.completed} completed passes.",
                fan,"adi","They were singing your number all the way to the station.");
        }
    }
}
