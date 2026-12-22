using System.Text.Json;

namespace RogueBreakout
{
    public static class SaveService
    {
        private static readonly string FilePath =
            Path.Combine(FileSystem.AppDataDirectory, "save.json");

        public static void Save(SaveData data)
        {
            string json = JsonSerializer.Serialize(data);
            File.WriteAllText(FilePath, json);
        }

        public static SaveData Load()
        {
            if (!File.Exists(FilePath))
                return new SaveData();

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();
            }
            catch (Exception)
            {
                return new SaveData();
            }
        }
    }
}
