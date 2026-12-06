using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Editor-time level generator: picks the right level builder.</summary>
    public static class LevelFactory
    {
        public static LevelInfo BuildWorld(int index, Transform world)
        {
            if (index == 0) return Level1.Build(world);
            if (index == 1) return Level2.Build(world);
            return Level3.Build(world);
        }
    }
}
