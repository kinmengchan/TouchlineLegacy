using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    public enum Correspondent { Coach, Teammate, Rival, Home }

    [Serializable]
    public struct CareerLetter
    {
        public Correspondent role;
        public string person,origin,club;
        public int started,season,reply,answered,replySeason,ending;
        public bool kept;
        public bool Returning => reply!=0;
        public bool Finished => ending!=0;
        public int Activity => role switch {
            Correspondent.Coach => reply==1 ? 5 : 11,
            Correspondent.Teammate => reply==1 ? 13 : 3,
            Correspondent.Rival => reply==1 ? 4 : 8,
            _ => reply==1 ? 12 : 1
        };
        public bool Valid => (role switch {
            Correspondent.Coach => person=="owen", Correspondent.Teammate => person=="adi",
            Correspondent.Rival => person=="malik", Correspondent.Home => true, _ => false
        }) &&
            !string.IsNullOrEmpty(person) && !string.IsNullOrEmpty(origin) && started>=0 && season>0 &&
            (reply==0 ? answered==0 && replySeason==0 && ending==0 :
                (reply==1 || reply==2) && answered>=started && replySeason>=season && ending>=0 && ending<=2);
    }

    public sealed partial class AcademyWeek
    {
        // One thread per role per playable career. Copies never mutate a preview's shared list.
        public int letterVersion=1;
        public List<CareerLetter> letters=new();

        void StartLetter(Correspondent role,string person,string origin,bool kept,string club=null)
        {
            if(letters.Exists(l=>l.role==role)) return;
            letters.Add(new CareerLetter {role=role,person=person,origin=origin,kept=kept,
                started=slot,season=Season,club=club});
        }

        void RememberTalk(TeamTalk talk,string club)
        {
            if(talk==null || !talk.Resolved || string.IsNullOrEmpty(talk.title)) return;
            switch(talk.person)
            {
                case "owen": StartLetter(Correspondent.Coach,talk.person,talk.title,talk.kept,club); break;
                case "adi": StartLetter(Correspondent.Teammate,talk.person,talk.title,talk.kept,club); break;
                case "malik": StartLetter(Correspondent.Rival,talk.person,talk.title,talk.kept,club); break;
            }
        }

        bool UpgradeLetters()
        {
            if(letterVersion==0) { letterVersion=1; letters=new List<CareerLetter>(); }
            if(letterVersion!=1 || letters==null || letters.Count>4) return false;
            int seen=0;
            foreach(var l in letters)
            {
                if(!l.Valid || (seen & (1<<(int)l.role))!=0) return false;
                seen|=1<<(int)l.role;
            }
            // Old saves have resolved conversations but no reliable club or resolution date.
            foreach(var talk in talks) RememberTalk(talk,null);
            return true;
        }

        public bool LetterReady(CareerLetter l,CityPack pack)
        {
            if(!CanManageLife || l.Finished || !l.Valid || pack.rules.callbackDays<=0) return false;
            if(l.role==Correspondent.Home && (homeLife.conflict==l.person || homeLife.Pending && homeLife.person==l.person))
                return false;
            if(l.Returning && Season<=l.replySeason) return false;
            return slot/3-(l.Returning ? l.answered : l.started)/3>=pack.rules.callbackDays;
        }

        public bool CanBookLetter(CareerLetter l) => l.Returning && !l.Finished && !Resting && !ReturnDue &&
            Period==(l.Activity==12 ? 2 : 1) && Available(l.Activity) &&
            !(homeLife.Pending && homeLife.due==slot);

        public bool ReplyLetter(int expected,int revision,CareerLetter shown,CityPack pack,int choice)
        {
            if(expected!=slot || revision!=lifeRevision || choice<1 || choice>2) return false;
            int index=letters.FindIndex(l=>l.role==shown.role);
            if(index<0 || !letters[index].Equals(shown) || !LetterReady(shown,pack)) return false;
            if(!shown.Returning)
            {
                shown.reply=choice;
                shown.answered=slot;
                shown.replySeason=Season;
            }
            else
            {
                if(choice==1 && (!CanBookLetter(shown) || !Book(expected,shown.Activity))) return false;
                if(choice==1 && shown.person!=ChildContact)
                {
                    bool race=shown.role==Correspondent.Rival && shown.reply==2;
                    city=city.CopyContact(shown.person);
                    city.TeamConnection(shown.person,race);
                    if(shown.role==Correspondent.Rival && !race) city.Find(shown.person).teamRival=false;
                }
                shown.ending=choice;
            }
            letters=new List<CareerLetter>(letters) {[index]=shown};
            lifeRevision++;
            return true;
        }
    }
}
