using System.Collections.Generic;
using UnityEngine;

namespace Touchline.Presentation
{
    // Local coordinates in metres. Each bone owns one coloured mesh, including kit details.
    internal sealed partial class MatchPlayer
    {
        readonly List<Vector3> points=new();
        readonly List<Color> colors=new();
        readonly List<int> tris=new();
        readonly List<Mesh> meshes;
        readonly Material material;

        public readonly Transform torso;
        public readonly Transform[] boots=new Transform[2];
        public readonly Transform[] forearms=new Transform[2];
        static Color C(uint rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        static readonly uint[] skin={0xd28a5c,0x955238,0xf2ae78,0x713b2a,0xbb6947};
        static readonly uint[] hair={0x241830,0x42232a,0x141932,0x222336,0x9c5526};
        static readonly int[] digits={119,36,93,109,46,107,123,37,127,111};
        static Transform Joint(Transform parent,string name,float x,float y,float z=0)
        {
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition=new Vector3(x,y,z);
            return t;
        }
        Mesh Finish(Transform t)
        {
            var mesh=new Mesh {name="Kit / "+t.name};
            if(t==head)
            {
                for(int i=0;i<colors.Count;i++)
                {
                    var c=colors[i];
                    c.a=.6f;
                    colors[i]=c;
                }
            }
            mesh.SetVertices(points); mesh.SetColors(colors); mesh.SetTriangles(tris,0);
            mesh.RecalculateNormals();
            meshes.Add(mesh);
            Attach(t,mesh);
            points.Clear(); colors.Clear(); tris.Clear();
            return mesh;
        }
        void Attach(Transform t,Mesh mesh)
        {
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
        Color bodySkin;
        void Vertex(float x,float y,float z,Color color)
        {
            if(color==bodySkin) color.a=.66f;
            points.Add(new Vector3(x,y,z)); colors.Add(color.linear);
        }
        void Quad(int a,int b,int c,int d)
        {
            tris.Add(a); tris.Add(b); tris.Add(c);
            tris.Add(a); tris.Add(c); tris.Add(d);
        }

        // Loft elliptical sections. Each row is height, width radius, depth radius and offsets.
        void Form(Color tint,params (float y,float w,float r,float x,float z)[] rows)
        {
            int n=rows[0].w>.08f ? 32 : rows[0].w>.028f ? 20 : 12;
            int first=points.Count;
            foreach(var row in rows)
            {
                int start=points.Count;
                for(int k=0;k<n;k++)
                {
                    float a=k*(Mathf.PI*2/n);
                    Vertex(row.x+row.w*Mathf.Sin(a),row.y,row.z+row.r*Mathf.Cos(a),tint);
                    int u=start+k,v=start+(k+1)%n;
                    if(start>first) Quad(u-n,v-n,v,u);
                }
            }
            // Split cap vertices so flat ends cannot bend the normals of curved sides.
            for(int i=0;i<n;i++)
            {
                points.Add(points[first+i]); colors.Add(colors[first+i]);
            }
            first=points.Count-n;
            for(int i=0;i<n;i++)
            {
                points.Add(points[first-n+i]); colors.Add(colors[first-n+i]);
            }
            int end=points.Count-n;
            for(int k=1;k<n-1;k++)
            {
                tris.Add(first); tris.Add(first+k+1); tris.Add(first+k);
                tris.Add(end); tris.Add(end+k); tris.Add(end+k+1);
            }
        }
        static readonly (float y,float w,float r,float x,float z)[] jersey={
            (.012f,.18f,.123f,0,0),(.055f,.181f,.119f,0,0),(.078f,.167f,.107f,0,0),
                (.092f,.178f,.113f,0,0),(.113f,.172f,.106f,0,.003f),(.126f,.169f,.111f,0,.001f),
                (.148f,.166f,.103f,0,0),(.166f,.165f,.109f,0,.002f),(.182f,.169f,.104f,0,0),
                (.225f,.183f,.111f,0,0),
                (.304f,.202f,.123f,0,0),(.407f,.222f,.126f,0,.006f),(.471f,.214f,.109f,0,0),
                (.501f,.187f,.107f,0,0),(.524f,.093f,.078f,0,0)
        };

        // Subdivide long kit graphics, then drape their edges around the same shirt sections.
        void Detail(Color tint,float side,float layer,params (float x,float y)[] path)
        {
            void Place(Vector2 p)
            {
                int i=1;
                while(i<jersey.Length-1 && jersey[i].y<p.y) i++;
                var a=jersey[i-1]; var b=jersey[i];
                float f=Mathf.InverseLerp(a.y,b.y,p.y);
                float u=p.x/Mathf.Lerp(a.w,b.w,f);
                float z=Mathf.Lerp(a.z,b.z,f)+Mathf.Lerp(a.r,b.r,f)*Mathf.Sqrt(Mathf.Max(0,1-u*u));
                Vertex(side*p.x,p.y,z+layer,tint);
            }
            void Patch(Vector2 a,Vector2 b,Vector2 c,int level)
            {
                if(level>0)
                {
                    var ab=(a+b)*.5f; var bc=(b+c)*.5f; var ca=(a+c)*.5f;
                    Patch(a,ab,ca,level-1); Patch(ab,b,bc,level-1);
                    Patch(ca,bc,c,level-1); Patch(ab,bc,ca,level-1);
                    return;
                }
                int k=points.Count;
                Place(a); Place(b); Place(c);
                bool ccw=((b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x))*side>0;
                tris.Add(k); tris.Add(k+(ccw ? 1 : 2)); tris.Add(k+(ccw ? 2 : 1));
            }
            Vector2 Pt(int i) => new Vector2(path[i].x,path[i].y);
            for(int i=1;i<path.Length-1;i++)
                Patch(Pt(0),Pt(i),Pt(i+1),path[0].y>.35f && path[0].y<.5f && layer>.003f ? 1 : 2);
        }

        void Mark(float x,float y,float z,float w,float h,float tilt,Color color)
        {
            int k=points.Count;
            Vertex(x-w,y-h-tilt,z,color); Vertex(x+w,y-h+tilt,z,color);
            Vertex(x+w,y+h+tilt,z,color); Vertex(x-w,y+h-tilt,z,color);
            if(z>0) Quad(k,k+1,k+2,k+3); else Quad(k+3,k+2,k+1,k);
        }
        // Share the print across portraits and matches. Keep a clear border
        // for the clamped UVs outside the number on the shirt.
        static readonly Texture2D[] prints=new Texture2D[100];
        internal static Texture2D ShirtPrint(int number)
        {
            if(prints[number]) return prints[number];
            const int size=128;
            var pixels=new byte[size*size];
            void Draw(int digit,int centre)
            {
                for(int segment=0;segment<7;segment++)
                {
                    if((digits[digit] & (1<<segment))==0) continue;
                    bool bar=segment%3==0;
                    int x=centre+(bar ? 0 : segment%3==1 ? -18 : 18);
                    int y=bar ? 112-segment/3*48 : segment<3 ? 88 : 40;
                    int dx=bar ? 24 : 6,dy=bar ? 6 : 24;
                    for(int row=y-dy;row<y+dy;row++)
                        for(int col=x-dx;col<x+dx;col++) pixels[row*size+col]=255;
                }
            }
            if(number>=10) Draw(number/10,35);
            Draw(number%10,number>=10 ? 93 : 64);
            var print=new Texture2D(size,size,TextureFormat.R8,false,true) {wrapMode=TextureWrapMode.Clamp};
            print.LoadRawTextureData(pixels);
            print.Apply(false,true);
            return prints[number]=print;
        }
        void Digit(int number,float x,float size,Color tint)
        {
            for(int i=0;i<7;i++)
            {
                if((digits[number]&(1<<i))==0) continue;
                bool bar=i%3==0;
                float ox=bar ? 0 : (i%3==1 ? -1 : 1)*size*.48f;
                float oy=bar ? 1-i/3 : i<3 ? .5f : -.5f;
                Mark(x+ox,.333f+oy*size,-.133f,(bar ? .63f : .15f)*size,
                    (bar ? .15f : .56f)*size,0,tint);
            }
        }
        readonly Mesh shirtMesh;
        readonly List<Vector3> shirtPoints;
        readonly int numberOffset;
        int number;
        readonly Color numberInk;

        // Reserve the same vertices for all shirt numbers so a substitution needs
        // neither another draw call nor a rebuilt rig. Unused bars have zero area.
        void Number(int id)
        {
            int start=points.Count;
            Color white=numberInk,ink=C(0x101a32);
            if(id==7)
            {
                Mark(0,.397f,-.134f,.085f,.022f,0,white);
                Mark(.036f,.297f,-.135f,.022f,.086f,0,white);
                int k=points.Count-4;
                points[k]+=Vector3.left*.076f; points[k+1]+=Vector3.left*.076f;
            }
            else if(id>=10) { Digit(id/10,-.052f,.085f,white); Digit(id%10,.055f,.085f,white); }
            else Digit(id,0,.105f,id==1 ? ink : white);
            while(points.Count-start<14*4) Mark(0,.333f,-.133f,0,0,0,white);
        }

        public void BindNumber(int shirt)
        {
            if(number==shirt || shirt<1 || shirt>99) return;
            number=shirt;
            Number(shirt);
            for(int i=0;i<points.Count;i++) shirtPoints[numberOffset+i]=points[i];
            points.Clear(); colors.Clear(); tris.Clear();
            shirtMesh.SetVertices(shirtPoints);
            shirtMesh.RecalculateNormals();
        }

        public MatchPlayer(Transform root,int id,bool away,Material cloth,List<Mesh> cache,
            Transform[] legs,Transform[] knees,Transform[] arms,int slot,Mesh[] portraits,ClubStrip strip)
        {
            var actor=root; material=cloth; meshes=cache;
            bool keeper=id==1;
            int variant=(id+(away ? 3 : 0))%skin.Length;
            if(away && id==4) variant=1;
            Color face=C(skin[variant]),cut=C(hair[variant]),ink=C(0x101a32),white=C(0xfff7e6);
            bodySkin=face;
            Color shirt=keeper ? C(away ? 0xffbc16u : 0x944af2u) : C(away ? 0xe72a3au : 0x10569bu);
            Color trim=keeper ? ink : away ? white : C(0x34f1d3);
            Color shorts=keeper ? ink : away ? white : C(0x102343);
            numberInk=strip.Active && !keeper ? strip.Number : white;
            if(strip.Active && !keeper)
            {
                shirt=strip.shirt;
                trim=strip.trim;
                shorts=ink;
            }
            Color boot=C(id%3==1 ? 0xffcf39u : id%3==2 ? 0xf76453u : 0xe2f7fbu);
            torso=Joint(actor,"Spine",0,.962f);
            Form(shorts,(-.127f,.172f,.114f,0,-.01f),(-.047f,.19f,.129f,0,-.012f),(.065f,.154f,.102f,0,0));
            Color panel=Color.Lerp(shirt,ink,.62f);
            int shirtStart=points.Count;
            Form(shirt,jersey);
            for(int n=shirtStart;n<points.Count;n++)
            {
                var colour=colors[n];
                float lateral=Mathf.Abs(points[n].x);
                colour.a=(lateral>.172f ? 241 : lateral>.144f ? 245 : n%2==0 ? 248 : 250)/255f;
                colors[n]=colour;
            }
            Form(trim,(.015f,.182f,.126f,0,0),(.029f,.183f,.125f,0,0));
            Form(face,(.49f,.072f,.068f,0,0),(.55f,.057f,.057f,0,0),(.61f,.055f,.052f,0,-.004f));
            Form(panel,(.498f,.122f,.113f,0,0),(.53f,.095f,.087f,0,0),(.542f,.083f,.081f,0,0));
            Form(trim,(.527f,.099f,.093f,0,0),(.539f,.09f,.087f,0,0));
            for(int i=-1;i<=1;i+=2)
            {
                Detail(trim,i,.003f,(0,.452f),(.08f,.513f),(.102f,.508f),(0,.424f));
                Detail(panel,i,.005f,(0,.472f),(.08f,.512f),(0,.452f));
                // Shoulder slash, side darts and diagonal creases at the waistband.
                Detail(trim,i,.006f,(.083f,.504f),(.135f,.494f),(.17f,.478f),(.147f,.471f));
                Detail(panel,i,.003f,(.143f,.346f),(.188f,.409f),(.166f,.298f),(.142f,.23f));
                Detail(panel,i,.003f,(.151f,.209f),(.134f,.188f),(.103f,.168f),(.143f,.203f));
                Detail(Shade(shirt,1.28f),i,.003f,(.158f,.158f),(.115f,.129f),(.045f,.113f),(.127f,.144f));
                Detail(panel,i,.0032f,(.131f,.093f),(.07f,.079f),(.028f,.082f),(.095f,.102f));
                Detail(trim,i,.003f,(0,.254f),(.134f,.3f),(.126f,.275f),(0,.225f));
                Detail(panel,i,.003f,(0,.215f),(.119f,.264f),(.103f,.241f),(0,.198f));
            }
            // Glasswater lighthouse and Kilnbridge chevrons.
            Detail(ink,1,.0035f,(.052f,.418f),(.082f,.428f),(.112f,.418f),(.107f,.377f),(.082f,.355f),(.057f,.377f));
            Detail(trim,1,.0044f,(.057f,.414f),(.082f,.423f),(.107f,.414f),(.102f,.38f),(.082f,.362f),(.062f,.38f));
            if(away)
            {
                Detail(ink,1,.0053f,(.063f,.393f),(.082f,.411f),(.101f,.393f),(.082f,.374f));
                Detail(white,1,.0065f,(.069f,.394f),(.082f,.404f),(.095f,.394f),(.082f,.398f));
            }
            else
            {
                Detail(ink,1,.0053f,(.074f,.383f),(.079f,.404f),(.085f,.404f),(.091f,.383f));
                Detail(ink,1,.0062f,(.068f,.407f),(.082f,.417f),(.096f,.407f));
                Detail(ink,1,.0062f,(.066f,.382f),(.099f,.382f),(.082f,.37f));
            }
            for(int n=0;n<3;n++) Detail(white,-1,.0035f,(.059f+n*.013f,.388f),(.066f+n*.013f,.406f),(.074f+n*.013f,.406f),(.067f+n*.013f,.388f));
            Mark(0,.461f,-.121f,.064f,.006f,0,trim);
            numberOffset=points.Count;
            number=id;
            Number(id);
            shirtPoints=new List<Vector3>(points);
            shirtMesh=Finish(torso);
            head=Joint(torso,"Head",0,.558f,0);
            // Reuse immutable geometry. Every actor still has its own head transform.
            if(portraits[variant]) Attach(head,portraits[variant]);
            else
            {
                Portrait(face,cut,variant);
                for(int n=0;n<points.Count;n++) points[n]-=Vector3.up*.558f;
                portraits[variant]=Finish(head);
            }
            for(int j=0;j<2;j++)
            {
                int k=slot*2+j;
                float side=j*2-1;
                var hip=legs[k]=Joint(actor,"Thigh",side*.104f,.901f);
                Form(face,(-.424f,.043f,.05f,0,.013f),(-.39f,.064f,.068f,0,.014f),(-.356f,.063f,.068f,0,.012f),(-.294f,.078f,.088f,0,.009f),(-.236f,.086f,.099f,0,.006f),(-.14f,.089f,.103f,0,0));
                Form(shorts,(-.216f,.094f,.116f,0,0),(-.09f,.098f,.12f,0,0),(.064f,.082f,.106f,0,0));
                Form(shirt,(-.218f,.095f,.118f,0,0),(-.195f,.096f,.119f,0,0));
                Finish(hip);
                var lower=knees[k]=Joint(hip,"Shin",0,-.379f,.008f);
                Form(face,(-.129f,.057f,.069f,0,-.012f),(-.029f,.066f,.071f,0,.004f),(.028f,.055f,.063f,0,.003f));
                Form(shirt,(-.434f,.043f,.048f,0,0),(-.356f,.038f,.043f,0,-.006f),(-.276f,.049f,.056f,0,-.012f),(-.194f,.065f,.076f,0,-.019f),(-.15f,.066f,.076f,0,-.016f),(-.083f,.061f,.066f,0,-.011f));
                Form(trim,(-.124f,.065f,.073f,0,-.012f),(-.091f,.064f,.069f,0,-.011f));
                Finish(lower);
                boots[j]=Joint(lower,"Boot",0,-.41f);
                Form(ink,(-.509f,.058f,.143f,0,.064f),(-.484f,.062f,.146f,0,.064f));
                Form(boot,(-.487f,.062f,.147f,0,.065f),(-.444f,.056f,.129f,0,.052f),(-.398f,.046f,.068f,0,0));
                Form(ink,(-.46f,.061f,.14f,0,.06f),(-.45f,.058f,.136f,0,.057f));
                for(int n=0;n<points.Count;n++) points[n]+=Vector3.up*.41f;
                Finish(boots[j]);
                var arm=arms[k]=Joint(torso,"Sleeve",side*.214f,.458f);
                Form(face,(-.315f,.045f,.047f,0,0),(-.215f,.058f,.064f,0,0),(-.111f,.06f,.063f,0,0));
                Form(shirt,(-.18f,.072f,.083f,0,0),(-.083f,.071f,.083f,0,0),(-.036f,.069f,.085f,-.004f*side,0),(.007f,.057f,.072f,-.013f*side,0),(.026f,.042f,.052f,-.028f*side,0),(.036f,.018f,.027f,-.043f*side,0));
                Form(trim,(-.183f,.073f,.085f,0,0),(-.154f,.075f,.088f,0,0));
                Form(panel,(-.159f,.075f,.089f,0,0),(-.14f,.076f,.09f,0,0));
                if(id==7 && j==0) Form(boot,(-.129f,.079f,.092f,0,0),(-.068f,.081f,.096f,0,0));
                Finish(arm);
                var elbow=forearms[j]=Joint(arm,"Elbow",0,-.29f);
                Form(keeper ? shirt : face,(-.25f,.032f,.037f,0,0),(-.101f,.052f,.048f,0,0),(.02f,.044f,.045f,0,0));
                Form(white,(-.254f,.036f,.038f,0,0),(-.222f,.037f,.039f,0,0));
                float glove=keeper ? .066f : .032f;
                Color palm=keeper ? trim : face;
                Form(palm,(-.334f,glove*.77f,.047f,0,.01f),(-.295f,glove*.82f,.051f,0,.005f),(-.246f,.031f,.035f,0,0));
                Form(palm,(-.335f,.01f,.012f,-side*.037f,.052f),(-.297f,.019f,.021f,-side*.024f,.048f),(-.273f,.013f,.012f,0,.036f));
                for(int finger=0;finger<4;finger++)
                {
                    float z=-.022f+finger*.019f;
                    float tip=-.396f+.004f*(finger-2)*(finger-2);
                    float curl=-side*(.027f-.004f*finger);
                    Form(palm,(tip,.003f,.004f,curl,z+.004f),(tip+.006f,.008f,.009f,curl,z+.003f),
                        (tip+.024f,.009f,.009f,curl*.48f,z),(-.344f,.011f,.01f,0,z),(-.318f,.012f,.011f,0,z));
                }
                Finish(elbow);
            }
            points.TrimExcess(); colors.TrimExcess(); tris.TrimExcess();
        }
    }
}
