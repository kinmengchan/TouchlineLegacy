using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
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
