using UnityEngine;

namespace MysteryIsland
{
    public static class TerrainKit
    {
        public static float DistToPath(Vector2 p, Vector2[] pts)
        {
            float best = 1e9f;
            for (int i = 0; i < pts.Length - 1; i++)
            {
                Vector2 a = pts[i], b = pts[i + 1], ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
                best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
            }
            return best;
        }

        public static TerrainLayer Layer(Texture2D tex, float tile, float smooth = 0.1f)
        {
            TerrainLayer l = new TerrainLayer();
            l.diffuseTexture = AssetPersist.Texture(tex);
            l.tileSize = new Vector2(tile, tile);
            l.smoothness = smooth;
            return AssetPersist.Layer(l);
        }

        /// <summary>heights(x,z) in metres, weights(x,z,height,slopeDeg) returns one weight per layer.</summary>
        public static Terrain Create(Transform parent, float sizeX, float sizeZ, float maxHeight, int res,
            System.Func<float, float, float> heights, TerrainLayer[] layers,
            System.Func<float, float, float, float, float[]> weights)
        {
            TerrainData td = new TerrainData();
            td.heightmapResolution = res;
            td.size = new Vector3(sizeX, maxHeight, sizeZ);
            float[,] hts = new float[res, res];
            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                    hts[z, x] = Mathf.Clamp01(heights(x * sizeX / (res - 1), z * sizeZ / (res - 1)) / maxHeight);
            td.SetHeights(0, 0, hts);
            td.terrainLayers = layers;
            int ar = 256;
            td.alphamapResolution = ar;
            float[,,] a = new float[ar, ar, layers.Length];
            for (int z = 0; z < ar; z++)
                for (int x = 0; x < ar; x++)
                {
                    float u = x / (ar - 1f), v = z / (ar - 1f);
                    float wx = u * sizeX, wz = v * sizeZ;
                    float slope = td.GetSteepness(u, v);
                    float[] w = weights(wx, wz, heights(wx, wz), slope);
                    float sum = 0.0001f;
                    for (int k = 0; k < w.Length; k++) sum += w[k];
                    for (int k = 0; k < layers.Length; k++) a[z, x, k] = k < w.Length ? w[k] / sum : 0f;
                }
            td.SetAlphamaps(0, 0, a);
            AssetPersist.TerrainData(td);
            GameObject go = Terrain.CreateTerrainGameObject(td);
            go.name = "Terrain";
            go.transform.SetParent(parent, false);
            go.transform.position = Vector3.zero;
            Terrain t = go.GetComponent<Terrain>();
            t.drawInstanced = true;
            return t;
        }

        public static void Grass(Terrain t, float sizeX, float sizeZ, System.Func<float, float, float, float, float> density, int seed)
        {
            TerrainData td = t.terrainData;
            int dr = 256;
            td.SetDetailResolution(dr, 16);
            DetailPrototype dp = new DetailPrototype();
            dp.prototypeTexture = AssetPersist.Texture(ProcTex.Blade());
            dp.usePrototypeMesh = false;
            dp.renderMode = DetailRenderMode.GrassBillboard;
            dp.minWidth = 0.9f; dp.maxWidth = 1.6f; dp.minHeight = 0.7f; dp.maxHeight = 1.3f;
            dp.noiseSpread = 0.4f;
            dp.healthyColor = new Color(0.6f, 0.85f, 0.35f);
            dp.dryColor = new Color(0.8f, 0.82f, 0.4f);
            td.detailPrototypes = new DetailPrototype[] { dp };
            int[,] layer = new int[dr, dr];
            System.Random r = new System.Random(seed);
            for (int z = 0; z < dr; z++)
                for (int x = 0; x < dr; x++)
                {
                    float wx = x / (dr - 1f) * sizeX, wz = z / (dr - 1f) * sizeZ;
                    float slope = td.GetSteepness(x / (dr - 1f), z / (dr - 1f));
                    float p = density(wx, wz, t.SampleHeight(new Vector3(wx, 0, wz)), slope);
                    layer[z, x] = ((float)r.NextDouble() < p) ? 1 + r.Next(4) : 0;
                }
            td.SetDetailLayer(0, 0, 0, layer);
            t.detailObjectDistance = 90f;
            t.detailObjectDensity = 1f;
            UnityEditor.EditorUtility.SetDirty(td);
        }
    }
}
