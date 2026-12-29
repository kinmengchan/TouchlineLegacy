using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class MatchScreen
    {
        sealed class RunFilm
        {
            public string snapshot,label;
            public int start,marker,outlet,carrier;
            public readonly List<Vector2[]> actual=new();
            public Vector2[] Positions(FullMatch g)
            {
                Vector2 At(int i) => new Vector2(g.squad[i].x,g.squad[i].y);
                return new[]{At(FullMatch.User),At(marker),At(outlet),new Vector2(g.x,g.y)};
            }
        }

        RunFilm recording,bestRun;

        void SampleRun()
        {
            if(game.Practice || game.delegated || game.tick%6!=0) return;
            var f=game.flankV1;
            if(f.actor==0 || f.receiver<0 || game.owner<0 || game.owner==FullMatch.User)
            { recording=null; return; }
            if(f.started==game.tick)
            {
                // Only keep candidate lanes. The alternative is never simulated during play.
                recording=new RunFilm {snapshot=JsonUtility.ToJson(game),start=game.tick,
                    carrier=game.owner,marker=game.team==0 ? 13 : game.owner,outlet=f.receiver};
            }
            if(recording==null || recording.start!=f.started || game.tick-f.started>2*FullMatch.Hz) return;
            recording.actual.Add(recording.Positions(game));
            if(!f.covered) return;
            recording.label=game.team==0 ? "Decoy" : "Recovery";
            bestRun=recording; recording=null;
        }

        void Comparison(VisualElement stats,RunFilm film)
        {
            var branch=JsonUtility.FromJson<FullMatch>(film.snapshot);
            var runner=branch.squad[FullMatch.User];
            int d=branch.Direction(0);
            // Hold the observed course at the start, including standing still.
            branch.steerX=Mathf.Clamp(runner.vx*1000/branch.SprintSpeed,-1000,1000);
            branch.steerY=Mathf.Clamp(runner.vy*1000/branch.SprintSpeed,-1000,1000);
            var other=new List<Vector2[]> {film.Positions(branch)};
            for(int i=1;i<film.actual.Count;i++)
            {
                for(int k=0;k<6 && !branch.pending && !branch.finished && branch.owner==film.carrier;k++)
                    branch.Step();
                other.Add(film.Positions(branch));
                if(branch.owner!=film.carrier || branch.pending || branch.finished) break;
            }
            int frames=other.Count;
            int index=reduced ? frames-1 : 0;
            Text(stats,"ACTUAL       /       POSSIBLE ALTERNATIVE","role");
            Text(stats,"Right keeps your course. Blue is you, red the opponent, gold the outlet.","description");
            var chart=new VisualElement {name="RunComparison",pickingMode=PickingMode.Ignore};
            chart.style.height=145; chart.style.flexShrink=0;
            chart.style.backgroundColor=(Color)new Color32(9,78,70,255);
            stats.Add(chart);
            var bounds=new Rect(film.actual[0][0],Vector2.zero);
            foreach(var list in new[]{film.actual,other})
                foreach(var frame in list)
                    foreach(var pos in frame)
                        bounds=Rect.MinMaxRect(Mathf.Min(bounds.xMin,pos.x),Mathf.Min(bounds.yMin,pos.y),
                            Mathf.Max(bounds.xMax,pos.x),Mathf.Max(bounds.yMax,pos.y));
            var colors=new Color[]{new Color32(58,160,255,255),new Color32(255,96,74,255),
                new Color32(255,212,74,255),Color.white};
            chart.generateVisualContent+=ctx=>{
                var pen=ctx.painter2D;
                float w=chart.contentRect.width/2,h=chart.contentRect.height;
                float scale=Mathf.Min((w-26)/(bounds.width+1),(h-26)/(bounds.height+1));
                pen.strokeColor=Color.white; pen.lineWidth=1;
                pen.BeginPath(); pen.MoveTo(new Vector2(w,0)); pen.LineTo(new Vector2(w,h)); pen.Stroke();
                for(int half=0;half<2;half++)
                {
                    var trace=half==0 ? film.actual : other;
                    Vector2 At(int frame,int slot)
                    {
                        var delta=(trace[frame][slot]-bounds.center)*scale*d;
                        return new Vector2((half+.5f)*w+delta.x,h*.5f-delta.y);
                    }
                    for(int actor=0;actor<4;actor++)
                    {
                        pen.strokeColor=pen.fillColor=colors[actor]; pen.lineWidth=2;
                        if(index>0)
                        {
                            pen.BeginPath(); pen.MoveTo(At(0,actor));
                            for(int i=1;i<=index;i++) pen.LineTo(At(i,actor));
                            pen.Stroke();
                        }
                        pen.BeginPath(); pen.Arc(At(index,actor),actor==3 ? 3 : 6,0,360); pen.Fill();
                    }
                }
            };
            var timer=chart.schedule.Execute(()=>{
                index=(index+1)%frames;
                chart.MarkDirtyRepaint();
            }).Every(180);
            if(reduced) timer.Pause();
            bool playing=!reduced;
            Button toggle=null;
            toggle=Button(stats,"RunToggle",playing ? "Pause comparison" : "Play comparison",()=>{
                playing=!playing;
                if(playing) timer.Resume(); else timer.Pause();
                toggle.text=playing ? "Pause comparison" : "Play comparison";
            },"quiet");
        }

        void RoleReview(VisualElement stats)
        {
            var r=game.AssessRole();
            Text(stats,r.Limited ? "WINGER   /   Limited evidence" :
                $"WINGER   /   Provisional {r.Rating/10f:0.0}   •   {r.Episodes} opportunities","role");
            if(!r.Limited)
            {
                void Line(string name,int score)
                {
                    if(score>=0) Text(stats,$"{name}    {score}/100","description");
                }
                Line("Movement",r.Movement); Line("Distribution",r.Distribution);
                Line("Control",r.Control); Line("Creation",r.Creation);
                Line("Discipline",r.Discipline); Line("Defending",r.Defence); Line("Finishing",r.Finishing);
            }
            if(bestRun!=null)
                Button(stats,"WatchRun","Compare "+bestRun.label.ToLowerInvariant()+"   ›",()=>{
                    panel.Clear();
                    Comparison(panel,bestRun);
                    Button(panel,"BackToReport","Back to report",()=>BuildControls(),"primary");
                },"quiet");
        }
    }
}
