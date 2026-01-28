using System.Reflection;
using HarmonyLib;

namespace SubnauticaNight
{
    /// <summary>
    /// Harmony patches for the game's StoryGoalManager to detect when goals are completed.
    /// </summary>
    [HarmonyPatch]
    internal static class StoryGoalManagerPatches
    {
        /// <summary>
        /// Dynamically resolves StoryGoalManager.OnGoalComplete(string key) without needing
        /// a compile-time reference to the game's type or namespace.
        /// </summary>
        [HarmonyTargetMethod]
        private static MethodBase? TargetMethod()
        {
            var type = AccessTools.TypeByName("StoryGoalManager");
            if (type == null)
            {
                Plugin.Logger.LogError("StoryGoalManager type not found; goal logging will be disabled.");
                return null!;
            }

            var method = AccessTools.Method(type, "OnGoalComplete", new[] { typeof(string) });
            if (method == null)
            {
                Plugin.Logger.LogError("StoryGoalManager.OnGoalComplete(string) not found; goal logging will be disabled.");
            }

            return method!;
        }

        /// <summary>
        /// Postfix that runs after a goal is processed; logs successfully completed goals.
        /// </summary>
        /// <param name="key">Goal key passed to the game method.</param>
        /// <param name="__result">Result returned by the original method.</param>
        [HarmonyPostfix]
        private static void OnGoalComplete_Postfix(string key, bool __result)
        {
            // Only log when the underlying system reports success.
            if (!__result)
            {
                return;
            }

            GoalLogger.LogGoalComplete(key);
        }
    }
}

