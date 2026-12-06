using System.Collections.Generic;
using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Procedurally generated textures and UI sprites (so the project needs no external art to run).</summary>
    public static class ProcTex
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { cache.Clear(); sprites.Clear(); }
        public static void ClearCache() { cache.Clear(); sprites.Clear(); }

        static Texture2D Create(string name, int w, int h, bool mips, TextureWrapMode wrap)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, mips);
            t.name = name; t.wrapMode = wrap; t.filterMode = FilterMode.Bilinear; t.anisoLevel = 4;
            t.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return t;
        }

        static float Tile(float x, float y, float w, float h, float sc, float ox, float oy)
        {
            float a = Mathf.PerlinNoise(x * sc + ox, y * sc + oy);
            float b = Mathf.PerlinNoise((x - w) * sc + ox, y * sc + oy);
            float c = Mathf.PerlinNoise((x - w) * sc + ox, (y - h) * sc + oy);
            float d = Mathf.PerlinNoise(x * sc + ox, (y - h) * sc + oy);
            return (a * (w - x) * (h - y) + b * x * (h - y) + c * x * y + d * (w - x) * y) / (w * h);
        }

        static float Fbm(float x, float y, float size, float cycles, int seed)
        {
            float n = 0f, amp = 0.55f, tot = 0f, cy = cycles;
            for (int o = 0; o < 3; o++)
            {
                n += amp * Tile(x, y, size, size, cy / size, 50f + seed * 13.1f + o * 7.7f, 50f + seed * 5.3f + o * 3.3f);
                tot += amp; amp *= 0.55f; cy *= 2f;
            }
            return n / tot;
        }

        public static Texture2D Noise(string name, int size, Color dark, Color light, float cycles, int seed, float grain = 0.06f)
        {
            Texture2D t;
            if (cache.TryGetValue(name, out t) && t != null) return t;
            t = Create(name, size, size, true, TextureWrapMode.Repeat);
            Color[] px = new Color[size * size];
            System.Random r = new System.Random(seed);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.Clamp01((Fbm(x, y, size, cycles, seed) - 0.3f) * 2.2f);
                    Color c = Color.Lerp(dark, light, n);
                    float g = ((float)r.NextDouble() - 0.5f) * grain;
                    c.r += g; c.g += g; c.b += g;
                    px[y * size + x] = c;
                }
            t.SetPixels(px); t.Apply(true);
            cache[name] = t;
            return t;
        }

        public static Texture2D Bricks(string name, int size, Color brick, Color mortar, int cols, int rows, bool stagger, int seed)
        {
            Texture2D t;
            if (cache.TryGetValue(name, out t) && t != null) return t;
            t = Create(name, size, size, true, TextureWrapMode.Repeat);
            Color[] px = new Color[size * size];
            System.Random r = new System.Random(seed);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float fyAll = y * rows / (float)size;
                    int row = Mathf.FloorToInt(fyAll);
                    float fy = fyAll - row;
                    float bx = x * cols / (float)size + ((stagger && (row % 2) == 1) ? 0.5f : 0f);
                    int col = Mathf.FloorToInt(bx);
                    float fx = bx - col;
                    col = ((col % cols) + cols) % cols;
                    float h = Mathf.Abs(Mathf.Sin(col * 12.9898f + row * 78.233f + seed) * 43758.5453f) % 1f;
                    Color c;
                    if (fx < 0.045f || fx > 0.955f || fy < 0.07f || fy > 0.93f) c = mortar;
                    else
                    {
                        float shade = 0.82f + h * 0.3f;
                        float bevel = (fy > 0.82f ? 0.9f : 1f) * (fx < 0.12f ? 0.92f : 1f);
                        c = brick * (shade * bevel);
                        float g = ((float)r.NextDouble() - 0.5f) * 0.08f;
                        c.r += g; c.g += g; c.b += g;
                    }
                    c.a = 1f;
                    px[y * size + x] = c;
                }
            t.SetPixels(px); t.Apply(true);
            cache[name] = t;
            return t;
        }

        public static Texture2D Water(string name, int size, Color deep, Color light)
        {
            Texture2D t;
            if (cache.TryGetValue(name, out t) && t != null) return t;
            t = Create(name, size, size, true, TextureWrapMode.Repeat);
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size * Mathf.PI * 2f, v = y / (float)size * Mathf.PI * 2f;
                    float a = Mathf.Sin(u * 3f + Mathf.Sin(v * 2f) * 1.5f);
                    float b = Mathf.Sin(v * 4f + Mathf.Sin(u * 3f) * 1.2f);
                    float c = Mathf.Clamp01(0.5f + 0.28f * (a + b));
                    c = c * c;
                    px[y * size + x] = Color.Lerp(deep, light, c);
                }
            t.SetPixels(px); t.Apply(true);
            cache[name] = t;
            return t;
        }

        public static Texture2D SoftCircle()
        {
            Texture2D t;
            if (cache.TryGetValue("soft", out t) && t != null) return t;
            int s = 64;
            t = Create("soft", s, s, false, TextureWrapMode.Clamp);
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float dx = (x + 0.5f) / s * 2f - 1f, dy = (y + 0.5f) / s * 2f - 1f;
                    float d = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    px[y * s + x] = new Color(1f, 1f, 1f, d * d);
                }
            t.SetPixels(px); t.Apply(false);
            cache["soft"] = t;
            return t;
        }

        public static Texture2D Blade()
        {
            Texture2D t;
            if (cache.TryGetValue("blade", out t) && t != null) return t;
            int s = 64;
            t = Create("blade", s, s, true, TextureWrapMode.Clamp);
            Color[] px = new Color[s * s];
            for (int i = 0; i < px.Length; i++) px[i] = new Color(1, 1, 1, 0);
            float[] bx = { 0.18f, 0.32f, 0.46f, 0.6f, 0.74f, 0.86f };
            float[] lean = { -0.12f, 0.1f, -0.05f, 0.14f, -0.1f, 0.06f };
            float[] hgt = { 0.8f, 1f, 0.7f, 0.95f, 0.75f, 0.85f };
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float fy = y / (float)s, fx = x / (float)s;
                    for (int k = 0; k < bx.Length; k++)
                    {
                        if (fy > hgt[k]) continue;
                        float cx = bx[k] + lean[k] * fy * fy * 2f;
                        float w = 0.05f * (1f - fy / hgt[k]) + 0.004f;
                        if (Mathf.Abs(fx - cx) < w)
                        {
                            float g = 0.6f + 0.4f * fy;
                            px[y * s + x] = new Color(g * 0.8f, g, g * 0.55f, 1f);
                        }
                    }
                }
            t.SetPixels(px); t.Apply(true);
            cache["blade"] = t;
            return t;
        }

        public static Texture2D Swirl()
        {
            Texture2D t;
            if (cache.TryGetValue("swirl", out t) && t != null) return t;
            int s = 128;
            t = Create("swirl", s, s, false, TextureWrapMode.Clamp);
            Color[] px = new Color[s * s];
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float dx = (x + 0.5f) / s * 2f - 1f, dy = (y + 0.5f) / s * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float arms = 0.5f + 0.5f * Mathf.Sin(ang * 3f + r * 11f);
                    float edge = Mathf.Clamp01((1f - r) * 5f);
                    float core = Mathf.Clamp01(1f - r * 0.8f);
                    float a = Mathf.Clamp01((0.35f + arms * 0.65f) * edge * (0.4f + core * 0.6f));
                    px[y * s + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px); t.Apply(false);
            cache["swirl"] = t;
            return t;
        }

        static Sprite MakeSprite(string key, Texture2D tex, Vector4 border)
        {
            Sprite sp;
            if (sprites.TryGetValue(key, out sp) && sp != null) return sp;
            sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
            sprites[key] = sp;
            return sp;
        }

        public static Sprite RoundSprite()
        {
            Texture2D t;
            if (!cache.TryGetValue("roundrect", out t) || t == null)
            {
                int s = 64; float rad = 18f;
                t = Create("roundrect", s, s, false, TextureWrapMode.Clamp);
                Color[] px = new Color[s * s];
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float cx = Mathf.Clamp(x + 0.5f, rad, s - rad), cy = Mathf.Clamp(y + 0.5f, rad, s - rad);
                        float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                        float a = Mathf.Clamp01(rad - d + 0.5f);
                        px[y * s + x] = new Color(1, 1, 1, a);
                    }
                t.SetPixels(px); t.Apply(false);
                cache["roundrect"] = t;
            }
            return MakeSprite("roundrect", t, new Vector4(20, 20, 20, 20));
        }

        public static Sprite HeartSprite()
        {
            Texture2D t;
            if (!cache.TryGetValue("heart", out t) || t == null)
            {
                int s = 64;
                t = Create("heart", s, s, false, TextureWrapMode.Clamp);
                Color[] px = new Color[s * s];
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float fx = ((x + 0.5f) / s * 2f - 1f) * 1.25f;
                        float fy = ((y + 0.5f) / s * 2f - 1f) * 1.25f + 0.1f;
                        float v = Mathf.Pow(fx * fx + fy * fy - 1f, 3f) - fx * fx * fy * fy * fy;
                        float a = Mathf.Clamp01(0.5f - v * 14f);
                        float shade = 0.85f + 0.15f * fy;
                        px[y * s + x] = new Color(shade, shade, shade, a);
                    }
                t.SetPixels(px); t.Apply(false);
                cache["heart"] = t;
            }
            return MakeSprite("heart", t, Vector4.zero);
        }

        public static Sprite GemSprite()
        {
            Texture2D t;
            if (!cache.TryGetValue("gem", out t) || t == null)
            {
                int s = 64;
                t = Create("gem", s, s, false, TextureWrapMode.Clamp);
                Color[] px = new Color[s * s];
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float fx = (x + 0.5f) / s * 2f - 1f, fy = (y + 0.5f) / s * 2f - 1f;
                        float d = Mathf.Abs(fx) / 0.78f + Mathf.Abs(fy) / 0.95f;
                        float a = Mathf.Clamp01((1f - d) * 18f);
                        float shade = 0.75f + 0.25f * fy - 0.2f * Mathf.Abs(fx);
                        if (fx < 0f && fy > 0f && fx > -0.45f && fy < 0.55f && (fy + fx * 0.6f) > 0.1f) shade += 0.35f;
                        px[y * s + x] = new Color(shade, shade, shade, a);
                    }
                t.SetPixels(px); t.Apply(false);
                cache["gem"] = t;
            }
            return MakeSprite("gem", t, Vector4.zero);
        }
    }
}
