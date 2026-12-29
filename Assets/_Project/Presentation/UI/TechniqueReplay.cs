using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void ComparisonToggle(System.Action refresh)
        {
            var w=Week;
            Option("ToggleComparison",w.hideComparisonV1 ? "Show family comparisons" : "Hide family comparisons",()=>{
                if(Week!=w) return;
                w.hideComparisonV1=!w.hideComparisonV1;
                save.Store();
                refresh();
            });
        }

        void FamilyComparison()
        {
            var w=Week;
            if(!w.CanCompare || w.hideComparisonV1) { Draw(); return; }
            Detail("TWO GENERATIONS");
            Text($"Academy trial   /   {w.IntakeScore} of 3 passed","city-tag");
            Text((w.intakeMask&2)!=0 ? "You carried the ball into space." :
                "Keep the ball close as you move a metre upfield.","city-beat");
            var parent=w.parentMomentV1;
            var child=w.trialMomentV1;
            var pair=new VisualElement {name="FamilyClips"};
            pair.style.flexDirection=FlexDirection.Row;
            body.Add(pair);
            int index=0;
            int count=Mathf.Max(parent.frames.Count,child.frames.Count);
            void Lane(TechniqueFilm film,string title,string id,Color pitchColor)
            {
                var field=new VisualElement {name=id};
                field.style.width=Length.Percent(50);
                field.style.paddingRight=3; field.style.paddingLeft=3;
                pair.Add(field);
                ProfileText(field,title,"city-meta");
                var pitch=new VisualElement {pickingMode=PickingMode.Ignore};
                pitch.style.height=220;
                pitch.style.backgroundColor=pitchColor;
                field.Add(pitch);
                ProfileText(field,film.frames.Count==1 ? "Saved still" : film.closing ? "Closing down" : "Dropping off","city-tag");
                var first=film.frames[0];
                float lo=-3000,hi=3000,near=-1600,far=5000;
                foreach(var f in film.frames)
                {
                    lo=Mathf.Min(lo,Mathf.Min(f.playerX,Mathf.Min(f.markerX,f.ballX))-first.playerX-600);
                    hi=Mathf.Max(hi,Mathf.Max(f.playerX,Mathf.Max(f.markerX,f.ballX))-first.playerX+600);
                    near=Mathf.Min(near,Mathf.Min(f.playerY,Mathf.Min(f.markerY,f.ballY))-first.playerY-600);
                    far=Mathf.Max(far,Mathf.Max(f.playerY,Mathf.Max(f.markerY,f.ballY))-first.playerY+600);
                }
                pitch.generateVisualContent+=ctx=>{
                    var pen=ctx.painter2D;
                    float width=pitch.contentRect.width,height=pitch.contentRect.height;
                    float scale=Mathf.Min((width-16)/(hi-lo),(height-16)/(far-near));
                    Vector2 At(int x,int y)=>new Vector2(width/2+(x-first.playerX-(lo+hi)/2)*scale,
                        height/2-(y-first.playerY-(near+far)/2)*scale);
                    void Dot(Vector2 position,float r,Color colour)
                    {
                        pen.fillColor=colour; pen.BeginPath(); pen.Arc(position,r,0,360); pen.Fill();
                    }
                    pen.lineWidth=1;
                    pen.strokeColor=new Color(1,1,1,.18f);
                    for(int n=1;n<4;n++)
                    {
                        pen.BeginPath(); pen.MoveTo(new Vector2(0,n*height/4));
                        pen.LineTo(new Vector2(width,n*height/4)); pen.Stroke();
                    }
                    int end=Mathf.Min(index,film.frames.Count-1);
                    for(int i=0;i<end;i++)
                    {
                        var trail=film.frames[i];
                        Dot(At(trail.playerX,trail.playerY),3,new Color(1,1,1,.65f));
                        Dot(At(trail.markerX,trail.markerY),2,new Color(1,.45f,.27f,.65f));
                    }
                    var frame=film.frames[end];
                    var player=At(frame.playerX,frame.playerY);
                    Dot(player,12,Color.white);
                    Dot(player,10,new Color32(22,103,248,255));
                    Dot(At(frame.markerX,frame.markerY),10,new Color32(255,92,66,255));
                    Dot(At(frame.ballX,frame.ballY),5,new Color32(229,255,54,255));
                };
            }
            Lane(parent,"PARENT","ParentClip",new Color32(11,83,79,255));
            Lane(child,"YOU","ChildClip",new Color32(12,100,81,255));
            Text("Blue   Player      Red   Defender      Lime   Ball","city-meta");
            Text(parent.closing ? "The defender backed off this time. Could you carry forward before choosing a pass?" :
                "The defender stepped in this time. Which shoulder left you a way out?","city-beat");
            bool playing=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)==0;
            var timer=pair.schedule.Execute(()=>{
                index=(index+1)%(count+10);
                foreach(var lane in pair.Children()) lane[1].MarkDirtyRepaint();
            }).Every(100);
            if(!playing) { timer.Pause(); index=count-1; }
            Button control=null;
            control=Option("PlayComparison",playing ? "Pause both" : "Play both",()=>{
                playing=!playing;
                if(playing) { if(index>=count-1) index=0; timer.Resume(); }
                else timer.Pause();
                control.text=playing ? "Pause both" : "Play both";
            });
            Option("FinishComparison","Return to Today",()=>Draw(),true);
            ComparisonToggle(MatchMemories);
        }

        void Watch(TechniqueFilm film,bool archive)
        {
            Detail(archive ? "FAMILY FILM ROOM" : "COACH DEMO");
            Text(TechniqueBook.Names[(int)film.move].ToUpperInvariant(),"city-name");
            if(archive) Text($"Generation {film.generation}   ·   {film.year}   /   Mirrored challenge","city-tag");
            DrawFilm(film);
            Text(film.cue,"city-beat");
            if(archive && Week.CanStudy(film) && string.IsNullOrEmpty(save.fixture))
            {
                Text("This uses your one family lesson. Pass the same booked trial to learn the move.");
                Option("StudyFilm","Open this trial",()=>{
                    if(Week.Study(film)) save.Store();
                    Locker();
                },true);
            }
            Option("FilmBack",archive ? "Back to family" : "Back to techniques",()=>{ if(archive) Family(); else Locker(); });
        }

        void DrawFilm(TechniqueFilm film)
        {
            var frames=film.frames;
            if(frames==null || frames.Count<2) { Text("Written cue only   ·   No recording available"); return; }
            var pitch=new VisualElement { name="TechniqueReplay",pickingMode=PickingMode.Ignore };
            pitch.style.height=190;
            pitch.style.backgroundColor=(Color)new Color32(9,83,73,255);
            body.Add(pitch);
            int index=0;
            bool shot=film.move==Technique.Chip || film.move==Technique.Curl;
            float left=shot ? -4000 : frames[0].playerX-2300;
            float right=shot ? 4000 : frames[0].playerX+2300;
            float bottom=frames[0].playerY-550;
            float top=shot ? 53000 : bottom+4100;
            foreach(var f in frames)
            {
                left=Mathf.Min(left,f.ballX-500,f.markerX-400);
                right=Mathf.Max(right,f.ballX+500,f.markerX+400);
                top=Mathf.Max(top,f.ballY+500);
            }
            pitch.generateVisualContent+=ctx=>{
                var p=ctx.painter2D;
                float w=pitch.contentRect.width,h=pitch.contentRect.height;
                float scale=Mathf.Min((w-24)/(right-left),(h-14)/(top-bottom));
                Vector2 At(float x,float y)=>new Vector2(w*.5f+(x-(left+right)*.5f)*scale,h-7-(y-bottom)*scale);
                void Dot(Vector2 pos,float radius,Color color)
                {
                    p.fillColor=color;
                    p.BeginPath(); p.Arc(pos,radius,0,360); p.Fill();
                }
                p.lineWidth=1;
                p.strokeColor=new Color(1,1,1,.22f);
                p.BeginPath();
                p.MoveTo(new Vector2(0,h*.5f)); p.LineTo(new Vector2(w,h*.5f)); p.Stroke();
                if(shot)
                {
                    p.strokeColor=Color.white; p.lineWidth=3;
                    p.BeginPath(); p.MoveTo(At(-3550,52110)); p.LineTo(At(3550,52110)); p.Stroke();
                }
                int end=Mathf.Min(index,frames.Count-1);
                for(int j=0;j<end;j+=2)
                    Dot(At(frames[j].ballX,frames[j].ballY),2,new Color(1,1,1,.52f));
                var f=frames[end];
                var runner=At(f.playerX,f.playerY);
                Dot(runner,11,Color.white);
                Dot(runner,9,new Color32(23,88,215,255));
                Dot(At(f.markerX,f.markerY),9,new Color32(255,92,66,255));
                var ball=At(f.ballX,f.ballY);
                Dot(ball,6,new Color32(6,31,50,255));
                Dot(ball,4+Mathf.Clamp(f.height/1500f,0,3),new Color32(229,255,54,255));
            };
            var timer=pitch.schedule.Execute(()=>{
                index=(index+1)%(frames.Count+12);
                pitch.MarkDirtyRepaint();
            }).Every(90);
            Text("BLUE   You     /     RED   Opponent     /     LIME   Ball","city-meta");
            bool playing=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)==0;
            if(!playing) { timer.Pause(); index=frames.Count-1; }
            Button control=null;
            control=Option("PlayFilm",playing ? "Pause replay" : "Play replay",()=>{
                playing=!playing;
                if(playing) { if(index>=frames.Count-1) index=0; timer.Resume(); }
                else timer.Pause();
                control.text=playing ? "Pause replay" : "Play replay";
            });
        }
    }
}
