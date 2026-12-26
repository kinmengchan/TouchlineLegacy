using System;
using Touchline.Domain;
using UnityEngine;

namespace Touchline.Presentation
{
    // The current exhibition is one offline profile. No exhibition data enters After Hours.
    internal sealed class SquadRecords
    {
        const string Key="Touchline.Exhibition.Records.v1";
        public readonly SquadSheet sheet=JsonUtility.FromJson<SquadSheet>(
            Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        public readonly SquadLedger ledger;
        public readonly PlayerRecord[] roster=new PlayerRecord[32];
        public SquadRecords()
        {
            ledger=PlayerPrefs.HasKey(Key) ? JsonUtility.FromJson<SquadLedger>(PlayerPrefs.GetString(Key)) : new SquadLedger();
            if(ledger.version!=1) throw new InvalidOperationException("Unsupported exhibition records");
            var book=FootballerLook.ReadBook();
            for(int i=0;i<roster.Length;i++)
            {
                var source=sheet.players[i];
                var id=book.Identity(i+1);
                if(id!=null)
                {
                    // A signing has no claim to the former occupant's story or ratings.
                    var template=sheet.players[Convert.ToInt32(id.Substring(0,4),16)%sheet.players.Length];
                    source=new PlayerRecord {name="Signing "+id.Substring(0,5).ToUpperInvariant(),role=source.role,
                        startingAge=template.startingAge,ratings=template.ratings};
                }
                roster[i]=ledger.Resolve(id??source.id,source);
            }
        }
        public void Finish(FullMatch game,string fixture)
        {
            var looks=new string[32];
            for(int i=0;i<32;i++) looks[i]=FootballerLook.ForPlayer(i+1);
            if(ledger.Complete(game,fixture,sheet,roster,looks))
                PlayerPrefs.SetString(Key,JsonUtility.ToJson(ledger));
        }
        public string Connections(PlayerRecord person)
        {
            var pack=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
            var session=CityScreen.ReadSession();
            var lines=new System.Collections.Generic.List<string>();
            foreach(var contact in pack.people)
            {
                var story=session.Find(contact.id);
                if(person==roster[6] ? story.Stage==0 : person.cityId!=contact.id) continue;
                string name=person==roster[6] ? contact.name : roster[6].name;
                lines.Add($"{name}   ·   {story.Relationship(pack.rules)}   ·   Trust {story.Trust(pack.rules)}");
            }
            return lines.Count>0 ? string.Join("\n",lines) : person==roster[6] ? "Meet people in After Hours." :
                Array.IndexOf(roster,person) is <11 or >=22 and <27 ? "Glasswater teammate" : "Kilnbridge opponent";
        }
    }
}
