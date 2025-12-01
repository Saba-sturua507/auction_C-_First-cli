

using FinalProject_C__console_Saba_Sturua.Enums;
using FinalProject_C__console_Saba_Sturua.Services;
using System.Buffers;

namespace FinalProject_C__console_Saba_Sturua.Models.LonasInTheBnk
{
    internal class Loans
    {
        private string _currency;
        private int _ForHowMuchPersonTookLoan;
        private int _ForHowMuchTimePersonTookLoan;

        public long ownerId { get; set; }
        public bool IsPaidOff { get; set; }
        public int ForHowMuchPersonTookLoan
        { get
        { return _ForHowMuchPersonTookLoan; }
        set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }
                value = _ForHowMuchPersonTookLoan;
            } 
        }
        public int ForHowMuchTimePersonTookLoan
        {
            get
            { return _ForHowMuchTimePersonTookLoan; }
            set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }
                value = _ForHowMuchTimePersonTookLoan;
            }
        }
        public DateOnly Deadline { get; set; }
        public decimal HowMuchMoneyIsleft { get; set; }
        public string Currency
        {
            get { return _currency; }
            set
            {
                _currency = value;
            }
        }

        public int HowMuchYouMustPayMonthly { get; set; }
        public string Status => IsPaidOff ? "Closed" : "Active";
        public Guid _id { get; set; }
        public string ShortCodeForUser { get; set; }

        public Loans() { }

        public Loans(
            string currency,
            int forHowMuchPersonTookLoan,
            int forHowMuchTimePersonTookLoan,
            long ownerid,
            bool isPaidOff,
            DateOnly deadline,
            decimal howMuchMoneyIsleft,
            int howMuchYouMustPayMonthly,
            Guid id,
            string shortCodeForUser)
        {
            Currency = currency;
            ForHowMuchPersonTookLoan = forHowMuchPersonTookLoan;
            ForHowMuchTimePersonTookLoan = forHowMuchTimePersonTookLoan;
            this.ownerId = ownerid;
            IsPaidOff = isPaidOff;
            Deadline = deadline;
            HowMuchMoneyIsleft = howMuchMoneyIsleft;
            HowMuchYouMustPayMonthly = howMuchYouMustPayMonthly;
            _id = id;
            ShortCodeForUser = shortCodeForUser;
        }

    }
}
