using System.Text.Json;

namespace FinalProject_C__console_Saba_Sturua.Services.DataSavings
{
    internal static class DataStorage
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        /// <summary>
        /// get bin\Debug.net8.0
        /// </summary>
        private static readonly string workingDirectory = Environment.CurrentDirectory;

        /// <summary>
        /// now level up to where the program cs is
        /// </summary>
        private static readonly string projectPath = Directory.GetParent(workingDirectory)?.Parent?.Parent?.FullName ?? string.Empty;

        /// <summary>
        /// now create a path to data folder
        /// </summary>
        private static readonly string dataDir = Path.Combine(projectPath, "Data");

        /// <summary>
        /// create path to user.json
        /// </summary>
        private static readonly string textpath = Path.Combine(dataDir, "user.json");

        /// <summary>
        /// it saves data when i change it
        /// </summary>
        /// <param name="users">we give it new users whenever we chabge it</param>
        public static void SaveDataOfUsers(List<User> users)
        {
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            } 


            string json = JsonSerializer.Serialize(users, options);
            File.WriteAllText(textpath, json);
        }

        /// <summary>
        /// loads all of users
        /// </summary>
        /// <returns>all users</returns>
        public static List<User> LoadAllUsers()
        {
            if (!File.Exists(textpath))
            {
                return new List<User>();
            }

            string json = File.ReadAllText(textpath);
            
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
    }
}
