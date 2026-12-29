using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        enum FootballScene { None, Training, Lockers, Interview }

        // The scenery stays cached while the two actors move in the transparent portrait.
        static VisualElement FootballBackdrop(FootballScene scene)
        {
            var set=new VisualElement {name=scene.ToString()+"Set",pickingMode=PickingMode.Ignore};
            set.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                float sx=set.contentRect.width/400,sy=set.contentRect.height/216;
                Vector2 V(float x,float y)=>new Vector2(x*sx,y*sy);
                Color32 C(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
                void Box(int color,float x,float y,float w,float h)
                {
                    p.fillColor=C(color); p.BeginPath(); p.MoveTo(V(x,y)); p.LineTo(V(x+w,y));
                    p.LineTo(V(x+w,y+h)); p.LineTo(V(x,y+h)); p.ClosePath(); p.Fill();
                }
                void Line(int color,float width,float x,float y,float a,float b)
                {
                    p.strokeColor=C(color); p.lineWidth=width*sy;
                    p.BeginPath(); p.MoveTo(V(x,y)); p.LineTo(V(a,b)); p.Stroke();
                }
                void Dot(int color,float x,float y,float r)
                {
                    p.fillColor=C(color); p.BeginPath(); p.Arc(V(x,y),r*sy,0,360); p.Fill();
                }
                if(scene==FootballScene.Training)
                {
                    Box(0x59B6EE,0,0,400,115);
                    for(int i=0;i<8;i++) Box(0xA2DFFA,0,42+7*i,400,1+i);
                    for(int i=0;i<5;i++)
                    {
                        int x=i*89;
                        Box(0xEFFBFF,x,23+i%3*13,52,4);
                        Box(0xEFFBFF,x+17,19+i%3*13,23,4);
                        Box(0x699AAA,x,77-i%3*7,65,38);
                        Box(0x467287,x+42,77-i%3*7,22,38);
                        for(int j=0;j<4;j++) Box(0xB3D8DC,x+4+9*j,82-i%3*7,4,7);
                    }
                    for(int i=0;i<31;i++)
                    {
                        Dot(0x176578,i*14,99,13+i%4*3);
                        Dot(0x399576,i*14-4,93,9+i%4*3);
                    }
                    foreach(int pole in new[]{32,353})
                    {
                        Box(0x324965,pole,33,4,81);
                        Box(0x294259,pole-16,24,36,17);
                        for(int j=0;j<10;j++) Dot(0xFFFADE,pole-12+7*(j%5),29+7*(j/5),2.6f);
                    }
                    Box(0x23537D,0,104,400,12);
                    Box(0x82C457,0,116,400,100);
                    for(int i=0;i<4;i++) Box(0x57AE55,0,119+i*i*8,400,4+3*i);
                    Line(0xE4FFC3,2,0,140,400,140);
                    Line(0xE4FFC3,3,186,140,135,216);
                    for(int i=0;i<=10;i++) Line(0xBDDCDE,1,162+i*8,94,162+i*8,125);
                    for(int i=0;i<4;i++) Line(0xBDDCDE,1,162,95+7*i,242,95+7*i);
                    Box(0xFFFFFF,160,92,84,3); Box(0xFFFFFF,160,92,3,34); Box(0xFFFFFF,241,92,3,34);
                    foreach(int x in new[]{20,198,375})
                    {
                        Box(0xFF6726,x-7,155,14,3);
                        Line(0xFF6726,7,x,144,x,155);
                        Box(0xFFFFFF,x-4,148,8,3);
                    }
                }
                else if(scene==FootballScene.Lockers)
                {
                    Box(0x142038,0,0,400,216);
                    for(int i=0;i<5;i++)
                    {
                        int x=40+80*i;
                        Box(0x774735,x-39,0,78,205);
                        Box(0xB3764C,x-38,0,75,28);
                        Box(0x332837,x-34,33,68,136);
                        Box(0x493543,x-32,48,64,110);
                        Box(0xFFDB97,x-30,33,60,3);
                        Box(0x151D32,x-22,5,44,18);
                        Box(0xDA965E,x-38,169,76,6);
                        Line(0xCFB69D,2,x,38,x,54);
                        Line(0xCFB69D,2,x,50,x-19,61);
                        Line(0xCFB69D,2,x,50,x+19,61);
                        Line(0x119497,17,x-25,80,x-15,63);
                        Line(0x119497,17,x+25,80,x+15,63);
                        Box(0x0D727F,x-19,59,38,69);
                        Box(0x109297,x-19,59,31,63);
                        Box(0xFFDC80,x-10,59,20,4);
                        if(i==2)
                        {
                            Line(0xE0FCED,4,x-9,77,x+8,77);
                            Line(0xE0FCED,4,x+8,77,x-3,101);
                        }
                        else
                        {
                            Box(0xE0FCED,x-8,76,4,24);
                            if(i==0) Box(0xE0FCED,x+5,76,4,24);
                            if(i==1 || i==4)
                            {
                                Box(0xE0FCED,x+5,76,4,24);
                                Box(0xE0FCED,x-8,76,17,4);
                                Box(0xE0FCED,x-8,88,17,4);
                                if(i==4) Box(0xE0FCED,x-8,97,17,4);
                                else Box(0x109297,x-8,92,4,8);
                            }
                        }
                        for(int j=0;j<3;j++) Box(0x493543,x-19+j*14,10,9,8);
                    }
                    Box(0xDA965E,0,178,400,7);
                }
                else
                {
                    Box(0x071932,0,0,400,216);
                    for(int i=0;i<36;i++)
                    {
                        int x=34+i%6*67,y=18+i/6*36;
                        bool light=(i+i/6)%2==0;
                        Box(light ? 0xB7D6DC : 0x183D69,x-31,y-16,62,32);
                        int ink=light ? 0x183D69 : 0x7DE5CE;
                        if(light)
                        {
                            Line(ink,5,x-14,y+6,x-4,y-6);
                            Line(ink,5,x-4,y-6,x+4,y+5);
                            Line(ink,5,x+4,y+5,x+14,y-6);
                        }
                        else for(int j=-1;j<=1;j++) Line(ink,5,x-4+j*9,y+6,x+4+j*9,y-6);
                    }
                }
            };
            return set;
        }

        // Move the microphone from the reporter to the player as the question ends.
        static Action<float> Microphone(VisualElement stage)
        {
            var mic=new VisualElement {name="PressMic",pickingMode=PickingMode.Ignore};
            mic.StretchToParentSize(); stage.Add(mic);
            float reach=0;
            mic.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                float k=mic.contentRect.height/216;
                var tip=new Vector2(mic.contentRect.width*Mathf.Lerp(.39f,.61f,reach),(106+18*Mathf.Sin(reach*Mathf.PI))*k);
                var basePoint=new Vector2(.43f*mic.contentRect.width,196*k);
                void Segment(float start,float end,float width,Color32 tint)
                {
                    p.lineWidth=width*k; p.strokeColor=tint; p.BeginPath();
                    p.MoveTo(Vector2.Lerp(tip,basePoint,start)); p.LineTo(Vector2.Lerp(tip,basePoint,end)); p.Stroke();
                }
                Segment(0,1,10,new Color32(12,19,35,255));
                Segment(.17f,.36f,23,new Color32(238,64,64,255));
                Segment(.24f,.28f,15,new Color32(255,255,255,255));
                p.fillColor=new Color32(27,34,55,255);
                p.BeginPath(); p.Arc(tip,13*k,0,360); p.Fill();
            };
            return seconds=>{
                float next=Mathf.SmoothStep(0,1,(seconds-2.18f)/.56f);
                if(next==reach) return;
                reach=next; mic.MarkDirtyRepaint();
            };
        }
    }
}
