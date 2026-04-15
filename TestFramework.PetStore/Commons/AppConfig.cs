using System.Text.Json;
using TestFramework.PetStore.Commons.ConfigResolver;

namespace TestFramework.PetStore.Commons
{
    public class AppConfig
    {
        public required RootConfig Config { get; set; }

        public static AppConfig Load(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Config file not found: {filePath}");

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<AppConfig>(json)
                ?? throw new InvalidOperationException($"Failed to deserialize AppConfig from {filePath}");
        }
    }
}