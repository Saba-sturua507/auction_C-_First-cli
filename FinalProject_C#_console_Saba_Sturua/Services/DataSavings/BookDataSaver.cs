using FinalProject_C__console_Saba_Sturua.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FinalProject_C__console_Saba_Sturua.Services.DataSavings
{
    internal class BookDataSaver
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
        private static readonly string textpath = Path.Combine(dataDir, "Book.json");

        /// <summary>
        /// it saves data when i change it
        /// </summary>
        /// <param name="Books">we give it new Books whenever we change it</param>
        public static void SaveDataOfBooks(List<Book> Books)
        {
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }


            string json = JsonSerializer.Serialize(Books, options);
            File.WriteAllText(textpath, json);
        }

        /// <summary>
        /// loads all of Books
        /// </summary>
        /// <returns>all Books</returns>
        public static List<Book> LoadAllBooks()
        {
            if (!File.Exists(textpath))
            {
                return new List<Book>();
            }

            string json = File.ReadAllText(textpath);

            return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
        }
    }
}
