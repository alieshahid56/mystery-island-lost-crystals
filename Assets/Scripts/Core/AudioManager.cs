using System.Collections.Generic;
using UnityEngine;

namespace MysteryIsland
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager I;
        public static float MusicVolume = 0.35f;
        public static float SfxVolume = 0.9f;
        public static bool MusicOn = true;

        AudioSource music, ambient;
        AudioSource[] pool;
        int poolIdx, currentTheme = -1;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        public static void Ensure()
        {
            if (I == null)
            {
                GameObject go = new GameObject("AudioManager");
                go.AddComponent<AudioManager>();
            }
        }

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);
            MusicOn = PlayerPrefs.GetInt("MI_music", 1) == 1;
            music = gameObject.AddComponent<AudioSource>();
            music.loop = true; music.playOnAwake = false; music.spatialBlend = 0f;
            ambient = gameObject.AddComponent<AudioSource>();
            ambient.loop = true; ambient.playOnAwake = false; ambient.spatialBlend = 0f;
            pool = new AudioSource[10];
            for (int i = 0; i < pool.Length; i++)
            {
                pool[i] = gameObject.AddComponent<AudioSource>();
                pool[i].playOnAwake = false; pool[i].spatialBlend = 0f;
            }
        }

        AudioClip GetClip(string id)
        {
            AudioClip c;
            if (clips.TryGetValue(id, out c) && c != null) return c;
            c = Resources.Load<AudioClip>("Audio/" + id);
            if (c == null) c = SynthAudio.Get(id);
            clips[id] = c;
            return c;
        }

        public static void Play(string id, float vol = 1f, float pitch = 1f)
        {
            Ensure();
            I.PlayInternal(id, vol, pitch);
        }

        void PlayInternal(string id, float vol, float pitch)
        {
            AudioClip c = GetClip(id);
            if (c == null) return;
            AudioSource s = pool[poolIdx++ % pool.Length];
            s.pitch = pitch;
            s.PlayOneShot(c, vol * SfxVolume);
        }

        public static void PlayAt(string id, Vector3 pos, float vol = 1f)
        {
            Ensure();
            AudioClip c = I.GetClip(id);
            if (c != null) AudioSource.PlayClipAtPoint(c, pos, vol * SfxVolume);
        }

        public static void StartTheme(int theme)
        {
            Ensure();
            I.DoTheme(theme);
        }

        void DoTheme(int theme)
        {
            if (currentTheme == theme && music.isPlaying) return;
            currentTheme = theme;
            AudioClip m = Resources.Load<AudioClip>("Audio/music" + theme);
            music.clip = m != null ? m : SynthAudio.Music(theme);
            music.volume = MusicOn ? MusicVolume : 0f;
            music.Play();
            if (theme <= 2)
            {
                AudioClip a = Resources.Load<AudioClip>("Audio/ambient" + theme);
                ambient.clip = a != null ? a : SynthAudio.Ambient(theme);
                ambient.volume = 0.45f;
                ambient.Play();
            }
            else ambient.Stop();
        }

        public static void SetMusicOn(bool on)
        {
            Ensure();
            MusicOn = on;
            PlayerPrefs.SetInt("MI_music", on ? 1 : 0);
            I.music.volume = on ? MusicVolume : 0f;
        }
    }
}
