using System.Text.Json;

namespace LibraryCheckIn.IO
{
    public class AppConfiguration
    {
        public string OutputDirectory { get; set; } = "./out";
        public string DefaultInputDirectory { get; set; } = "./SampleData";
        public bool IncludeTimestampInFilename { get; set; } = true;
        public int MaxPenaltyScore { get; set; } = 100;
        public int MinPenaltyScore { get; set; } = 0;

        /// <summary>
        /// Loads configuration from a JSON file
        /// If file doesn't exist, returns default configuration
        /// </summary>
        public static AppConfiguration LoadConfiguration(string configPath = "./config.json")
        {
            if (!File.Exists(configPath))
            {
                Console.WriteLine($"Configuration file not found at {configPath}, using defaults.");
                return new AppConfiguration();
            }

            try
            {
                string jsonContent = File.ReadAllText(configPath);
                var config = JsonSerializer.Deserialize<AppConfiguration>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return config ?? new AppConfiguration();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading configuration: {ex.Message}. Using defaults.");
                return new AppConfiguration();
            }
        }

        /// <summary>
        /// Saves the current configuration to a JSON file
        /// </summary>
        public void SaveConfiguration(string configPath = "./config.json")
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string jsonContent = JsonSerializer.Serialize(this, options);
                File.WriteAllText(configPath, jsonContent);
                
                Console.WriteLine($"Configuration saved to {configPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving configuration: {ex.Message}");
            }
        }
    }
}
