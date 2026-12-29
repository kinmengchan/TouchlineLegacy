using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal static class VenueArt
    {
        internal static Image Scene(District area,bool apartment,int period)
        {
            // Two columns, read from the top. Inset the edges against texture filtering.
            int tile=area switch {
                District.Home=>apartment ? 1 : 0,
                District.Ground=>2, District.Stadium=>3, District.Market=>4,
                District.Cafe=>5, District.Pier=>6, District.Station=>7,
                _=>throw new ArgumentOutOfRangeException(nameof(area))
            };
            return new Image {
                tintColor=period==2 ? new Color32(211,202,255,255) :
                    period==0 ? new Color32(255,237,208,255) : Color.white,
                name="VenueScene", image=Resources.Load<Texture2D>("Glasswater/Venues"),
                uv=new Rect(tile%2*.5f+.004f,1-(tile/2+1)*.25f+.004f,.492f,.242f),
                scaleMode=ScaleMode.StretchToFill, pickingMode=PickingMode.Ignore
            };
        }
    }

    internal sealed partial class AcademyHub
    {
        void LocalConversation(District area,string title,GlasswaterGuide guide)
        {
            var w=Week;
            void Talk(string host,string question,string line,string destination,Action visit)
            {
                Option("VenueTalk",host+"   /   "+question,()=>{
                    body.Clear();
                    scroll.scrollOffset=Vector2.zero;
                    Option("VenueBack","‹    Back to "+title,()=>OpenMap(area));
                    Conversation(title,host,area,OutfitAt(area),Reaction.Warm,guest:Neighbour(area,w.apartment));
                    Text(question,"city-name");
                    Text("“"+line+"”","city-beat");
                    Option("VenueFollow",destination,visit,true);
                });
            }
            switch(area)
            {
                case District.Home:
                    if(w.apartment)
                        Talk("Nell next door","Settling in?",
                            $"You can hear the terraces from this window. Just keep {AcademyWeek.WeeklyRent} credits aside for rent each week.",
                            "Check my weekly costs",Budget);
                    else
                        Talk("Family","Tea before you go?",w.Period==2 ?
                            "The kettle’s on. Tell me one thing about your day that won’t make the papers." :
                            "Your first boots are still by the door. I keep meaning to put them away.",
                            "Check family and legacy",Family);
                    break;
                case District.Ground:
                    Talk("Kit man Len","What’s on today?",w.Resting ?
                        "Leave the boots on the peg. You can still study film in a free afternoon or evening." :
                        "Pick your moves before kick-off. Once you’re out there, the kit stays the same.",
                        "Check my techniques",Locker);
                    break;
                case District.Stadium:
                    Talk("Steward Jo","Where’s the next game?",w.Away ?
                        $"Away to {ClubName(w.Opponent)}. Our lot will be singing on the train all the way there." :
                        $"We’ve got {ClubName(w.Opponent)} here. I’ll be opening the gates early.",
                        "See the fixtures",League);
                    break;
                case District.Market:
                    if(w.Signed)
                        Talk("Shopkeeper Kit","Anything for film study?",w.cameraOwned ?
                            "You’ve got the camera. Try watching a run twice, once without looking at the ball." :
                            "This little camera lets you study film at home. Saves a trip across town.",
                            w.cameraOwned ? "Head home" : "Check prices",()=>{ if(w.cameraOwned) OpenMap(District.Home); else Budget(); });
                    break;
                case District.Cafe:
                    Talk("Cook Bea","Room at the table?",w.Available(12) ?
                        "Pull up a chair. Bring a dish and I’ll take care of the rest." :
                        "We keep the long table for family suppers. Try a free evening.",
                        w.Available(12) ? "Preview family dinner" : "Visit family",()=>{ if(w.Available(12)) Draw(12); else Family(); });
                    break;
                case District.Pier:
                    var person=guide.evening?.person;
                    Talk("Ferry hand Sol","Anyone about?",person!=null ?
                        $"Try the {person.place}. There’s still time to catch up tonight." :
                        "Quiet down here. The lights come on one by one, all the way round to the café.",
                        person!=null ? "Find tonight’s invitation" : "Walk to the café",
                        ()=>OpenMap(person!=null ? GlasswaterGuide.Locate(person.place) : District.Cafe));
                    break;
                case District.Station:
                    if(guide.outing!=null || w.Signed)
                        Talk("Conductor Val","Back by supper?",w.PassReady ?
                            "Show your pass on a distant route and you’ll be home for the evening." :
                            "Watch the return time. A distant trip can take your whole evening without a pass.",
                            guide.outing!=null ? "Compare routes" : "Check travel budget",
                            ()=>{ if(guide.outing!=null) LifeVisit(guide.outing); else Budget(); });
                    break;
            }
        }
    }
}
