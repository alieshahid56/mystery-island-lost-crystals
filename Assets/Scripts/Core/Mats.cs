using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MysteryIsland
{
    /// <summary>Runtime materials that work in both URP and the Built-in render pipeline.</summary>
    public static class Mats
    {
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        static Shader litShader;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { cache.Clear(); litShader = null; }
        public static void ClearCache() { cache.Clear(); litShader = null; }

        public static bool IsSRP { get { return GraphicsSettings.currentRenderPipeline != null; } }

        static Shader LitShader
        {
            get
            {
                if (litShader != null) return litShader;
                if (IsSRP) litShader = Shader.Find("Universal Render Pipeline/Lit");
                if (litShader == null) litShader = Shader.Find("Standard");
                if (litShader == null) litShader = Shader.Find("Universal Render Pipeline/Lit");
                if (litShader == null) litShader = Shader.Find("Sprites/Default");
                return litShader;
            }
        }

        static Material NewMat(Color c, float smooth, float metal, Texture tex, float tx, float ty)
        {
            Material m = new Material(LitShader);
            m.hideFlags = HideFlags.DontUnloadUnusedAsset;
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
            if (tex != null)
            {
                m.mainTexture = tex;
                m.mainTextureScale = new Vector2(tx, ty);
            }
            return m;
        }

        static string Key(string prefix, Color c, float s, float mt, Texture tex, float tx, float ty)
        {
            return prefix + ColorUtility.ToHtmlStringRGBA(c) + s.ToString("F2") + mt.ToString("F2") + (tex != null ? tex.name : "") + tx.ToString("F2") + ty.ToString("F2");
        }

        public static Material Lit(Color c, float smooth = 0.2f, float metal = 0f)
        {
            return Tiled(c, null, 1f, 1f, smooth, metal);
        }

        public static Material Tiled(Color c, Texture tex, float tx, float ty, float smooth = 0.15f, float metal = 0f)
        {
            string key = Key("L", c, smooth, metal, tex, tx, ty);
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = NewMat(c, smooth, metal, tex, tx, ty);
            cache[key] = m;
            return m;
        }

        public static Material Emissive(Color c, float intensity = 2f, float smooth = 0.5f)
        {
            string key = Key("E", c, smooth, intensity, null, 1f, 1f);
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = NewMat(c, smooth, 0f, null, 1f, 1f);
            SetEmission(m, c * intensity);
            cache[key] = m;
            return m;
        }

        public static void SetEmission(Material m, Color hdr)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", hdr);
        }

        /// <summary>A NEW (uncached) transparent material that scripts may animate.</summary>
        public static Material TransparentInstance(Color c, Texture tex = null, float smooth = 0.85f)
        {
            Material m = NewMat(c, smooth, 0f, tex, 1f, 1f);
            if (m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_SrcBlend", 5f);
                m.SetFloat("_DstBlend", 10f);
                if (m.HasProperty("_SrcBlendAlpha")) { m.SetFloat("_SrcBlendAlpha", 1f); m.SetFloat("_DstBlendAlpha", 10f); }
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetOverrideTag("RenderType", "Transparent");
            }
            else if (m.HasProperty("_Mode"))
            {
                m.SetFloat("_Mode", 3f);
                m.SetFloat("_SrcBlend", 5f);
                m.SetFloat("_DstBlend", 10f);
                m.SetFloat("_ZWrite", 0f);
                m.DisableKeyword("_ALPHATEST_ON");
                m.EnableKeyword("_ALPHABLEND_ON");
                m.SetOverrideTag("RenderType", "Transparent");
            }
            m.SetShaderPassEnabled("ShadowCaster", false);
            m.renderQueue = 3000;
            return m;
        }

        public static Material Particle(Texture tex)
        {
            string key = "P" + (tex != null ? tex.name : "");
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            Shader s = Shader.Find("Sprites/Default");
            if (s == null) s = LitShader;
            m = new Material(s);
            m.hideFlags = HideFlags.DontUnloadUnusedAsset;
            if (tex != null) m.mainTexture = tex;
            cache[key] = m;
            return m;
        }
    }
}
