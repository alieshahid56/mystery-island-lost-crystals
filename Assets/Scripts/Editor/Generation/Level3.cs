using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Level 3: Crystal Cavern - glowing floating islands over a void, moving platforms, precise jumps.</summary>
    public static class Level3
    {
        static Material rockTop, rockSide;
        static Transform plats;
        static System.Random rnd;

        static Transform Plat(string name, float x, float topY, float z, float sx, float sz)
        {
            GameObject p = WK.Box(name, plats, new Vector3(x, topY - 0.6f, z), new Vector3(sx, 1.2f, sz), rockTop);
            GameObject under = WK.Prim(PrimitiveType.Sphere, "Underside", p.transform, new Vector3(x, topY - 2.2f, z), new Vector3(sx * 0.8f, 3.2f, sz * 0.8f), rockSide, false);
            if (rnd.Next(2) == 0) WK.CrystalCluster(p.transform, new Vector3(x + (sx * 0.5f - 0.5f) * (rnd.Next(2) * 2 - 1), topY, z + (sz * 0.5f - 0.5f) * (rnd.Next(2) * 2 - 1)), RandGlow(), 0.7f, rnd, false);
            return p.transform;
        }

        static Color RandGlow()
        {
            Color[] c = { new Color(0.3f, 0.8f, 1f), new Color(0.8f, 0.35f, 1f), new Color(0.3f, 1f, 0.7f), new Color(1f, 0.4f, 0.7f) };
            return c[rnd.Next(c.Length)];
        }

        static Transform Mover(string name, Vector3 a, Vector3 b, float size, float speed, float startU, float pause)
        {
            Transform p = Plat(name, a.x, a.y, a.z, size, size);
            MovingPlatform mp = p.gameObject.AddComponent<MovingPlatform>();
            mp.a = p.position; mp.b = p.position + (b - a); mp.speed = speed; mp.startU = startU; mp.pause = pause;
            // glowing trim so moving platforms stand out
            WK.Box("Trim", p, p.position + Vector3.up * 0.62f, new Vector3(size - 0.3f, 0.06f, size - 0.3f), Mats.Emissive(new Color(1f, 0.75f, 0.25f), 1.4f), false);
            return p;
        }

        public static LevelInfo Build(Transform root)
        {
            rnd = new System.Random(303);
            WK.Sun(root, new Color(0.55f, 0.6f, 1f), 0.45f, new Vector3(60f, 30f, 0f));
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.26f, 0.22f, 0.42f);
            Color bg = new Color(0.05f, 0.04f, 0.11f);
            WK.Fog(bg, 0.011f);
            if (Camera.main != null) { Camera.main.clearFlags = CameraClearFlags.SolidColor; Camera.main.backgroundColor = bg; }
            QualitySettings.shadowDistance = 70f;

            Texture2D rock = ProcTex.Noise("l3_rock", 256, new Color(0.2f, 0.18f, 0.3f), new Color(0.42f, 0.38f, 0.55f), 6, 41);
            rockTop = Mats.Tiled(new Color(1f, 1f, 1f), rock, 2f, 2f, 0.25f);
            rockSide = Mats.Tiled(new Color(0.7f, 0.7f, 0.8f), rock, 2f, 2f, 0.1f);
            Transform root2 = new GameObject("Cavern").transform; root2.SetParent(root, false);
            plats = new GameObject("Platforms").transform; plats.SetParent(root2, false);
            Transform play = new GameObject("Gameplay").transform; play.SetParent(root, false);
            Color cy = new Color(0.3f, 0.9f, 1f);

            // ---- islands & platforms ----
            Plat("Start", 0f, 0f, 0f, 16f, 16f);
            float[][] a = { new float[] { 0f, 0.5f, 12f }, new float[] { 3.5f, 1f, 18f }, new float[] { -1f, 1.5f, 24f }, new float[] { 2.5f, 2f, 30f } };
            for (int i = 0; i < a.Length; i++) Plat("Step" + i, a[i][0], a[i][1], a[i][2], 4.5f, 4.5f);
            Plat("SideShelf", -7f, 2.2f, 26f, 3.5f, 3.5f);
            Plat("Island2", 0f, 2.5f, 40f, 12f, 12f);
            Plat("Island3", 0f, 2.5f, 74f, 12f, 12f);
            Plat("Island4", 0f, 10f, 92f, 9f, 9f);
            float[][] z = { new float[] { 6f, 10.5f, 101f }, new float[] { 11f, 11f, 107f }, new float[] { 6f, 11.5f, 113f } };
            for (int i = 0; i < z.Length; i++) Plat("Zig" + i, z[i][0], z[i][1], z[i][2], 4f, 4f);
            Plat("Zig3", 1f, 12f, 119f, 5f, 5f);
            Plat("Final", 0f, 12f, 150f, 14f, 14f);
            Plat("FinalShelf", -10.5f, 12.5f, 146f, 3.5f, 3.5f);

            // ---- moving platforms ----
            Mover("MoverA", new Vector3(0f, 2.5f, 51f), new Vector3(0f, 2.5f, 63f), 5f, 3f, 0f, 0.8f);
            Mover("MoverLift", new Vector3(0f, 2.5f, 84.5f), new Vector3(0f, 10f, 84.5f), 4.5f, 2.5f, 0f, 1.2f);
            Transform mx = Mover("MoverX", new Vector3(-5f, 12f, 127f), new Vector3(5f, 12f, 127f), 4.5f, 3.2f, 0f, 0.3f);
            Transform my = Mover("MoverY", new Vector3(5f, 12f, 133f), new Vector3(-5f, 12f, 133f), 4.5f, 3.2f, 0f, 0.3f);
            Mover("MoverZ", new Vector3(-5f, 12f, 139f), new Vector3(5f, 12f, 139f), 4.5f, 3.2f, 0.5f, 0.3f);

            // ---- gameplay ----
            Crystal.Create(play, new Vector3(-5f, 1.4f, 4f), cy);
            Crystal.Create(play, new Vector3(-7f, 3.6f, 26f), cy);
            Crystal.Create(play, new Vector3(-3f, 3.9f, 44f), cy);
            Crystal.Create(play, new Vector3(4f, 3.9f, 77f), cy);
            Crystal.Create(play, new Vector3(-2f, 11.4f, 95f), cy);
            Crystal.Create(play, new Vector3(11f, 12.5f, 107f), cy);
            Crystal c7 = Crystal.Create(play, new Vector3(5f, 13.8f, 133f), cy);
            c7.transform.SetParent(my, true);
            Crystal.Create(play, new Vector3(-10.5f, 13.9f, 146f), cy);

            Checkpoint.Create(play, new Vector3(0f, 2.5f, 38f), 0f, "1");
            Checkpoint.Create(play, new Vector3(0f, 2.5f, 72f), 0f, "2");
            Checkpoint.Create(play, new Vector3(0f, 10f, 90f), 0f, "3");
            Portal.Create(play, new Vector3(0f, 12f, 153f), 0f, 8);

            WK.KillZone(play, new Vector3(0f, -30f, 75f), new Vector3(700f, 6f, 700f), Hazard.Kind.Respawn, new Color(0.6f, 0.4f, 1f));

            HumanoidStyle pip = new HumanoidStyle();
            pip.shirt = new Color(0.8f, 0.4f, 0.15f); pip.pants = new Color(0.25f, 0.28f, 0.4f); pip.hat = 2; pip.beard = true;
            pip.hair = new Color(0.5f, 0.3f, 0.15f); pip.scale = 0.9f; pip.accent = new Color(0.5f, 0.5f, 0.55f);
            NPC.Create(play, new Vector3(4f, 0.05f, 2f), 200f, "Miner Pip", pip, new DialogueStage[]
            {
                new DialogueStage { minCrystals = -2, lines = new string[] { "That's all eight! The portal at the far end is singing. Hurry!" } },
                new DialogueStage { minCrystals = 1, lines = new string[] { "You've got {c} of {r}. Platforms with a gold edge MOVE, so time your jump!", "If you fall, you only restart from the last checkpoint flag." } },
                new DialogueStage { lines = new string[]
                {
                    "Whoa, a visitor! Name's Pip. I dig crystals down here in the Crystal Cavern.",
                    "Careful now. One slip and it's a loooong way down into the void.",
                    "Hop across the floating rocks. Platforms with a golden edge move, and one even rides up like a lift!",
                    "Collect all eight crystals and the portal at the end will open. See you on the other side!"
                } }
            });

            ObjectiveTracker ot = new GameObject("Objectives").AddComponent<ObjectiveTracker>();
            ot.finalText = "The portal is open! Reach it at the end of the cavern.";
            ot.Add("Collect the crystals ({c}/{r}). Gold-edged platforms move!", "", -2);

            // ---- decor ----
            Transform decor = new GameObject("Decor").transform; decor.SetParent(root, false);
            Material dark = Mats.Tiled(new Color(0.55f, 0.5f, 0.7f), rock, 3f, 6f, 0.15f);
            for (int i = 0; i < 38; i++)
            {
                float side = (rnd.Next(2) == 0 ? -1f : 1f);
                float x = side * (35f + (float)rnd.NextDouble() * 110f), zz = -30f + (float)rnd.NextDouble() * 260f;
                float h = 60f + (float)rnd.NextDouble() * 60f, r = 4f + (float)rnd.NextDouble() * 9f;
                float baseY = -50f + (float)rnd.NextDouble() * 70f;
                WK.Prim(PrimitiveType.Cylinder, "Pillar", decor, new Vector3(x, baseY + h * 0.5f, zz), new Vector3(r * 2f, h * 0.5f, r * 2f), dark, false);
                if (i % 3 == 0) WK.CrystalCluster(decor, new Vector3(x - side * r * 0.9f, baseY + h * 0.6f, zz), RandGlow(), 2.2f, rnd, i % 6 == 0);
            }
            WK.Box("Ceiling", decor, new Vector3(0f, 75f, 75f), new Vector3(500f, 2f, 500f), dark, false);
            for (int i = 0; i < 70; i++)
            {
                float x = -200f + (float)rnd.NextDouble() * 400f, zz = -80f + (float)rnd.NextDouble() * 400f, h = 10f;
                WK.MeshObj("Stalactite", decor, MeshUtil.Cone(7, 2f + rnd.Next(3), 10f + rnd.Next(4) * 7f), dark, new Vector3(x, 74f, zz), Quaternion.Euler(180f, 0f, 0f), Vector3.one);
            }
            for (int i = 0; i < 22; i++)
            {
                float x = -25f + (float)rnd.NextDouble() * 50f, zz = -5f + (float)rnd.NextDouble() * 165f, y = (float)rnd.NextDouble() * 18f - 8f;
                if (Mathf.Abs(x) < 8f && y > -3f) continue;
                WK.CrystalCluster(decor, new Vector3(x, y - 6f, zz), RandGlow(), 1.4f, rnd, i % 4 == 0);
            }
            FX.Dust(decor, new Vector3(0f, 8f, 75f), new Color(0.7f, 0.8f, 1f, 0.5f), 45f, 18f);
            WK.Batch(decor);

            return new LevelInfo { spawn = new Vector3(0f, 0.25f, -3f), yaw = 0f, required = 8, theme = 2, title = "Crystal Cavern", fallY = -45f };
        }
    }
}
