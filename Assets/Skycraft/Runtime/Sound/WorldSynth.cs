using System;
using System.Threading;

namespace Skycraft
{
    // Only the audio thread advances phases, envelopes and the noise generator.
    // Main-thread signals carry values, never references to scene objects.
    sealed partial class WorldSynth
    {
        public const int Rate=16000;
        public enum Event { Paper=1, Chest, Door, Thunder, Bird, Creak }
        public volatile float Wind, Rain, Surf, Machine, Motor, Revolutions, Motion, Level;
        public volatile int Cadence;
        int signal;
        public void Trigger(Event effect)=>Interlocked.Exchange(ref signal,(int)effect);

        static readonly float[] sine=WaveTable();
        static float[] WaveTable()
        {
            var table=new float[1024];
            for(int i=0;i<table.Length;i++) table[i]=(float)Math.Sin(i*Math.PI/512);
            return table;
        }
        static float Osc(ref float phase,float hz)
        {
            phase+=hz*1024/Rate;
            if(phase>=1024) phase-=1024;
            return sine[(int)phase];
        }
        uint seed=237109;
        float Noise()
        {
            seed^=seed<<13;
            seed^=seed>>17;
            seed^=seed<<5;
            return (seed>>8)*(1f/8388608)-1;
        }
        static void Follow(ref float value,float goal,float speed=.002f)=>value+=(goal-value)*speed;
        static float Envelope(float t,float length)
        {
            float remaining=1-t/length;
            return Math.Min(1,t*90)*remaining*remaining;
        }

        int age;
        Event active;
        float accent,rumble;
        float Accent(float noise)
        {
            float t=(float)age++/Rate;
            if(age>Rate*2) { active=0; return 0; }
            switch(active)
            {
                case Event.Thunder:
                    Follow(ref rumble,noise,.034f);
                    return rumble*Math.Min(1,t*7)*(1-t*.5f)*.93f;
                case Event.Bird:
                    if(t>.57f) break;
                    float chirp=t%.285f;
                    return Osc(ref accent,1750+2200*chirp+120*sine[(int)(chirp*4880)&1023])
                        *Envelope(chirp,.285f)*.083f;
                case Event.Chest:
                    if(t>.54f) break;
                    float knock=t%.18f;
                    return Envelope(knock,.18f)*(.17f*Osc(ref accent,173-201*knock)+.071f*noise);
                case Event.Paper:
                    if(t>.46f) break;
                    return noise*Envelope(t%.23f,.23f)*.112f;
                case Event.Door:
                    if(t>1.12f) break;
                    return Math.Min(1,t*7)*Math.Min(1,(1.12f-t)*7)*
                        (.058f*Osc(ref accent,73+25*t)+.029f*noise+.037f*air);
                case Event.Creak:
                    if(t>.74f) break;
                    return Envelope(t,.74f)*(.082f*Osc(ref accent,278+86*t+17*sine[(age/2)&1023])+.018f*noise);
            }
            active=0;
            return 0;
        }

        float wind,rain,surf,machine,motor,rate=67,level;
        float air,swell,breeze,rotor,factory,drop,drip,wash,pace,contact,stepPhase;
        float Ground(float noise,int mode,float speed)
        {
            if(mode==0 || speed<.02f) { pace=.86f; return 0; }
            pace+=speed/Rate;
            if(pace>=1) { pace-=1; contact=1; }
            float impulse=contact;
            contact*=mode==1?.997f:.991f;
            if(mode==1) return impulse*(.061f*noise+.094f*Osc(ref stepPhase,84+47*impulse));
            if(mode==2) return impulse*(.065f*noise+.036f*Osc(ref stepPhase,1152));
            return impulse*(.11f*noise+.08f*Osc(ref stepPhase,247));
        }

        public void Render(float[] data)
        {
            TakeSignal();
            float effects=InterfaceLevel,music=MusicLevel;
            int trigger=Interlocked.Exchange(ref signal,0);
            if(trigger!=0) { active=(Event)trigger; age=0; accent=0; }
            float targetWind=Wind,targetRain=Rain,targetSurf=Surf,targetMachine=Machine;
            float targetMotor=Motor,hz=Revolutions,speed=Motion,gain=Level;
            int mode=Cadence;
            for(int i=0;i<data.Length;i++)
            {
                Follow(ref wind,targetWind);
                Follow(ref rain,targetRain);
                Follow(ref surf,targetSurf);
                Follow(ref machine,targetMachine);
                Follow(ref motor,targetMotor);
                Follow(ref rate,hz,.0007f);
                Follow(ref level,gain);
                float n=Noise();
                Follow(ref air,n,.071f);
                Follow(ref wash,n,.29f);
                float gust=.71f+.29f*Osc(ref breeze,.18f);
                float sea=.57f+.43f*Osc(ref swell,.238f);
                float sample=wind*gust*air+surf*sea*wash;
                if(rain>.001f)
                {
                    if(n>.998f) drop=1;
                    drop*=.994f;
                    sample+=rain*(.066f*n+.093f*drop*Osc(ref drip,812+634*drop));
                }
                if(machine>.001f)
                    sample+=machine*(.048f*Osc(ref factory,51)+.022f*sine[((int)factory*3)&1023]+.024f*wash);
                if(motor>.001f)
                    sample+=motor*(.068f*Osc(ref rotor,rate)+.034f*sine[((int)rotor*2)&1023]+.031f*wash);
                sample+=Ground(n,mode,speed);
                if(active!=0) sample+=Accent(n);
                data[i]=Math.Max(-.8f,Math.Min(.8f,sample*level+MixSignals(effects,music)));
            }
        }
    }
}
