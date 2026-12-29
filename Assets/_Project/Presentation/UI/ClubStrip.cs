using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // Stable presentation-only identity. Never consume career or match randomness.
    internal readonly struct ClubStrip
    {
        public readonly Color shirt,trim;
        public readonly int motif;
        public bool Active => shirt.a>0;
        public Color Number => Light(shirt)>.4f ? Ink : Color.white;
        static Color Ink => RGB(0x101a32);
        static Color RGB(uint value) => new Color32((byte)(value>>16),(byte)(value>>8),(byte)value,255);
        static float Light(Color c)
        {
            var v=c.linear;
            return .2126f*v.r+.7152f*v.g+.0722f*v.b;
        }
        ClubStrip(Color primary,Color accent,int mark)
        {
            shirt=primary; trim=accent; motif=mark;
        }
        ClubStrip(uint primary,uint accent,int mark) : this(RGB(primary),RGB(accent),mark) {}

        public static ClubStrip Home(string club)
        {
            switch(club)
            {
                case null: case "": return default;
                case "Glasswater": case "Glasswater Assembly": return new ClubStrip(0x007663,0xffbf88,0);
                case "Kilnbridge": case "Kilnbridge Works": return new ClubStrip(0xce693a,0x101a32,1);
                case "Tidevault Athletic": return new ClubStrip(0x692657,0x83f2cf,2);
                case "Highmere Accord": return new ClubStrip(0x42184f,0xffcf50,3);
                case "Saltfen Rovers": return new ClubStrip(0xeaa128,0x063a49,4);
                case "Orchard Row": return new ClubStrip(0xff7364,0x083a32,5);
                case "Vesper Foundry": return new ClubStrip(0xa5aeff,0x232637,6);
                case "Cloudstep Union": return new ClubStrip(0xb10f54,0xffe1aa,7);
            }
            uint hash=17;
            foreach(char ch in club) hash=unchecked(hash*31+ch);
            float hue=hash%360/360f;
            var primary=Color.HSVToRGB(hue,.85f,.63f+(hash/360%4)*.06f);
            if(Light(primary)>.29f) primary=Color.HSVToRGB(hue,.85f,.64f);
            var accent=Color.HSVToRGB((hash/1440)%360/360f,.37f,1);
            if(Clash(primary,accent)) accent=Color.Lerp(accent,Color.white,.6f);
            return new ClubStrip(primary,accent,(int)(hash>>20)&7);
        }

        public static string Ground(string club)
        {
            if(string.IsNullOrEmpty(club)) return "";
            string district=club.LastIndexOf(' ')>0 ? club.Substring(0,club.LastIndexOf(' ')) : club;
            string end=Home(club).motif switch {
                0=>"Locks", 1=>"Furnace", 2=>"Pier", 3=>"Arch",
                4=>"Marsh", 5=>"Gardens", 6=>"Yards", _=>"Summit"
            };
            return district+" "+end;
        }

        public ClubStrip Away => Active ? new ClubStrip(trim,shirt,motif) : default;

        public static bool Clash(Color a,Color b)
        {
            if(Mathf.Abs(Light(a)-Light(b))<.22f) return true;
            Color.RGBToHSV(a,out float h,out float s,out _);
            Color.RGBToHSV(b,out float other,out float saturation,out _);
            return Mathf.Min(s,saturation)>.22f && Mathf.Abs(Mathf.DeltaAngle(h*360,other*360))<56;
        }

        public ClubStrip Visiting(ClubStrip host)
        {
            if(!Active || !host.Active || !Clash(host.shirt,trim)) return Away;
            // A clash strip keeps the club's own colour on the collar and sleeves.
            return new ClubStrip(Light(host.shirt)>.38f ? RGB(0x191b1e) : RGB(0xfff7e6),shirt,motif);
        }

        public void Apply(Material material)
        {
            material.SetVector("_ClubShirt",shirt.linear);
            material.SetVector("_ClubTrim",trim.linear);
            material.SetVector("_ClubNumber",Number.linear);
        }

        public VisualElement Badge()
        {
            var strip=this;
            var mark=new VisualElement {pickingMode=PickingMode.Ignore};
            mark.AddToClassList("club-crest");
            mark.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                float k=mark.layout.width/50;
                Vector2 V(float x,float y) => new Vector2(x*k,y*k);
                void Stroke(float x,float y,float a,float b)
                {
                    p.BeginPath(); p.MoveTo(V(x,y)); p.LineTo(V(a,b)); p.Stroke();
                }
                void Arc(float x,float y,float r,float start,float end)
                {
                    p.BeginPath(); p.Arc(V(x,y),r*k,start,end); p.Stroke();
                }
                p.strokeColor=Color.white; p.lineWidth=2*k;
                p.fillColor=strip.shirt;
                p.BeginPath();
                if(strip.motif==5 || strip.motif==6) p.Arc(V(25,24),21*k,0,360);
                else
                {
                    float corner=strip.motif%2==0 ? 5 : 12;
                    p.MoveTo(V(3,corner)); p.LineTo(V(25,2)); p.LineTo(V(47,corner));
                    p.LineTo(V(43,32)); p.LineTo(V(25,48)); p.LineTo(V(7,32));
                }
                p.ClosePath(); p.Fill(); p.Stroke();
                p.strokeColor=strip.trim; p.lineWidth=4*k;
                switch(strip.motif)
                {
                    case 0:
                        for(int j=0;j<3;j++) Stroke(16+j*9,21-j*5,16+j*9,33-j*3);
                        break;
                    case 1:
                        for(int j=0;j<3;j++) Stroke(13+j*9,31,19+j*9,16);
                        break;
                    case 2:
                        for(int y=22;y<=30;y+=8)
                        {
                            p.BeginPath(); p.MoveTo(V(11,y)); p.LineTo(V(21,y-6));
                            p.LineTo(V(29,y)); p.LineTo(V(39,y-6)); p.Stroke();
                        }
                        break;
                    case 3:
                        Arc(25,24,11,180,360); Stroke(14,24,14,31); Stroke(36,24,36,31);
                        Stroke(25,22,25,36); break;
                    case 4:
                        Stroke(20,35,29,12); Stroke(23,28,36,20); Stroke(22,30,14,19); break;
                    case 5:
                        Arc(19,28,5,0,360); Arc(31,19,5,0,360); break;
                    case 6:
                        Arc(25,24,13,15,165); Arc(25,24,13,195,345);
                        Stroke(14,24,36,24); Stroke(25,16,25,32); break;
                    default:
                        for(int j=0;j<3;j++) Arc(25,27,4+j*5,155,385);
                        break;
                }
            };
            return mark;
        }
    }
}
