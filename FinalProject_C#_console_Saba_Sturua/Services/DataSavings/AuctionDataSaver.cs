using FinalProject_C__console_Saba_Sturua.Models;
using FinalProject_C__console_Saba_Sturua.Services.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FinalProject_C__console_Saba_Sturua.Services.DataSavings
{
    internal static class AuctionDataSaver
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented=true };
        private static readonly string workingdirector = Environment.CurrentDirectory;
        private static readonly string projectpath = Directory.GetParent(workingdirector)?.Parent?.Parent?.FullName ?? string.Empty;
        private static readonly string dataDir = Path.Combine(projectpath, "Data");
        private static readonly string finalpath = Path.Combine(dataDir, "Auction.json");


        /// <summary>
        /// get all auctions
        /// </summary>
        /// <returns>it returns all current auctions</returns>
        public static List<AuctionModel> GetAllAuctions()
        {
            if (!File.Exists(finalpath))
            {
                return new List<AuctionModel>();
            }

            string json = File.ReadAllText(finalpath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<AuctionModel>();

            return JsonSerializer.Deserialize<List<AuctionModel>>(json) ?? new List<AuctionModel>();
        }

        /// <summary>
        /// it saves the data of auctions
        /// </summary>
        /// <param name="auct">we give it all current auctions</param>

        public static void SaveTheDataOfAuction(List<AuctionModel> auct)
        {
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            string json = JsonSerializer.Serialize(auct, options);
            File.WriteAllText(finalpath, json);
        }
    }
}
