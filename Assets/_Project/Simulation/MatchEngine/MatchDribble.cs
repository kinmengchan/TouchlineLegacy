using System;
using static Touchline.Domain.Meeting;

namespace Touchline.Domain
{
    public sealed partial class FullMatch
    {
        // The first six ticks are the existing receiving touch. Subsequent
        // impulses are pitch-space millimetres per tick, independent of the rig.
        public int rollTickV1,rollXV1,rollYV1,rollVxV1,rollVyV1,rollDragV1,rollContactV1;
        public Boot rollFootV1;
        public bool RollingCarry => ControllingTouch && lastMove==MatchAction.Carry &&
            rollTickV1==tick && rollTickV1>controlStart && (!Sliding || slideV1.start==tick) && !CuttingAcross && PullAge<0;
        public bool DribbleContact => RollingCarry && tick==rollContactV1;
        const int ReceiveTicks=6,ControlRadius=530,DribblePressureRadius=2600;

        // Approach the rolling ball before taking the new lane. Keep the
        // requested stick heading intact for the next boot contact.
        Point GatherCarry(Point here,Point requested)
        {
            if(lastMove!=MatchAction.Carry || touchTickV2!=tick-1 || touchTickV2<=controlStart ||
                Sliding || CuttingAcross || PullAge>=0 || tick<plantUntilV1) return requested;
            int dx=touchXV2-here.X,dy=touchYV2-here.Y;
            int ax=requested.X-here.X,ay=requested.Y-here.Y;
            int length=Distance(here,requested);
            if(length==0 || dx*ax+dy*ay< -ControlRadius*length/2 ||
                Math.Abs(dx*ay-dy*ax)<length*ControlRadius/2) return requested;
            int gap=Distance(here,new Point(touchXV2,touchYV2));
            if(gap<=ControlRadius) return requested;
            return new Point(touchXV2,touchYV2);
        }

        void RollDribble()
        {
            if(lastMove!=MatchAction.Carry || tick-controlStart<=ReceiveTicks || Sliding || CuttingAcross ||
                PullAge>=0 || tick<plantUntilV1 || slideV1.chop>controlStart && tick<slideV1.chop+27) return;
            var runner=squad[User];
            int speed=Distance(default,new Point(runner.vx,runner.vy));
            if(speed<5 || touchTickV2!=tick-1) return;
            var previous=new Point(touchXV2,touchYV2);
            int dx=carryX*Direction(0),dy=carryY*Direction(0);
            int length=Distance(default,new Point(dx,dy));
            if(length<120) return;
            if(rollTickV1!=tick-1 || rollTickV1<=controlStart)
            {
                rollVxV1=runner.vx*3/4;
                rollVyV1=runner.vy*3/4;
                rollDragV1=3;
                rollFootV1=ContactFoot==Boot.Left ? Boot.Right : Boot.Left;
                rollContactV1=controlStart;
            }
            int gap=Distance(previous,At(runner));
            if(gap<=ControlRadius && tick-rollContactV1>=6)
            {
                bool pressed=At(squad[Nearest(1,previous)]).SquaredDistance(previous)<DribblePressureRadius*DribblePressureRadius;
                int control=Math.Clamp(dribbling,0,100);
                int cadence=(37-11*Math.Min(speed,128)/128)/2;
                int requested=CarrySpeed(Math.Min(length,1000));
                int push=Math.Clamp((length-250)/9,0,22);
                int impulse=5+speed*(115-control/2)/160+push+Math.Max(0,requested-speed);
                if(pressed) impulse=impulse*3/5;
                // Decelerate relative to the carrier over roughly one footfall.
                rollDragV1=Math.Max(2,2*impulse/cadence);
                int pace=speed+impulse;
                rollContactV1=tick;
                rollFootV1=rollFootV1==Boot.Left ? Boot.Right : Boot.Left;
                // A controlled diagonal touch follows the moving hips while
                // they turn. A sharp sprint cut can still outrun the ball.
                int alignment=(dx*runner.vx+dy*runner.vy)*1000/(length*speed);
                if(alignment<980 && (!sprinting || alignment>=450 || speed<95))
                {
                    dx=dx*speed/length+2*runner.vx;
                    dy=dy*speed/length+2*runner.vy;
                    length=Math.Max(1,Distance(default,new Point(dx,dy)));
                }
                int lateral=rollFootV1==Boot.Left ? 12 : -12;
                rollVxV1=(dx*pace+dy*lateral)/length;
                rollVyV1=(dy*pace-dx*lateral)/length;
            }
            rollXV1=Math.Clamp(previous.X+rollVxV1,-34000,34000);
            rollYV1=Math.Clamp(previous.Y+rollVyV1,-52000,52000);
            int velocity=Math.Max(1,Distance(default,new Point(rollVxV1,rollVyV1)));
            int remaining=Math.Max(0,velocity-rollDragV1);
            rollVxV1=rollVxV1*remaining/velocity;
            rollVyV1=rollVyV1*remaining/velocity;
            rollTickV1=tick;
            // The carrier can run off the line of a heavy touch. Reuse the
            // ordinary loose-ball race instead of recalling it to the runner.
            int along=(rollXV1-runner.x)*runner.vx+(rollYV1-runner.y)*runner.vy;
            const int behindHeel=350,escapeRadius=1800;
            if(along < -behindHeel*speed ||
                At(runner).SquaredDistance(new Point(rollXV1,rollYV1))>escapeRadius*escapeRadius)
            {
                originX=x=rollXV1; originY=y=rollYV1;
                targetX=x+rollVxV1*5; targetY=y+rollVyV1*5;
                loose=touchRace=true;
                receiver=lastKicker=User; owner=-1;
                height=launchHeight=flight=offside=bend=carryUntil=rise=0;
                inAir=shield=shot=false;
                duration=8;
                Log("Heavy touch");
            }
        }
    }
}
