using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Turns objects that were created in memory (materials, meshes, textures, sprites, terrain data) into real
    /// project assets so that saved scenes and prefabs reference files instead of temporary objects.</summary>
    public static class AssetPersist
    {
        public const string MatDir = "Assets/Materials/Generated";
        public const string TexDir = "Assets/Art/Textures/Generated";
        public const string SpriteDir = "Assets/Art/Sprites/Generated";
        public const string MeshDir = "Assets/Art/Meshes/Generated";
        public const string TerrainDir = "Assets/Art/Terrain/Generated";
        public static string Tag = "Scene";

        static readonly Dictionary<int, Object> map = new Dictionary<int, Object>();
        static int counter;

        public static string[] AllDirs { get { return new[] { MatDir, TexDir, SpriteDir, MeshDir, TerrainDir }; } }

        public static void ResetSession()
        {
            map.Clear();
            counter = 0;
            Mats.ClearCache(); ProcTex.ClearCache(); MeshUtil.ClearCache();
        }

        public static void EnsureDirs()
        {
            foreach (string d in AllDirs) Directory.CreateDirectory(d);
            AssetDatabase.Refresh();
        }

        public static void ClearGenerated()
        {
            foreach (string d in AllDirs)
            {
                if (AssetDatabase.IsValidFolder(d)) AssetDatabase.DeleteAsset(d);
            }
            AssetDatabase.Refresh();
            EnsureDirs();
        }

        static string Clean(string n)
        {
            if (string.IsNullOrEmpty(n)) n = "Asset";
            foreach (char c in Path.GetInvalidFileNameChars()) n = n.Replace(c, '_');
            return n.Replace(' ', '_').Replace('/', '_');
        }

        static string Unique(string dir, string name, string ext)
        {
            return AssetDatabase.GenerateUniqueAssetPath(dir + "/" + Clean(name) + ext);
        }

        static bool IsAsset(Object o) { return o != null && EditorUtility.IsPersistent(o); }

        // ------------------------------------------------------------ textures / sprites
        public static Texture2D Texture(Texture2D tex)
        {
            if (tex == null || IsAsset(tex)) return tex;
            Object cached;
            if (map.TryGetValue(tex.GetInstanceID(), out cached) && cached != null) return (Texture2D)cached;
            string path = Unique(TexDir, tex.name, ".png");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                ti.wrapMode = tex.wrapMode;
                ti.filterMode = tex.filterMode;
                ti.mipmapEnabled = tex.mipmapCount > 1;
                ti.alphaSource = TextureImporterAlphaSource.FromInput;
                ti.alphaIsTransparency = true;
                ti.anisoLevel = 4;
                ti.maxTextureSize = 1024;
                ti.SaveAndReimport();
            }
            Texture2D asset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            map[tex.GetInstanceID()] = asset;
            return asset;
        }

        static Sprite SpriteAsset(Sprite sp)
        {
            if (sp == null || IsAsset(sp)) return sp;
            Object cached;
            if (map.TryGetValue(sp.GetInstanceID(), out cached) && cached != null) return (Sprite)cached;
            Texture2D tex = sp.texture;
            string path = Unique(SpriteDir, tex.name, ".png");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spriteBorder = sp.border;
                ti.spritePixelsPerUnit = sp.pixelsPerUnit;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.SaveAndReimport();
            }
            Sprite asset = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            map[sp.GetInstanceID()] = asset;
            return asset;
        }

        // ------------------------------------------------------------ materials / meshes / terrain
        public static Material Material(Material m)
        {
            if (m == null || IsAsset(m)) return m;
            m.hideFlags = HideFlags.None;
            string[] names = m.GetTexturePropertyNames();
            foreach (string n in names)
            {
                Texture2D t = m.GetTexture(n) as Texture2D;
                if (t != null && !IsAsset(t)) m.SetTexture(n, Texture(t));
            }
            string baseName = (m.shader != null ? m.shader.name.Substring(m.shader.name.LastIndexOf('/') + 1) : "Mat") + "_" + (counter++).ToString("000");
            m.name = baseName;
            AssetDatabase.CreateAsset(m, Unique(MatDir, baseName, ".mat"));
            return m;
        }

        public static Mesh Mesh(Mesh mesh)
        {
            if (mesh == null || IsAsset(mesh)) return mesh;
            mesh.hideFlags = HideFlags.None;
            if (string.IsNullOrEmpty(mesh.name)) mesh.name = "Mesh";
            AssetDatabase.CreateAsset(mesh, Unique(MeshDir, mesh.name + "_" + (counter++).ToString("000"), ".asset"));
            return mesh;
        }

        public static TerrainLayer Layer(TerrainLayer l)
        {
            if (l == null || IsAsset(l)) return l;
            string n = l.diffuseTexture != null ? l.diffuseTexture.name : "Layer";
            AssetDatabase.CreateAsset(l, Unique(TerrainDir, "TerrainLayer_" + n, ".terrainlayer"));
            return l;
        }

        public static TerrainData TerrainData(TerrainData td)
        {
            if (td == null || IsAsset(td)) return td;
            td.name = Tag + "_TerrainData";
            AssetDatabase.CreateAsset(td, Unique(TerrainDir, Tag + "_TerrainData", ".asset"));
            return td;
        }

        // ------------------------------------------------------------ whole scene
        static Object PersistObject(Object v)
        {
            if (v is Material) return Material((Material)v);
            if (v is Mesh) return Mesh((Mesh)v);
            if (v is Sprite) return SpriteAsset((Sprite)v);
            if (v is Texture2D) return Texture((Texture2D)v);
            if (v is TerrainData) return TerrainData((TerrainData)v);
            if (v is TerrainLayer) return Layer((TerrainLayer)v);
            return v;
        }

        /// <summary>Walks every component in the open scene and saves any in-memory asset it references.</summary>
        public static void PersistScene(UnityEngine.SceneManagement.Scene scene)
        {
            RenderSettings.skybox = Material(RenderSettings.skybox);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Component c in root.GetComponentsInChildren<Component>(true))
                {
                    if (c == null) continue;
                    if (c is Renderer && c.GetComponent<TextMesh>() != null) continue;
                    SerializedObject so = new SerializedObject(c);
                    SerializedProperty it = so.GetIterator();
                    bool changed = false;
                    while (it.NextVisible(true))
                    {
                        if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                        Object v = it.objectReferenceValue;
                        if (v == null || IsAsset(v) || v is GameObject || v is Component) continue;
                        Object nv = PersistObject(v);
                        if (nv != null && nv != v) { it.objectReferenceValue = nv; changed = true; }
                    }
                    if (changed) so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            AssetDatabase.SaveAssets();
        }
    }
}
