using UnityEngine;

namespace Touchline.Presentation
{
    internal sealed partial class MatchPlayer
    {
        public readonly Transform head;
        static Color Shade(Color a,float light) => new Color(a.r*light,a.g*light,a.b*light);

        // Each section describes cheek width and the front and rear limits of the skull.
        static readonly (float y,float width,float front,float back)[] profile={
            (.566f,.006f,.103f,.091f),(.571f,.032f,.122f,.052f),
            (.587f,.061f,.134f,.006f),(.611f,.087f,.139f,-.031f),
            (.644f,.101f,.144f,-.066f),(.671f,.113f,.146f,-.089f),
            (.701f,.116f,.146f,-.102f),(.732f,.115f,.148f,-.109f),
            (.764f,.117f,.144f,-.105f),(.799f,.109f,.132f,-.092f),
            (.833f,.081f,.101f,-.062f),(.853f,.035f,.059f,-.016f),(.857f,.003f,.023f,.019f)
        };
        float jawScale;
        static float Curve(float a,float b,float c,float d,float t) =>
            b+.5f*t*((c-a)+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));

        (float width,float front,float back) Section(float y)
        {
            int i=0;
            while(i<profile.Length-2 && y>profile[i+1].y) i++;
            var a=profile[Mathf.Max(0,i-1)]; var b=profile[i];
            var c=profile[i+1]; var d=profile[Mathf.Min(i+2,profile.Length-1)];
            float t=Mathf.InverseLerp(b.y,c.y,y);
            float w=Curve(a.width,b.width,c.width,d.width,t);
            return (w*(1+jawScale*Mathf.Clamp01((.69f-y)/.08f)),
                Curve(a.front,b.front,c.front,d.front,t),Curve(a.back,b.back,c.back,d.back,t));
        }

        static float Bell(float x,float radius) => Mathf.Exp(-x*x/(radius*radius));
        // Sculpt the nose, lips, cheekbones and sockets into the same continuous surface.
        static float Surface(float x,float y,float front,float back,float facing)
        {
            float z=(front+back)*.5f+(front-back)*.5f*facing;
            if(facing<=0) return z;
            float u=Mathf.Abs(x);
            float nose=Bell(x,.013f)*(.012f*Bell(y-.654f,.014f)+.011f*Bell(y-.672f,.033f));
            float eye=Bell(u-.047f,.029f);
            float lips=Bell(x,.031f)*(.004f*Bell(y-.619f,.008f)-.002f*Bell(y-.605f,.006f));
            float cheek=eye*(.002f*Bell(y-.669f,.017f)-.001f*Bell(y-.696f,.018f)+.0015f*Bell(y-.717f,.014f));
            return z+facing*(nose+lips+cheek);
        }

        // Conform facial linework to the actual mesh profile in every view.
        void OnFace(float x,float y,float offset,Color tint)
        {
            var row=Section(y);
            float f=Mathf.Sqrt(Mathf.Max(0,1-x*x/(row.width*row.width)));
            Vertex(x,y,Surface(x,y,row.front,row.back,f)+offset,tint);
        }
        void Stroke(Color tint,int side,float offset,params (float x,float y,float width)[] keys)
        {
            for(int i=0;i<keys.Length-1;i++)
            {
                var a=keys[Mathf.Max(i-1,0)]; var b=keys[i];
                var c=keys[i+1]; var d=keys[Mathf.Min(i+2,keys.Length-1)];
                for(int n=i==0 ? 0 : 1;n<=5;n++)
                {
                    float t=n*.2f;
                    float x=Curve(a.x,b.x,c.x,d.x,t)*side;
                    float y=Curve(a.y,b.y,c.y,d.y,t);
                    float w=Mathf.Max(.00004f,Curve(a.width,b.width,c.width,d.width,t));
                    int k=points.Count;
                    OnFace(x,y-w,offset,tint);
                    OnFace(x,y+w,offset,tint);
                    if(i==0 && n==0) continue;
                    if(side>0) Quad(k-2,k,k+1,k-1); else Quad(k-1,k+1,k,k-2);
                }
            }
        }
        void Disc(Color tint,float x,float y,float w,float h,float offset)
        {
            int start=points.Count;
            OnFace(x,y,offset,tint);
            for(int j=0;j<20;j++)
            {
                float a=j*Mathf.PI/10;
                OnFace(x+w*Mathf.Cos(a),y+h*Mathf.Sin(a),offset,tint);
                tris.Add(start); tris.Add(start+1+j); tris.Add(start+1+(j+1)%20);
            }
        }
        void Portrait(Color face,Color hairTone,int style)
        {
            jawScale=style==1 ? .07f : style==2 ? -.055f : 0;
            Color ink=C(0x181529),warm=Shade(face,.76f);
            const int sides=64;
            for(int r=0;r<=48;r++)
            {
                float y=.566f+.291f*r/48;
                var row=Section(y);
                int start=points.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*Mathf.PI*2/sides;
                    float x=row.width*Mathf.Sin(a);
                    float z=Surface(x,y,row.front,row.back,Mathf.Cos(a));
                    float shade=.87f+.13f*Mathf.Clamp01((y-.568f)/.056f);
                    Vertex(x,y,z,Shade(face,shade));
                    int k=start+j,v=start+(j+1)%sides;
                    if(r>0) Quad(k-sides,v-sides,v,k);
                }
            }
            Stroke(Color.Lerp(face,C(0x5d2329),.82f),1,.0009f,
                (-.028f,.62f,0),(-.018f,.618f,.001f),(0,.617f,.0013f),(.018f,.6185f,.001f),(.029f,.622f,0));
            Stroke(warm,1,.0008f,(-.013f,.61f,0),(0,.609f,.0012f),(.012f,.61f,0));
            for(int s=-1;s<=1;s+=2)
            {
                float e=.112f*s;
                Form(face,(.644f,.006f,.008f,e,.018f),(.65f,.012f,.016f,e,.018f),
                    (.682f,.021f,.021f,e,.012f),(.695f,.018f,.018f,e,.012f),(.702f,.01f,.013f,e,.013f));
                Form(warm,(.657f,.005f,.003f,e,.035f),(.684f,.012f,.006f,e,.031f),(.693f,.005f,.004f,e,.029f));
                Form(Shade(face,.78f),(.661f,.003f,.006f,s*.128f,.014f),
                    (.682f,.006f,.013f,s*.128f,.012f),(.691f,.003f,.009f,s*.125f,.011f));
                Stroke(Shade(face,.60f),s,.0012f,(.004f,.646f,0),(.009f,.647f,.001f),(.014f,.648f,0));
                Stroke(warm,s,.001f,(.016f,.692f,0),(.042f,.702f,.01f),(.068f,.709f,.009f),(.078f,.702f,0));
                Stroke(C(0xfff7ed),s,.0016f,(.019f,.686f,0),(.031f,.69f,.007f),
                    (.047f,.692f,.011f),(.061f,.695f,.011f),(.074f,.701f,0));
                float x=s*.046f;
                Disc(ink,x,.692f,.0128f,.012f,.0036f);
                Disc(style==2 ? C(0x1b8190) : C(0x99502c),x,.691f,.0104f,.0097f,.0043f);
                Disc(ink,x,.693f,.0061f,.0078f,.0049f);
                Disc(Color.white,x+.004f,.696f,.0031f,.0032f,.0055f);
                Disc(C(0xffeabc),x-.004f,.686f,.0012f,.001f,.0055f);
                Stroke(ink,s,.0059f,(.018f,.686f,0),(.033f,.699f,.0019f),(.053f,.704f,.003f),
                    (.068f,.704f,.003f),(.08f,.701f,0));
                Stroke(Shade(face,.47f),s,.0018f,(.049f,.681f,0),(.063f,.685f,.0008f),(.073f,.695f,0));
                float brow=.71f+.0009f*style;
                Stroke(Color.Lerp(hairTone,ink,.4f),s,.0016f,(.014f,brow,0),(.023f,brow+.003f,.004f),
                    (.049f,.724f,.0051f),(.069f,.73f,.0033f),(.085f,.727f,0));
            }
            Hair(hairTone,style);
        }

        // Blend the temple hairline down to the nape around an ellipsoidal skull.
        void Hair(Color tint,int style)
        {
            float volume=style==1 ? .145f : .164f;
            var gloss=Color.Lerp(tint,C(0x879cc7),.24f);
            const int sides=64;
            for(int r=0;r<=16;r++)
            {
                float t=r/16f;
                int start=points.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*Mathf.PI*2/sides;
                    float f=Mathf.Cos(a);
                    float hairline=.614f+.156f*Mathf.SmoothStep(0,1,(f+.8f)/1.58f);
                    hairline+=.006f*Mathf.Sin(7*a)+.003f*Mathf.Sin(13*a);
                    float angle=Mathf.Lerp(Mathf.Asin((hairline-.725f)/volume),1.569f,t);
                    float radius=Mathf.Cos(angle)*(1+.015f*Mathf.Sin(11*a+t*5));
                    float x=.129f*Mathf.Sin(a)*radius;
                    float y=.725f+volume*Mathf.Sin(angle);
                    float z=.019f+.143f*radius*f;
                    Vertex(x,y,z,Color.Lerp(Shade(tint,.64f),tint,Mathf.Min(1,t*2)));
                    int k=start+j,v=start+(j+1)%sides;
                    if(r>0) Quad(k-sides,v-sides,v,k);
                }
            }
            if(style==1)
            {
                for(int i=0;i<18;i++)
                {
                    float a=i*Mathf.PI/9;
                    float x=.093f*Mathf.Sin(a),z=.02f+.105f*Mathf.Cos(a);
                    Form(tint,(.77f,.022f,.022f,x,z),(.795f,.035f,.034f,x,z),
                        (.825f,.035f,.036f,x*.88f,z*.91f),(.85f,.024f,.023f,x*.79f,z*.83f),
                        (.858f,.01f,.01f,x*.76f,z*.79f));
                }
                return;
            }
            float sweep=style==3 ? -1 : 1;
            for(int s=-1;s<=1;s+=2)
            {
                Lock(new Vector3(s*.05f,.824f,.03f),new Vector3(s*.119f,.776f,.078f),
                    new Vector3(s*.111f,.681f,.061f),.022f,tint,gloss);
                for(int j=0;j<4;j++)
                    Lock(new Vector3(s*.03f,.842f,.042f),new Vector3(s*(.107f-j*.008f),.80f+j*.012f,-.033f),
                        new Vector3(s*(.092f-j*.014f),.71f+j*.029f,-.061f-j*.018f),.024f,tint,gloss);
            }
            for(int j=-3;j<=3;j++)
            {
                float x=j*.029f;
                float end=style==4 ? .771f+.005f*j : .736f+.001f*j*j+(j%2)*.014f;
                if(j==0 && style==2) end=.706f;
                Lock(new Vector3(x*.64f-.038f*sweep,.843f,.058f),
                    new Vector3(x*.94f-.029f*sweep,.858f,.19f-j*j*.005f),
                    new Vector3(x+.024f*sweep,end,.155f-.0055f*j*j),.033f,tint,gloss);
            }
            for(int j=-2;j<=2;j++)
            {
                float x=j*.041f;
                Lock(new Vector3(x*.52f,.847f,-.068f),new Vector3(x-.042f*sweep,.925f-j*j*.005f,.028f),
                    new Vector3(x-.052f*sweep,.847f+j*.01f,.113f),.041f,tint,gloss);
            }
            for(int j=0;j<6;j++)
            {
                float z=.025f*j;
                Lock(new Vector3(.068f*sweep,.821f,z*.79f),
                    new Vector3(-.012f*sweep,.923f-.0023f*j*j,z),
                    new Vector3(-.125f*sweep,.79f+.01f*Mathf.Sin(j*2),z-.082f),.029f,tint,gloss);
            }
        }

        void Lock(Vector3 root,Vector3 bend,Vector3 tip,float width,Color tint,Color gloss)
        {
            const int sides=10;
            Vector3 normal=(bend-new Vector3(0,.724f,.02f)).normalized;
            Vector3 across=Vector3.Cross(tip-root,normal).normalized;
            for(int r=0;r<=10;r++)
            {
                float t=r*.1f;
                Vector3 axis=Vector3.Lerp(bend-root,tip-bend,t).normalized;
                Vector3 ridge=Vector3.Cross(across,axis).normalized;
                Vector3 p=Vector3.Lerp(Vector3.Lerp(root,bend,t),Vector3.Lerp(bend,tip,t),t);
                float thickness=width*(.012f+Mathf.Sin(.55f+2.59f*t))*(1-.34f*t);
                int start=points.Count;
                for(int j=0;j<sides;j++)
                {
                    float a=j*Mathf.PI*2/sides;
                    var v=p+thickness*(across*Mathf.Sin(a)+ridge*(.55f*Mathf.Cos(a)));
                    float shine=Bell(t-.42f,.19f)*Mathf.Max(0,Mathf.Cos(a));
                    Vertex(v.x,v.y,v.z,Color.Lerp(tint,gloss,shine));
                    int k=start+j,next=start+(j+1)%sides;
                    if(r>0) Quad(k-sides,next-sides,next,k);
                }
            }
        }
    }
}
