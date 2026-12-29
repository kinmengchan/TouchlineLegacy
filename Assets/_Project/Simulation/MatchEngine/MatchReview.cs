using System;

namespace Touchline.Domain
{
    public readonly struct RoleAssessment
    {
        public readonly int Episodes,Rating;
        public readonly int Movement,Distribution,Control,Creation,Discipline,Defence,Finishing;
        public bool Limited => Episodes<3;

        public RoleAssessment(FullMatch g,bool holding)
        {
            int weighted=0,weights=0,count=0;
            int Grade(int n,int quality,int weight)
            {
                if(n<=0) return -1;
                int score=(Math.Clamp(quality,0,100*n)+100+(n+2)/2)/(n+2);
                weighted+=score*weight; weights+=weight; count+=n;
                return score;
            }
            var m=g.movementV1;
            var f=g.flankV1;
            Movement=Grade(m.offers,m.process*100/85,20);
            // A final delivery migrates out of distribution when the receiver shoots.
            Distribution=Grade(g.userPasses-g.createdShotsV1,(g.completed-g.createdShotsV1)*100,15);
            Control=Grade(g.carryAttemptsV1,g.carryKeepsV1*100,15);
            int creates=Math.Max(0,g.createdShotsV1-g.assistsV1)+g.independentDecoysV1;
            Creation=Grade(creates,creates*100,holding ? 10 : 15);
            Discipline=Grade(g.dutyRunsV1+g.offsideRunsV1,g.dutyRunsV1*100,holding ? 15 : 10);
            int stops=g.tackles+g.screens+g.delays+f.recoveries;
            Defence=Grade(stops+g.missedPokes,stops*100,holding ? 20 : 10);
            Finishing=Grade(g.attemptsV1+g.assistsV1,(g.scored+g.assistsV1)*100,holding ? 5 : 15);
            Episodes=count;
            Rating=weights==0 ? 0 : 20+(8*weighted+5*weights)/(10*weights);
        }
    }

    public sealed partial class FullMatch
    {
        public int attemptsV1,carryAttemptsV1,carryKeepsV1,dutyRunsV1,offsideRunsV1,independentDecoysV1;
        public bool reviewingCarryV1;
        public RoleAssessment AssessRole(bool holding=false) => new RoleAssessment(this,holding);

        void RecordDuty()
        {
            // One primary category per off-ball episode. A useful ignored offer already scored.
            var f=flankV1;
            if(f.actor==0 || team!=0 || owner<0 || owner>=11 || squad[owner].id!=f.actor || movementV1.quality>0) return;
            if(f.covered) independentDecoysV1++;
            else if(f.supported) dutyRunsV1++;
            else if(f.wasOffside) offsideRunsV1++;
        }
    }
}
