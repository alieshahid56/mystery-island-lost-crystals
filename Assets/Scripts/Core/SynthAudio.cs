using System.Collections.Generic;
using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Generates all music, ambience and sound effects in code (no audio files needed).
    /// Drop real clips named crystal, jump, etc. into Resources/Audio to override any of them.</summary>
    public static class SynthAudio
    {
        const int SR = 22050;
        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        static System.Random rng = new System.Random(77);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { cache.Clear(); }

        static float Hz(float semitonesFromA4) { return 440f * Mathf.Pow(2f, semitonesFromA4 / 12f); }

        static AudioClip Make(string name, float[] d)
        {
            AudioClip c = AudioClip.Create(name, d.Length, 1, SR, false);
            c.SetData(d, 0);
            c.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return c;
        }

        static float Wave(int type, float ph)
        {
            switch (type)
            {
                case 1: return 2f * Mathf.Abs(2f * (ph / (2f * Mathf.PI) - Mathf.Floor(ph / (2f * Mathf.PI) + 0.5f))) * 2f - 1f;
                case 2: return Mathf.Sin(ph) > 0f ? 0.6f : -0.6f;
                case 3: return 2f * (ph / (2f * Mathf.PI) - Mathf.Floor(ph / (2f * Mathf.PI) + 0.5f));
                case 4: return (float)rng.NextDouble() * 2f - 1f;
                default: return Mathf.Sin(ph);
            }
        }

        static void Add(float[] d, float start, float dur, float f0, float f1, float amp, float decay, int wave, float attack, bool wrap)
        {
            int s0 = (int)(start * SR), n = (int)(dur * SR);
            float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                int idx = s0 + i;
                if (wrap) idx %= d.Length; else if (idx >= d.Length) break;
                float t = i / (float)SR;
                float f = Mathf.Lerp(f0, f1, i / (float)n);
                ph += 2f * Mathf.PI * f / SR;
                float env = Mathf.Min(1f, t / Mathf.Max(0.002f, attack)) * Mathf.Exp(-t * decay) * Mathf.Clamp01((dur - t) / 0.03f);
                d[idx] += Wave(wave, ph) * env * amp;
            }
        }

        static void Note(float[] d, float start, float dur, float f, float amp, float decay, int wave, float attack, bool wrap = false)
        {
            Add(d, start, dur, f, f, amp, decay, wave, attack, wrap);
        }

        static void LowPass(float[] d, float a)
        {
            float y = 0f;
            for (int i = 0; i < d.Length; i++) { y += a * (d[i] - y); d[i] = y; }
        }

        static void Normalize(float[] d, float peak)
        {
            float m = 0.0001f;
            for (int i = 0; i < d.Length; i++) m = Mathf.Max(m, Mathf.Abs(d[i]));
            float k = peak / m;
            for (int i = 0; i < d.Length; i++) d[i] *= k;
        }

        public static AudioClip Get(string id)
        {
            AudioClip c;
            if (cache.TryGetValue(id, out c) && c != null) return c;
            c = Build(id);
            if (c != null) cache[id] = c;
            return c;
        }

        static AudioClip Build(string id)
        {
            float[] d;
            switch (id)
            {
                case "crystal":
                    d = new float[(int)(0.9f * SR)];
                    Note(d, 0f, 0.8f, Hz(19), 0.35f, 4.5f, 0, 0.003f);
                    Note(d, 0.08f, 0.8f, Hz(26), 0.3f, 4f, 0, 0.003f);
                    Note(d, 0f, 0.5f, Hz(19) * 2.76f, 0.08f, 9f, 0, 0.003f);
                    return Make(id, d);
                case "jump":
                    d = new float[(int)(0.22f * SR)];
                    Add(d, 0f, 0.2f, 300f, 620f, 0.3f, 6f, 1, 0.005f, false);
                    return Make(id, d);
                case "land":
                    d = new float[(int)(0.18f * SR)];
                    Add(d, 0f, 0.12f, 0f, 0f, 0.5f, 25f, 4, 0.002f, false);
                    LowPass(d, 0.12f);
                    Add(d, 0f, 0.15f, 110f, 60f, 0.5f, 18f, 0, 0.002f, false);
                    return Make(id, d);
                case "step":
                    d = new float[(int)(0.09f * SR)];
                    Add(d, 0f, 0.08f, 0f, 0f, 0.6f, 40f, 4, 0.002f, false);
                    LowPass(d, 0.25f);
                    return Make(id, d);
                case "hurt":
                    d = new float[(int)(0.4f * SR)];
                    Add(d, 0f, 0.35f, 520f, 140f, 0.35f, 3f, 3, 0.004f, false);
                    LowPass(d, 0.35f);
                    return Make(id, d);
                case "splash":
                    d = new float[(int)(0.6f * SR)];
                    Add(d, 0f, 0.55f, 0f, 0f, 0.7f, 7f, 4, 0.01f, false);
                    LowPass(d, 0.2f);
                    return Make(id, d);
                case "door":
                    d = new float[(int)(1.6f * SR)];
                    Add(d, 0f, 1.5f, 0f, 0f, 0.8f, 0.8f, 4, 0.1f, false);
                    LowPass(d, 0.05f);
                    Add(d, 0f, 1.5f, 58f, 48f, 0.5f, 0.6f, 0, 0.1f, false);
                    Normalize(d, 0.8f);
                    return Make(id, d);
                case "checkpoint":
                    d = new float[(int)(1.0f * SR)];
                    Note(d, 0f, 0.6f, Hz(3), 0.3f, 4f, 0, 0.004f);
                    Note(d, 0.1f, 0.6f, Hz(7), 0.3f, 4f, 0, 0.004f);
                    Note(d, 0.2f, 0.7f, Hz(10), 0.3f, 3.5f, 0, 0.004f);
                    Note(d, 0.3f, 0.7f, Hz(15), 0.3f, 3f, 0, 0.004f);
                    return Make(id, d);
                case "key":
                    d = new float[(int)(1.0f * SR)];
                    Note(d, 0f, 0.5f, Hz(10), 0.28f, 5f, 1, 0.004f);
                    Note(d, 0.09f, 0.5f, Hz(14), 0.28f, 5f, 1, 0.004f);
                    Note(d, 0.18f, 0.5f, Hz(17), 0.28f, 5f, 1, 0.004f);
                    Note(d, 0.27f, 0.7f, Hz(22), 0.28f, 3.5f, 1, 0.004f);
                    return Make(id, d);
                case "plate":
                    d = new float[(int)(0.35f * SR)];
                    Add(d, 0f, 0.3f, 140f, 90f, 0.5f, 10f, 0, 0.003f, false);
                    Add(d, 0f, 0.05f, 0f, 0f, 0.3f, 50f, 4, 0.001f, false);
                    return Make(id, d);
                case "portalOpen":
                    d = new float[(int)(2.0f * SR)];
                    Add(d, 0f, 1.8f, 180f, 900f, 0.25f, 0.8f, 0, 0.3f, false);
                    Add(d, 0.2f, 1.6f, 270f, 1350f, 0.15f, 0.8f, 0, 0.3f, false);
                    Note(d, 1.1f, 0.8f, Hz(15), 0.25f, 2.5f, 0, 0.01f);
                    Note(d, 1.2f, 0.8f, Hz(22), 0.2f, 2.5f, 0, 0.01f);
                    return Make(id, d);
                case "complete":
                    d = new float[(int)(2.4f * SR)];
                    int[] ns = { 3, 7, 10, 15, 19 };
                    for (int i = 0; i < ns.Length; i++) Note(d, i * 0.16f, 1.2f, Hz(ns[i]), 0.22f, 2.2f, 1, 0.006f);
                    Note(d, 0.8f, 1.5f, Hz(3), 0.2f, 1.5f, 0, 0.01f);
                    Note(d, 0.8f, 1.5f, Hz(10), 0.15f, 1.5f, 0, 0.01f);
                    return Make(id, d);
                case "click":
                    d = new float[(int)(0.08f * SR)];
                    Note(d, 0f, 0.06f, 900f, 0.4f, 30f, 0, 0.001f);
                    return Make(id, d);
                case "talk":
                    d = new float[(int)(0.07f * SR)];
                    Add(d, 0f, 0.06f, 380f, 440f, 0.18f, 18f, 2, 0.002f, false);
                    return Make(id, d);
            }
            return null;
        }

        /// <summary>Looping background music. theme 0 = meadow, 1 = temple, 2 = cavern, 3 = menu.</summary>
        public static AudioClip Music(int theme)
        {
            string key = "music" + theme;
            AudioClip c;
            if (cache.TryGetValue(key, out c) && c != null) return c;
            float bpm = theme == 0 ? 108f : theme == 1 ? 82f : theme == 2 ? 70f : 92f;
            float beat = 60f / bpm;
            int beats = 32;
            float[] d = new float[(int)(beats * beat * SR)];
            int[] scale, roots;
            if (theme == 0) { scale = new int[] { 0, 2, 4, 7, 9, 12, 14, 16 }; roots = new int[] { -9, -12, -16, -14 }; }
            else if (theme == 1) { scale = new int[] { 0, 1, 4, 5, 7, 8, 10, 12 }; roots = new int[] { -19, -19, -24, -22 }; }
            else if (theme == 2) { scale = new int[] { 0, 3, 5, 7, 10, 12, 15, 17 }; roots = new int[] { -14, -17, -12, -19 }; }
            else { scale = new int[] { 0, 2, 4, 7, 9, 12, 14, 16 }; roots = new int[] { -12, -9, -7, -5 }; }
            System.Random r = new System.Random(theme * 101 + 7);
            for (int bar = 0; bar < 4; bar++)
            {
                float t0 = bar * 8 * beat;
                int root = roots[bar];
                float padAmp = theme == 2 ? 0.07f : 0.055f;
                Note(d, t0, 8 * beat, Hz(root + scale[0] + 12), padAmp, 0.15f, 0, 1.2f, true);
                Note(d, t0, 8 * beat, Hz(root + scale[2] + 12), padAmp, 0.15f, 0, 1.2f, true);
                Note(d, t0, 8 * beat, Hz(root + scale[4] + 12), padAmp * 0.8f, 0.15f, 0, 1.2f, true);
                Note(d, t0, 4 * beat, Hz(root - 12), 0.22f, 1.1f, 0, 0.02f, true);
                Note(d, t0 + 4 * beat, 4 * beat, Hz(root - 12 + (theme == 1 ? 7 : 0)), 0.2f, 1.1f, 0, 0.02f, true);
                float prob = theme == 2 ? 0.38f : theme == 1 ? 0.5f : 0.72f;
                for (int step = 0; step < 16; step++)
                {
                    if (r.NextDouble() > prob) continue;
                    int idx = r.Next(scale.Length);
                    float f = Hz(root + 12 + scale[idx] + (theme == 2 ? 12 : 0));
                    float st = t0 + step * beat * 0.5f;
                    Note(d, st, 0.8f, f, theme == 2 ? 0.1f : 0.13f, 3.2f, theme == 0 ? 1 : 0, 0.004f, true);
                    if (theme == 2) Note(d, st + beat * 0.75f, 0.8f, f, 0.05f, 3.2f, 0, 0.004f, true);
                }
                if (theme == 0 || theme == 3)
                    for (int b = 0; b < 8; b++) Add(d, t0 + b * beat, 0.05f, 0f, 0f, 0.05f, 60f, 4, 0.001f, true);
                if (theme == 1)
                    for (int b = 0; b < 8; b += 2) Add(d, t0 + b * beat, 0.3f, 90f, 45f, 0.25f, 9f, 0, 0.002f, true);
            }
            Normalize(d, 0.75f);
            c = Make(key, d);
            cache[key] = c;
            return c;
        }

        /// <summary>Looping ambience: wind (+birds), desert wind (+drone), cave drone (+drips).</summary>
        public static AudioClip Ambient(int theme)
        {
            string key = "amb" + theme;
            AudioClip c;
            if (cache.TryGetValue(key, out c) && c != null) return c;
            int len = SR * 10, fade = SR / 2;
            float[] a = new float[len + fade];
            if (theme == 2)
            {
                Add(a, 0f, 10.5f, 55f, 55f, 0.18f, 0f, 0, 0.5f, false);
                Add(a, 0f, 10.5f, 82.5f, 82.5f, 0.1f, 0f, 0, 0.5f, false);
                for (int i = 0; i < 9; i++)
                {
                    float st = (float)rng.NextDouble() * 9.5f;
                    float f = 1100f + (float)rng.NextDouble() * 700f;
                    Add(a, st, 0.25f, f, f * 0.6f, 0.12f, 14f, 0, 0.002f, false);
                    Add(a, st + 0.22f, 0.25f, f, f * 0.6f, 0.05f, 14f, 0, 0.002f, false);
                }
            }
            else
            {
                float[] n = new float[a.Length];
                for (int i = 0; i < n.Length; i++) n[i] = (float)rng.NextDouble() * 2f - 1f;
                LowPass(n, theme == 1 ? 0.03f : 0.05f);
                for (int i = 0; i < n.Length; i++)
                {
                    float lfo = 0.6f + 0.4f * Mathf.Sin(i / (float)SR * 2f * Mathf.PI * 0.2f);
                    a[i] += n[i] * lfo * 3.5f;
                }
                if (theme == 0)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        float st = (float)rng.NextDouble() * 9f;
                        float f = 2200f + (float)rng.NextDouble() * 900f;
                        Add(a, st, 0.12f, f, f * 1.25f, 0.06f, 12f, 0, 0.004f, false);
                        Add(a, st + 0.14f, 0.12f, f * 1.1f, f * 1.4f, 0.06f, 12f, 0, 0.004f, false);
                    }
                }
                else
                {
                    Add(a, 0f, 10.5f, 49f, 49f, 0.08f, 0f, 0, 0.5f, false);
                }
            }
            float[] d = new float[len];
            for (int i = 0; i < len; i++)
            {
                if (i < fade)
                {
                    float t = i / (float)fade;
                    d[i] = a[i] * t + a[len + i] * (1f - t);
                }
                else d[i] = a[i];
            }
            Normalize(d, 0.5f);
            c = Make(key, d);
            cache[key] = c;
            return c;
        }
    }
}
