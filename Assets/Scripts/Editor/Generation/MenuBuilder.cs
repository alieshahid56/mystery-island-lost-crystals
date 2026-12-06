using UnityEngine;
using UnityEngine.UI;

namespace MysteryIsland
{
    /// <summary>Editor-time builder for the main menu scene.</summary>
    public static class MenuBuilder
    {
        public static void BuildScenery(Transform root)
        {
            WK.Sun(root, new Color(1f, 0.9f, 0.75f), 1.2f, new Vector3(35f, -40f, 0f));
            WK.ProceduralSky(new Color(0.45f, 0.55f, 0.85f), new Color(0.3f, 0.4f, 0.3f), 1.2f, 1f, 0.05f);
            WK.Fog(new Color(0.7f, 0.8f, 0.95f), 0.006f);
            System.Random r = new System.Random(5);
            Texture2D grass = ProcTex.Noise("m_grass", 256, new Color(0.17f, 0.4f, 0.12f), new Color(0.38f, 0.62f, 0.2f), 8, 3);
            WK.Prim(PrimitiveType.Cylinder, "Island", root, new Vector3(0, -1.5f, 0), new Vector3(34f, 1.5f, 34f), Mats.Tiled(Color.white, grass, 6f, 6f, 0.1f), false);
            WK.Prim(PrimitiveType.Sphere, "Under", root, new Vector3(0, -6f, 0), new Vector3(30f, 12f, 30f), Mats.Lit(new Color(0.4f, 0.32f, 0.25f), 0.1f), false);
            for (int i = 0; i < 28; i++)
            {
                float a = (float)r.NextDouble() * Mathf.PI * 2f, d = 8f + (float)r.NextDouble() * 8f;
                WK.Tree(root, new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d), 0.9f + (float)r.NextDouble() * 0.7f, r.Next(3) == 0, r);
            }
            GameObject big = new GameObject("BigCrystal");
            big.transform.SetParent(root, false);
            big.transform.position = new Vector3(0, 3.5f, 0);
            big.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Crystal(6, 0.9f, 1.4f, 1.3f);
            big.AddComponent<MeshRenderer>().sharedMaterial = Mats.Emissive(new Color(0.3f, 0.9f, 1f), 1.8f, 0.8f);
            big.AddComponent<Rotator>().speed = 30f;
            WK.PointLight(big.transform, big.transform.position, new Color(0.3f, 0.9f, 1f), 18f, 2f);
            FX.Sparkles(big.transform, Vector3.zero, new Color(0.5f, 1f, 1f), 3f);
            for (int i = 0; i < 6; i++)
            {
                GameObject s = new GameObject("Orbit" + i);
                s.transform.SetParent(big.transform, false);
                s.transform.localPosition = new Vector3(Mathf.Cos(i * 1.05f) * 3.2f, Mathf.Sin(i * 2f) * 0.8f, Mathf.Sin(i * 1.05f) * 3.2f);
                s.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Crystal(5, 0.2f, 0.25f, 0.28f);
                s.AddComponent<MeshRenderer>().sharedMaterial = Mats.Emissive(i % 2 == 0 ? new Color(0.8f, 0.4f, 1f) : new Color(0.4f, 1f, 0.7f), 1.8f, 0.8f);
            }
            WK.Clouds(root, r, 6, 40f, 120f);
        }

        public static void BuildAll()
        {
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            Camera cam = camGO.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            camGO.AddComponent<AudioListener>();

            Transform root = new GameObject("MenuWorld").transform;
            BuildScenery(root);

            GameObject ctrl = new GameObject("MenuController");
            MainMenuController mc = ctrl.AddComponent<MainMenuController>();
            mc.cam = camGO.transform;
            new GameObject("AudioManager").AddComponent<AudioManager>();
            BuildUI();
            UIF.EnsureEventSystem();
        }

        static void BuildUI()
        {
            Canvas cv = UIF.MakeCanvas("MenuUI", 10);
            Transform t = cv.transform;
            Vector2 C = new Vector2(0.5f, 0.5f), TC = new Vector2(0.5f, 1f), BC = new Vector2(0.5f, 0f);
            Color green = new Color(0.2f, 0.65f, 0.4f), blue = new Color(0.2f, 0.45f, 0.8f), red = new Color(0.75f, 0.3f, 0.3f);

            GameObject how = Panel(t, "HowToPlayPanel", "HOW TO PLAY",
                "<b>Goal:</b> collect the crystal shards in each level, then enter the glowing portal.\n\n" +
                "<b>WASD</b> / arrows - move        <b>Shift</b> - run        <b>Space</b> - jump\n" +
                "<b>Mouse</b> - camera        <b>Scroll</b> - zoom        <b>E</b> - talk / interact        <b>Esc</b> - pause\n\n" +
                "Thorns, spikes and blades cost a heart. Water, lava and the void send you back to the last checkpoint flag. " +
                "Checkpoints refill your hearts.\n\nLevel 2: find keys, open doors, step on pressure plates.\nLevel 3: ride the gold-edged moving platforms.");
            GameObject credits = Panel(t, "CreditsPanel", "CREDITS",
                "<b>Mystery Island: The Lost Crystals</b>\n\nAli - Programming, game systems, team lead\nHamza - Level design\nAhad - UI, art and audio\n\n" +
                "Course: CSC495 Game Development\nEngine: Unity 6 (C#)\n\nAssets and licences are listed in ASSET_CREDITS.md.");
            GameObject levels = new GameObject("LevelSelectPanel");
            levels.transform.SetParent(t, false);
            Image bg = levels.AddComponent<Image>(); bg.color = new Color(0, 0, 0, 0.7f); UIF.Stretch(levels);
            Image box = UIF.Panel(levels.transform, "Box", new Color(0.08f, 0.12f, 0.22f, 0.97f), C, C, Vector2.zero, new Vector2(800, 640));
            UIF.Label(box.transform, "LEVEL SELECT", 60, Color.white, TextAnchor.MiddleCenter, C, C, new Vector2(0, 250), new Vector2(700, 80));
            for (int i = 0; i < 3; i++)
                UIF.Btn(box.transform, "Level " + (i + 1) + " - " + GameManager.LevelTitles[i], new Vector2(0, 110 - i * 100), new Vector2(620, 80), green, ButtonAction.Kind.LoadLevel, i, null, 34);
            UIF.Btn(box.transform, "Back", new Vector2(0, -230), new Vector2(300, 70), red, ButtonAction.Kind.ClosePanel, 0, levels);

            UIF.Label(t, "MYSTERY ISLAND", 130, Color.white, TextAnchor.MiddleCenter, TC, TC, new Vector2(0, -80), new Vector2(1600, 170));
            UIF.Label(t, "THE LOST CRYSTALS", 60, new Color(0.45f, 0.95f, 1f), TextAnchor.MiddleCenter, TC, TC, new Vector2(0, -230), new Vector2(1200, 80));
            UIF.Btn(t, "PLAY", new Vector2(0, -20), new Vector2(520, 90), green, ButtonAction.Kind.StartGame, 0, null, 44);
            UIF.Btn(t, "LEVEL SELECT", new Vector2(0, -125), new Vector2(520, 80), blue, ButtonAction.Kind.TogglePanel, 0, levels);
            UIF.Btn(t, "HOW TO PLAY", new Vector2(0, -220), new Vector2(520, 80), blue, ButtonAction.Kind.TogglePanel, 0, how);
            UIF.Btn(t, "CREDITS", new Vector2(0, -315), new Vector2(520, 80), blue, ButtonAction.Kind.TogglePanel, 0, credits);
            UIF.Btn(t, "QUIT", new Vector2(0, -410), new Vector2(520, 80), red, ButtonAction.Kind.Quit);
            UIF.Label(t, "CSC495 Game Development  |  Prototype build  |  Unity 6", 24, new Color(1, 1, 1, 0.7f), TextAnchor.LowerCenter, BC, BC, new Vector2(0, 14), new Vector2(1400, 34), FontStyle.Normal);

            levels.SetActive(false); how.SetActive(false); credits.SetActive(false);
        }

        static GameObject Panel(Transform parent, string objName, string title, string body)
        {
            Vector2 C = new Vector2(0.5f, 0.5f);
            GameObject go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            Image bg = go.AddComponent<Image>(); bg.color = new Color(0, 0, 0, 0.7f); UIF.Stretch(go);
            Image box = UIF.Panel(go.transform, "Box", new Color(0.08f, 0.12f, 0.22f, 0.97f), C, C, Vector2.zero, new Vector2(1200, 780));
            UIF.Label(box.transform, title, 64, Color.white, TextAnchor.MiddleCenter, C, C, new Vector2(0, 320), new Vector2(1000, 80));
            UIF.Label(box.transform, body, 32, Color.white, TextAnchor.UpperLeft, C, C, new Vector2(0, 20), new Vector2(1060, 560), FontStyle.Normal);
            UIF.Btn(box.transform, "Back", new Vector2(0, -330), new Vector2(300, 70), new Color(0.75f, 0.3f, 0.3f), ButtonAction.Kind.ClosePanel, 0, go);
            return go;
        }
    }
}
