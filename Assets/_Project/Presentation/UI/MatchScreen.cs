using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class MatchScreen
    {
        internal static bool OpenReview;
        readonly SquadRecords records=new();
        readonly AcademySave academy;
        readonly MatchAudio audio;
        MatchCrowd crowd;
        MatchSoundscape soundscape;
        GoalReplay replay;

        void ResetSound()
        {
            eye.ExhibitionEnd(false,false,reduced);
            audio.ResetMatch();
            crowd=null;
            soundscape=null;
            replay=null;
        }

        void Listen()
        {
            if(soundscape==null || contactLead>0) return;
            var cue=soundscape.Observe(game,paused || revisit!=null || studio);
            if(cue!=PitchSound.None)
            {
                float level=cue switch {
                    PitchSound.Whistle or PitchSound.FinalWhistle=>.23f,
                    PitchSound.Pulse=>.36f,
                    PitchSound.BootDrive=>.42f+.0025f*game.shotPower,
                    PitchSound.FirstTouch when game.DribbleContact=>Mathf.Lerp(.11f,.24f,
                        new Vector2(game.rollVxV1,game.rollVyV1).magnitude/220f),
                    PitchSound.FirstTouch=>game.owner==FullMatch.User ? .33f : .12f,
                    PitchSound.BootPass=>game.lastKicker==FullMatch.User ? .47f : .23f,
                    _=>.52f
                };
                audio.Play(cue,level);
            }
            if(crowd!=null && soundscape.Stand!=CrowdCue.Quiet)
            {
                crowd.Lift(soundscape.Stand);
                audio.Respond(soundscape.Stand,crowd.Profile);
            }
        }

        readonly string revisit;
        int revisitTick;
        const string FixtureKey="Touchline.Exhibition.Active.v1";
        string fixtureId;
        const string SaveKey="Touchline.Fixture.1";
        static readonly string[] Titles={"Full match","One on one","Through ball","Finishing","Cross",
            "Aerial duel","Interception","Penalty","Free kick","Corner","Throw-in","Goal kick","Shootout","Rebound","Close down","Screen pass","Beat the press","Pick a runner","Advantage"};
        const string ReviewKey="Touchline.Review.1";
        static readonly string[] Hints={"","Beat the keeper or square the ball","Thread a pass ahead of the striker",
            "Pick a corner and set your power","CROSS floats it • MORE for driven, early or low","Head it or bring it down",
            "Try an early tackle from distance","Choose a corner from the spot","Beat the wall or lay it off",
            "Deliver to the six-yard box","Find a short outlet or throw ahead","Move to receive the keeper’s pass",
            "Alternate kicks until a winner emerges","Second chance   /   Finish the rebound",
            "Jockey first, then time your tackle","Screen the return to the keeper",
            "Carry   /   Choose a touch and exit lane","Through   /   Choose your runner","Advantage   /   Attack before the whistle"};
        readonly VisualElement top,field,controls,panel,lobby,wrapper,review;
        readonly Button[] targets=new Button[11];
        bool reviewing, picking;
        int checkedMask,flagMask;
        const int Seed=872101;
        int nextAttempt=Seed;
        readonly Label board,clock,report,performance;
        readonly EyeView eye;
        readonly Button skipGoal;
        readonly bool reduced=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)!=0;
        const string GoalKey="Touchline.Celebration.v1";
        int preview=-1,goalMove,rotation;
        int Favourite => PlayerPrefs.GetInt(GoalKey,-1);
        readonly Action<string> navigate;
        FullMatch game;
        double budget;
        int speed=12,steer=-1,saveMinute=-1,shotX,shotY,effort=75;
        bool broadcast,paused,aiming;
        ShotMethod method;
        readonly Button angle;

        static VisualElement Box(VisualElement parent,string style)
        {
            var box=new VisualElement();
            parent.Add(box);
            box.AddToClassList(style);
            return box;
        }
        static Label Text(VisualElement parent,string value,string style)
        {
            var label=new Label(value);
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }
        static Button Button(VisualElement parent,string name,string title,Action click,string style="nav")
        {
            var b=new Button(click) { name=name,text=title };
            b.AddToClassList(style);
            parent.Add(b);
            return b;
        }
        static void Show(VisualElement element,bool on) =>
            element.style.display=on ? DisplayStyle.Flex : DisplayStyle.None;

        public MatchScreen(VisualElement root,Camera camera,Action<string> navigate,MatchAudio sound)
        {
            audio=sound;
            checkedMask=PlayerPrefs.GetInt(ReviewKey+".seen",0);
            flagMask=PlayerPrefs.GetInt(ReviewKey+".flag",0);
            this.navigate=navigate;
            root.AddToClassList("fixture");
            wrapper=Box(root,"fixture-body");
            top=Box(wrapper,"fixture-row");
            Button(top,"PauseFixture","II",Pause,"mini");
            board=Text(top,"","scoreline");
            top.AddToClassList("match-banner");
            angle=Button(top,"CameraMode","3D",()=>{ broadcast=!broadcast; Render(); },"mini");
            clock=Text(wrapper,"","ticker");
            clock.name="DecisionClock";
            clock.generateVisualContent+=ctx=>{
                if(game==null || !game.pending) return;
                var pen=ctx.painter2D;
                float span=clock.contentRect.width/32;
                float left=1-Mathf.Clamp01((float)(game.decisionElapsed/game.DecisionSeconds));
                pen.lineWidth=4;
                for(int i=0;i<32;i++)
                {
                    pen.strokeColor=i>=left*32 ? new Color32(36,64,82,255) :
                        left<.22f ? new Color32(255,91,69,255) : new Color32(216,255,38,255);
                    pen.BeginPath(); pen.MoveTo(new Vector2(i*span,clock.layout.height-2));
                    pen.LineTo(new Vector2((i+1)*span-2,clock.layout.height-2)); pen.Stroke();
                }
            };
            performance=Text(wrapper,"","performance");
            performance.name="LiveRating";
            Show(performance,false);
            field=Box(wrapper,"stadium");
            field.generateVisualContent+=Draw;
            eye=new EyeView(field,camera);
            for(int i=0;i<targets.Length;i++)
            {
                int slot=i;
                targets[i]=Button(field,"Runner"+slot,(slot+1).ToString(),()=>{
                    if(picking && !paused) { selected=slot; Render(); }
                },"runner");
                Show(targets[i],false);
            }
            field.RegisterCallback<PointerDownEvent>(e=>{
                if(!studio || spinId>=0) return;
                spinId=e.pointerId; spinStart=e.position.x; startAngle=turn;
                field.CapturePointer(spinId);
            });
            field.RegisterCallback<PointerMoveEvent>(e=>{
                if(studio && spinId==e.pointerId) { turn=startAngle+(spinStart-e.position.x)*240/field.contentRect.width; Render(); }
            });
            field.RegisterCallback<PointerUpEvent>(e=>{
                if(spinId==e.pointerId) { field.ReleasePointer(spinId); spinId=-1; }
            });
            field.RegisterCallback<PointerCaptureOutEvent>(e=>{if(spinId==e.pointerId) spinId=-1;});
            field.RegisterCallback<GeometryChangedEvent>(_=>Render());
            field.Add(sight); Show(sight,false);
            field.Add(passGuide); passGuide.StretchToParentSize();
            passGuide.generateVisualContent+=DrawPassGuide;
            Show(passGuide,false);
            field.Add(hud); hud.StretchToParentSize();
            skipGoal=Button(field,"SkipGoal","Skip",SkipGoal,"mini");
            skipGoal.style.position=Position.Absolute;
            skipGoal.style.bottom=8; skipGoal.style.right=8;
            Show(skipGoal,false);
            report=Text(wrapper,"","news");
            report.name="MatchCue";
            controls=Box(wrapper,"match-controls");
            panel=Box(wrapper,"sheet");
            review=Box(wrapper,"fixture-row");
            review.AddToClassList("review-bar");
            lobby=Box(root,"fixture-body");
            if(AcademySave.Launch)
            {
                AcademySave.Launch=false;
                academy=AcademySave.Load(records.sheet);
                revisit=AcademySave.Revisit;
                AcademySave.Revisit=null;
                bool parent=revisit!=null && revisit==academy.parentPlay;
                string film=parent ? academy.parentFilmLookV1 : academy.recordedLookV1;
                int age=parent ? academy.parentFilmAge : academy.recordedAge;
                eye.HeroStyle=revisit==null ? academy.identityV1.style :
                    parent ? academy.parentFilmStyleV1 : academy.recordedStyleV1;
                eye.HeroLook=revisit!=null && FootballerLook.Valid(film) ? film : academy.Look;
                eye.HeroAge=revisit!=null && age>=16 ? age : academy.week.Age;
                walkout=AcademySave.Walkout && !reduced && revisit==null;
                AcademySave.Walkout=false;
                if(revisit!=null) RestartMemory();
                else Start(JsonUtility.FromJson<FullMatch>(academy.fixture),true);
            }
            else if(OpenReview)
            {
                OpenReview=false;
                Summary();
            }
            else Lobby();
        }

        void Lobby()
        {
            studio=false; spinId=-1;
            ResetSound(); Show(top,true); eye.Hide(); game=null; reviewing=false;
            Show(wrapper,false); Show(lobby,true);
            lobby.Clear();
            var scroll=new ScrollView(ScrollViewMode.Vertical);
            lobby.Add(scroll);
            var card=Box(scroll,"fixture-card");
            card.AddToClassList("challenge-hub");
            scroll.verticalScrollerVisibility=ScrollerVisibility.Hidden;
            Button(card,"MainMenu","‹    Main menu",()=>navigate("MainMenu"),"quiet");
            Text(card,"MATCH CENTRE    /    EXHIBITION","kicker");
            AcademyHub.Versus(card,"Glasswater","Kilnbridge","11 v 11");
            Text(card,"07    RIGHT WING      /      4-3-3","role");
            Text(card,"Hold width. Attack the space behind the fullback.\nTrack the overlap when you lose possession.","description");

            if(PlayerPrefs.HasKey(SaveKey))
                Button(card,"ContinueMatch","RESUME MATCH",()=>Start(JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(SaveKey)),true),"primary");
            var modes=Box(card,"fixture-row");
            Button(modes,"Key","Key moments",()=>Kickoff(true));
            Button(modes,"League","FULL MATCH",()=>Kickoff(false),"gold");
            var duets=Box(card,"fixture-row");
            Button(duets,"FirstTimeDrill","First time",()=>Start(FullMatch.ReceptionDrill(Seed)));
            Button(duets,"TrapDrill","Wide trap",()=>Start(FullMatch.TrapDrill(Seed)));
            Button(card,"ChopDrill","SLIDE & CHOP    /    1 v 1",()=>Start(FullMatch.ChopDrill(Seed)),"wide");
            Button(card,"Studio","PLAYER STUDIO    /    View squad",()=>{turn=-14; face=true; running=false; seconds=0; expression=nextExpression=EyeView.Expression.Neutral; intensity=0; Studio(3);},"wide");
            int seen=0;
            for (int i=1;i<Titles.Length;i++) if((checkedMask&(1<<i))!=0) seen++;
            Button(card,"ReviewAll","REVIEW ALL     /     "+seen+" OF "+(Titles.Length-1),()=>{
                reviewing=true;
                int first=1;
                while (first<Titles.Length && (checkedMask&(1<<first))!=0) first++;
                Start(FullMatch.Start(Seed,(Situation)(first==Titles.Length ? 1 : first)));
            },"primary");
            if (seen>0) Button(card,"Summary","Review notes   /   Revisit flags",Summary,"wide");
            Text(card,$"TRAINING GROUND     /     {Titles.Length-1} SITUATIONS","kicker");
            for(int i=1;i<Titles.Length;i+=2)
            {
                var row=Box(card,"fixture-row");
                for(int j=i;j<i+2 && j<Titles.Length;j++)
                {
                    var s=(Situation)j;
                    string badge=(flagMask&(1<<j))!=0 ? "!  " : (checkedMask&(1<<j))!=0 ? "+  " : "";
                    Button(row,s.ToString(),badge+Titles[j],()=>Start(FullMatch.Start(nextAttempt++,s)));
                }
            }
            Text(card,"DEFENDER DUEL     /     SAME START","kicker");
            var duels=Box(card,"fixture-row");
            foreach(var style in new[]{DefenderStyle.Press,DefenderStyle.Screen,DefenderStyle.Read})
                Button(duels,"Duel"+style,style.ToString(),()=>Start(FullMatch.DefenderDrill(Seed,style)),"third");
            var links=Box(card,"fixture-row");
            Button(links,"Match2D","Winger drill",()=>navigate("Match2D"),"quiet");

        }

        bool studio,face,running;
        EyeView.Expression expression,nextExpression;
        float intensity,windup,goalSeconds,contactLead;
        float turn,spinStart,startAngle,seconds;
        int studioSlot,spinId=-1;
        readonly System.Collections.Generic.Stack<string> undoLooks=new();
        string draft;
        void EditLook()
        {
            controls.Clear();
            report.text="TAP A FEATURE TO CHANGE IT";
            eye.PreviewLook(draft);
            void Change(string code)
            {
                undoLooks.Push(draft);
                draft=code;
                EditLook();
            }
            for(int i=0;i<9;i+=3)
            {
                var parts=Box(controls,"fixture-row");
                for(int j=i;j<i+3;j++)
                {
                    int part=j;
                    Button(parts,"Part"+j,FootballerLook.Parts[j]+"\n"+FootballerLook.Label(draft,j),
                        ()=>Change(FootballerLook.Next(draft,part)),"third");
                }
            }
            var tools=Box(controls,"fixture-row");
            Button(tools,"UndoLook","Undo",()=>{ draft=undoLooks.Pop(); EditLook(); },"third").SetEnabled(undoLooks.Count>0);
            Button(tools,"DefaultLook","Reset",()=>Change(FootballerLook.Original),"third");
            Button(tools,"TestFace","Face · "+nextExpression,()=>{ CycleExpression(); EditLook(); },"third");
            void End(bool save)
            {
                if(save) FootballerLook.Save(draft);
                eye.PreviewLook(FootballerLook.ForPlayer(7));
                undoLooks.Clear();
                draft=null;
                Studio(3);
            }
            var footer=Box(controls,"fixture-row");
            Button(footer,"CancelLook","Cancel",()=>End(false),"third");
            Button(footer,"KaiLook","Kai 07",()=>Change(FootballerLook.Kai),"third");
            Button(footer,"SaveLook","Save look",()=>End(true),"third").AddToClassList("save-look");
            Render();
        }
        void CycleExpression()
        {
            nextExpression=nextExpression==EyeView.Expression.Wink ? EyeView.Expression.Neutral : nextExpression+1;
        }
        void PreviewGoal(int index)
        {
            var names=EyeView.Celebrations;
            preview=(index+names.Length)%names.Length;
            seconds=reduced ? 40f/FullMatch.Hz : 0;
            controls.Clear();
            clock.text=$"CELEBRATIONS     /     {preview+1:00}    OF    {names.Length:00}";
            report.text=names[preview].ToUpperInvariant();
            var row=Box(controls,"fixture-row");
            Button(row,"PrevGoal","‹ Prev",()=>PreviewGoal(preview-1),"third");
            Button(row,"ReplayGoal","Replay",()=>PreviewGoal(preview),"third");
            Button(row,"NextGoal","Next ›",()=>PreviewGoal(preview+1),"third");
            void Choose(int value)
            {
                PlayerPrefs.SetInt(GoalKey,value); PlayerPrefs.Save();
                PreviewGoal(preview);
            }
            if(studioSlot==3)
            {
                Button(controls,"PickGoal",Favourite==preview ? "07    /    Selected" : "Use for No. 7",()=>Choose(preview),"wide");
                Button(controls,"RotateGoals",Favourite<0 ? "Rotation on" : $"Rotate all {names.Length}",()=>Choose(-1),"quiet");
            }
            Button(controls,"CloseCelebrations","Player studio",()=>Studio(studioSlot),"quiet");
            Render();
        }

        void SelectGoalMove()
        {
            int id=game.squad[game.lastKicker].id;
            int count=EyeView.Celebrations.Length;
            // Live goals derive their index from the score so resume restores the same move.
            int index=game.Practice ? rotation++ : game.goals[0]+game.goals[1]-1;
            goalMove=id==7 && Favourite>=0 && Favourite<count ? Favourite :
                (int)((index+(long)id-7+count)%count);
        }

        void SkipGoal()
        {
            if(game==null || !game.celebrate || paused) return;
            replay?.Clear();
            if(game.finished) goalSeconds=2;
            else
            {
                // Only consume the frozen goal hold. Stop before the first live kickoff tick.
                int remaining=game.hold;
                while(game.celebrate && remaining-->0) game.Step();
                budget=0;
            }
            Render();
        }

        void Studio(int slot)
        {
            preview=-1;
            Show(hud,false); Show(sight,false);
            studio=true; studioSlot=slot;
            Show(lobby,false); Show(wrapper,true); Show(top,false);
            Show(panel,false); Show(review,false); Show(controls,true);
            foreach(var target in targets) Show(target,false);
            controls.Clear();
            clock.text=slot==3 ? "GLASSWATER     /     07    RIGHT WING" : slot==0 ? "GLASSWATER     /     08    MIDFIELD" :
                slot==10 ? "GLASSWATER     /     09    FORWARD" : slot==1 ? "KILNBRIDGE     /     04    DEFENCE" : "KILNBRIDGE     /     01    KEEPER";
            int id=EyeView.StarterId(slot);
            var person=records.roster[id-1];
            report.text=person.name+"    /    "+person.role+"    /    AGE "+person.Age(records.ledger.season);
            var team=Box(controls,"fixture-row");
            void Select(int id,string name) => Button(team,"Player"+id,name,()=>Studio(id),slot==id ? "kit-active" : "kit");
            Select(3,"07"); Select(0,"08"); Select(10,"09"); Select(1,"04"); Select(2,"01");
            var row=Box(controls,"fixture-row");
            Button(row,"Turn","Turn 90°",()=>{turn+=90; Render();},"third");
            Button(row,"RunPose",running ? "Stand" : "Run",()=>{running=!running;face=false; Studio(studioSlot);},"third");
            Button(row,"Zoom",face ? "Full kit" : "Portrait",()=>{face=!face; running=false; Studio(studioSlot);},"third");
            var footer=Box(controls,"fixture-row");
            string style=slot==3 ? "third" : "nav";
            Button(footer,"Expression","Face · "+nextExpression,()=>{ CycleExpression(); Studio(slot); },style);
            if(slot==3)
                Button(footer,"EditLook","Edit look",()=>{
                    draft=FootballerLook.ForPlayer(7);
                    face=true; running=false;
                    EditLook();
                },"third").AddToClassList("primary");
            Button(footer,"StudioExit","Match centre",Lobby,style);
            var links=Box(controls,"fixture-row");
            Button(links,"Record","Player record",()=>Record(id-1));
            Button(links,"Celebrate","Celebrations",()=>PreviewGoal(0));
            Render();
        }

        void Record(int index)
        {
            studio=false;
            eye.Hide();
            Show(wrapper,false); Show(lobby,true);
            lobby.Clear();
            var navigation=Box(lobby,"fixture-row");
            Button(navigation,"PrevRecord","‹ Prev",()=>Record((index+31)%32),"third");
            Button(navigation,"BackStudio","Studio",()=>{Show(lobby,false); Studio(studioSlot);},"third");
            Button(navigation,"NextRecord","Next ›",()=>Record((index+1)%32),"third");
            var scroll=new ScrollView(ScrollViewMode.Vertical);
            scroll.style.flexGrow=1;
            lobby.Add(scroll);
            var card=Box(scroll,"fixture-card");
            var player=records.roster[index];
            var book=records.ledger;
            bool home=index<11 || index>=22 && index<27;
            Text(card,(home ? "GLASSWATER" : "KILNBRIDGE")+"     /     "+player.role+"     /     AGE "+player.Age(book.season),"kicker");
            Text(card,player.name,"mast");
            var results=book.history.FindAll(h=>h.Played(player.id));
            Text(card,$"SEASON {book.season}    ·    {results.Count} appearances","role");
            Text(card,"Exhibition preview   /   "+book.round+" of "+records.sheet.matchesPerSeason+" fixtures","description");
            Text(card,"CONNECTIONS","kicker");
            Text(card,records.Connections(player),"description");
            Text(card,"MATCH HISTORY","kicker");
            if(results.Count==0) Text(card,"Complete a full fixture to log an appearance.","description");
            for(int j=results.Count-1;j>=0;j--)
            {
                var h=results[j];
                var goals=index==6 ? $"    ·    {h.userGoals} goals" : "";
                Text(card,$"S{h.season}  R{h.round}    GLA {h.home} – {h.away} KIL"+goals,"description");
            }
            if(player.Age(book.season)>records.sheet.declineAfter)
                Text(card,"Season end · Speed or acceleration may drop one point.","description");
            for(int i=0;i<player.ratings.Length;i+=2)
            {
                if(i==0) Text(card,"RATINGS    /    99","kicker");
                var row=Box(card,"fixture-row");
                for(int j=i;j<i+2;j++)
                {
                    var stat=Text(row,records.sheet.labels[j]+"   "+player.ratings[j],"description");
                    stat.style.width=Length.Percent(49);
                }
            }
        }

        void Kickoff(bool key)
        {
            void Begin()
            {
                var match=FullMatch.Start(Seed+records.ledger.history.Count);
                match.keyMoments=key;
                Start(match);
            }
            if(!PlayerPrefs.HasKey(SaveKey)) { Begin(); return; }
            lobby.Clear();
            Text(lobby,"CURRENT MATCH","mast");
            Text(lobby,"Starting a new fixture replaces your saved match.","description");
            Button(lobby,"Replace","Start new match",Begin,"primary");
            Button(lobby,"CancelNew","Keep saved match",Lobby,"wide");
        }

        void Summary()
        {
            ResetSound(); eye.Hide(); game=null;
            Show(wrapper,false); Show(lobby,true);
            lobby.Clear();
            var scroll=new ScrollView(ScrollViewMode.Vertical);
            lobby.Add(scroll);
            var card=Box(scroll,"fixture-card");
            scroll.verticalScrollerVisibility=ScrollerVisibility.Hidden;
            card.AddToClassList("challenge-hub");
            int seenCount=0;
            for(int n=1;n<Titles.Length;n++) if((checkedMask&(1<<n))!=0) seenCount++;
            Text(card,$"MATCH REVIEW     /     {seenCount:00} OF 18","kicker");
            Text(card,"MATCHDAY DRILLS","mast");
            Text(card,"Replay the same move. Flag tough plays for later.\nYour career stays untouched.","description");
            Button(card,"FirstReview","PLAY ALL 18     »",()=>{
                reviewing=true; Start(FullMatch.Start(Seed,Situation.OneOnOne));
            },"primary");
            var routes=Box(card,"fixture-row");
            Button(routes,"ReviewExit","‹    Main menu",()=>navigate("MainMenu"),"quiet");
            Button(routes,"Lobby","Match centre    ›",Lobby,"quiet");
            var grid=Box(card,"challenge-grid");
            for(int i=1;i<Titles.Length;i++)
            {
                var scenario=(Situation)i;
                bool flagged=(flagMask&(1<<i))!=0;
                string mark=flagged ? "FLAG" : (checkedMask&(1<<i))!=0 ? "OK" : "OPEN";
                var tile=Button(grid,"Check"+i,"",()=>{
                    reviewing=true; Start(FullMatch.Start(Seed,scenario));
                },"challenge");
                tile.EnableInClassList("flagged",flagged);
                var number=Text(tile,$"{i:00}    /    {mark}","challenge-index");
                number.pickingMode=PickingMode.Ignore;
                var title=Text(tile,Titles[i].ToUpperInvariant(),"challenge-title");
                title.pickingMode=PickingMode.Ignore;
                tile.generateVisualContent+=ctx=>PitchDiagram(ctx,tile,(int)scenario);

            }

        }

        void Mark(bool flag)
        {
            int index=(int)game.scenario;
            checkedMask|=1<<index;
            if(flag) flagMask|=1<<index; else flagMask&=~(1<<index);
            PlayerPrefs.SetInt(ReviewKey+".seen",checkedMask);
            PlayerPrefs.SetInt(ReviewKey+".flag",flagMask);
            PlayerPrefs.Save();
            if (index==Titles.Length-1) Summary();
            else Start(FullMatch.Start(Seed,(Situation)(index+1)));
        }

        void Start(FullMatch match,bool resume=false)
        {
            if(!match.Practice)
            {
                fixtureId=resume ? PlayerPrefs.GetString(FixtureKey,"") : "";
                if(fixtureId.Length==0) fixtureId=Guid.NewGuid().ToString("N");
            }
            walkout=walkout && !match.Practice && !match.delegated && match.tick==0;
            recording=bestRun=null;
            presentationTime=0;
            eye.EndPresentation();
            setbackFrame=null;
            ResetSound();
            windup=goalSeconds=contactLead=0; game=match;
            soundscape=new MatchSoundscape(match);
            if(!match.Practice && !match.delegated && !reduced && revisit==null) replay=new GoalReplay();
            if(!resume && !match.delegated && revisit==null)
            {
                if(match.pending && soundscape.Clutch) audio.Play(PitchSound.Pulse,.36f);
                else if(!walkout && match.restart==Restart.Kickoff) audio.Play(PitchSound.Whistle,.23f);
            }
            eye.TrainingKit=academy!=null && match.Lesson && !match.EntranceTrial;
            if(academy!=null && !match.Practice && (!match.knockout || match.clubCup))
            {
                eye.SetClubs(match.squad[0].team,match.squad[11].team,match.awayFixture,reduced);
                var profile=revisit==null ? academy.crowdV1 :
                    revisit==academy.parentPlay ? academy.parentCrowdV1 : academy.recordedCrowdV1;
                if(profile.capacity==0) profile=CrowdProfile.For(academy.week,match);
                crowd=new MatchCrowd(profile,match);
                eye.CrowdFrame(crowd.Frame(0));
                if(!match.delegated && revisit==null)
                {
                    audio.StartCrowd(profile);
                    if(walkout) audio.Respond(match.awayFixture ? CrowdCue.Boos : CrowdCue.Welcome,profile);
                }
                board.style.borderLeftColor=eye.OurStrip.shirt;
                board.style.borderRightColor=eye.TheirStrip.shirt;
            }
            else if(!match.Practice && !match.delegated && revisit==null)
            {
                eye.ExhibitionEnd(true,match.awayFixture,reduced);
                var profile=new CrowdProfile { capacity=20000,attendance=15000 };
                crowd=new MatchCrowd(profile,match);
                eye.CrowdFrame(crowd.Frame(0));
                audio.StartCrowd(profile);
            }
            game.SetbackShown+=StartSetback;
            if(!resume)
            {
                for(int i=0;i<records.roster.Length;i++)
                {
                    var stats=records.roster[i].ratings;
                    game.SetProfile(i+1,stats);
                }
            }
            if(game.celebrate) SelectGoalMove();
            else if(resume && game.shot && game.flight==0 && game.lastKicker==FullMatch.User &&
                game.lastMove==MatchAction.Shoot && !game.delegated)
                contactLead=EyeView.ApproachTicks(game.launchRestart);
            game.steerX=game.steerY=0; steer=-1;
            speed=game.Practice ? 1 : game.delegated ? 240 : game.keyMoments ? 48 : 12;
            paused=broadcast=false;
            RestoreKick();
            review.Clear();
            Show(review,reviewing);
            if(reviewing)
            {
                Button(review,"Repeat","RETRY",()=>Start(FullMatch.Start(game.seed,game.scenario)),"third");
                Button(review,"Flag","FLAG",()=>Mark(true),"third");
                Button(review,"Next","NEXT  »",()=>Mark(false),"third");
            }
            budget=0; saveMinute=-1;
            eye.Reset();
            Show(lobby,false); Show(wrapper,true);
            BuildControls();
            Render();
        }
        void RestartMemory()
        {
            var snapshot=JsonUtility.FromJson<FullMatch>(revisit);
            snapshot.decisionElapsed=0;
            revisitTick=snapshot.tick;
            budget=0;
            Start(snapshot,true);
        }

        void Save()
        {
            if(game==null || revisit!=null) return;
            game.kickDraft=game.pending && (aiming || picking) ? new FullMatch.KickDraft {
                active=true,action=intent,side=shotX,level=shotY,style=method,target=selected
            } : default;
            if(game.Lesson && academy!=null)
            {
                if(game.EntranceTrial ? academy.week.CurrentEpisode(game) :
                    academy.week.skillBook.activeSlot==game.lessonSlot &&
                    academy.week.skillBook.activeAttempt==game.lessonAttempt)
                {
                    academy.fixture=JsonUtility.ToJson(game);
                    academy.Store();
                }
                return;
            }
            if(game.Practice) return;
            if(academy!=null)
            {
                if(game.finished)
                {
                    var catalogue=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
                    academy.week.EnableRotation(catalogue.rotation);
                    if(game.testimonialV1)
                    {
                        if(!academy.week.FinishFarewell(game)) return;
                    }
                    else if(!academy.week.Complete(game,catalogue.nations)) return;
                    academy.fixture="";
                }
                else
                {
                    academy.CaptureDecision(game);
                    academy.fixture=JsonUtility.ToJson(game);
                }
                academy.Store();
                saveMinute=game.Minute;
                return;
            }
            if(game.finished)
            {
                records.Finish(game,fixtureId);
                PlayerPrefs.DeleteKey(SaveKey);
                PlayerPrefs.DeleteKey(FixtureKey);
            }
            else
            {
                PlayerPrefs.SetString(FixtureKey,fixtureId);
                PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(game));
            }
            PlayerPrefs.Save();
            saveMinute=game.Minute;
        }
        public void Dispose() { Save(); eye.Dispose(); }
        void MovementReview(VisualElement stats)
        {
            var flank=game.flankV1;
            if(flank.decoys>0)
                Text(stats,$"Drew the marker   •   Opened a lane to #{eye.HeroStyle.ShirtFor(flank.lastOutlet)}","description");
            if(flank.recoveries>0)
                Text(stats,$"Tracked back   •   Closed the lane to #{eye.HeroStyle.ShirtFor(flank.lastThreat)}","description");
            if(flank.anticipations>0)
                Text(stats,"Your marker read the pattern. Change direction on the next run.","description");
            if(flank.overlaps>0)
                Text(stats,$"#{eye.HeroStyle.ShirtFor(flank.lastPartner)} on the ball   •   Your fullback offered width as you cut inside.","description");
            var r=game.movementV1;
            if(r.offers>0)
            {
                Text(stats,r.offers<3 ? "OFF THE BALL  •  Limited evidence" :
                    $"OFF THE BALL  •  Movement {r.Score}/100","role");
                Text(stats,$"{r.minute}′   You gave #{eye.HeroStyle.ShirtFor(r.passer)} a clear option.  {r.best}/85","description");
                if(r.offers>=3)
                    Text(stats,$"Impact   {15*r.reached/r.offers}/15   •   Received {r.reached} of {r.offers} runs","description");
                Text(stats,"Runs   /   Seen   /   Picked   /   Received","description");
                for(int i=1;i<r.links.Length;i++)
                {
                    var link=r.links[i];
                    if(link.available>0)
                        Text(stats,$"#{eye.HeroStyle.ShirtFor(i)}     {link.available}    /    {link.recognised}    /    {link.selected}    /    {link.reached}","description");
                }
            }
            if(r.offsideMinute>0)
                Text(stats,$"{r.offsideMinute}′   Beyond the line. Practise curving your run to stay onside.","description");
            else if(r.offers>0)
                Text(stats,"Next drill   •   Play a one-two and break into the open lane.","description");
        }

        public void Pause()
        {
            if(game==null || game.finished || game.interval) return;
            if(walkout) EndWalkout();
            if(ChargingShot) ReleaseKick();
            StopSteering();
            Save(); paused=true; BuildControls(); Render();
        }
        void StopSteering()
        {
            if(game!=null) game.steerX=game.steerY=0;
            steer=-1;
        }
        void Resolve(MatchAction move)
        {
            if(!game.Choose(move,shotX,shotY,effort,method)) return;
            Committed();
        }

        void Committed()
        {
            eye.ForgetRunner();
            contactLead=game.owner<0 && game.lastKicker==FullMatch.User && !game.loose &&
                game.lastMove!=MatchAction.Head ?
                (game.shot || game.launchRestart==Restart.FreeKick ? EyeView.ApproachTicks(game.launchRestart) : 10) : 0;
            // Keep the left finger captured across a short pass. Shot aim must never drive a run.
            bool run=game.ChoosingRun && steer>=0 && !aiming;
            if(run) SteerWorld();
            windup=0; aiming=picking=false; budget=0; Save(); BuildControls(game.ControllingTouch || run); Render();
        }

        void Back()
        {
            aiming=picking=false; shotX=shotY=0; windup=0; effort=75; method=ShotMethod.Normal;
            Save(); BuildControls(); Render();
        }

        void BuildControls(bool keepStick=false)
        {
            // Removing a captured stick loses the live finger until it is lifted.
            bool keepScan=keepStick && game.pending && game.owner==FullMatch.User &&
                game.restart==Restart.None && eye.Shoulder!=0 && !aiming && !picking &&
                !paused && !game.finished && !game.interval && leftLook?.parent==hud && rightLook?.parent==hud;
            keepStick=keepStick && steer>=0 && !paused && !game.finished && !game.interval &&
                game.Manual && !game.delegated && thumb?.parent?.parent==hud;
            if(!keepStick) { StopSteering(); direction=Vector2.zero; }
            else if(game.pending) game.steerX=game.steerY=0;
            passFinger=shieldFinger=-1;
            chargeId=-1; defenceSteps=0; game.sprinting=false;
            if(!keepScan) { eye.Shoulder=0; leftLook=rightLook=null; }
            callPad=null; incomingTouch=null; quickFinger=-1; quickPass=quickShot=null;
            if(keepStick || keepScan)
            {
                for(int i=hud.childCount-1;i>=0;i--)
                {
                    if(keepStick && hud[i]==thumb.parent) continue;
                    if(keepScan && (hud[i]==leftLook || hud[i]==rightLook)) continue;
                    hud.RemoveAt(i);
                }
            }
            else hud.Clear();
            controls.Clear(); panel.Clear();
            bool modal=paused || game.finished || game.interval;
            Show(panel,modal); Show(controls,false); Show(hud,!modal);
            if(walkout)
            {
                Button(hud,"SkipWalkout","Kick off   ›",EndWalkout,"primary");
                return;
            }
            if(!modal)
            {
                if(!keepScan && !aiming && !picking)
                {
                    foreach(int side in new[]{-1,1})
                    {
                        var glance=Text(hud,side<0 ? "‹ SCAN" : "SCAN ›","glance");
                        if(side<0) { leftLook=glance; glance.style.left=8; }
                        else { rightLook=glance; glance.style.right=8; }
                        glance.name=side<0 ? "ScanLeft" : "ScanRight";
                        Hold(glance,held=>{
                            if(held) { eye.BeginScan(); eye.Shoulder=side; scanSeconds=0; eye.ScanAngle=reduced ? 74 : 47; }
                            else if(eye.Shoulder==side) eye.Shoulder=0;
                        });
                    }
                }
                if(game.pending) Decisions();
                else PlayControls();
                return;
            }
            if(revisit!=null)
            {
                Text(panel,paused ? "MEMORY PAUSED" : "MATCH MEMORY","mast");
                Text(panel,eye.HeroStyle.ApplyNumber(game.news),"role");
                Text(panel,"Practice only   /   Your original result stands.","description");
                if(paused && !game.finished) Button(panel,"Resume","Resume",()=>{paused=false; BuildControls();},"primary");
                Button(panel,"ReplayMemory","Try another move",RestartMemory,"quiet");
                Button(panel,"BackToWeek","Return to academy",()=>{AcademySave.Return=true; navigate("MainMenu");},"primary");
                return;
            }
            string outcome=game.returnLeg && !game.penalties ? (Margin>0 ? "THROUGH" : "ELIMINATED") :
                Margin>0 ? "VICTORY" : Margin<0 ? "DEFEAT" : "DRAW";
            string result=game.EntranceTrial ? game.EntranceStage : game.overhit ? "OVERHIT" : game.scored>0 ? "GOAL!" : "DRILL COMPLETE";
            Text(panel,game.finished ? game.Practice ? result : outcome : game.interval ? "HALF TIME" : "PAUSED","mast").name="MatchHeading";
            if(academy!=null && academy.identityV1.created)
                Text(panel,$"{eye.HeroStyle.Number:00}    "+academy.identityV1.shirt+"    /    RW","kicker");
            if(game.finished && game.Lesson && academy!=null)
            {
                if(game.EntranceTrial)
                {
                    Text(panel,game.entranceExpired ? "TIME UP" : game.LessonPassed ? "PASSED" : "NEEDS WORK","role");
                    Text(panel,game.EntranceCue,"description");
                    Text(panel,$"{game.lessonWins+(game.LessonPassed ? 1 : 0)} passed   /   2 needed","description");
                    Button(panel,"NextEpisode",game.lessonAttempt==0 ? "Next   /   Movement" :
                        game.lessonAttempt==1 ? "Next   /   Recovery" : "See coach report",()=>{
                        if(!academy.week.GradeEpisode(game,out var episode)) return;
                        if(episode==null) academy.showComparisonV1=academy.week.CanCompare && !academy.week.hideComparisonV1;
                        academy.fixture=episode==null ? "" : JsonUtility.ToJson(episode);
                        academy.Store();
                        if(episode!=null) Start(episode,true);
                        else { AcademySave.Return=true; navigate("MainMenu"); }
                    },"primary");
                    return;
                }
                int wins=game.lessonWins+(game.LessonPassed ? 1 : 0);
                Text(panel,game.mentorAttempt ? (game.LessonPassed ? "TRIAL OPEN" : "KEEP PRACTISING") :
                    (game.LessonPassed ? "SUCCESS" : "TRY AGAIN")+"   ·   "+wins+" / 3","role");
                Text(panel,game.LessonCue,"description");
                Button(panel,"NextAttempt",game.mentorAttempt || game.lessonAttempt==2 ? "Finish training" : "Next attempt",()=>{
                    if(!academy.week.ResolveLesson(game,out var next)) return;
                    academy.fixture=next==null ? "" : JsonUtility.ToJson(next);
                    academy.Store();
                    if(next!=null) Start(next,true);
                    else { AcademySave.Return=true; navigate("MainMenu"); }
                },"primary");
                return;
            }
            if(reviewing && game.finished)
            {
                Text(panel,game.overhit ? "Release the strike before the ring fills." : eye.HeroStyle.ApplyNumber(game.news),"role");
                Button(panel,"ReviewIndex","All scenarios",Summary,"quiet");
                return;
            }
            VisualElement stats=panel;
            bool movement=game.flankV1.HasEvidence || game.movementV1.offers>0 || game.movementV1.offsideMinute>0;
            bool review=!game.Practice && (game.AssessRole().Episodes>0 || bestRun!=null);
            if(review || movement || CareerFixture && (game.interval || game.finished))
            {
                // Keep the tactical cue and next action in reach even on incident-heavy days.
                stats=new ScrollView(ScrollViewMode.Vertical) {
                    name="MatchdayReport",verticalScrollerVisibility=ScrollerVisibility.Hidden
                };
                panel.Add(stats);
            }
            if(review) RoleReview(stats);
            if(movement) MovementReview(stats);
            if(!game.Practice && !game.finished)
            {
                Text(stats,$"Us   {game.PlanFor(0).Label}    •    Them   {game.PlanFor(1).Label}","description");
                if(game.announcedIntentV1!=0) Text(stats,game.Instruction,"role");
            }
            if(stats==panel || game.news!="Half time" && game.news!="Full time")
                Text(stats,eye.HeroStyle.ApplyNumber(game.news),"role");
            if(game.bookingMask!=0 || game.callbacks>0 || game.Cautions(0)+game.Cautions(1)>0)
                Text(stats,$"Bookings  {game.Cautions(0)} / {game.Cautions(1)}    •    Sent off  {game.Dismissals(0)} / {game.Dismissals(1)}","description");
            if(game.missedPokes+game.screens+game.delays>0)
                Text(stats,$"Delays  {game.delays}    •    Screens  {game.screens}    •    Misses  {game.missedPokes}","description");
            if(game.parries+game.catches>0)
                Text(stats,$"Both keepers    /    Catches  {game.catches}    •    Parries  {game.parries}","description");
            Text(stats,$"Shots    {game.shots[0]}  /  {game.shots[1]}     •     Passes    {game.passes[0]}  /  {game.passes[1]}","description");
            Text(stats,$"No. {eye.HeroStyle.Number}    {game.Rating/10f:0.0}    •    Goals   {game.scored}    •    Tackles   {game.tackles}","description");
            if(game.createdShotsV1>0)
                Text(stats,$"Chances created   {game.createdShotsV1}    •    Assists   {game.assistsV1}","description");
            if(game.finished && academy!=null && !string.IsNullOrEmpty(academy.week.wingReport) &&
                academy.week.wingReportSlot+1==academy.week.slot)
                Text(stats,academy.week.wingReport,"description");
            if(!game.Practice && (game.finished || game.interval))
            {
                for(int j=0;j<Math.Min(game.entries,3);j++)
                    Text(stats,eye.HeroStyle.ApplyNumber(game.timeline[(game.entries-1-j)%8]),"description");
            }
            if(!game.Practice)
                Text(stats,$"Passes  {game.completed}/{game.userPasses}    •    Touch races won  {game.wonTouches}    •    Lost  {game.losses}","description");
            if(!game.Manual && !game.finished && !game.Practice)
                Button(panel,"SkipToResult","Skip to result",SkipToResult,"primary");
            if(game.interval)
            {
                if(CareerFixture) Text(panel,HalfTalk(),"role").name="HalfTalk";
                if(game.Manual)
                    Button(panel,"Substitute",game.requestChange ? "Play second half instead" : "Request substitution at half-time",
                        ()=>{game.requestChange=!game.requestChange; Save(); BuildControls();},"quiet");
                Button(panel,"ResumeHalf",game.requestChange ? "Watch second half" : "Second half",()=>{eye.EndPresentation(); presentationTime=0; game.NextHalf(); Save(); BuildControls(); Render();},"primary");
            }
            else if(game.finished && academy==null && !reviewing)
                Button(panel,"Again","Play again",()=>Start(game.RetryDrill(reviewing ? game.seed : nextAttempt++)),"primary");
            else if(!game.finished) Button(panel,"Resume","Resume",()=>{paused=false; BuildControls();},"primary");
            if(reviewing && academy==null) Button(panel,"ReviewIndex","All scenarios",Summary,"quiet");
            if(academy==null) Button(panel,"Lobby","Match centre",()=>{Save(); Lobby();},"quiet");
            else Button(panel,"BackToWeek",game.testimonialV1 ? "Return to the farewell" : "Return to academy",()=>{
                Save(); AcademySave.Return=true; navigate("MainMenu");
            },"primary");
        }

        public void Advance(float dt)
        {
            if(!paused && !studio) soundscape?.Advance(dt);
            if(crowd!=null && !paused && !game.delegated)
                eye.CrowdFrame(crowd.Frame(replay?.Playing==true ? dt*.35f : dt));
            if(studio)
            {
                if(preview>=0 && reduced) return;
                seconds+=dt;
                if(preview>=0 && seconds>=2.4f) seconds%=2.4f;
                if(intensity==0) expression=nextExpression;
                intensity=Mathf.MoveTowards(intensity,expression==nextExpression ? 1 : 0,dt*6);
                Render();
                return;
            }
            if(game!=null && !paused && setbackFrame!=null)
            {
                setbackTime+=dt;
                if(setbackTime>=(reduced ? .6f : OutcomeMotion+OutcomeHold))
                {
                    setbackFrame=null;
                    BuildControls();
                }
                Render();
                return;
            }
            if(walkout || CareerFixture && (game.interval || game.finished))
            {
                if(walkout && presentationTime>=3.4f) { EndWalkout(); return; }
                if(presentationTime<3.4f)
                {
                    presentationTime=reduced ? 3.4f : Mathf.Min(3.4f,presentationTime+dt);
                    Render();
                }
                return;
            }
            // A scored practice attempt stops the domain clock at the whistle.
            if(game!=null && game.finished && game.celebrate && !paused && goalSeconds<2)
            {
                goalSeconds=Mathf.Min(2,goalSeconds+dt);
                Render();
                return;
            }
            if(game==null || paused || game.finished || game.interval) return;
            if(game.Lesson && game.pending && eye.Shoulder!=0) game.lessonScanned=true;
            if(eye.Shoulder!=0 && !reduced)
            {
                scanSeconds+=dt;
                eye.ScanAngle=Mathf.SmoothStep(47,112,scanSeconds/.86f);
            }
            if(contactLead>0)
            {
                contactLead=Mathf.Max(0,contactLead-dt*FullMatch.Hz);
                Render();
                return;
            }
            if(!game.pending)
            {
                if(!game.CanPrepareTouch) quickFinger=passFinger=-1;
                if(passFinger>=0) passTime+=dt;
                if(quickFinger>=0 && (quickTime+=dt)>1) QueueStrike();
            }
            if(game.pending)
            {
                game.decisionElapsed+=dt;
                if(passFinger>=0) passTime+=dt;
                if(chargeId>=0)
                {
                    charging+=dt;
                    if(ChargingShot && charging>1.000001)
                    {
                        effort=FullMatch.MaxPower+1;
                        ReleaseKick();
                        return;
                    }
                    effort=WingerGestures.Charge(charging);
                }
                if(game.decisionElapsed+0.000001>=game.DecisionSeconds)
                {
                    if(game.Timeout()) Committed();
                    return;
                }
                windup=Mathf.MoveTowards(windup,aiming ? 1 : 0,dt*5);
                Render();
                return;
            }
            if(game.celebrate && !game.delegated)
            {
                if(replay?.Playing==true)
                {
                    replay.Advance(dt);
                    Render();
                    return;
                }
                budget+=dt*FullMatch.Hz;
                while(budget>=1 && game.celebrate) { game.Step(); budget--; }
                if(!game.celebrate) budget=0;
                Render();
                return;
            }
            bool reading=game.ReadingWindow;
            bool close=reading || game.SlideVisible || game.LinkedPlay || game.Practice || game.TacticalNotice && !game.delegated ||
                !game.delegated && (game.challenged && game.tick-game.challengeStart<60 || game.duelUntil>game.tick);
            budget+=Math.Min(.1f,dt)*FullMatch.Hz*(close || steer>=0 || eye.Shoulder!=0 ? 1 : speed);
            int steps=Math.Min(1800,(int)budget);
            budget-=steps;
            bool simulating=game.delegated && (academy!=null || !game.Manual);
            if(simulating) steps=1800;
            while(steps-->0)
            {
                if(eye.Shoulder!=0) game.RequestReception();
                bool prepared=game.TouchPrepared;
                bool playing=game.Manual;
                replay?.BeforeStep(game);
                game.Step();
                SampleRun();
                Listen();
                if(game.team!=0 || game.restart!=Restart.None) eye.ForgetRunner();
                if(academy!=null && revisit==null && !game.Practice)
                    (game.testimonialV1 ? academy.farewellMomentV1 : academy.recordedMomentV1)?.SampleMoment(game);
                if(playing && !game.Manual && !game.delegated && !game.Practice && revisit==null)
                {
                    budget=0; eye.Shoulder=0; StopSteering();
                    Save(); BuildControls(); break;
                }
                if(prepared && !game.TouchPrepared && (game.ControllingTouch || game.touchRace || game.lastKicker==FullMatch.User))
                {
                    eye.ForgetRunner();
                    budget=0;
                    Save();
                    break;
                }
                if(revisit!=null && (game.pending || game.interval || game.tick-revisitTick>=FullMatch.Hz*6 ||
                    game.restart!=Restart.None || game.celebrate))
                {
                    game.pending=false;
                    game.finished=true;
                }
                if(game.TacticalNotice && !game.delegated && game.tick==game.roleRevisionTick &&
                    !game.pending && revisit==null) { budget=0; break; }
                // Spend no accelerated ticks inside a new receiving window.
                if(!reading && game.ReadingWindow && setbackFrame==null) { budget=0; break; }
                if(setbackFrame!=null)
                {
                    passFinger=shieldFinger=-1;
                    budget=0; aiming=picking=false;
                    StopSteering();
                    Save();
                    break;
                }
                if(shieldFinger>=0 && !game.shield && !game.pending) BuildControls();
                if(simulating && game.interval) game.NextHalf();
                if(defenceSteps>0 && --defenceSteps==0 && steer<0) StopSteering();
                if(game.celebrate && !game.delegated)
                {
                    SelectGoalMove();
                    if(!game.finished) replay?.Confirm(game);
                    if(!game.finished) { budget=0; break; }
                }
                if(game.pending || game.interval || game.finished)
                {
                    budget=0; aiming=false;
                    shotX=shotY=0; effort=75; method=ShotMethod.Normal;
                    Save(); BuildControls(game.pending); break;
                }
            }
            if (!game.Practice && game.Minute!=saveMinute && game.Minute%5==0) Save();
            Render();
        }

#if UNITY_EDITOR
        internal bool ShowingSetback => setbackFrame!=null;
        internal void LoadControlSample(FullMatch sample) => Start(sample);
        internal void RenderMotionSample(FullMatch sample,float leadTicks,bool reduced) => eye.ShowFixture(sample,false,reduced:reduced,leadTicks:leadTicks);
#endif
        FullMatch setbackFrame;
        Setback setbackKind;
        int setbackRival;
        const float OutcomeMotion=1.48f,OutcomeHold=.17f;
        float setbackTime,scanSeconds;

        void StartSetback(FullMatch frame,Setback kind,int rival)
        {
            setbackFrame=frame; setbackKind=kind; setbackRival=rival; setbackTime=0;
            eye.RememberCamera();
        }

        string SetbackLabel() => setbackKind switch {
            Setback.Dispossessed=>"TACKLED  /  Possession lost",
            Setback.MissedTackle=>"MISSED TACKLE  /  Runner through",
            Setback.Interception=>"PASS INTERCEPTED",
            Setback.PassOut=>"PASS OUT OF PLAY",
            Setback.Offside=>"OFFSIDE  /  Run too early",
            Setback.Block=>"SHOT BLOCKED",
            Setback.ReboundCleared=>"REBOUND    /    Defence recovered",
            Setback.Save=>"SAVED  /  Keeper held it",
            Setback.Over=>"OVER THE BAR",
            Setback.Short=>"SHOT FELL SHORT",
            Setback.HeavyTouch=>"HEAVY TOUCH  /  Lost the race",
            _=>setbackFrame.overhit ? "OVERHIT  /  Wide" : "WIDE OF GOAL"
        };

        void ShowRating()
        {
            bool visible=game!=null && !game.Practice && !studio && revisit==null &&
                !game.finished && !game.interval && !paused && !walkout;
            Show(performance,visible);
            if(!visible) return;
            string plan=!game.OnPitch ? $"OFF {game.offMinute}′" : !game.Manual ? "SENT OFF" :
                game.PlannedExit==0 ? "" : game.ExitSoon ? $"SUB IN {game.PlannedExit-game.Minute} MIN" :
                $"PLANNED OFF {game.PlannedExit}′";
            performance.text=$"{eye.HeroStyle.Number:00}    RATING  {game.Rating/10f:0.0}"+(plan=="" ? "" : "     /     "+plan);
            performance.EnableInClassList("warning",game.ExitSoon || !game.Manual);
        }

        void SkipToResult()
        {
            if(game.Manual || game.finished || game.Practice || revisit!=null) return;
            if(game.interval) { eye.EndPresentation(); presentationTime=0; game.NextHalf(); }
            paused=false;
            game.delegated=true;
            speed=240;
            StopSteering();
            Save(); BuildControls(); Render();
        }

        void Render()
        {
            if(game!=null)
            {
                audio.SuspendCrowd(paused || studio || game.delegated || revisit!=null);
                Listen();
                audio.Break(game.interval || game.finished && !game.celebrate);
            }
            if(crowd!=null && game!=null)
            {
                var cue=crowd.Observe(game);
                if(cue!=CrowdCue.Quiet)
                {
                    audio.Respond(cue,crowd.Profile);
                    eye.CrowdFrame(crowd.Frame(0));
                }
            }
            if(game==null || paused || studio || game.finished || game.interval || setbackFrame!=null || walkout)
                Show(passGuide,false);
            ShowRating();
            Show(skipGoal,!studio && game!=null && game.celebrate && !paused && !game.delegated && (!game.finished || goalSeconds<2));
            if(studio)
            {
                eye.Portrait(studioSlot,turn,preview<0 && face,seconds,preview<0 && running,expression,Mathf.SmoothStep(0,1,intensity),preview);
                return;
            }
            if(game==null) return;
            if(callPad!=null) Show(callPad,game.owner>=0 && game.owner<11 && game.owner!=FullMatch.User);
            if(setbackFrame!=null && !paused)
            {
                angle.SetEnabled(false);
                Show(panel,false); Show(hud,false); Show(sight,false);
                foreach(var target in targets) Show(target,false);
                report.text=SetbackLabel();
                if(EyeView.NearMiss(setbackFrame,setbackKind))
                    report.text=setbackKind==Setback.Over ? "JUST OVER   /   Crossbar" : "JUST WIDE   /   Post";
                if(!game.Practice && setbackTime>.56f*OutcomeMotion && !reduced)
                    report.text=MatchSoundscape.Reply(setbackFrame,setbackKind) ?? report.text;
                clock.text=game.Practice ? Titles[(int)game.scenario].ToUpperInvariant() : $"{game.Minute:00}′";
                eye.ShowSetback(setbackFrame,setbackKind,setbackRival,setbackTime/OutcomeMotion,reduced);
                return;
            }
            int[] goals=game.penalties ? game.penGoals : game.goals;
            string opponent=game.TeamCode(1);
            string home=game.TeamCode(0);
            board.text=$"{home}     {goals[0]}   -   {goals[1]}     {opponent}";
            if(game.EntranceTrial) board.text=$"TRIAL   {game.lessonAttempt+1} / 3";
            string time=game.trapDrillV1 ? "WIDE TRAP" : game.receptionDrillV1 ? "FIRST TIME" :
                game.defenderDrillV1!=DefenderStyle.None ? "DUEL / "+game.defenderDrillV1.ToString().ToUpperInvariant() :
                game.chopDrillV1 ? "SLIDE & CHOP" : game.EntranceTrial ? game.EntranceStage : game.knockout && game.penalties ? "SHOOTOUT" : game.Practice ? (reviewing ? $"{(int)game.scenario:00}/{Titles.Length-1}   " : "")+Titles[(int)game.scenario].ToUpperInvariant() :
                $"{game.period}H   {game.Minute:00}:{game.periodTick/60%60:00}"+(game.added>0 ? " +"+game.added/3600 : "");
            if(game.returnLeg && !game.penalties)
            {
                int lead=game.goals[0]-game.goals[1]+game.aggregateLead;
                time+="   AGG "+(lead>0 ? "+" : "")+lead;
            }
            if(walkout || CareerFixture && (game.finished || game.interval))
            {
                RenderPresentation(time);
                return;
            }
            double remaining=game.pending ? Math.Max(0,game.DecisionSeconds-game.decisionElapsed) : 0;
            clock.MarkDirtyRepaint();
            clock.EnableInClassList("urgent",game.pending && remaining<=1);
            clock.text=time+"     /     "+(game.finished ? "END" : game.interval ? "BREAK" : game.pending ? $"{(aiming ? "AIM" : picking ? "TARGET" : game.defending ? "DEFEND" : "DECIDE")}   {Math.Ceiling(remaining*10)/10:0.0}s" : game.delegated ? "SIMULATING" : game.loose ? "LOOSE BALL" : game.team==1 ? "DEFEND" : game.Direction(0)>0 ? "ATTACK ↑" : "ATTACK ↓");
            report.text=game.pending ? game.defending ? "Stop the runner" : game.inAir ? "Aerial contact" :
                game.restart!=Restart.None ? game.restart.ToString()+$"   /   No. {eye.HeroStyle.Number}" : "Aim with stick or drag PASS to direct the ball" : eye.HeroStyle.ApplyNumber(game.news);
            if(game.ControllingTouch && game.lastMove==MatchAction.Feint && game.feintRead!=MarkerRead.None)
                report.text=game.feintRead==MarkerRead.Shift ? "BITES    /    Break away" :
                    game.feintRead==MarkerRead.Step ? "STEPS IN    /    Protect the ball" : "HOLDS    /    Find another lane";
            if(game.ChoosingRun) report.text=game.returnPartnerV1<=1 ? "OVERLAP   /   Steer your run" :
                game.returnCalledV1 ? "CALLED   /   Find space" : "ONE-TWO   /   Run or call";
            if(game.ReadingWindow) report.text=game.kickQueuedV1 ?
                (game.firstTouchV1==MatchAction.Shoot ? $"FIRST TIME   /   {game.kickStyleV1} {game.kickPowerV1}%" :
                    $"FIRST TIME   /   Pass to #{eye.HeroStyle.ShirtFor(game.kickReceiverV1)}") : game.TouchPrepared ?
                (game.firstTouchV1==MatchAction.Cushion ? "CUSHION" : game.firstTouchV1==MatchAction.Push ? "PUSH" : "CARRY")+
                (game.firstSideV1<0 ? " LEFT" : game.firstSideV1>0 ? " RIGHT" : "")+
                " SET   /   Touch to change" :
                game.returningV1 ? "RETURN   /   Scan or set your touch" :
                game.CanPrepareTouch && incomingTouch!=null ? "INCOMING   /   Scan or set your touch" :
                game.readIncoming ? "READY   /   Take control on receipt" : "INCOMING   /   Hold ‹‹ or ›› to scan";
            if (game.pending && game.Practice && !aiming && game.decisions==0) report.text=Hints[(int)game.scenario];
            if(game.trapDrillV1 && game.pending && game.decisions==0)
                report.text="Hold SHIELD   /   Release and find #8";
            if(game.receptionDrillV1 && game.ReadingWindow && !game.TouchPrepared)
                report.text="Aim   /   Release PASS or SHOOT before contact";
            if(game.chopDrillV1 && game.pending && game.decisions==0)
                report.text="Hold ↑ and tap TOUCH   /   Flick on the slide";
            if(!paused && !game.pending && game.SlideVisible)
            {
                var slide=game.slideV1;
                if(slide.result==SlideResult.Chopped) report.text="CHOP   /   Defender beaten";
                else if(game.Sliding && slide.victim==FullMatch.User && game.Allows(Technique.Cut))
                    report.text=slide.side==0 ? "SLIDE   /   Flick sideways or back" : slide.backChop ? "BACK CHOP" : "SIDE CHOP";
            }
            if(game.EntranceTrial && game.pending) report.text=game.EntranceCue;
            else if(game.Lesson && game.pending) report.text=(game.mentorAttempt ? "MENTOR   ·   " : $"{game.lessonAttempt+1}/3   ·   ")+game.LessonCue;
            if(game.pending && game.defending && !game.followUp && !game.inAir && game.restart==Restart.None)
                report.text="Tackle standing   /   Aim + SLIDE to commit";
            if(game.pending && game.defending && game.followUp) report.text="CONTAINED    /    Choose your next step";
            if(game.pending && game.owner==FullMatch.User && game.news=="Return intercepted") report.text="INTERCEPTED    /    Start the counter";
            if(game.pending && game.owner==FullMatch.User && game.news=="Poke recovered") report.text="BALL WON    /    Start the counter";
            if(game.loose) report.text=game.touchRace ? "HEAVY TOUCH    /    Chase the ball" : game.poked ? "POKED FREE    /    Race for the ball" :
                game.LiveBlock ? "BLOCKED    /    Ball still live" : game.keeperOutcome==KeeperOutcome.Parried ?
                "PARRIED    /    Race for the loose ball" : "LOOSE BALL";
            if(game.loose && game.poked && game.SlideVisible && game.slideV1.result==SlideResult.Ball)
                report.text="SLIDE   /   Race for the ball";
            if (game.pending && game.secondChance && !aiming) report.text="SECOND CHANCE    /    Choose your finish";
            if(game.pending && game.regathered) report.text="CONTROLLED    /    Choose your next move";
            if(game.TacticalNotice && !game.delegated && !game.pending && !game.ReadingWindow &&
                !game.LinkedPlay && game.Manual)
                report.text=paused && game.announcedIntentV1!=0 ? $"MATCH PLAN   /   No. {eye.HeroStyle.Number}" : game.Instruction;
            if(game.Advantage) report.text="ADVANTAGE    /    "+((game.advantageUntil-game.tick)/60f).ToString("0.0")+" s";
            if(!game.Manual && !game.finished) report.text=game.delegated ? "Simulating to full time…" : game.OnPitch ? "Sent off   /   Watching" :
                game.offMinute==45 ? "Off at half-time   /   Your request" : $"Substituted {game.offMinute}′   /   Planned minutes";
            if(game.pending && game.news=="Advantage recalled") report.text="ADVANTAGE RECALLED    /    Free kick";


            if (game.pending && game.penalties) report.text="Your kick   /   Round "+(game.penKicks[0]+1);
            if(contactLead>0 && game.shot) report.text=game.overhit ? "OVERHIT    /    WIDE" : contactLead>10 ? "RUN-UP" : "STRIKE";
            if(crowd!=null && game.celebrate && !game.delegated)
            {
                bool hosts=game.team==(game.awayFixture ? 1 : 0);
                clock.text="GOAL   /   "+game.TeamCode(game.team)+"   ·   "+time;
                report.text=hosts ? "The home end erupts!" : "The away end roars over the boos!";
                if(crowd.Profile.derby) report.text=hosts ? "Derby goal! The home end erupts!" : "The away end owns the derby moment!";
                if(game.Minute>=82 && game.goals[game.team]==game.goals[1-game.team]+1)
                    report.text="Late lead!   /   "+game.TeamCode(game.team);
            }
            bool player=eye.Shoulder!=0 || game.celebrate && !game.delegated || game.pending || game.DefensiveView && !game.delegated || game.scenario==Situation.Rebound || game.LinkedPlay;
            bool live=player || broadcast!=game.Practice;
            bool showingReplay=replay?.Playing==true && !paused && !game.delegated;
            angle.SetEnabled(!aiming && !picking && !showingReplay);
            angle.text=player ? (broadcast ? "BACK" : "WIDE") : live ? "2D" : "3D";
            if(showingReplay && field.contentRect.width>0 && field.contentRect.height>0)
            {
                clock.text="REPLAY   /   "+game.TeamCode(game.team)+"   ·   "+time;
                report.text=$"GOAL   /   #{eye.HeroStyle.ShirtFor(game.squad[game.lastKicker].id)}";
                eye.ShowReplay(replay.Frame(),replay.Progress,replay.LeadTicks);
            }
            else if(live && field.contentRect.width>0 && field.contentRect.height>0)
                eye.ShowFixture(game,!player || broadcast || picking,windup,method,effort,goalSeconds,goalMove,reduced,contactLead);
            else eye.Hide();
            if(game.ChoosingRun && eye.Active && !broadcast && eye.Shoulder==0 && game.owner>=0)
            {
                // Only cue the known recipient. A shoulder check still reveals the passing lane.
                var point=eye.PlayerPoint(game.owner);
                if(point.z<=0 || point.x<0 || point.x>1)
                {
                    bool left=(point.x<.5f)!=(point.z<0);
                    string side=left ? "LEFT" : "RIGHT";
                    string action=game.returnCalledV1 ? "Find space" : "Run or call";
                    report.text=$"#{RunnerNumber(game.owner)} {side}   /   {action}";
                }
            }
            Show(hud,!paused && !game.finished && !game.interval && !game.celebrate && contactLead<=0);
            if(eye.Shoulder!=0 && !paused && eye.Active)
            {
                if(game.DefensiveView && game.team==1) eye.ReadThreat(game);
                else eye.ReadShoulder(game);
            }
            if(game.DefensiveView && game.team==1 && !paused && eye.Threat(game) is string threat)
                report.text=threat;
            DrawPad();
            bool stickPreview=PreviewStick();
            bool guide=stickPreview || !paused && passFinger>=0 && selected>=0 &&
                passDrag.magnitude<=WingerGestures.Cancel;
            Show(passGuide,guide);
            if(guide) passGuide.MarkDirtyRepaint();
            if(!stickPreview && eye.Shoulder==0 && !aiming && !picking && !paused && passFinger<0 && shieldFinger<0 &&
                !game.TouchPrepared && (game.ReadingWindow || game.pending && !game.defending && !game.inAir))
            {
                string pressure=eye.LastPressure(game);
                if(pressure!=null)
                {
                    int option=eye.ScannedRunner(game);
                    report.text="SAW "+pressure+(option<0 ? "" : $"  /  #{RunnerNumber(option)} {eye.ReadLane}");
                }
            }
            for(int i=0;i<targets.Length;i++)
            {
                bool visible=picking && !paused && eye.Active && game.CanTarget(i);
                if(visible)
                {
                    int shirt=RunnerNumber(i);
                    if(targetShirts[i]!=shirt)
                    {
                        targetShirts[i]=shirt;
                        targets[i].text=shirt.ToString();
                    }
                    targets[i].EnableInClassList("equipped",i==selected);
                    Vector3 v=eye.PlayerPoint(i);
                    float x=v.x*field.contentRect.width, y=(1-v.y)*field.contentRect.height;
                    visible=v.z>0 && x>18 && x<field.contentRect.width-18 && y>32 && y<field.contentRect.height;
                    targets[i].style.left=x-16; targets[i].style.top=y-32;
                }
                Show(targets[i],visible);
            }
            field.MarkDirtyRepaint();
        }

        const int PitchControlsHeight=159;
        void Draw(MeshGenerationContext ctx)
        {
            if(game==null || eye.Active) return;
            var p=ctx.painter2D;
            float w=field.contentRect.width,h=field.contentRect.height;
            if(!paused && !game.finished && !game.interval) h=Mathf.Max(1,h-PitchControlsHeight);
            float scale=Mathf.Min(w/72,h/108);
            Vector2 Pos(float x,float y)=>new Vector2(w/2+x*scale,h/2-y*scale);
            void Line(float x,float y,float x2,float y2)
            {
                p.BeginPath(); p.MoveTo(Pos(x,y)); p.LineTo(Pos(x2,y2)); p.Stroke();
            }
            void Rect(float x,float y,float width,float height)
            {
                p.BeginPath(); p.MoveTo(Pos(x,y)); p.LineTo(Pos(x+width,y)); p.LineTo(Pos(x+width,y-height));
                p.LineTo(Pos(x,y-height)); p.ClosePath(); p.Fill();
            }
            for(int n=0;n<16;n++)
            {
                p.fillColor=n%2==0 ? new Color32(20,125,90,255) : new Color32(24,136,95,255);
                Rect(-34,52-n*6.5f,68,6.5f);
            }
            p.lineWidth=1.2f; p.strokeColor=new Color(1,1,1,.76f);
            Line(-34,0,34,0);
            p.BeginPath(); p.Arc(Pos(0,0),9.15f*scale,0,360); p.Stroke();
            for(int side=-1;side<=1;side+=2)
            {
                Line(-34,52*side,34,52*side); Line(34*side,52,34*side,-52);
                void Area(float width,float z)
                {
                    Line(-width,52*side,-width,z*side); Line(width,52*side,width,z*side);
                    Line(-width,z*side,width,z*side);
                }
                Area(20.16f,35.5f); Area(9.16f,46.5f); Area(3.66f,53.5f);
            }
            void Disc(Vector2 at,float radius,Color col)
            { p.fillColor=col; p.BeginPath(); p.Arc(at,radius,0,360); p.Fill(); }
            for(int i=0;i<22;i++)
            {
                if(game.cards[i]>=2) continue;
                var a=game.squad[i];
                var pos=Pos(a.x*.001f,a.y*.001f);
                if(i==FullMatch.User && game.Manual) Disc(pos,9,new Color32(243,255,53,255));
                Disc(pos,6.5f,new Color32(3,21,42,255));
                var strip=i<11 ? eye.OurStrip : eye.TheirStrip;
                if(strip.Active) Disc(pos,5.65f,strip.Number);
                Disc(pos,5,strip.Active ? strip.shirt : i<11 ? new Color32(0,237,219,255) : new Color32(255,102,74,255));
            }
            Disc(Pos(game.x*.001f,game.y*.001f),4,Color.white);
        }
    }
}
