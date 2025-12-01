using FinalProject_C__console_Saba_Sturua.MethodsWhichHelpMe;
using FinalProject_C__console_Saba_Sturua.Models;
using FinalProject_C__console_Saba_Sturua.Services.DataSavings;
using FinalProject_C__console_Saba_Sturua.Services.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_C__console_Saba_Sturua.Services.AllBookService
{
    internal class AuctionServices
    {
        private readonly string PlayingMessage = "Yes";
        private readonly AuthManager? _authmanager;
        private readonly List<AuctionModel> auctions=new List<AuctionModel>();
        private readonly AuctionModel? on_Which_Auction_Is_User_Active;
        private User?
            AdminUser => _authmanager?.CurrentLoggedInUser?.role == "Admin"
            ? _authmanager.CurrentLoggedInUser : null;
        private readonly AuctionModel? CurrentAuction;

        public AuctionServices(AuthManager? authmanager)
        {
            _authmanager = authmanager;
            auctions = AuctionDataSaver.GetAllAuctions();

            for(int i = auctions.Count-1; i >=0 ; i--)
            {
                if (auctions[i].the_end_of_auction < HelpingMethods.today)
                {

                    if (auctions[i].book!=null && auctions[i].who_Owns_Thing_At_Time!=null)
                    {                        
                        auctions[i].who_Owns_Thing_At_Time.booksFromAuction.Add(auctions[i].book);
                        auctions[i].who_Owns_Thing_At_Time.AllBooks.Add(auctions[i].book);
                    }
                    auctions.Remove(auctions[i]);
                }
            }
            AuctionDataSaver.SaveTheDataOfAuction(auctions);
            DataStorage.SaveDataOfUsers(_authmanager.users);
        }




        public EveryOperationResult<List<AuctionModel>>  ShowAllAuctions()
        {
            if (AdminUser == null)
            {
                return EveryOperationResult<List<AuctionModel>>.BadCall("User is not admin or not logged in");
            }

            return EveryOperationResult<List<AuctionModel>>.GoodCall(auctions,"here are you auctions");
        }

        public EveryOperationResult<AuctionModel> CreateAuction(decimal minbid,decimal minprice,string deadline,string start_time,string book_title,string book_author)
        {
            if (AdminUser==null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("User is not admin or not logged in");
            }

            Book? book = AdminUser.AllBooks.FirstOrDefault(x => x.Name==book_title && x.Author==book_author);

            if (book==null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("We did not find a book");
            }

            Guid guid = Guid.NewGuid();
            string auctionShortID = Guid.NewGuid().ToString("N")[..6].ToUpper();

            DateOnly deadlineintime=HelpingMethods.DateIntoDataOnly(deadline);
            DateOnly start_time_In_dataonly = HelpingMethods.DateIntoDataOnly(start_time);


            if (deadlineintime <= start_time_In_dataonly)
            {
                return EveryOperationResult<AuctionModel>.BadCall("start date in more than deadlime");
            }


            AuctionModel auction = new AuctionModel(AdminUser, deadlineintime, start_time_In_dataonly, minprice, minbid, minprice, auctionShortID, book);
            auctions.Add(auction);
            AuctionDataSaver.SaveTheDataOfAuction(auctions);

            return EveryOperationResult<AuctionModel>.GoodCall(auction,"auction has been done succesfully");
        }

        public EveryOperationResult<List<AuctionModel>> FilterAuctions(
            decimal? minamountbid,
            decimal? minamountmoney,
            decimal? maxamountbid,
            decimal? maxamountmoney)
        {
            if (AdminUser == null)
            {
                return EveryOperationResult<List<AuctionModel>>.BadCall("User is not logged in");
            }

            IEnumerable<AuctionModel> allauctions = auctions;

            if (minamountbid != null)
            {
                allauctions = allauctions.Where(a=> a.minimum_how_much_one_bids>=minamountbid);
            }

            if (maxamountbid != null)
            {
                allauctions = allauctions.Where(a => a.minimum_how_much_one_bids <= maxamountbid);
            }

            if(minamountmoney != null)
            {
                allauctions = allauctions.Where(a => a.minimum_price>=minamountmoney);
            }

            if(maxamountmoney != null)
            {
                allauctions = allauctions.Where(a=> a.minimum_price<=maxamountmoney);
            }

            List<AuctionModel> finallist = allauctions.ToList();

            return EveryOperationResult<List<AuctionModel>>.GoodCall(finallist,"Here are all auctions");

        }

        public EveryOperationResult<AuctionModel> GetSpecificAuction(string shortcodeForAuction)
        {
            if (AdminUser == null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("User is not logged in");
            }

            AuctionModel? auction = auctions.FirstOrDefault(a => a.AuctionShortId==shortcodeForAuction);

            if(auction == null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("We did not find Your auction");
            }


            return EveryOperationResult<AuctionModel>.GoodCall(auction,"now you can bid at auction");
        }



        public EveryOperationResult<AuctionModel> WhatAuctionAndDoesHePlay(string message,string ShortCodeForAuction)
        {

            AuctionModel? auction = auctions.FirstOrDefault(a => a.AuctionShortId == ShortCodeForAuction);
            if (auction == null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("We did not find auction");
            }

            if (!PlayingMessage.Equals(message, StringComparison.OrdinalIgnoreCase))
            {
                return EveryOperationResult<AuctionModel>.BadCall("Why did you quit? you must gamble to win money");
            }

            return EveryOperationResult<AuctionModel>.GoodCall(auction,"Good luck");
        }



        public EveryOperationResult<AuctionModel> GoAuctioning(decimal amount,string auctionShortCode)
        {
            if (AdminUser == null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("User is not logged in");
            }

            if (AdminUser.balance <= amount)
            {
                return EveryOperationResult<AuctionModel>.BadCall("you have  insufficiant amount of money");
            }

            AuctionModel? auction = auctions.FirstOrDefault(a => a.AuctionShortId==auctionShortCode);

            if (auction == null)
            {
                return EveryOperationResult<AuctionModel>.BadCall("Can not find any auction");
            }

            if(amount < auction.minimum_how_much_one_bids)
            {
                return EveryOperationResult<AuctionModel>.BadCall("you must bid more");
            }

            

            auction.the_Price_At_The_End += amount;
            AdminUser.balance -= amount;
            auction.who_Owns_Thing_At_Time = AdminUser;

            AuctionDataSaver.SaveTheDataOfAuction(auctions);
            DataStorage.SaveDataOfUsers(_authmanager.users);


            return EveryOperationResult<AuctionModel>.GoodCall(auction,"You did auctioning!");
        }
        

    }
}


