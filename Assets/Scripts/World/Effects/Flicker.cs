using UnityEngine;

namespace MysteryIsland
{
    public class Flicker : MonoBehaviour
    {
        Light l; float baseI, seed;
        void Start() { l = GetComponent<Light>(); if (l != null) baseI = l.intensity; seed = Random.value * 100f; }
        void Update() { if (l != null) l.intensity = baseI * (0.8f + 0.4f * Mathf.PerlinNoise(Time.time * 6f, seed)); }
    }
}
