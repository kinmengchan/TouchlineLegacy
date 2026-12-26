using System;
using System.Collections.Generic;
using Touchline.Domain;

namespace Touchline.Gameplay
{
    [Serializable]
    public struct SteeringProfile
    {
        public RoleProfile role;
        public BreakTuning play;
        public int version, runMmPerTick, sprintMmPerTick, acceleration, braking, deadZonePercent;

        public void Validate()
        {
            if (version != 1 || runMmPerTick <= 0 || sprintMmPerTick <= runMmPerTick ||
                sprintMmPerTick > 1000 || acceleration <= 0 || braking <= 0 ||
                deadZonePercent < 0 || deadZonePercent >= 100)
                throw new ArgumentException("Invalid steering profile");
        }
    }

    public enum RunControl { Steer, Sprint, Call }
    public enum RunPhase { Down, Move, Up, Cancel }

    public readonly struct RunIntent
    {
        public readonly int Pointer, Tick, Sequence, X, Y;
        public readonly RunControl Control;
        public readonly RunPhase Phase;

        public RunIntent(int pointer, int tick, int sequence, RunControl control, RunPhase phase, int x, int y)
        {
            Pointer = pointer; Tick = tick; Sequence = sequence;
            Control = control; Phase = phase; X = x; Y = y;
        }
    }

    // One attempt. Inputs at tick N precede movement from N to N+1.
    public sealed class WingerRun
    {
        readonly SteeringProfile profile;
        readonly int[] owners = { -1, -1, -1 };
        readonly List<RunIntent> history = new();
        BreakState state;
        int x, y;
        public BreakState State => state;
        public BreakPlay Play { get; }
        public IReadOnlyList<RunIntent> History => history;
        public bool Paused { get; private set; }
        public bool Started { get; private set; }
        public RolePicture Position => profile.role.Read(state,BreakPhase.Attack,false,false);
        public int PositionedTicks { get; private set; }
        public int Calls { get; private set; }
        public bool ReceiveAssist { get; set; }
        public bool Guiding => ReceiveAssist && Play != null && Play.Window.Count>0 &&
            Play.Result==PlayResult.Live && Play.Contact?.FollowUp!=true && Play.Contact?.Struck!=true && !manual;
        bool manual, stickReleased;
        int entryX, entryY;
        public bool Held(RunControl control) => owners[(int)control] >= 0;

        public WingerRun(BreakState start, SteeringProfile profile, bool live = false)
        {
            profile.Validate();
            this.profile = profile;
            state = start;
            if (live) Play = new BreakPlay(profile.play);
        }

        public bool Input(int pointer, RunControl control, RunPhase phase, int dx = 0, int dy = 0)
        {
            if (Paused || pointer < 0) return false;
            int slot = (int)control;
            if (phase == RunPhase.Down)
            {
                if (Held(control) || Array.IndexOf(owners, pointer) >= 0) return false;
                owners[slot] = pointer;
                if (control == RunControl.Call) Calls++;
            }
            else if (owners[slot] != pointer) return false;

            if (phase == RunPhase.Up || phase == RunPhase.Cancel)
            {
                owners[slot] = -1;
                dx = dy = 0;
            }
            if (control == RunControl.Steer)
            {
                dx = Math.Clamp(dx,-1000,1000);
                dy = Math.Clamp(dy,-1000,1000);
                int length = (int)Math.Ceiling(Math.Sqrt(dx*dx+dy*dy));
                if (length <= profile.deadZonePercent*10) dx = dy = 0;
                else if (length > 1000) { dx = dx*1000/length; dy = dy*1000/length; }
                if (phase == RunPhase.Move && dx == x && dy == y) return false;
                if (Guiding)
                {
                    // Lifting a thumb is safe. A new drag or a sharp change hands control back.
                    if (dx==0 && dy==0) stickReleased=true;
                    else if (stickReleased || dx*entryX+dy*entryY<=0) manual=true;
                }
                x = dx; y = dy;
            }
            else if (phase == RunPhase.Move) return false;
            history.Add(new RunIntent(pointer,state.ClockTicks,history.Count,control,phase,dx,dy));
            Started = true;
            return true;
        }

        public void SetPaused(bool paused)
        {
            if (paused == Paused) return;
            if (paused)
                for (int i=0; i<owners.Length; i++)
                    if (owners[i] >= 0) Input(owners[i],(RunControl)i,RunPhase.Cancel);
            Paused = paused;
        }

        public void Step()
        {
            if (!Started || Paused || Play != null && Play.Result != PlayResult.Live) return;
            if (Play?.AwaitingFollowUp==true) return;
            if (Play?.Contact?.FollowUp==true && (Play.Contact.Active || Play.Contact.Carrying))
            {
                Play.Step(ref state,profile.role,Calls,profile.sprintMmPerTick,profile.acceleration);
                state.ClockTicks++;
                return;
            }
            ref var actor = ref state.Winger;
            int speed = Held(RunControl.Sprint) ? profile.sprintMmPerTick : profile.runMmPerTick;
            int dx = speed*x/1000 - actor.vx, dy = speed*y/1000 - actor.vy;
            int limit = x == 0 && y == 0 ? profile.braking : profile.acceleration;
            if (ReceiveAssist && !manual && Play?.Contact?.Struck==true &&
                Play.Contact.Action==FirstAction.Touch && !Held(RunControl.Steer))
            {
                var here=Meeting.At(actor);
                var goal=Play.Contact.Exit;
                var next=here.Towards(goal,speed,Meeting.Distance(here,goal));
                dx=next.X-actor.x-actor.vx;
                dy=next.Y-actor.y-actor.vy;
            }
            if (Guiding)
            {
                // Pace the approach to the committed pass. Respect the same speed and acceleration caps.
                var desired=Play.Approach(Meeting.At(actor),speed);
                dx=desired.X-actor.x-actor.vx;
                dy=desired.Y-actor.y-actor.vy;
                limit=profile.acceleration;
            }
            int length = (int)Math.Ceiling(Math.Sqrt(dx*dx + dy*dy));
            if (length > limit)
            {
                dx = dx*limit/length;
                dy = dy*limit/length;
            }
            actor.vx += dx;
            actor.vy += dy;
            actor.x = Math.Clamp(actor.x+actor.vx,-34000,34000);
            actor.y = Math.Clamp(actor.y+actor.vy,0,52000);
            if (Math.Abs(actor.x) == 34000) actor.vx = 0;
            if (actor.y == 0 || actor.y == 52000) actor.vy = 0;
            if (actor.vx != 0 || actor.vy != 0)
            {
                actor.faceX = actor.vx;
                actor.faceY = actor.vy;
            }
            if (Position.InPosition) PositionedTicks++;
            if (Play!=null && Play.Window.Count==0)
            {
                entryX=x;
                entryY=y;
                stickReleased=x==0 && y==0;
            }
            Play?.Step(ref state,profile.role,Calls,profile.sprintMmPerTick,profile.acceleration);
            state.ClockTicks++;
        }
    }
}
