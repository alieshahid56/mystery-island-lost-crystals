using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Menu commands + first-import automation.</summary>
    [InitializeOnLoad]
    public static class MysteryIslandSetup
    {
        static MysteryIslandSetup()
        {
            EditorApplication.update += WaitAndRun;
        }

        static bool done;

        static void WaitAndRun()
        {
            if (done) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            done = true;
            EditorApplication.update -= WaitAndRun;
            if (SceneBaker.AllScenesExist()) return;
            if (EditorSceneManager.GetActiveScene().isDirty)
            {
                Debug.Log("[Mystery Island] Save your scene, then run the menu: Mystery Island > 1 - Build All Scenes (generate project).");
                return;
            }
            SceneBaker.BakeAll(true);
        }

        [MenuItem("Mystery Island/3 - Include Required Shaders In Builds")]
        public static void AddShaders()
        {
            string[] shaders = { "Standard", "Universal Render Pipeline/Lit", "Skybox/Procedural", "Sprites/Default" };
            Object gs = AssetDatabase.LoadAssetAtPath<Object>("ProjectSettings/GraphicsSettings.asset");
            if (gs == null) return;
            SerializedObject so = new SerializedObject(gs);
            SerializedProperty arr = so.FindProperty("m_AlwaysIncludedShaders");
            if (arr == null) return;
            foreach (string n in shaders)
            {
                Shader s = Shader.Find(n);
                if (s == null) continue;
                bool has = false;
                for (int i = 0; i < arr.arraySize; i++) if (arr.GetArrayElementAtIndex(i).objectReferenceValue == s) { has = true; break; }
                if (has) continue;
                arr.InsertArrayElementAtIndex(arr.arraySize);
                arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = s;
            }
            so.ApplyModifiedProperties();
        }

        [MenuItem("Mystery Island/Open Main Menu And Play")]
        public static void PlayFromMenu()
        {
            if (!File.Exists(SceneBaker.MenuPath)) SceneBaker.BakeAll(false);
            EditorSceneManager.OpenScene(SceneBaker.MenuPath);
            EditorApplication.isPlaying = true;
        }
    }
}
