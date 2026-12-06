using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Level 1: Green Valley - meadows, a river with stepping stones, a bridge, thorn patches and a hill with the portal.</summary>
    public static class Level1
    {
        const float W = 200f, WaterY = 2f;
        static readonly Vector2 Hill = new Vector2(145f, 160f);
        static Vector2[] pathPts;

        static float River1(float x) { return 75f + 6f * Mathf.Sin(x * 0.06f); }
        static float River2(float x) { return 125f + 8f * Mathf.Sin(x * 0.05f); }
        static float Sm(float a, float b, float v) { float t = Mathf.Clamp01((v - a) / (b - a)); return t * t * (3f - 2f * t); }

        static float Height(float x, float z)
        {
            float h = 4.5f + (Mathf.PerlinNoise(x * 0.025f + 11f, z * 0.025f + 5f) - 0.5f) * 3.2f + (Mathf.PerlinNoise(x * 0.09f, z * 0.09f) - 0.5f) * 0.8f;
            h = Mathf.Lerp(4.6f, h, Sm(8f, 22f, Vector2.Distance(new Vector2(x, z), new Vector2(25f, 25f))));
            float dh = Vector2.Distance(new Vector2(x, z), Hill);
            h += 14f * Mathf.Exp(-(dh * dh) / (2f * 15f * 15f));
            h = Mathf.Lerp(0.4f, h, Sm(5f, 9.5f, Mathf.Abs(z - River1(x))));
            h = Mathf.Lerp(0.4f, h, Sm(5f, 9.5f, Mathf.Abs(z - River2(x))));
            float bd = Vector2.Distance(new Vector2(x, z), new Vector2(100f, River2(100f) - 13f));
            h = Mathf.Lerp(4.3f, h, Sm(3f, 8f, bd));
            bd = Vector2.Distance(new Vector2(x, z), new Vector2(100f, River2(100f) + 13f));
            h = Mathf.Lerp(4.3f, h, Sm(3f, 8f, bd));
            float e = Mathf.Min(Mathf.Min(x, z), Mathf.Min(W - x, W - z));
            h = Mathf.Lerp(h, 32f, 1f - Sm(0f, 14f, e));
            return h;
        }

        public static LevelInfo Build(Transform root)
        {
            System.Random rnd = new System.Random(1234);
            pathPts = new Vector2[]
            {
                new Vector2(25, 25), new Vector2(40, 45), new Vector2(50, River1(50f) - 14f), new Vector2(50, River1(50f) + 14f),
                new Vector2(72, 100), new Vector2(100, River2(100f) - 14f), new Vector2(100, River2(100f) + 14f), new Vector2(125, 150), new Vector2(145, 160)
            };

            // ---------- lighting & sky ----------
            WK.Sun(root, new Color(1f, 0.96f, 0.86f), 1.15f, new Vector3(50f, -30f, 0f));
            WK.ProceduralSky(new Color(0.5f, 0.6f, 0.8f), new Color(0.4f, 0.45f, 0.35f), 1.25f, 1f, 0.045f);
            WK.Fog(new Color(0.75f, 0.85f, 0.95f), 0.0032f);
            QualitySettings.shadowDistance = 90f;

            // ---------- terrain ----------
            Texture2D grass = ProcTex.Noise("l1_grass", 256, new Color(0.17f, 0.4f, 0.12f), new Color(0.38f, 0.62f, 0.2f), 8, 3);
            Texture2D dirt = ProcTex.Noise("l1_dirt", 256, new Color(0.38f, 0.28f, 0.17f), new Color(0.56f, 0.44f, 0.28f), 6, 5);
            Texture2D rockT = ProcTex.Noise("l1_rock", 256, new Color(0.34f, 0.34f, 0.36f), new Color(0.6f, 0.6f, 0.62f), 5, 8);
            Texture2D sand = ProcTex.Noise("l1_sand", 256, new Color(0.65f, 0.58f, 0.4f), new Color(0.82f, 0.76f, 0.56f), 7, 12);
            TerrainLayer[] layers = { TerrainKit.Layer(grass, 7f), TerrainKit.Layer(dirt, 6f), TerrainKit.Layer(rockT, 10f), TerrainKit.Layer(sand, 6f) };
            Terrain terrain = TerrainKit.Create(root, W, W, 40f, 257, Height, layers, (x, z, h, slope) =>
            {
                float path = TerrainKit.DistToPath(new Vector2(x, z), pathPts);
                float wDirt = h > 2.4f ? (1f - Sm(1.6f, 3.2f, path)) : 0f;
                float wRock = Sm(28f, 40f, slope) + Sm(18f, 30f, h);
                float wSand = 1f - Sm(2.1f, 3.0f, h);
                return new float[] { 1f, wDirt * 1.6f, wRock * 2f, wSand * 2.5f };
            });
            TerrainKit.Grass(terrain, W, W, (x, z, h, slope) =>
            {
                if (h < 3f || slope > 32f || h > 17f) return 0f;
                float path = TerrainKit.DistToPath(new Vector2(x, z), pathPts);
                return path < 2.4f ? 0.05f : 0.75f;
            }, 7);

            // ---------- water ----------
            Material waterMat = Mats.TransparentInstance(new Color(0.35f, 0.6f, 0.85f, 0.72f), ProcTex.Water("l1_water", 128, new Color(0.1f, 0.35f, 0.6f, 0.8f), new Color(0.45f, 0.75f, 0.95f, 0.8f)), 0.95f);
            waterMat.mainTextureScale = new Vector2(30f, 30f);
            GameObject water = WK.Prim(PrimitiveType.Plane, "Water", root, new Vector3(W / 2f, WaterY, W / 2f), new Vector3(W / 10f, 1f, W / 10f), waterMat, false);
            water.AddComponent<Scroller>().speed = new Vector2(0.02f, 0.012f);
            WK.KillZone(root, new Vector3(W / 2f, WaterY - 1.4f, W / 2f), new Vector3(W, 3.1f, W), Hazard.Kind.Respawn, new Color(0.7f, 0.9f, 1f, 0.9f));
            WK.BorderWalls(root, W, W);

            // ---------- stepping stones ----------
            Transform props = new GameObject("Props").transform; props.SetParent(root, false);
            Material stoneMat = Mats.Tiled(new Color(0.75f, 0.75f, 0.78f), rockT, 1f, 1f, 0.15f);
            float zc1 = River1(50f);
            float[] offs = { -6.5f, -3.25f, 0f, 3.25f, 6.5f };
            for (int i = 0; i < offs.Length; i++)
            {
                float rad = 1.15f + (i % 2) * 0.1f;
                WK.Disc("StepStone" + i, props, new Vector3(50f + (i % 2 == 0 ? 0.3f : -0.3f), WaterY, zc1 + offs[i]), rad, 0.9f, stoneMat);
            }
            WK.Sign(props, new Vector3(46f, terrain.SampleHeight(new Vector3(46f, 0, zc1 - 12f)), zc1 - 12f), 0f, "Hop across the\nstepping stones!\nWater sends you\nback to a checkpoint.");

            // ---------- bridge ----------
            BuildBridge(props, River2(100f));

            // ---------- portal on the hill ----------
            float topY = terrain.SampleHeight(new Vector3(Hill.x, 0, Hill.y));
            WK.Disc("PortalPlinth", props, new Vector3(Hill.x, topY + 0.1f, Hill.y), 5.5f, 0.7f, stoneMat);
            Portal.Create(props, new Vector3(Hill.x, topY + 0.45f, Hill.y), 63f, 5);

            // ---------- gameplay objects ----------
            Transform play = new GameObject("Gameplay").transform; play.SetParent(root, false);
            System.Func<float, float, float> G = (x, z) => terrain.SampleHeight(new Vector3(x, 0, z));
            Color cy = new Color(0.3f, 0.9f, 1f);
            Crystal.Create(play, new Vector3(33f, G(33f, 44f) + 1.4f, 44f), cy);
            Crystal.Create(play, new Vector3(50.3f, WaterY + 1.9f, zc1), cy);
            Crystal.Create(play, new Vector3(78f, G(78f, 102f) + 1.4f, 102f), cy);
            Crystal.Create(play, new Vector3(108f, G(108f, River2(100f) + 18f) + 1.4f, River2(100f) + 18f), cy);
            Crystal.Create(play, new Vector3(128f, G(128f, 153f) + 1.4f, 153f), cy);

            Vector2[] thorn = { new Vector2(47.5f, 52.2f), new Vector2(42.7f, 55f), new Vector2(47.4f, 58f),
                                new Vector2(60.5f, 93f), new Vector2(64f, 99f), new Vector2(69f, 95f),
                                new Vector2(112f, 142.8f), new Vector2(117f, 141f) };
            float[] tr = { 1.6f, 1.6f, 1.3f, 1.5f, 1.5f, 1.4f, 1.5f, 1.4f };
            for (int i = 0; i < thorn.Length; i++) WK.Thorns(play, new Vector3(thorn[i].x, G(thorn[i].x, thorn[i].y), thorn[i].y), tr[i], rnd);
            WK.Sign(props, new Vector3(37f, G(37f, 47f), 47f), 20f, "Beware of thorns!\nThey hurt - go around\nor jump past them.");

            float cp1z = zc1 + 14f;
            Checkpoint.Create(play, new Vector3(50f, G(50f, cp1z), cp1z), 20f, "1");
            float cp2z = River2(100f) + 16f;
            Checkpoint.Create(play, new Vector3(100f, G(100f, cp2z), cp2z), 30f, "2");

            WK.Sign(props, new Vector3(29.5f, G(29.5f, 29f), 29f), 200f, "Green Valley\nSPACE = jump\nHold SHIFT to run");
            WK.Sign(props, new Vector3(131f, G(131f, 150f), 150f), 100f, "The portal waits\nat the summit!");

            HumanoidStyle finn = new HumanoidStyle();
            finn.shirt = new Color(0.25f, 0.5f, 0.3f); finn.pants = new Color(0.35f, 0.25f, 0.15f); finn.hair = Color.white;
            finn.beard = true; finn.robe = true; finn.hat = 3; finn.staffGem = new Color(0.3f, 0.9f, 1f); finn.accent = new Color(0.6f, 0.4f, 0.2f);
            NPC.Create(play, new Vector3(30f, G(30f, 33f), 33f), 210f, "Elder Finn", finn, new DialogueStage[]
            {
                new DialogueStage { minCrystals = -2, lines = new string[] { "You did it! The portal on the hill is awake.", "Climb to the summit and step through. The Temple awaits, brave explorer!" } },
                new DialogueStage { minCrystals = 1, lines = new string[] { "You carry {c} of {r} crystal shards. Keep going!", "Remember: checkpoints (the flags) refill your hearts." } },
                new DialogueStage { lines = new string[]
                {
                    "Welcome, young explorer! This is Green Valley, the first home of the Lost Crystals.",
                    "Five crystal shards are scattered across the valley. Gather them all and the portal on the hill will awaken.",
                    "Hold SHIFT to run and SPACE to jump. Watch out for thorns, and stay out of the water!",
                    "Follow the dirt path. Good luck, and may the crystals guide you!"
                } }
            });

            ObjectiveTracker ot = new GameObject("Objectives").AddComponent<ObjectiveTracker>();
            ot.finalText = "The portal is awake! Climb the hill and step through it.";
            ot.Add("Talk to Elder Finn, then collect the 5 crystals ({c}/{r}).", "", -2);

            // ---------- scenery ----------
            Transform nature = new GameObject("Nature").transform; nature.SetParent(root, false);
            Material rockMat = Mats.Tiled(new Color(0.8f, 0.8f, 0.82f), rockT, 1f, 1f, 0.1f);
            int trees = 0;
            for (int i = 0; i < 900 && trees < 190; i++)
            {
                float x = 16f + (float)rnd.NextDouble() * (W - 32f), z = 16f + (float)rnd.NextDouble() * (W - 32f);
                if (!Free(x, z, terrain, 4.5f, 11f, 12f)) continue;
                float h = G(x, z);
                WK.Tree(nature, new Vector3(x, h - 0.05f, z), 0.9f + (float)rnd.NextDouble() * 0.7f, h > 8.5f || rnd.Next(4) == 0, rnd);
                trees++;
            }
            int rocks = 0;
            for (int i = 0; i < 500 && rocks < 55; i++)
            {
                float x = 14f + (float)rnd.NextDouble() * (W - 28f), z = 14f + (float)rnd.NextDouble() * (W - 28f);
                if (!Free(x, z, terrain, 2.8f, 9.5f, 6f)) continue;
                WK.Rock(nature, new Vector3(x, G(x, z) - 0.1f, z), 0.6f + (float)rnd.NextDouble() * 1.4f, rnd, rockMat);
                rocks++;
            }
            Color[] fc = { Color.white, new Color(1f, 0.9f, 0.3f), new Color(1f, 0.5f, 0.7f), new Color(0.7f, 0.5f, 1f), new Color(1f, 0.55f, 0.2f) };
            int fl = 0;
            for (int i = 0; i < 800 && fl < 220; i++)
            {
                float x = 14f + (float)rnd.NextDouble() * (W - 28f), z = 14f + (float)rnd.NextDouble() * (W - 28f);
                if (!Free(x, z, terrain, 2.2f, 9.5f, 0f)) continue;
                float h = G(x, z);
                if (h > 11f) continue;
                WK.Flower(nature, new Vector3(x, h, z), fc[rnd.Next(fc.Length)]);
                fl++;
            }
            Transform anim = new GameObject("Animated").transform; anim.SetParent(root, false);
            for (int i = 0; i < 14; i++)
            {
                float x = 20f + (float)rnd.NextDouble() * 150f, z = 20f + (float)rnd.NextDouble() * 150f;
                Butterfly.Create(anim, new Vector3(x, G(x, z) + 1.2f, z), fc[rnd.Next(fc.Length)]);
            }
            WK.Clouds(anim, rnd, 9, 85f, 200f);
            WK.Batch(nature);

            return new LevelInfo
            {
                spawn = new Vector3(25f, G(25f, 25f) + 0.2f, 25f),
                yaw = 45f, required = 5, theme = 0, title = "Green Valley", fallY = -30f
            };
        }

        static bool Free(float x, float z, Terrain t, float pathClear, float riverClear, float hillClear)
        {
            float h = t.SampleHeight(new Vector3(x, 0, z));
            if (h < 3.3f) return false;
            if (TerrainKit.DistToPath(new Vector2(x, z), pathPts) < pathClear) return false;
            if (Mathf.Abs(z - River1(x)) < riverClear || Mathf.Abs(z - River2(x)) < riverClear) return false;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(25f, 25f)) < 9f) return false;
            if (Vector2.Distance(new Vector2(x, z), Hill) < hillClear) return false;
            return true;
        }

        static void BuildBridge(Transform parent, float zc)
        {
            Transform b = new GameObject("Bridge").transform; b.SetParent(parent, false);
            float x = 100f, deckTop = 4.1f, len = 26f;
            Material wood = Mats.Lit(new Color(0.5f, 0.34f, 0.2f), 0.1f);
            Material wood2 = Mats.Lit(new Color(0.42f, 0.28f, 0.16f), 0.1f);
            GameObject col = WK.Box("DeckCollider", b, new Vector3(x, deckTop - 0.2f, zc), new Vector3(3.8f, 0.4f, len), null, true);
            col.GetComponent<Renderer>().enabled = false;
            int planks = Mathf.RoundToInt(len / 0.95f);
            for (int i = 0; i < planks; i++)
            {
                float z = zc - len / 2f + 0.5f + i * (len - 1f) / (planks - 1);
                WK.Box("Plank", b, new Vector3(x + ((i * 37) % 5 - 2) * 0.01f, deckTop - 0.1f, z), new Vector3(3.6f, 0.18f, 0.88f), (i % 2 == 0) ? wood : wood2, false);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                WK.Box("RailTop", b, new Vector3(x + s * 1.8f, deckTop + 1.0f, zc), new Vector3(0.14f, 0.14f, len), wood2, true);
                WK.Box("RailMid", b, new Vector3(x + s * 1.8f, deckTop + 0.5f, zc), new Vector3(0.1f, 0.1f, len), wood2, false);
                for (int i = 0; i <= 8; i++)
                    WK.Box("Post", b, new Vector3(x + s * 1.8f, deckTop + 0.5f, zc - len / 2f + 0.5f + i * (len - 1f) / 8f), new Vector3(0.2f, 1.2f, 0.2f), wood, false);
            }
            for (int i = -1; i <= 1; i += 2)
                WK.Prim(PrimitiveType.Cylinder, "Support", b, new Vector3(x, 1.8f, zc + i * 6f), new Vector3(0.7f, 2.2f, 0.7f), wood, false);
        }
    }
}
