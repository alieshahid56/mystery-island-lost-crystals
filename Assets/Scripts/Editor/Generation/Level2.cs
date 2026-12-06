using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Level 2: Ancient Temple - courtyard, fire-pit platforming, keys, locked doors, pressure plates, spikes and rotating blades.</summary>
    public static class Level2
    {
        const float SX = 160f, SZ = 180f, G = 5f;
        static float Sm(float a, float b, float v) { float t = Mathf.Clamp01((v - a) / (b - a)); return t * t * (3f - 2f * t); }
        static float Inset(float x, float z, float x0, float x1, float z0, float z1) { return Mathf.Min(Mathf.Min(x - x0, x1 - x), Mathf.Min(z - z0, z1 - z)); }

        static float Height(float x, float z)
        {
            float h = G + (Mathf.PerlinNoise(x * 0.03f + 3f, z * 0.03f + 9f) - 0.5f) * 4f + (Mathf.PerlinNoise(x * 0.1f, z * 0.1f) - 0.5f) * 0.8f;
            float ins = Inset(x, z, 38f, 122f, -10f, 190f);
            h = Mathf.Lerp(h, G, Sm(-10f, 0f, ins));
            float pit = Inset(x, z, 104f, 134f, 22f, 52f);
            if (pit > 0f) h = Mathf.Lerp(h, 0.4f, Sm(0f, 4f, pit));
            float e = Mathf.Min(Mathf.Min(x, z), Mathf.Min(SX - x, SZ - z));
            h = Mathf.Lerp(h, 26f, 1f - Sm(0f, 7f, e));
            return h;
        }

        public static LevelInfo Build(Transform root)
        {
            System.Random rnd = new System.Random(77);
            WK.Sun(root, new Color(1f, 0.72f, 0.45f), 1.25f, new Vector3(28f, -40f, 0f));
            WK.ProceduralSky(new Color(0.85f, 0.6f, 0.45f), new Color(0.5f, 0.38f, 0.28f), 1.15f, 1.6f, 0.06f);
            WK.Fog(new Color(0.88f, 0.62f, 0.42f), 0.0035f);
            QualitySettings.shadowDistance = 100f;

            Texture2D sand = ProcTex.Noise("l2_sand", 256, new Color(0.7f, 0.55f, 0.32f), new Color(0.9f, 0.76f, 0.5f), 7, 21);
            Texture2D rockT = ProcTex.Noise("l2_rock", 256, new Color(0.4f, 0.3f, 0.24f), new Color(0.65f, 0.52f, 0.42f), 5, 22);
            Texture2D brick = ProcTex.Bricks("l2_brick", 256, new Color(0.78f, 0.66f, 0.46f), new Color(0.35f, 0.28f, 0.2f), 4, 8, true, 5);
            Texture2D floorT = ProcTex.Bricks("l2_floor", 256, new Color(0.7f, 0.6f, 0.45f), new Color(0.3f, 0.25f, 0.18f), 4, 4, false, 9);
            Texture2D lavaT = ProcTex.Noise("l2_lava", 128, new Color(0.55f, 0.08f, 0.02f), new Color(1f, 0.6f, 0.1f), 5, 31, 0.02f);

            TerrainLayer[] layers = { TerrainKit.Layer(sand, 8f), TerrainKit.Layer(rockT, 10f) };
            Terrain terrain = TerrainKit.Create(root, SX, SZ, 40f, 257, Height, layers, (x, z, h, slope) =>
            {
                float e = Mathf.Min(Mathf.Min(x, z), Mathf.Min(SX - x, SZ - z));
                return new float[] { 1f, Sm(25f, 40f, slope) * 3f + (1f - Sm(2f, 10f, e)) * 2f + (h < 2.5f ? 2f : 0f) };
            });
            WK.BorderWalls(root, SX, SZ);

            Transform st = new GameObject("Structure").transform; st.SetParent(root, false);
            Transform play = new GameObject("Gameplay").transform; play.SetParent(root, false);
            float wallH = 9f, cy = G + wallH / 2f;
            Color tint = new Color(1f, 0.95f, 0.88f);

            // floors
            WK.Stone("CourtyardFloor", st, new Vector3(80f, G - 0.03f, 33.5f), new Vector3(48f, 0.3f, 43f), floorT, tint);
            WK.Stone("TempleFloor", st, new Vector3(80f, G - 0.03f, 105.5f), new Vector3(48f, 0.3f, 99f), floorT, tint);

            // outer wall with red door
            WK.Stone("OuterWallL", st, new Vector3(38.75f, cy, 55f), new Vector3(77.5f, wallH, 2f), brick, tint);
            WK.Stone("OuterWallR", st, new Vector3(121.25f, cy, 55f), new Vector3(77.5f, wallH, 2f), brick, tint);
            WK.Stone("Lintel1", st, new Vector3(80f, G + 7.5f, 55f), new Vector3(5f, 3f, 2f), brick, tint);
            MakeDoor(st, new Vector3(80f, G + 3f, 55f), new Vector3(5f, 6f, 1.6f), "red", new Color(0.85f, 0.2f, 0.2f), brick);

            // hall side walls and end wall
            WK.Stone("HallWallW", st, new Vector3(55f, cy, 106f), new Vector3(2f, wallH, 102f), brick, tint);
            WK.Stone("HallWallE", st, new Vector3(105f, cy, 106f), new Vector3(2f, wallH, 102f), brick, tint);
            WK.Stone("EndWall", st, new Vector3(80f, cy, 156f), new Vector3(52f, wallH, 2f), brick, tint);

            // inner gate wall (z=100)
            WK.Stone("GateWallL", st, new Vector3(66f, cy, 100f), new Vector3(20f, wallH, 2f), brick, tint);
            WK.Stone("GateWallR", st, new Vector3(94f, cy, 100f), new Vector3(20f, wallH, 2f), brick, tint);
            WK.Stone("Lintel2", st, new Vector3(80f, G + 7.5f, 100f), new Vector3(8f, 3f, 2f), brick, tint);
            GameObject gateObj = WK.Stone("PuzzleGate", st, new Vector3(80f, G + 3f, 100f), new Vector3(8f, 6f, 1.6f), brick, new Color(0.7f, 0.85f, 1f));
            PuzzleGate gate = gateObj.AddComponent<PuzzleGate>();
            gate.required = 2;
            WK.Box("GateRune", gateObj.transform, gateObj.transform.position + new Vector3(0, 0, -0.85f), new Vector3(3f, 3f, 0.05f), Mats.Emissive(new Color(0.3f, 0.8f, 1f), 1.4f), false);

            // corridor sides (z 101..135)
            WK.Stone("CorrSideW", st, new Vector3(62f, cy, 118f), new Vector3(12f, wallH, 34f), brick, tint);
            WK.Stone("CorrSideE", st, new Vector3(98f, cy, 118f), new Vector3(12f, wallH, 34f), brick, tint);

            // gold door wall (z=135)
            WK.Stone("GoldWallL", st, new Vector3(66.75f, cy, 135f), new Vector3(21.5f, wallH, 2f), brick, tint);
            WK.Stone("GoldWallR", st, new Vector3(93.25f, cy, 135f), new Vector3(21.5f, wallH, 2f), brick, tint);
            WK.Stone("Lintel3", st, new Vector3(80f, G + 7.5f, 135f), new Vector3(5f, 3f, 2f), brick, tint);
            MakeDoor(st, new Vector3(80f, G + 3f, 135f), new Vector3(5f, 6f, 1.6f), "gold", new Color(1f, 0.8f, 0.2f), brick);

            // ---------- fire pit with platforms ----------
            Material lava = Mats.TransparentInstance(new Color(1f, 0.6f, 0.2f, 1f), lavaT, 0.4f);
            lava.mainTextureScale = new Vector2(6f, 6f);
            Mats.SetEmission(lava, new Color(1f, 0.4f, 0.08f) * 1.4f);
            GameObject lavaPlane = WK.Box("Lava", st, new Vector3(119f, 1.2f, 37f), new Vector3(30f, 0.1f, 30f), lava, false);
            lavaPlane.AddComponent<Scroller>().speed = new Vector2(0.03f, 0.02f);
            WK.KillZone(play, new Vector3(119f, 1.8f, 37f), new Vector3(30f, 3.6f, 30f), Hazard.Kind.Respawn, new Color(1f, 0.5f, 0.1f));
            WK.PointLight(st, new Vector3(119f, 3f, 37f), new Color(1f, 0.4f, 0.1f), 22f, 2.2f);
            FX.Emitter(st, new Vector3(119f, 2f, 37f), new Color(1f, 0.55f, 0.15f, 0.9f), 0.2f, 2.8f, 1.6f, 26f, 13f, -0.12f, 150);
            Material platMat = Mats.Tiled(new Color(0.95f, 0.88f, 0.75f), floorT, 1f, 1f, 0.1f);
            Vector2[] pp = { new Vector2(108f, 25f), new Vector2(113.5f, 28f), new Vector2(119f, 31.5f), new Vector2(124f, 36f), new Vector2(119.5f, 40.5f), new Vector2(124f, 45.5f) };
            for (int i = 0; i < pp.Length; i++)
                WK.Box("Platform" + i, st, new Vector3(pp[i].x, G - 0.3f, pp[i].y), new Vector3(3.5f, 0.8f, 3.5f), platMat);
            WK.Box("KeyIsland", st, new Vector3(129.5f, G - 0.3f, 48f), new Vector3(5.5f, 0.8f, 5.5f), platMat);
            WK.Box("KeyPedestal", st, new Vector3(129.5f, G + 0.4f, 48f), new Vector3(1.1f, 0.8f, 1.1f), platMat);
            KeyItem.Create(play, new Vector3(129.5f, G + 1.9f, 48f), "red", new Color(1f, 0.25f, 0.25f));
            Color cy2 = new Color(0.3f, 0.9f, 1f);
            Crystal.Create(play, new Vector3(119.5f, G + 1.5f, 40.5f), cy2);

            // ---------- courtyard dressing ----------
            for (int i = 0; i < 5; i++)
            {
                WK.Pillar(st, new Vector3(62f, G + 0.1f, 18f + i * 8f), 7f, 0.7f, brick, i == 1 || i == 3);
                WK.Pillar(st, new Vector3(98f, G + 0.1f, 18f + i * 8f), 7f, 0.7f, brick, i == 2);
            }
            Crystal.Create(play, new Vector3(70f, G + 1.4f, 30f), cy2);
            Crystal.Create(play, new Vector3(90f, G + 1.4f, 44f), cy2);
            WK.Torch(st, new Vector3(76f, G + 0.1f, 52.5f));
            WK.Torch(st, new Vector3(84f, G + 0.1f, 52.5f));
            WK.Sign(st, new Vector3(88f, G + 0.1f, 14f), 180f, "Ancient Temple\nThe RED KEY lies across\nthe fire pit. Hop the\nstone platforms!");
            WK.Sign(st, new Vector3(72f, G + 0.1f, 52f), 180f, "A red door guards\nthe temple.");

            // ---------- hall ----------
            for (int i = 0; i < 3; i++)
            {
                WK.Pillar(st, new Vector3(66f, G + 0.1f, 64f + i * 12f), 8f, 0.6f, brick, false);
                WK.Pillar(st, new Vector3(94f, G + 0.1f, 64f + i * 12f), 8f, 0.6f, brick, false);
            }
            for (int i = 0; i < 4; i++)
            {
                WK.Torch(st, new Vector3(57.5f, G + 0.1f, 60f + i * 12f));
                WK.Torch(st, new Vector3(102.5f, G + 0.1f, 60f + i * 12f));
            }
            MakeBar(play, new Vector3(80f, G + 0.45f, 66f), 36f, 40f);
            MakeBar(play, new Vector3(80f, G + 0.45f, 88f), 36f, -52f);
            MakePlate(play, new Vector3(60.5f, G + 0.12f, 72f), gate);
            MakePlate(play, new Vector3(99.5f, G + 0.12f, 72f), gate);
            Crystal.Create(play, new Vector3(60.5f, G + 1.4f, 84f), cy2);
            Crystal.Create(play, new Vector3(99.5f, G + 1.4f, 84f), cy2);
            WK.Sign(st, new Vector3(76f, G + 0.1f, 58f), 0f, "Spinning blades!\nJump over them.\nTwo plates open\nthe inner gate.");
            Checkpoint.Create(play, new Vector3(80f, G + 0.12f, 59f), 0f, "1");

            // ---------- spike corridor ----------
            float[] rows = { 106f, 112f, 118f, 124f };
            for (int r = 0; r < rows.Length; r++)
                for (int t = 0; t < 6; t++)
                    SpikeTrap.Create(play, new Vector3(70f + t * 4f, G + 0.12f, rows[r]), new Vector2(4f, 2.4f), r * 0.85f);
            for (int i = 0; i < 4; i++)
            {
                WK.Torch(st, new Vector3(68.8f, G + 0.1f, 104f + i * 9f));
                WK.Torch(st, new Vector3(91.2f, G + 0.1f, 104f + i * 9f));
            }
            Crystal.Create(play, new Vector3(80f, G + 1.4f, 115f), cy2);
            WK.Box("GoldPedestal", st, new Vector3(80f, G + 0.5f, 130f), new Vector3(1.4f, 0.9f, 1.4f), platMat);
            KeyItem.Create(play, new Vector3(80f, G + 2f, 130f), "gold", new Color(1f, 0.85f, 0.2f));
            WK.Sign(st, new Vector3(74f, G + 0.1f, 102.5f), 0f, "Spikes! Wait for the\norange glow to fade,\nthen dash across.");
            Checkpoint.Create(play, new Vector3(80f, G + 0.12f, 103f), 0f, "2");

            // ---------- portal room ----------
            for (int i = 0; i < 3; i++) { WK.Torch(st, new Vector3(58f, G + 0.1f, 140f + i * 5f)); WK.Torch(st, new Vector3(102f, G + 0.1f, 140f + i * 5f)); }
            WK.Disc("PortalPlinth", st, new Vector3(80f, G + 0.15f, 147f), 4.5f, 0.5f, platMat);
            Portal.Create(st, new Vector3(80f, G + 0.4f, 147f), 0f, 6);
            Checkpoint.Create(play, new Vector3(80f, G + 0.12f, 138.5f), 0f, "3");

            // ---------- NPC ----------
            HumanoidStyle nova = new HumanoidStyle();
            nova.shirt = new Color(0.1f, 0.5f, 0.55f); nova.pants = new Color(0.1f, 0.5f, 0.55f); nova.robe = true; nova.hat = 4; nova.glowEyes = true;
            nova.hair = new Color(0.1f, 0.08f, 0.15f); nova.accent = new Color(1f, 0.82f, 0.25f); nova.skin = new Color(0.82f, 0.6f, 0.45f);
            nova.staffGem = new Color(1f, 0.6f, 0.2f); nova.scale = 1.1f;
            NPC.Create(play, new Vector3(84f, G + 0.15f, 20f), 180f, "Guardian Nova", nova, new DialogueStage[]
            {
                new DialogueStage { requireFlag = "door:gold", lines = new string[] { "The last door is open. Take the crystals and step through the portal!" } },
                new DialogueStage { requireFlag = "gate", lines = new string[] { "The inner gate is open! Beyond it, spikes guard the Golden Key.", "Watch the orange glow: it warns you before the spikes rise." } },
                new DialogueStage { requireFlag = "door:red", lines = new string[] { "You opened the temple! In the hall, two plates open the inner gate.", "Beware the spinning blades. Jump over them!" } },
                new DialogueStage { requireFlag = "key:red", lines = new string[] { "You have the Red Key! Return to the temple wall and the door will open for you." } },
                new DialogueStage { lines = new string[]
                {
                    "Greetings, traveler. I am Nova, guardian of the Ancient Temple.",
                    "A Crystal Shard sleeps deep inside. Six crystals must be gathered to wake the portal.",
                    "First, find the Red Key on the island in the fire pit. Hop across the stone platforms and don't fall in!",
                    "Then open the Red Door in the great wall. Good luck!"
                } }
            });

            // ---------- objectives ----------
            ObjectiveTracker ot = new GameObject("Objectives").AddComponent<ObjectiveTracker>();
            ot.finalText = "Enter the portal!";
            ot.Add("Find the Red Key on the island in the fire pit.", "key:red", -1);
            ot.Add("Open the Red Door in the temple wall.", "door:red", -1);
            ot.Add("Step on both pressure plates ({plates}/2) to open the inner gate.", "gate", -1);
            ot.Add("Cross the spike corridor and take the Golden Key.", "key:gold", -1);
            ot.Add("Unlock the Golden Door.", "door:gold", -1);
            ot.Add("Collect the remaining crystals ({c}/{r}).", "", -2);

            // ---------- scenery outside ----------
            Transform nature = new GameObject("Nature").transform; nature.SetParent(root, false);
            Material rockMat = Mats.Tiled(new Color(0.85f, 0.75f, 0.65f), rockT, 1f, 1f, 0.1f);
            int palms = 0;
            for (int i = 0; i < 500 && palms < 26; i++)
            {
                float x = 8f + (float)rnd.NextDouble() * (SX - 16f), z = 10f + (float)rnd.NextDouble() * 48f;
                if (x > 36f && x < 124f) continue;
                WK.Palm(nature, new Vector3(x, terrain.SampleHeight(new Vector3(x, 0, z)) - 0.1f, z), 0.9f + (float)rnd.NextDouble() * 0.5f, rnd);
                palms++;
            }
            int rocks = 0;
            for (int i = 0; i < 600 && rocks < 45; i++)
            {
                float x = 8f + (float)rnd.NextDouble() * (SX - 16f), z = 8f + (float)rnd.NextDouble() * (SZ - 16f);
                if (x > 34f && x < 126f && z < 160f) continue;
                WK.Rock(nature, new Vector3(x, terrain.SampleHeight(new Vector3(x, 0, z)) - 0.1f, z), 0.8f + (float)rnd.NextDouble() * 2f, rnd, rockMat);
                rocks++;
            }
            FX.Dust(nature, new Vector3(80f, G + 3f, 40f), new Color(1f, 0.85f, 0.6f, 0.4f), 40f, 10f);
            WK.Batch(nature);

            return new LevelInfo
            {
                spawn = new Vector3(80f, G + 0.25f, 16f), yaw = 0f, required = 6, theme = 1, title = "Ancient Temple", fallY = -30f
            };
        }

        static void MakeDoor(Transform parent, Vector3 pos, Vector3 size, string key, Color glow, Texture2D brick)
        {
            GameObject d = WK.Stone("Door_" + key, parent, pos, size, brick, new Color(0.65f, 0.5f, 0.4f));
            d.AddComponent<LockedDoor>().keyId = key;
            WK.Prim(PrimitiveType.Sphere, "Lock", d.transform, pos + new Vector3(0, 0, -0.85f), new Vector3(0.9f, 0.9f, 0.2f), Mats.Emissive(glow, 2f), false);
            WK.PointLight(d.transform, pos + new Vector3(0, 0, -2f), glow, 8f, 1.2f);
        }

        static void MakePlate(Transform parent, Vector3 pos, PuzzleGate gate)
        {
            GameObject root = new GameObject("PressurePlate");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            WK.Box("Base", root.transform, pos + Vector3.up * 0.02f, new Vector3(3.2f, 0.12f, 3.2f), Mats.Lit(new Color(0.3f, 0.26f, 0.22f), 0.2f), false);
            GameObject top = WK.Box("Top", root.transform, pos + Vector3.up * 0.16f, new Vector3(2.6f, 0.14f, 2.6f), Mats.Emissive(new Color(1f, 0.55f, 0.15f), 1.2f), false);
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.center = new Vector3(0, 0.5f, 0); bc.size = new Vector3(2.8f, 1.2f, 2.8f);
            PressurePlate pl = root.AddComponent<PressurePlate>();
            pl.gate = gate; pl.plate = top.transform;
            WK.PointLight(root.transform, pos + Vector3.up * 1.5f, new Color(1f, 0.55f, 0.15f), 6f, 1f);
        }

        static void MakeBar(Transform parent, Vector3 pos, float length, float speed)
        {
            GameObject root = new GameObject("SpinningBlade");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.useGravity = false;
            Rotator r = root.AddComponent<Rotator>(); r.axis = Vector3.up; r.speed = speed;
            Material red = Mats.Lit(new Color(0.75f, 0.15f, 0.15f), 0.4f), white = Mats.Lit(new Color(0.9f, 0.9f, 0.9f), 0.4f);
            int segs = 9;
            for (int i = 0; i < segs; i++)
            {
                GameObject s = WK.Box("Seg", root.transform, pos + new Vector3(-length / 2f + (i + 0.5f) * length / segs, 0, 0), new Vector3(length / segs, 0.5f, 0.6f), (i % 2 == 0) ? red : white, false);
            }
            WK.Prim(PrimitiveType.Cylinder, "Hub", root.transform, pos, new Vector3(1.4f, 0.4f, 1.4f), Mats.Lit(new Color(0.25f, 0.25f, 0.3f), 0.7f, 0.7f), false);
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(length, 0.9f, 0.9f); bc.center = new Vector3(0, 0.1f, 0);
            Hazard h = root.AddComponent<Hazard>();
            h.kind = Hazard.Kind.Damage;
        }
    }
}
