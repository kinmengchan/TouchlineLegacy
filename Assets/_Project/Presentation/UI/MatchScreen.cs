using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed class MatchScreen
    {
        readonly SquadRecords records=new();
        const string FixtureKey="Touchline.Exhibition.Active.v1";
        string fixtureId;
        const string SaveKey="Touchline.Fixture.1";
        static readonly string[] Titles={"Full match","One on one","Through ball","Finishing","Cross",
            "Aerial duel","Interception","Penalty","Free kick","Corner","Throw-in","Goal kick","Shootout","Rebound","Close down","Screen pass","Beat the press","Pick a runner","Advantage"};
        const string ReviewKey="Touchline.Review.1";
        static readonly string[] Hints={"","Beat the keeper or square the ball","Thread a pass ahead of the striker",
            "Pick a corner and set your power","Try a low cross, loft or cutback","Head it or bring it down",
            "Try an early tackle from distance","Choose a corner from the spot","Beat the wall or lay it off",
            "Deliver to the six-yard box","Find a short outlet or throw ahead","Move to receive the keeper’s pass",
            "Alternate kicks until a winner emerges","Second chance   /   Finish the rebound",
            "Jockey first, then time your tackle","Screen the return to the keeper",
            "Carry   /   Choose a touch and exit lane","Through   /   Choose your runner","Advantage   /   Attack before the whistle"};
        readonly VisualElement top,field,controls,panel,lobby,wrapper,review;
        readonly Button[] targets=new Button[11];
        bool reviewing, picking, dribbling, lead;
        int weight=2;
        int checkedMask,flagMask;
        const int Seed=872101;
        readonly Label board,clock,report;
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
        Vector2 origin;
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

        public MatchScreen(VisualElement root,Camera camera,Action<string> navigate)
        {
            checkedMask=PlayerPrefs.GetInt(ReviewKey+".seen",0);
            flagMask=PlayerPrefs.GetInt(ReviewKey+".flag",0);
            this.navigate=navigate;
            root.AddToClassList("fixture");
            wrapper=Box(root,"fixture-body");
            top=Box(wrapper,"fixture-row");
            Button(top,"PauseFixture","II",Pause,"mini");
            board=Text(top,"","scoreline");
            angle=Button(top,"CameraMode","3D",()=>{ broadcast=!broadcast; Render(); },"mini");
            clock=Text(wrapper,"","ticker");
            field=Box(wrapper,"stadium");
            field.generateVisualContent+=Draw;
            eye=new EyeView(field,camera);
            for(int i=0;i<targets.Length;i++)
            {
                int slot=i;
                targets[i]=Button(field,"Runner"+slot,(slot+1).ToString(),()=>{
                    if(picking && !paused && game.Deliver(slot,lead,weight)) Committed();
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
            skipGoal=Button(field,"SkipGoal","Skip",SkipGoal,"mini");
            skipGoal.style.position=Position.Absolute;
            skipGoal.style.bottom=8; skipGoal.style.right=8;
            Show(skipGoal,false);
            report=Text(wrapper,"","news");
            controls=Box(wrapper,"match-controls");
            panel=Box(wrapper,"sheet");
            review=Box(wrapper,"fixture-row");
            lobby=Box(root,"fixture-body");
            Lobby();
        }

        void Lobby()
        {
            studio=false; spinId=-1;
            Show(top,true); eye.Hide(); game=null; reviewing=false;
            Show(wrapper,false); Show(lobby,true);
            lobby.Clear();
            var scroll=new ScrollView(ScrollViewMode.Vertical);
            lobby.Add(scroll);
            var card=Box(scroll,"fixture-card");
            Text(card,"GLASSWATER   /   MATCH CENTRE","kicker");
            Text(card,"ELEVEN   v   ELEVEN","mast");
            Text(card,"07    RIGHT WING      /      4-3-3","role");
            Text(card,"Hold width. Attack the space behind the fullback.\nTrack the overlap when you lose possession.","description");
            Button(card,"Studio","PLAYER STUDIO    /    View squad",()=>{turn=-14; face=true; running=false; seconds=0; expression=nextExpression=EyeView.Expression.Neutral; intensity=0; Studio(3);},"wide");
            if(PlayerPrefs.HasKey(SaveKey))
                Button(card,"ContinueMatch","RESUME MATCH",()=>Start(JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(SaveKey)),true),"primary");
            int seen=0;
            for (int i=1;i<Titles.Length;i++) if((checkedMask&(1<<i))!=0) seen++;
            Button(card,"ReviewAll","REVIEW ALL     /     "+seen+" OF "+(Titles.Length-1),()=>{
                reviewing=true;
                int first=1;
                while (first<Titles.Length && (checkedMask&(1<<first))!=0) first++;
                Start(FullMatch.Start(Seed,(Situation)(first==Titles.Length ? 1 : first)));
            },"primary");
            if (seen>0) Button(card,"Summary","Review notes   /   Revisit flags",Summary,"wide");
            var modes=Box(card,"fixture-row");
            Button(modes,"Key","Key moments",()=>Kickoff(true));
            Button(modes,"League","Full 90 min",()=>Kickoff(false));
            Text(card,$"TRAINING GROUND     /     {Titles.Length-1} SITUATIONS","kicker");
            for(int i=1;i<Titles.Length;i+=2)
            {
                var row=Box(card,"fixture-row");
                for(int j=i;j<i+2 && j<Titles.Length;j++)
                {
                    var s=(Situation)j;
                    string badge=(flagMask&(1<<j))!=0 ? "!  " : (checkedMask&(1<<j))!=0 ? "+  " : "";
                    Button(row,s.ToString(),badge+Titles[j],()=>Start(FullMatch.Start(Seed,s)));
                }
            }
            var links=Box(card,"fixture-row");
            Button(links,"Match2D","Winger drill",()=>navigate("Match2D"),"quiet");
            Button(links,"MainMenu","Main menu",()=>navigate("MainMenu"),"quiet");
        }

        bool studio,face,running;
        EyeView.Expression expression,nextExpression;
        float intensity,windup,goalSeconds;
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
            Button(footer,"CancelLook","Cancel",()=>End(false));
            Button(footer,"SaveLook","Save look",()=>End(true)).AddToClassList("save-look");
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
                Button(controls,"RotateGoals",Favourite<0 ? "Rotation on" : "Rotate all eight",()=>Choose(-1),"quiet");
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
                var match=FullMatch.Start(Seed);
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
            eye.Hide(); game=null;
            Show(wrapper,false); Show(lobby,true);
            lobby.Clear();
            var scroll=new ScrollView(ScrollViewMode.Vertical);
            lobby.Add(scroll);
            var card=Box(scroll,"fixture-card");
            Text(card,"REVIEW NOTES","mast");
            Text(card,"Tap a situation to retry. Marks stay on this device.","description");
            for(int i=1;i<Titles.Length;i++)
            {
                var scenario=(Situation)i;
                bool flagged=(flagMask&(1<<i))!=0;
                string mark=flagged ? "FLAG" : (checkedMask&(1<<i))!=0 ? "OK" : "OPEN";
                Button(card,"Check"+i,$"{i:00}    {Titles[i]}    /    {mark}",()=>{
                    reviewing=true; Start(FullMatch.Start(Seed,scenario));
                },flagged ? "flagged" : "wide");
            }
            Button(card,"Lobby","Match centre",Lobby,"primary");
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
            windup=goalSeconds=0; game=match;
            if(game.celebrate) SelectGoalMove();
            game.steerX=game.steerY=0; steer=-1;
            speed=game.Practice ? 1 : game.delegated ? 240 : game.keyMoments ? 48 : 12;
            paused=broadcast=aiming=picking=dribbling=false;
            method=ShotMethod.Normal; effort=75; shotX=shotY=0;
            review.Clear();
            Show(review,reviewing);
            if(reviewing)
            {
                Button(review,"Repeat","RETRY",()=>Start(FullMatch.Start(game.seed,game.scenario)),"third");
                Button(review,"Flag","FLAG  >",()=>Mark(true),"third");
                Button(review,"Next","OK  >",()=>Mark(false),"third");
            }
            budget=0; saveMinute=-1;
            eye.Reset();
            Show(lobby,false); Show(wrapper,true);
            BuildControls();
            Render();
        }
        void Save()
        {
            if(game==null || game.Practice) return;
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
        public void Pause()
        {
            if(game==null || game.finished || game.interval) return;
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
            windup=0; aiming=picking=dribbling=false; budget=0; Save(); BuildControls(); Render();
        }

        void Back()
        {
            aiming=picking=dribbling=false; shotX=shotY=0;
            BuildControls(); Render();
        }

        void PassMenu()
        {
            Text(controls,lead ? "LEAD A RUNNER    /    5.2 m ahead" : "PASS TO FEET    /    Select a teammate","kicker");
            var options=new System.Collections.Generic.List<int>();
            for(int i=0;i<11;i++) if(game.CanTarget(i)) options.Add(i);
            options.Sort((a,b)=>game.GapTo(a).CompareTo(game.GapTo(b)));
            for(int i=0;i<options.Count;i+=3)
            {
                var row=Box(controls,"fixture-row");
                for(int j=i;j<i+3 && j<options.Count;j++)
                {
                    int slot=options[j];
                    int dx=(game.squad[slot].x-game.x)*game.Direction(0);
                    string lane=dx< -2200 ? "L" : dx>2200 ? "R" : "C";
                    Button(row,"Target"+slot,$"#{slot+1}  {lane}  {game.GapTo(slot)/1000}m",()=>{
                        if(game.Deliver(slot,lead,weight)) Committed();
                    },"third");
                }
            }
            var pace=Box(controls,"fixture-row");
            for(int i=1;i<=3;i++)
            {
                int n=i;
                Button(pace,"Weight"+n,n==1 ? "Soft" : n==2 ? "Normal" : "Driven",()=>{weight=n; BuildControls();},weight==n ? "chosen" : "third");
            }
            Button(controls,"CancelPass","Back",Back,"quiet");
        }

        void TouchMenu()
        {
            Text(controls,"EXIT LANE    /    Facing their goal","kicker");
            void Lane(MatchAction action,string title)
            {
                var row=Box(controls,"fixture-row");
                for(int i=-1;i<=1;i++)
                {
                    int dir=i;
                    if(action==MatchAction.Feint && i==0) continue;
                    string label=dir<0 ? "‹ "+title : dir>0 ? title+" ›" : title+" ↑";
                    Button(row,action.ToString()+dir,label,()=>{
                        if(game.Choose(action,dir*850,800)) Committed();
                    },action==MatchAction.Feint ? "nav" : "third");
                }
            }
            Lane(MatchAction.Carry,"Close");
            Lane(MatchAction.Push,"Push");
            Lane(MatchAction.Feint,"Feint");
            Button(controls,"CancelTouch","Back",Back,"quiet");
        }

        void PlayControls()
        {
            var row=Box(controls,"fixture-row");
            var pad=Text(row,"DRAG   /   RUN","steering");
            pad.RegisterCallback<PointerDownEvent>(e=>{
                if (steer>=0 || game==null || game.delegated) return;
                steer=e.pointerId; origin=e.position;
                pad.CapturePointer(steer);
            });
            pad.RegisterCallback<PointerMoveEvent>(e=>{
                if (steer!=e.pointerId || game==null) return;
                var v=Vector2.ClampMagnitude(((Vector2)e.position-origin)/35,1);
                game.steerX=(int)(v.x*1000); game.steerY=(int)(-v.y*1000);
            });
            pad.RegisterCallback<PointerUpEvent>(e=>{if(steer==e.pointerId) StopSteering();});
            pad.RegisterCallback<PointerCaptureOutEvent>(e=>{if(steer==e.pointerId) StopSteering();});
            pad.RegisterCallback<PointerCancelEvent>(e=>{if(steer==e.pointerId) StopSteering();});
            Button(row,"Signal","CALL",()=>game.Call(),"third");
            Button(row,"Rate",speed+"x",()=>{
                speed=speed==1 ? 4 : speed==4 ? 12 : speed==12 ? 48 : 1;
                game.delegated=false;
                BuildControls();
            },"third");
            if(!game.Manual) { pad.SetEnabled(false); row.Q<Button>("Signal").SetEnabled(false); }
            if(game.Practice)
            {
                if(!reviewing) Button(controls,"ResetPlay","Restart situation",()=>Start(FullMatch.Start(game.seed,game.scenario)),"quiet");
            }
            else Button(controls,"Simulate",game.delegated ? "Take control" : "Simulate to interval",()=>{
                game.delegated=!game.delegated; speed=game.delegated ? 240 : 12;
                BuildControls();
            },"quiet");
        }

        void StrikeControls()
        {
            Text(controls,"PICK A TARGET     /     "+method.ToString().ToUpperInvariant()+"   "+effort+"%","kicker");
            for(int y=1;y>=-1;y--)
            {
                var row=Box(controls,"fixture-row");
                for(int x=-1;x<=1;x++)
                {
                    int dx=x*850,dy=y*1000;
                    Button(row,"Aim"+x+"_"+y,shotX==dx && shotY==dy ? "●" : "·",()=>{
                        shotX=dx; shotY=dy; BuildControls();
                    },shotX==dx && shotY==dy ? "chosen" : "target");
                }
            }
            var adjust=Box(controls,"fixture-row");
            Button(adjust,"Reduce","- 5%",()=>{ effort=Math.Max(25,effort-5); BuildControls(); },"third");
            Button(adjust,"Style",method.ToString(),()=>{method=(ShotMethod)(((int)method+1)%4); BuildControls();},"third");
            Button(adjust,"Increase","+ 5%",()=>{effort=Math.Min(100,effort+5); BuildControls();},"third");
            var commit=Box(controls,"fixture-row");
            Button(commit,"Change","Back",()=>{ aiming=false; BuildControls(); });
            Button(commit,"Strike","STRIKE",()=>Resolve(MatchAction.Shoot),"gold");
        }

        void Decisions()
        {
            if(aiming) { StrikeControls(); return; }
            if(picking) { PassMenu(); return; }
            if(dribbling) { TouchMenu(); return; }
            void Pair(MatchAction a,MatchAction b)
            {
                var row=Box(controls,"fixture-row");
                void Choose(MatchAction action)
                {
                    if(action==MatchAction.Pass || action==MatchAction.Through)
                    {
                        lead=action==MatchAction.Through; picking=true; weight=2; BuildControls(); Render();
                    }
                    else if(action==MatchAction.Carry) { dribbling=true; BuildControls(); Render(); }
                    else Resolve(action);
                }
                Button(row,a.ToString(),a.ToString(),()=>Choose(a));
                Button(row,b.ToString(),b.ToString(),()=>Choose(b));
            }
            if(game.defending)
            {
                var row=Box(controls,"fixture-row");
                Button(row,"Contain","Jockey",()=>Resolve(MatchAction.Contain));
                Button(row,"Tackle","Tackle",()=>Resolve(MatchAction.Tackle));
                Pair(MatchAction.Screen,MatchAction.Recover);
                Text(controls,$"Gap  {game.ChallengeGap/1000f:0.0} m    /    Screen the keeper or recover goal-side","description");
                return;
            }
            if(!game.inAir && game.restart!=Restart.Indirect && game.restart!=Restart.Throw && game.restart!=Restart.Corner)
                Button(controls,"Shoot","SHOOT    /    AIM",()=>{ aiming=true; BuildControls(); },"primary");
            if(game.restart==Restart.Penalty) return;
            if(game.inAir)
            {
                Pair(MatchAction.Head,MatchAction.Cushion);
                Pair(MatchAction.Pass,MatchAction.Clear);
                return;
            }
            Pair(MatchAction.Pass,MatchAction.Through);
            if(game.restart==Restart.Throw) return;
            if(game.restart==Restart.None) Pair(MatchAction.Carry,MatchAction.Shield);
            if(game.restart==Restart.None || game.restart==Restart.Corner || game.restart==Restart.FreeKick) Pair(MatchAction.Low,MatchAction.Loft);
            Pair(MatchAction.Cutback,MatchAction.Clear);
        }

        void BuildControls()
        {
            StopSteering();
            controls.Clear(); panel.Clear();
            bool modal=paused || game.finished || game.interval;
            Show(panel,modal); Show(controls,!modal);
            if(!modal)
            {
                if(game.pending) Decisions();
                else PlayControls();
                return;
            }
            Text(panel,game.finished ? "RESULT" : game.interval ? "HALF TIME" : "PAUSED","mast");
            Text(panel,game.news,"role");
            if(game.bookingMask!=0 || game.callbacks>0 || game.Cautions(0)+game.Cautions(1)>0)
                Text(panel,$"Bookings  {game.Cautions(0)} / {game.Cautions(1)}    •    Sent off  {game.Dismissals(0)} / {game.Dismissals(1)}","description");
            if(game.missedPokes+game.screens+game.delays>0)
                Text(panel,$"Delays  {game.delays}    •    Screens  {game.screens}    •    Misses  {game.missedPokes}","description");
            if(game.parries+game.catches>0)
                Text(panel,$"Both keepers    /    Catches  {game.catches}    •    Parries  {game.parries}","description");
            Text(panel,$"Shots    {game.shots[0]}  /  {game.shots[1]}     •     Passes    {game.passes[0]}  /  {game.passes[1]}","description");
            Text(panel,$"No. 7    {game.Rating/10f:0.0}    •    Goals   {game.scored}    •    Tackles   {game.tackles}","description");
            if(!game.Practice && (game.finished || game.interval))
            {
                for(int j=0;j<Math.Min(game.entries,3);j++)
                    Text(panel,game.timeline[(game.entries-1-j)%8],"description");
            }
            if(!game.Practice)
                Text(panel,$"Passes  {game.completed}/{game.userPasses}    •    Touch races won  {game.wonTouches}    •    Lost  {game.losses}","description");
            if(game.interval)
            {
                if(game.Manual)
                    Button(panel,"Substitute",game.requestChange ? "Play second half instead" : "Request substitution at half-time",
                        ()=>{game.requestChange=!game.requestChange; Save(); BuildControls();},"quiet");
                Button(panel,"ResumeHalf",game.requestChange ? "Watch second half" : "Second half",()=>{game.NextHalf(); Save(); BuildControls(); Render();},"primary");
            }
            else if(game.finished)
                Button(panel,"Again","Play again",()=>Start(FullMatch.Start(game.seed,game.scenario)),"primary");
            else Button(panel,"Resume","Resume",()=>{paused=false; BuildControls();},"primary");
            Button(panel,"Lobby","Match centre",()=>{Save(); Lobby();},"quiet");
        }

        public void Advance(float dt)
        {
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
            // A scored practice attempt stops the domain clock at the whistle.
            if(game!=null && game.finished && game.celebrate && !paused && goalSeconds<2)
            {
                goalSeconds=Mathf.Min(2,goalSeconds+dt);
                Render();
                return;
            }
            if(game==null || paused || game.finished || game.interval) return;
            if(game.pending)
            {
                windup=Mathf.MoveTowards(windup,aiming ? 1 : 0,dt*5);
                Render();
                return;
            }
            if(game.celebrate && !game.delegated)
            {
                budget+=dt*FullMatch.Hz;
                while(budget>=1 && game.celebrate) { game.Step(); budget--; }
                if(!game.celebrate) budget=0;
                Render();
                return;
            }
            bool close=game.Practice || game.challenged && !game.delegated && game.tick-game.challengeStart<60 || !game.delegated && (game.loose || game.owner<0 && game.lastKicker==FullMatch.User ||
                game.owner==FullMatch.User && game.carryUntil>game.tick || game.duelUntil>game.tick);
            budget+=Math.Min(.1f,dt)*FullMatch.Hz*(close || steer>=0 ? 1 : speed);
            int steps=Math.Min(1800,(int)budget);
            budget-=steps;
            while(steps-->0)
            {
                game.Step();
                if(game.celebrate && !game.delegated)
                {
                    SelectGoalMove();
                    if(!game.finished) { budget=0; break; }
                }
                if(game.pending || game.interval || game.finished)
                {
                    budget=0; aiming=false;
                    shotX=shotY=0; effort=75; method=ShotMethod.Normal;
                    Save(); BuildControls(); break;
                }
            }
            if (!game.Practice && game.Minute!=saveMinute && game.Minute%5==0) Save();
            Render();
        }

#if UNITY_EDITOR
        internal void RenderMotionSample(FullMatch sample) => eye.ShowFixture(sample,false);
#endif
        void Render()
        {
            Show(skipGoal,!studio && game!=null && game.celebrate && !paused && !game.delegated && (!game.finished || goalSeconds<2));
            if(studio)
            {
                eye.Portrait(studioSlot,turn,preview<0 && face,seconds,preview<0 && running,expression,Mathf.SmoothStep(0,1,intensity),preview);
                return;
            }
            if(game==null) return;
            int[] goals=game.penalties ? game.penGoals : game.goals;
            board.text=$"GLA     {goals[0]}   -   {goals[1]}     KIL";
            string time=game.Practice ? (reviewing ? $"{(int)game.scenario:00}/{Titles.Length-1}   " : "")+Titles[(int)game.scenario].ToUpperInvariant() :
                $"{game.period}H   {game.Minute:00}:{game.periodTick/60%60:00}"+(game.added>0 ? " +"+game.added/3600 : "");
            clock.text=time+"     /     "+(game.finished ? "END" : game.interval ? "BREAK" : game.pending ? "DECIDE" : game.delegated ? "SIMULATING" : game.loose ? "LOOSE BALL" : game.team==1 ? "DEFEND" : game.Direction(0)>0 ? "ATTACK ↑" : "ATTACK ↓");
            report.text=game.pending ? game.defending ? "Stop the runner" : game.inAir ? "Aerial contact" :
                game.restart!=Restart.None ? game.restart.ToString()+"   /   No. 7" : "No. 7   /   Choose your move" : game.news;
            if (game.pending && game.Practice && !aiming && game.decisions==0) report.text=Hints[(int)game.scenario];
            if(game.pending && game.defending && game.followUp) report.text="CONTAINED    /    Choose your next step";
            if(game.pending && game.owner==FullMatch.User && game.news=="Return intercepted") report.text="INTERCEPTED    /    Start the counter";
            if(game.pending && game.owner==FullMatch.User && game.news=="Poke recovered") report.text="BALL WON    /    Start the counter";
            if(game.loose) report.text=game.touchRace ? "HEAVY TOUCH    /    Chase the ball" : game.poked ? "POKED FREE    /    Race for the ball" : "PARRIED    /    Race for the loose ball";
            if (game.pending && game.secondChance && !aiming) report.text="SECOND CHANCE    /    Choose your finish";
            if(game.pending && game.regathered) report.text="CONTROLLED    /    Choose your next move";
            if(game.Advantage) report.text="ADVANTAGE    /    "+((game.advantageUntil-game.tick)/60f).ToString("0.0")+" s";
            if(!game.Manual && !game.finished) report.text=game.OnPitch ? "SENT OFF    /    Watching" : "SUBSTITUTED    /    Watching";
            if(game.pending && game.news=="Advantage recalled") report.text="ADVANTAGE RECALLED    /    Free kick";
            if(picking) report.text="L   Left     /     C   Centre     /     R   Right";
            if(dribbling) report.text="Push for distance    /    Feint to change direction";
            if (game.pending && game.penalties) report.text="Your kick   /   Round "+(game.penKicks[0]+1);
            bool player=game.celebrate && !game.delegated || game.pending || game.DefensiveView && !game.delegated || game.scenario==Situation.Rebound || !game.delegated && (game.loose || game.owner<0 && game.lastKicker==FullMatch.User ||
                game.owner==FullMatch.User && game.carryUntil>game.tick);
            bool live=player || broadcast!=game.Practice;
            angle.text=player ? (broadcast ? "BACK" : "WIDE") : live ? "2D" : "3D";
            if(live && field.contentRect.width>0 && field.contentRect.height>0)
                eye.ShowFixture(game,!player || broadcast || picking,windup,method,effort,goalSeconds,goalMove,reduced);
            else eye.Hide();
            for(int i=0;i<targets.Length;i++)
            {
                bool visible=picking && !paused && eye.Active && game.CanTarget(i);
                if(visible)
                {
                    Vector3 v=eye.PlayerPoint(i);
                    float x=v.x*field.contentRect.width, y=(1-v.y)*field.contentRect.height;
                    visible=v.z>0 && x>18 && x<field.contentRect.width-18 && y>32 && y<field.contentRect.height;
                    targets[i].style.left=x-16; targets[i].style.top=y-32;
                }
                Show(targets[i],visible);
            }
            field.MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext ctx)
        {
            if(game==null || eye.Active) return;
            var p=ctx.painter2D;
            float w=field.contentRect.width,h=field.contentRect.height;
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
                if(i==FullMatch.User) Disc(pos,9,new Color32(243,255,53,255));
                Disc(pos,6.5f,new Color32(3,21,42,255));
                Disc(pos,5,i<11 ? new Color32(0,237,219,255) : new Color32(255,102,74,255));
            }
            Disc(Pos(game.x*.001f,game.y*.001f),4,Color.white);
        }
    }
}
