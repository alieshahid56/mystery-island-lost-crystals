using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryIsland
{
    /// <summary>
    /// Level generation tool: builds every scene ONCE in the editor and saves it as normal scene objects
    /// (Player, NPCs, Terrain, Crystals, HUD ...) plus real assets and prefabs. After baking, nothing is generated at runtime.
    /// </summary>
    public static class SceneBaker
    {
        public const string MenuPath = "Assets/Scenes/MainMenu/MainMenu.unity";
        public const string TestPath = "Assets/Scenes/Testing/Testing_Sandbox.unity";
        public static readonly string[] LevelPaths =
        {
            "Assets/Scenes/Levels/Level1_GreenValley.unity",
            "Assets/Scenes/Levels/Level2_AncientTemple.unity",
            "Assets/Scenes/Levels/Level3_CrystalCavern.unity"
        };
        static readonly string[] LevelNames = { "Level1", "Level2", "Level3" };

        static readonly string[] Folders =
        {
            "Assets/Art/Textures", "Assets/Art/Meshes", "Assets/Art/Sprites", "Assets/Art/Terrain", "Assets/Art/Mixamo",
            "Assets/Audio/Music", "Assets/Audio/SFX", "Assets/Audio/Ambient",
            "Assets/Materials", "Assets/Prefabs/Characters", "Assets/Prefabs/Gameplay", "Assets/Prefabs/UI",
            "Assets/Resources/Character", "Assets/Resources/Audio",
            "Assets/Scenes/Levels", "Assets/Scenes/MainMenu", "Assets/Scenes/Testing"
        };

        public static bool AllScenesExist()
        {
            return File.Exists(MenuPath) && LevelPaths.All(File.Exists);
        }

        [MenuItem("Mystery Island/1 - Build All Scenes (generate project)")]
        public static void BakeAllMenu() { BakeAll(false); }

        public static void BakeAll(bool auto)
        {
            if (!auto && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                foreach (string f in Folders) Directory.CreateDirectory(f);
                AssetDatabase.Refresh();
                AssetPersist.ResetSession();
                AssetPersist.ClearGenerated();
                EditorUtility.DisplayProgressBar("Mystery Island", "Main menu...", 0.05f);
                BakeMenu();
                for (int i = 0; i < 3; i++)
                {
                    EditorUtility.DisplayProgressBar("Mystery Island", "Building level " + (i + 1) + " (terrain, objects, assets)...", 0.15f + i * 0.25f);
                    BakeLevel(i);
                }
                EditorUtility.DisplayProgressBar("Mystery Island", "Testing sandbox...", 0.92f);
                BakeTest();
                var list = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MenuPath, true) };
                foreach (string p in LevelPaths) list.Add(new EditorBuildSettingsScene(p, true));
                EditorBuildSettings.scenes = list.ToArray();
                MysteryIslandSetup.AddShaders();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorSceneManager.OpenScene(LevelPaths[0]);
                Debug.Log("[Mystery Island] All scenes generated. Open Assets/Scenes/MainMenu/MainMenu and press Play.");
            }
            finally { EditorUtility.ClearProgressBar(); }
        }

        // ------------------------------------------------------------ menu
        static void BakeMenu()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MenuBuilder.BuildAll();
            FinishScene(scene, MenuPath);
        }

        // ------------------------------------------------------------ levels
        static void BakeLevel(int i)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetPersist.Tag = LevelNames[i];

            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            Camera cam = camGO.AddComponent<Camera>();
            cam.nearClipPlane = 0.2f; cam.farClipPlane = 500f; cam.fieldOfView = 62f;
            camGO.AddComponent<AudioListener>();
            ThirdPersonCamera tpc = camGO.AddComponent<ThirdPersonCamera>();

            Transform world = new GameObject("World").transform;
            LevelInfo info = LevelFactory.BuildWorld(i, world);
            while (world.childCount > 0) world.GetChild(0).SetParent(null, true);
            Object.DestroyImmediate(world.gameObject);

            // ---- managers ----
            GameObject gmGO = new GameObject("GameManager");
            GameManager gm = gmGO.AddComponent<GameManager>();
            gm.Configure(info);
            gm.levelIndex = i; gm.musicTheme = info.theme;
            new GameObject("AudioManager").AddComponent<AudioManager>();

            // ---- player ----
            GameObject p = new GameObject("Player");
            p.tag = "Player"; p.layer = 2;
            p.transform.position = info.spawn;
            p.transform.rotation = Quaternion.Euler(0, info.yaw, 0);
            CharacterController cc = p.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.9f, 0); cc.stepOffset = 0.4f; cc.slopeLimit = 50f; cc.skinWidth = 0.05f;
            p.AddComponent<PlayerController>();
            PlayerVisual pv = p.AddComponent<PlayerVisual>();
            pv.BuildPlaceholder();
            gm.Player = p.GetComponent<PlayerController>();
            tpc.target = p.transform;

            // ---- HUD ----
            GameObject hud = new GameObject("GameHUD");
            UIManager ui = hud.AddComponent<UIManager>();
            ui.BuildUI();
            UIF.EnsureEventSystem();

            Organize();
            AssetPersist.PersistScene(scene);
            MakePrefabs(LevelNames[i]);
            FinishScene(scene, LevelPaths[i]);
        }

        static void FinishScene(Scene scene, string path)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
        }

        // ------------------------------------------------------------ hierarchy tidy-up
        static Transform Group(string name)
        {
            GameObject g = GameObject.Find("/" + name);
            if (g == null) g = new GameObject(name);
            return g.transform;
        }

        static void Move<T>(string group, string prefix, string pad, System.Func<T, bool> filter = null) where T : Component
        {
            T[] all = Object.FindObjectsByType<T>(FindObjectsSortMode.InstanceID);
            int n = 1;
            Transform g = null;
            foreach (T c in all)
            {
                if (filter != null && !filter(c)) continue;
                if (g == null) g = Group(group);
                c.gameObject.name = prefix + "_" + n.ToString(pad);
                n++;
                bool onPlatform = c.GetComponentInParent<MovingPlatform>() != null;
                if (!onPlatform) c.transform.SetParent(g, true);
            }
        }

        static void Organize()
        {
            Move<Crystal>("Crystals", "Crystal", "00");
            Move<Checkpoint>("Checkpoints", "Checkpoint", "00");
            Move<NPC>("NPCs", "NPC", "00", null);
            Move<KeyItem>("Puzzle", "Key", "00");
            Move<PressurePlate>("Puzzle", "PressurePlate", "00");
            Move<SpikeTrap>("SpikeTraps", "SpikeTile", "000");
            Move<Hazard>("Hazards", "Hazard", "00", h => h.GetComponent<SpikeTrap>() == null && h.GetComponent<Rotator>() == null && h.kind == Hazard.Kind.Damage);
            Move<Hazard>("Hazards", "SpinningBlade", "00", h => h.GetComponent<SpikeTrap>() == null && h.kind == Hazard.Kind.Damage && h.GetComponent<Rotator>() != null);
            Move<Hazard>("Hazards", "KillZone", "00", h => h.kind == Hazard.Kind.Respawn);
            foreach (Portal pt in Object.FindObjectsByType<Portal>(FindObjectsSortMode.None)) { pt.gameObject.name = "LevelPortal"; pt.transform.SetParent(null, true); }
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) l.gameObject.name = "Directional Light";
            foreach (string n in new[] { "Gameplay" })
            {
                GameObject g = GameObject.Find("/" + n);
                if (g != null && g.transform.childCount == 0) Object.DestroyImmediate(g);
            }
            GameObject ob = GameObject.Find("/Objectives");
            if (ob != null) ob.name = "ObjectiveManager";
            foreach (string n in new[] { "Props", "Nature", "Animated", "Structure", "Decor", "Cavern" })
            {
                GameObject g = GameObject.Find("/" + n);
                if (g != null && g.transform.childCount == 0) Object.DestroyImmediate(g);
            }
        }

        static void MakePrefabs(string tag)
        {
            Save(GameObject.Find("/Player"), "Assets/Prefabs/Characters/Player.prefab");
            foreach (NPC n in Object.FindObjectsByType<NPC>(FindObjectsSortMode.None))
                Save(n.gameObject, "Assets/Prefabs/Characters/" + n.gameObject.name + "_" + n.npcName.Replace(" ", "") + ".prefab");
            Crystal c = Object.FindFirstObjectByType<Crystal>();
            if (c != null) Save(c.gameObject, "Assets/Prefabs/Gameplay/Crystal.prefab");
            Checkpoint cp = Object.FindFirstObjectByType<Checkpoint>();
            if (cp != null) Save(cp.gameObject, "Assets/Prefabs/Gameplay/Checkpoint.prefab");
            GameObject portal = GameObject.Find("/LevelPortal");
            if (portal != null) Save(portal, "Assets/Prefabs/Gameplay/LevelPortal_" + tag + ".prefab");
            Save(GameObject.Find("/GameHUD"), "Assets/Prefabs/UI/GameHUD.prefab");
        }

        static void Save(GameObject go, string path)
        {
            if (go == null) return;
            PrefabUtility.SaveAsPrefabAssetAndConnect(go, path, InteractionMode.AutomatedAction);
        }

        // ------------------------------------------------------------ testing sandbox
        static void BakeTest()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetPersist.Tag = "Sandbox";
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.AddComponent<Camera>().farClipPlane = 300f;
            camGO.AddComponent<AudioListener>();
            ThirdPersonCamera tpc = camGO.AddComponent<ThirdPersonCamera>();

            WK.Sun(null, new Color(1f, 0.96f, 0.86f), 1.1f, new Vector3(50f, -30f, 0f)).gameObject.name = "Directional Light";
            WK.ProceduralSky(new Color(0.5f, 0.6f, 0.8f), new Color(0.4f, 0.45f, 0.35f), 1.2f, 1f, 0.045f);
            Transform env = new GameObject("Environment").transform;
            Material floor = Mats.Tiled(new Color(0.8f, 0.9f, 0.8f), ProcTex.Noise("test_floor", 256, new Color(0.2f, 0.4f, 0.15f), new Color(0.4f, 0.65f, 0.25f), 8, 4), 20f, 20f, 0.1f);
            WK.Box("Ground", env, new Vector3(0, -0.5f, 0), new Vector3(80, 1, 80), floor);
            Material stone = Mats.Lit(new Color(0.6f, 0.6f, 0.65f), 0.2f);
            WK.Box("Ramp", env, new Vector3(8, 0.8f, 6), new Vector3(6, 0.4f, 8), stone).transform.rotation = Quaternion.Euler(-15, 0, 0);
            for (int i = 0; i < 4; i++) WK.Box("Step" + i, env, new Vector3(-8, 0.4f + i * 0.8f, 4 + i * 3.2f), new Vector3(4, 0.8f, 3), stone);
            GameObject mp = WK.Box("MovingPlatform", env, new Vector3(0, 0.3f, 12), new Vector3(4, 0.6f, 4), Mats.Emissive(new Color(1f, 0.75f, 0.25f), 1f));
            MovingPlatform mpc = mp.AddComponent<MovingPlatform>();
            mpc.a = mp.transform.position; mpc.b = mp.transform.position + new Vector3(10, 0, 0); mpc.speed = 3f;
            Transform play = new GameObject("TestObjects").transform;
            System.Random rnd = new System.Random(1);
            WK.Thorns(play, new Vector3(0, 0, 8), 1.5f, rnd);
            for (int i = 0; i < 3; i++) Crystal.Create(play, new Vector3(-4 + i * 4, 1.4f, 3), new Color(0.3f, 0.9f, 1f));
            Checkpoint.Create(play, new Vector3(0, 0, 18), 0f, "T1");
            Portal.Create(play, new Vector3(0, 0, 26), 0f, 3);

            GameObject gmGO = new GameObject("GameManager");
            GameManager gm = gmGO.AddComponent<GameManager>();
            gm.RequiredCrystals = 3; gm.CheckpointPos = new Vector3(0, 0.3f, -3); gm.FallY = -20f; gm.levelIndex = 0; gm.musicTheme = 0;
            new GameObject("AudioManager").AddComponent<AudioManager>();
            GameObject p = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Characters/Player.prefab"));
            p.name = "Player";
            p.transform.position = new Vector3(0, 0.3f, -3);
            gm.Player = p.GetComponent<PlayerController>();
            tpc.target = p.transform;
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/GameHUD.prefab"));
            UIF.EnsureEventSystem();
            AssetPersist.PersistScene(scene);
            FinishScene(scene, TestPath);
        }
    }
}
