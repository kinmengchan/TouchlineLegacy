using System;
using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void ScoutLeague(WorldSquads squads,string[] clubs,Action back)
        {
            var w=Week;
            bool domestic=w.Signed && squads.country==w.ClubCountry;
            void Places() => ScoutLeague(squads,clubs,back);
            void Club(string club)
            {
                Detail("SQUAD REPORT");
                Banner(club,squads.year+"   /   "+squads.country,District.Ground);
                Text(squads.Coach(club),"city-name");
                Text("Manager since "+squads.ManagerSince(club,squads.year),"city-tag");
                Option("AllSquads","‹   Scouting",Places);
                for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
                {
                    if(domestic && club==w.Team(0) && shirt==7)
                    {
                        Text($"{save.identityV1.style.Number:00}   /   You   ·   {w.Age} yrs   ·   OVR {w.Overall}","city-tag");
                        continue;
                    }
                    var player=squads.Player(club,shirt);
                    Text($"{shirt:00}   /   {player.name}   ·   {player.age} yrs   ·   OVR {player.overall}",
                        player.prospect || player.origin!=club ? "city-tag" : "city-job");
                    if(player.prospect) Text("Wonderkid   /   Potential "+player.potential,"city-meta");
                    else if(player.veteran) Text("Veteran   /   Peak "+player.potential,"city-meta");
                    if(player.origin!=club) Text("Signed from "+player.origin);
                    var memory=w.PreviousMeeting(player.id);
                    if(memory.games>0) Text($"Faced you {memory.games}×   /   Last result against you   {memory.theirs}–{memory.ours} with {memory.club}","city-tag");
                }
            }

            Detail("SCOUTING");
            Banner("SUMMER REPORT",squads.year+"   /   "+squads.country,District.Stadium);
            Option("ScoutBack","‹   Standings",back);
            if(domestic)
                Option("ScoutOpponent","Next league rival   /   "+w.Team(w.Opponent),()=>Club(w.Team(w.Opponent)),true);
            Text("TRANSFER WIRE","city-meta");
            if(squads.moves.Count==0) Text("No exchanges on record.");
            else foreach(var move in squads.moves) Text(move,"city-beat");
            WorldPlayer young=default,older=default;
            string academy="",veterans="";
            foreach(string club in clubs)
            {
                for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
                {
                    if(domestic && club==w.Team(0) && shirt==7) continue;
                    var player=squads.Player(club,shirt);
                    if(player.prospect && player.potential>young.potential) { young=player; academy=club; }
                    if(player.veteran && player.overall>older.overall) { older=player; veterans=club; }
                }
            }
            if(young.id!=null)
            {
                Text("ONE TO WATCH   /   "+academy,"city-meta");
                Text($"{young.name}   ·   Age {young.age}   /   OVR {young.overall} → {young.potential} potential","city-tag");
            }
            if(older.id!=null)
            {
                Text("VETERAN   /   "+veterans,"city-meta");
                Text($"{older.name}   ·   Age {older.age}   /   OVR {older.overall}   ·   Peak {older.potential}");
            }
            Text("MANAGER CHANGES","city-meta");
            int changes=0;
            foreach(string club in clubs)
                if(squads.ManagerSince(club,squads.year)==squads.year)
                {
                    Text(club+(squads.Dismissed(club) ? "   /   Sacked after finishing bottom. New boss   " : "   /   ")+squads.Coach(club));
                    changes++;
                }
            if(changes==0) Text("All managers retained.");
            Text("CLUB SQUADS","city-meta");
            for(int i=0;i<clubs.Length;i++)
            {
                string club=clubs[i];
                Option("ScoutClub"+i,club,()=>Club(club));
            }
        }
    }
}
