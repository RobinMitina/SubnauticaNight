using System;
using System.IO;
using BepInEx;

namespace SubnauticaNight
{
    /// <summary>
    /// Helper class that logs information about completed story goals to a text file.
    /// </summary>
    internal static class GoalLogger
    {
        private const string FileName = "SubnauticaNight_CompletedGoals.txt";

        /// <summary>
        /// Full path to the log file in the BepInEx plugins directory.
        /// </summary>
        private static string FilePath =>
            Path.Combine(Paths.PluginPath, FileName);

        /// <summary>
        /// Append information about a completed goal to the log file.
        /// </summary>
        /// <param name="key">Story goal key.</param>
        /// <param name="extraInfo">Optional additional information (e.g. game day, player position).</param>
        public static void LogGoalComplete(string key, string? extraInfo = null)
        {
            try
            {
                var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // You can later extend this line to include more game-specific data.
                var line = $"{time}; key={key}";

                if (!string.IsNullOrEmpty(extraInfo))
                {
                    line += $"; {extraInfo}";
                }

                File.AppendAllText(FilePath, line + Environment.NewLine);
            }
            catch (Exception e)
            {
                // Make sure logging failures never break gameplay.
                Plugin.Logger.LogError($"Failed to write goal log: {e}");
            }
        }
    }
}

