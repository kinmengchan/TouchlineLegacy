using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // Each scene owns its listener and sources. No sound state participates in a replay.
    internal sealed class MatchAudio
    {
        const string MusicKey = "Touchline.Sound.Music";
        const string EffectsKey = "Touchline.Sound.Effects";
        readonly AudioSource music, effects;
        AudioSource stands,reaction;
        AudioClip roar,jeer,surge,groan;
        AudioSource pitch;
        AudioClip[] clips, touches;
        int touchIndex;

        public void ResetMatch()
        {
            if(stands) { stands.Stop(); reaction.Stop(); }
            if(pitch) pitch.Stop();
            touchIndex=0;
            suspended=atInterval=false;
        }

        public void Play(PitchSound cue,float volume)
        {
            if(cue==PitchSound.None || suspended || !Effects) return;
            if(!pitch)
            {
                pitch=effects.gameObject.AddComponent<AudioSource>();
                pitch.playOnAwake=false;
                clips=new AudioClip[(int)PitchSound.Pulse+1];
                for(int i=1;i<clips.Length;i++)
                    clips[i]=Resources.Load<AudioClip>("Audio/"+(PitchSound)i);
                touches=new[]{clips[(int)PitchSound.FirstTouch],Resources.Load<AudioClip>("Audio/TouchInside"),
                    Resources.Load<AudioClip>("Audio/TouchOutside")};
            }
            var clip=clips[(int)cue];
            if(cue==PitchSound.FirstTouch)
            {
                clip=touches[touchIndex];
                touchIndex=(touchIndex+1)%touches.Length;
            }
            pitch.PlayOneShot(clip,volume);
        }
        bool suspended,atInterval;

        public void StartCrowd(CrowdProfile profile)
        {
            if(!Effects || profile.capacity==0) return;
            if(!stands)
            {
                stands=effects.gameObject.AddComponent<AudioSource>();
                reaction=effects.gameObject.AddComponent<AudioSource>();
                stands.playOnAwake=reaction.playOnAwake=false;
                stands.loop=true;
                stands.clip=Resources.Load<AudioClip>("Audio/Terrace");
                roar=Resources.Load<AudioClip>("Audio/Roar");
                jeer=Resources.Load<AudioClip>("Audio/Jeer");
                surge=Resources.Load<AudioClip>("Audio/Surge");
                groan=Resources.Load<AudioClip>("Audio/Groan");
            }
            suspended=false;
            stands.volume=profile.Volume;
            stands.pitch=profile.derby ? 1.06f : 1;
            stands.Play();
        }

        public void Break(bool atBreak)
        {
            if(!stands || suspended || atInterval==atBreak) return;
            atInterval=atBreak;
            if(atBreak) { stands.Pause(); reaction.Pause(); }
            else if(Effects) { stands.UnPause(); reaction.UnPause(); }
        }

        public void SuspendCrowd(bool pause)
        {
            if(pause==suspended) return;
            suspended=pause;
            if(pitch) { if(pause) pitch.Pause(); else pitch.UnPause(); }
            if(!stands || atInterval) return;
            if(pause) { stands.Pause(); reaction.Pause(); }
            else { stands.UnPause(); reaction.UnPause(); }
        }

        public void Respond(CrowdCue cue,CrowdProfile profile)
        {
            if(!reaction || suspended || cue==CrowdCue.Quiet || !Effects) return;
            float strength=(.52f+.25f*profile.Fill)*(profile.derby ? 1.17f : 1);
            reaction.Stop();
            if(cue==CrowdCue.HomeAttack) reaction.PlayOneShot(surge,.51f*strength);
            if(cue==CrowdCue.AwayAttack) reaction.PlayOneShot(surge,.27f*strength);
            if(cue==CrowdCue.HomeSave) reaction.PlayOneShot(surge,.85f*strength);
            if(cue==CrowdCue.Relief) reaction.PlayOneShot(surge,.32f*strength);
            if(cue==CrowdCue.Groan) reaction.PlayOneShot(groan,.65f*strength);
            if(cue==CrowdCue.HomeGoal) reaction.PlayOneShot(roar,strength);
            if(cue==CrowdCue.Welcome) reaction.PlayOneShot(roar,.52f*strength);
            if(cue==CrowdCue.AwayGoal)
            {
                reaction.PlayOneShot(roar,.35f*strength);
                reaction.PlayOneShot(jeer,.54f*strength);
            }
            if(cue==CrowdCue.Boos) reaction.PlayOneShot(jeer,(profile.hostile ? .92f : .50f)*strength);
        }
        readonly AudioClip tap, open, call;
        public bool Music => PlayerPrefs.GetInt(MusicKey,1) != 0;
        public bool Effects => PlayerPrefs.GetInt(EffectsKey,1) != 0;

        public MatchAudio(GameObject host, VisualElement root, bool menu)
        {
            if (host.GetComponent<AudioListener>() == null) host.AddComponent<AudioListener>();
            effects = host.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            tap = Resources.Load<AudioClip>("Audio/Tap");
            open = Resources.Load<AudioClip>("Audio/Open");
            call = Resources.Load<AudioClip>("Audio/Call");
            root.RegisterCallback<PointerDownEvent>(Sound,TrickleDown.TrickleDown);
            if (!menu) return;
            music = host.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.volume = .23f;
            music.loop = true;
            music.clip = Resources.Load<AudioClip>("Audio/Glasswater");
            if (Music) music.Play();
        }

        // The match pad has its own timed contact sounds. Do not layer a
        // navigation click over a pass, tackle or shot before contact.
        internal static string ButtonSound(VisualElement target)
        {
            Button button=null;
            for(var node=target;node!=null;node=node.parent)
            {
                if(node.name=="MatchPad") return button?.name=="Signal" ? "Call" : null;
                if(button==null && node is Button b) button=b;
            }
            if(button==null || !button.enabledInHierarchy) return null;
            return button.name switch {
                "Call"=>"Call",
                "Academy" or "SceneGallery" or "Match2D" or "CityStories"=>"Open",
                _=>"Tap"
            };
        }

        void Sound(PointerDownEvent e)
        {
            if (!Effects || !(e.target is VisualElement target)) return;
            switch(ButtonSound(target))
            {
                case "Call": effects.PlayOneShot(call,.55f); break;
                case "Open": effects.PlayOneShot(open,.48f); break;
                case "Tap": effects.PlayOneShot(tap,.5f); break;
            }
        }

        public void ToggleMusic()
        {
            PlayerPrefs.SetInt(MusicKey,Music ? 0 : 1);
            if (Music) music.Play(); else music.Stop();
            PlayerPrefs.Save();
        }

        public void ToggleEffects()
        {
            PlayerPrefs.SetInt(EffectsKey,Effects ? 0 : 1);
            if (Effects) effects.PlayOneShot(tap,.5f);
            else { effects.Stop(); ResetMatch(); }
            PlayerPrefs.Save();
        }

        public void Detach(VisualElement root)
        {
            root.UnregisterCallback<PointerDownEvent>(Sound,TrickleDown.TrickleDown);
            if(pitch) Object.Destroy(pitch);
            if(stands) Object.Destroy(stands);
            if(reaction) Object.Destroy(reaction);
            if (music) Object.Destroy(music);
            if (effects) Object.Destroy(effects);
        }
    }
}
