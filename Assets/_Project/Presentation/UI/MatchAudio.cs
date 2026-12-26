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

        void Sound(PointerDownEvent e)
        {
            if (!Effects || !(e.target is VisualElement target)) return;
            if (target.name == "Call") effects.PlayOneShot(call,.55f);
            else if (target.name == "Match2D" || target.name == "CityStories") effects.PlayOneShot(open,.48f);
            else if (target is Button || target.name == "Sprint") effects.PlayOneShot(tap,.5f);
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
            PlayerPrefs.Save();
        }

        public void Detach(VisualElement root)
        {
            root.UnregisterCallback<PointerDownEvent>(Sound,TrickleDown.TrickleDown);
            if (music) Object.Destroy(music);
            if (effects) Object.Destroy(effects);
        }
    }
}
