using System;
using System.Collections.Generic;
using UnityEngine;

namespace Touchline.Presentation
{
    // Nine versioned palette indices. Existing presets must keep their order.
    public static class FootballerLook
    {
        public const string SaveKey="Touchline.Look.v1.Glasswater.AcademyWinger";
        public const string Original="000000000";
        public const string Kai="000000031";
        public const string Veteran="212111132";
        public static readonly string[] Parts={"Jaw","Eyes","Brows","Nose","Mouth","Hair","Hair colour","Iris","Skin"};
        static readonly string[][] Labels={
            new[]{"Taper","Soft","Square"},new[]{"Sharp","Almond","Level"},
            new[]{"Arch","Bold","Straight"},new[]{"Fine","Classic","Strong"},
            new[]{"Small","Medium","Wide"},new[]{"Sweep","Crop","Quiff"},
            new[]{"Midnight","Chestnut","Gold","Black","Copper"},
            new[]{"Teal","Hazel","Blue","Brown"},new[]{"Peach","Honey","Bronze","Umber","Deep","Fair"}
        };

        // Authored fixture identities, including substitutes 23–32. Never index by
        // display number, formation position, match seed or the order of scene loads.
        static readonly Dictionary<int,string> Squad=new()
        {
            [1]="121101311", [2]="202210232", [3]="010022413", [4]="201201134",
            [5]="120112120", [6]="211002315", [7]=Original, [8]="112211334",
            [9]="220122212", [10]="021100421", [11]="102011135",
            [12]="200112421", [13]="011201134", [14]="222022312", [15]="221121133",
            [16]="112100211", [17]="020212035", [18]="201011332", [19]="012220120",
            [20]="120102414", [21]="002111323", [22]="211202115",
            [23]="002201433", [24]="210112334", [25]="121021211", [26]="012122130",
            [27]="100210325", [28]="221110334", [29]="111012221", [30]="201122032",
            [31]="012001110", [32]="122210431"
        };
        public static bool Valid(string code)
        {
            if(code==null || code.Length!=Labels.Length) return false;
            for(int i=0;i<code.Length;i++)
                if(code[i]<'0' || code[i]-'0'>=Labels[i].Length) return false;
            return true;
        }
        // FullMatch uses 1–22 for starters and 23–32 for reserves. A permanent
        // replacement updates the registration, never the former player's record.
        const string RegisterKey="Touchline.Fixture.Registrations.v1";
        public static int Revision { get; private set; }
        public static void RegisterReplacement(int id,Guid player,string initialLook)
        {
            if(!Squad.ContainsKey(id) || id==7) throw new ArgumentOutOfRangeException(nameof(id));
            if(player==Guid.Empty || !Valid(initialLook)) throw new ArgumentException("Invalid signing");
            var book=ReadBook();
            book.Register(id,player,initialLook);
            PlayerPrefs.SetString(RegisterKey,JsonUtility.ToJson(book));
            PlayerPrefs.Save();
            Revision++;
        }
        internal static ClubFaces ReadBook()
        {
            if(!PlayerPrefs.HasKey(RegisterKey)) return new ClubFaces();
            return JsonUtility.FromJson<ClubFaces>(PlayerPrefs.GetString(RegisterKey));
        }
        public static string CareerLook(string key)
        {
            uint seed=17;
            foreach(char c in key) seed=unchecked(seed*31+c);
            var code=new char[Labels.Length];
            for(int i=0;i<code.Length;i++)
            {
                seed=unchecked(seed*1664525u+1013904223u);
                code[i]=(char)('0'+(seed>>8)%Labels[i].Length);
            }
            return new string(code);
        }
        public static string ForPlayer(int id)
        {
            if(id==7)
            {
                var saved=PlayerPrefs.GetString(SaveKey,Original);
                return Valid(saved) ? saved : Original;
            }
            string starter=Squad.TryGetValue(id,out var code) ? code : Original;
            return ReadBook().Resolve(id,starter);
        }
        public static string Label(string code,int part) => Labels[part][code[part]-'0'];
        public static string Next(string code,int part)
        {
            var chars=code.ToCharArray();
            chars[part]=(char)('0'+(chars[part]-'0'+1)%Labels[part].Length);
            return new string(chars);
        }
        public static void Save(string code)
        {
            if(!Valid(code)) throw new ArgumentException(nameof(code));
            PlayerPrefs.SetString(SaveKey,code);
            PlayerPrefs.Save();
        }
    }

    [Serializable]
    public sealed class ClubFaces
    {
        [Serializable]
        sealed class Member
        {
            public int registration;
            public string identity,look;
        }
        [SerializeField] List<Member> members=new();
        public void Register(int registration,Guid player,string initialLook)
        {
            if(registration<=0 || player==Guid.Empty || !FootballerLook.Valid(initialLook))
                throw new ArgumentException("Invalid registration");
            string key=player.ToString("N");
            var incoming=members.Find(m=>m.identity==key);
            if(incoming==null)
            {
                incoming=new Member {identity=key,look=initialLook};
                members.Add(incoming);
            }
            foreach(var member in members)
                if(member.registration==registration) member.registration=0;
            incoming.registration=registration;
        }
        public string Identity(int registration) =>
            members.Find(m=>m.registration==registration && registration>0)?.identity;

        public string Resolve(int registration,string fallback)
        {
            foreach(var member in members)
                if(registration>0 && member.registration==registration && FootballerLook.Valid(member.look))
                    return member.look;
            return fallback;
        }
    }

    internal sealed class FaceRig
    {
        static readonly uint[] Hair={0x191934,0x633322,0xCA903B,0x18131D,0xA63C23};
        static readonly uint[] Eyes={0x138592,0x89853C,0x3789CE,0x713D23};
        static readonly uint[] Skin={0xF4A673,0xDE925D,0xBB6947,0x955238,0x713B2A,0xFFD0A2};
        readonly SkinnedMeshRenderer surface;
        readonly Material material;
        readonly Dictionary<string,int> channels=new();
        int identity,revision;
        string current;
        readonly MatchPlayer squadBody;
        public FaceRig(SkinnedMeshRenderer renderer,Material kit,MatchPlayer squadBody=null)
        {
            this.squadBody=squadBody;
            surface=renderer;
            surface.sharedMaterial=material=kit;
            var mesh=renderer.sharedMesh;
            for(int i=0;i<mesh.blendShapeCount;i++)
            {
                string name=mesh.GetBlendShapeName(i);
                channels[name.Substring(name.LastIndexOf('.')+1)]=i;
            }
        }
        string careerKey;
        string boundLook;
        int boundAge;
        public void Bind(int id,string key=null,string look=null,int age=16)
        {
            if(id!=7) { look=null; age=16; }
            if(identity==id && careerKey==key && revision==FootballerLook.Revision && boundLook==look && boundAge==age) return;
            boundLook=look; boundAge=age;
            careerKey=key;
            revision=FootballerLook.Revision;
            identity=id;
            Apply(look ?? (string.IsNullOrEmpty(key) || id==7 ? FootballerLook.ForPlayer(id) : FootballerLook.CareerLook(key)),age);
        }
        public void Set(string channel,float amount)
        {
            if(channels.TryGetValue(channel,out int index))
                surface.SetBlendShapeWeight(index,100*Mathf.Clamp01(amount));
        }
        static Color Tint(uint rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        Transform spine;
        Vector3 restScale;
        int lastNumber=-1,lastBuild=-1,lastTrim=-1,lastOutfit=-1;
        public void Dress(MatchStyle style,int casual=0)
        {
            if(lastNumber!=style.Number)
            {
                lastNumber=style.Number;
                material.SetFloat("_CustomNumber",lastNumber==7 ? 0 : 1);
                if(lastNumber!=7) material.SetTexture("_ShirtPrint",MatchPlayer.ShirtPrint(lastNumber));
            }
            if(lastBuild==style.build && lastTrim==style.trim && lastOutfit==casual) return;
            if(lastBuild<0)
            {
                spine=Array.Find(surface.bones,b=>b && b.name=="GW_Spine");
                if(spine) restScale=spine.localScale;
            }
            if(spine)
            {
                float width=style.build switch {1=>.94f,2=>1.06f,_=>1f};
                spine.localScale=new Vector3(restScale.x*width,restScale.y,restScale.z);
            }
            material.SetFloat("_PearlTrim",style.trim);
            material.SetFloat("_Everyday",casual);
            lastBuild=style.build; lastTrim=style.trim; lastOutfit=casual;
        }

        int currentAge;
        public void Apply(string code,int age=16)
        {
            if(current==code && currentAge==age) return;
            currentAge=age;
            current=code;
            if(squadBody!=null)
            {
                // Body variation follows the saved appearance, even after a transfer.
                // Keep boot locations and head proportions independent of the torso.
                int build=0;
                for(int i=0;i<6;i++) build=(build*7+code[i]-'0')%31;
                float width=.91f+.03f*(build%7);
                float height=.95f+.025f*(build/7);
                float depth=.94f+.04f*(build%4);
                squadBody.torso.localScale=new Vector3(width,height,depth);
                squadBody.head.localScale=new Vector3(1/width,1/height,1/depth);
            }
            for(int i=0;i<5;i++) Set(FootballerLook.Parts[i],(code[i]-'0')*.5f);
            Set("Crop",code[5]=='1' ? 1 : 0);
            Set("Lift",code[5]=='2' ? 1 : 0);
            material.SetVector("_LookSkin",Tint(Skin[code[8]-'0']).linear);
            // Mature the jaw and soften the hair colour without changing the saved preset.
            float jaw=(code[0]-'0')*.5f;
            Set("Jaw",Mathf.Lerp(jaw,1,.18f*Mathf.InverseLerp(16,26,age)));
            float silver=.35f*Mathf.InverseLerp(30,44,age);
            var colour=Color.Lerp(Tint(Hair[code[6]-'0']),Tint(0xC2C4CE),silver);
            material.SetVector("_LookHair",code[6]=='0' && silver==0 ? Color.clear : colour.linear);
            material.SetVector("_LookEye",Tint(Eyes[code[7]-'0']).linear);
        }
    }
}
