using System;
using System.Threading;

namespace Skycraft
{
    sealed partial class WorldSynth
    {
        public enum Cue { Tap=1, Mail, Stamp, Retry, Bridge, Lake, Workshop, Finished }
        public volatile float InterfaceLevel,MusicLevel;
        int pending;
        Cue note;
        int cueAge,barAge,chord;
        float primary,secondary,keys,pad,low,middle,high;

        public void Signal(Cue cue)=>Interlocked.Exchange(ref pending,(int)cue);

        void TakeSignal()
        {
            int next=Interlocked.Exchange(ref pending,0);
            if(next==0) return;
            note=(Cue)next;
            cueAge=0;
            primary=secondary=0;
        }

        float Tone()
        {
            float seconds=(float)cueAge++/Rate;
            float hz=note switch {
                Cue.Mail=>745,Cue.Stamp=>913,Cue.Retry=>277,Cue.Bridge=>456,
                Cue.Lake=>558,Cue.Workshop=>674,Cue.Finished=>809,_=>514
            };
            float length=note==Cue.Tap?.055f:note==Cue.Stamp?.14f:note==Cue.Mail?.81f:.42f;
            if(seconds>=length) { note=0; return 0; }
            float overtone=note==Cue.Mail?2.63f:1.98f;
            return Envelope(seconds,length)*(.125f*Osc(ref primary,hz)+.048f*Osc(ref secondary,hz*overtone));
        }

        // Slow, original three-voice swells for the porch. Each voicing
        // fades to silence before the oscillators change their frequencies.
        static readonly float[,] PorchChords={
            {146.83f,220f,329.63f},{174.61f,220f,293.66f},
            {130.81f,196f,329.63f},{164.81f,246.94f,369.99f}
        };

        float Porch()
        {
            const int length=Rate*6;
            if(barAge>=length) { chord=(chord+1)%4; barAge=0; }
            float t=(float)barAge++/length;
            float swell=t*(1-t)*4;
            return swell*swell*(.033f*Osc(ref low,PorchChords[chord,0])
                +.025f*Osc(ref middle,PorchChords[chord,1])
                +.018f*Osc(ref high,PorchChords[chord,2]));
        }

        float MixSignals(float effects,float music)
        {
            Follow(ref keys,effects);
            Follow(ref pad,music,.00036f);
            return (note==0?0:keys*Tone())+(pad<.0001f?0:pad*Porch());
        }
    }
}
