

using FinalProject_C__console_Saba_Sturua.Enums;
using FinalProject_C__console_Saba_Sturua.Services;

namespace FinalProject_C__console_Saba_Sturua.Models.Cards
{
    internal class CardsForBank
    {
        private string _currency;
        public decimal Balance { get; set; }
        public long ownerId { get; set; }
        public decimal CreditLimit { get; set; }
        public string Currency {
            get { return _currency; }
            set
            {
                _currency = value;
            }
        } 
        public Guid _IdGuid { get; set; }
        public string ShortCodeForUser { get; set; }


        public CardsForBank() { }
        public CardsForBank(Guid idGuid, string shortCodeForUser, long ownerid, decimal balance, decimal creditLimit, string currency)
        {
            _IdGuid = idGuid;
            ShortCodeForUser = shortCodeForUser ?? throw new ArgumentNullException(nameof(shortCodeForUser));
            this.ownerId = ownerid;
            Balance = balance;
            CreditLimit = creditLimit;
            Currency = currency; 
        }
    }
}
