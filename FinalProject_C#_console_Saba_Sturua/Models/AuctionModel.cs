using FinalProject_C__console_Saba_Sturua.MethodsWhichHelpMe;
using FinalProject_C__console_Saba_Sturua.Services;

namespace FinalProject_C__console_Saba_Sturua.Models
{
    internal class AuctionModel
    {

        private User _DirectorOfAuction;
        private DateOnly _the_start_of_auction;
        private DateOnly _the_end_of_auction;
        private User _who_Owns_Thing_At_Time;
        private User _who_got_At_Last;
        private decimal _minimum_price;
        private decimal _minimum_how_much_one_bids;
        private Book _book;

        public Guid AuctionWholeId { get; set; }
        public string AuctionShortId { get; set; }
        public User DirectorOfAuction 
        {
            get {  return _DirectorOfAuction; }
            set
            {
                _DirectorOfAuction = value ?? throw new ArgumentNullException(nameof(value));
            }
        }
        public DateOnly the_start_of_auction
        {
            get => _the_start_of_auction;
            set
            {
                if (value < DateOnly.FromDateTime(DateTime.Today))
                    throw new ArgumentOutOfRangeException(nameof(value), "Start date cannot be in the past.");

                // Optional: ensure end date is still valid
                if (_the_end_of_auction != default && value > _the_end_of_auction)
                    throw new ArgumentOutOfRangeException(nameof(value), "Start date cannot be after end date.");

                _the_start_of_auction = value;
            }
        }

        public DateOnly the_end_of_auction
        {
            get => _the_end_of_auction;
            set
            {
                if (value < _the_start_of_auction)
                    throw new ArgumentOutOfRangeException(nameof(value), "End date cannot be before start date.");

                _the_end_of_auction = value;
            }
        }

        public User who_Owns_Thing_At_Time {
            get { return _who_Owns_Thing_At_Time; }
            set
            {
                _who_Owns_Thing_At_Time=value;
            }
        }
        public User? who_got_At_Last { get; set; } = null;
        public decimal minimum_price {
            get { return _minimum_price; }
            set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }
                _minimum_price=value;
            }
        }
        public decimal minimum_how_much_one_bids {
            get { return _minimum_how_much_one_bids; } 
            set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }
                _minimum_how_much_one_bids=value;
            }
        }
        public decimal the_Price_At_The_End { get; set; }
        public Book book { get; set; }

        public AuctionModel() { }

        public AuctionModel(
            User ownerofauction,
            DateOnly deadline,
            DateOnly start_time,
            decimal minprice,
            decimal minbid,
            decimal priceattheend,
            string auctionshortId,
            Book book)
        {
            this.DirectorOfAuction = ownerofauction;
            this.minimum_price = minprice;
            this.the_end_of_auction = deadline;
            this.the_start_of_auction = start_time;
            this.minimum_how_much_one_bids = minbid;
            this.book = book;
            this.the_Price_At_The_End = priceattheend;
            this.AuctionShortId = auctionshortId;
        }

        public override string ToString()
        {
            return $"Auction {AuctionShortId}:\n" +
                   $"- Book: {book.Name} by {book.Author}\n" +
                   $"- Director: {DirectorOfAuction.username}\n" +
                   $"- Start: {the_start_of_auction:dd MMM yyyy}\n" +
                   $"- End: {the_end_of_auction:dd MMM yyyy}\n" +
                   $"- Minimum Price: {minimum_price:C}\n" +
                   $"- Minimum Bid Increment: {minimum_how_much_one_bids:C}\n" +
                   $"- Current Price: {the_Price_At_The_End:C}\n" +
                   $"- Current Owner: {(who_Owns_Thing_At_Time != null ? who_Owns_Thing_At_Time.username : "None")}\n" +
                   $"- Last Winner: {(who_got_At_Last != null ? who_got_At_Last.username : "None")}";
        }


    }
}
