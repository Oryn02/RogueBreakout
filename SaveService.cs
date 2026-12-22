using System.Text.Json;

namespace RogueBreakout
{
    /// <summary>
    /// Saves and loads the player's data as a JSON file.
    /// </summary>
    public static class SaveService
    {
        // AppDataDirectory works on both Windows and Android
        private static readonly string FilePath =
            Path.Combine(FileSystem.AppDataDirectory, "save.json");

        /// <summary>
        /// Writes the data to the save file, replacing the old one.
        /// </summary>
        /// <param name="data">The data to save.</param>
        public static void Save(SaveData data)
        {
            string json = JsonSerializer.Serialize(data);
            File.WriteAllText(FilePath, json);
        }

        /// <summary>
        /// Reads the save file.
        /// </summary>
        /// <returns>The saved data, or default values if the file is missing or broken.</returns>
        public static SaveData Load()
        {
            // First time playing, so there's no file yet
            if (!File.Exists(FilePath))
                return new SaveData();

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();
            }
            catch (Exception)
            {
                // Broken save file: start fresh instead of crashing
                return new SaveData();
            }
        }
    }
}
