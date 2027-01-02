using UnityEngine;

namespace Skycraft
{
    public sealed partial class SkySession
    {
        WorldSynth synth;
        AudioSource channel;
        AudioClip stream;
        AudioListener ears;
        bool soundUnavailable,bookSound;
        float nextCall,weatherCheck;
        bool wetSound;
        Vector3 soundPosition;
        int soundSlot=-1;
        float ambience;

        void OpenSound()
        {
            if(soundUnavailable || channel || AudioSettings.outputSampleRate<=0) return;
            try
            {
                if(!FindFirstObjectByType<AudioListener>()) ears=gameObject.AddComponent<AudioListener>();
                synth=new WorldSynth();
                stream=AudioClip.Create("Valley soundscape",WorldSynth.Rate*2,1,WorldSynth.Rate,true,synth.Render);
                if(!stream) { soundUnavailable=true; CloseSound(); return; }
                channel=gameObject.AddComponent<AudioSource>();
                channel.playOnAwake=false;
                channel.spatialBlend=0;
                channel.dopplerLevel=0;
                channel.loop=true;
                channel.clip=stream;
                channel.Play();
            }
            catch(System.Exception)
            {
                // A handset with no output device still has the complete visual game.
                soundUnavailable=true;
                CloseSound();
            }
        }

        void CloseSound()
        {
            if(channel) { channel.Stop(); channel.clip=null; Destroy(channel); }
            if(stream) Destroy(stream);
            if(ears) Destroy(ears);
            channel=null;
            stream=null;
            ears=null;
            synth=null;
        }

        void WorldSound(WorldSynth.Event effect)=>synth?.Trigger(effect);

        void SoundStep()
        {
            if(soundSlot!=Slot) { SetVolumes(); weatherCheck=nextCall=0; }
            VoiceStep();
            if(!channel) OpenSound();
            if(synth==null) return;
            if(paused)
            {
                synth.Level=synth.MusicLevel=0;
                synth.InterfaceLevel=effectLevel;
                return;
            }
            bool playing=InWorld && !DistrictBusy;
            bool story=playing && Opening;
            bool harbour=playing && journal && currentPlace=="W2" && !State.pageRecovered &&
                State.discoveries.Contains("harbour.meeting");
            bool exhibition=playing && journal && (storeOpen || visitingPart!=null);
            bool free=playing && !story && !journal && !localMap && !framing && !aligned && !edgePrompt && !salon;
            bool journey=View==Page.Journey && !PickingLanguage;
            bool plane=free && Flying;
            bool water=free && OnWater;
            bool rail=journey?serviceUsed=="train":free && ByRail;
            bool road=journey?!rail:free && Driving;
            bool village=!PickingLanguage && (playing?currentPlace=="W1":View==Page.Home);
            float now=Time.unscaledTime;
            if(now>=weatherCheck)
            {
                weatherCheck=now+.35f;
                wetSound=playing && PlayerPrefs.GetInt(WeatherKey)==1;
            }
            bool wet=harbour || (story && shotNumber>=2) || (playing && wetSound && !(plane && course));
            float velocity=0;
            if(playing)
            {
                Vector3 pos=walker.transform.position;
                float delta=Vector3.Distance(pos,soundPosition);
                if(free && delta<1.45f && Time.deltaTime>.001f) velocity=Mathf.Min(16,delta/Time.deltaTime);
                soundPosition=pos;
            }
            if(playing && journal && !bookSound && !story) WorldSound(WorldSynth.Event.Paper);
            bookSound=playing && journal;
            if(decorationCut==0 && now>=nextCall && village && !wet && !plane && !story && !journal)
            {
                nextCall=now+7.3f+2*Mathf.Sin(now);
                WorldSound(DayPeriod==3?WorldSynth.Event.Creak:WorldSynth.Event.Bird);
            }
            bool speaking=story || speaker || harbour || now<quietUntil;
            synth.Level=PickingLanguage?0:ambience*(speaking?.35f:1);
            synth.InterfaceLevel=effectLevel;
            synth.MusicLevel=!PickingLanguage && (View==Page.Home || View==Page.Settings || View==Page.DifficultyChoice)
                ?musicLevel*(speaking?.25f:1):0;
            synth.Rain=wet?1:0;
            synth.Wind=plane?.51f:playing || village?.199f:.055f;
            synth.Surf=decorationCut>0?0:water?.27f:playing && (currentPlace=="W2" || currentPlace=="W5" || currentPlace=="W6")?.132f:0;
            synth.Machine=exhibition?1:0;
            synth.Motor=plane?.86f:road || rail?.63f:water?.4f:0;
            synth.Revolutions=plane?87+velocity*4:journey?78:48+velocity*6;
            synth.Cadence=rail?3:!free || !walker.isGrounded?0:riding=="cycle"?2:riding==""?1:0;
            synth.Motion=rail?3.74f:velocity*(riding=="cycle"?2.63f:.67f);
        }
    }
}
