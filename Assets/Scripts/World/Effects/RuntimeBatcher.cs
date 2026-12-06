using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Combines the static scenery under this object into few draw calls when the game starts.</summary>
    public class RuntimeBatcher : MonoBehaviour
    {
        void Start()
        {
            if (transform.childCount > 1) StaticBatchingUtility.Combine(gameObject);
        }
    }
}
