using FinalProject_C__console_Saba_Sturua.Enums;
using FinalProject_C__console_Saba_Sturua.MethodsWhichHelpMe;
using FinalProject_C__console_Saba_Sturua.Models.Cards;
using FinalProject_C__console_Saba_Sturua.Models.LonasInTheBnk;
using FinalProject_C__console_Saba_Sturua.Services.DataSavings;
using FinalProject_C__console_Saba_Sturua.Services.Operations;
using System.Data.SqlTypes;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.Json;

namespace FinalProject_C__console_Saba_Sturua.Services
{
    internal class BankManager
    {
        private readonly Random random = new Random();
        private readonly AuthManager _authManager;

        private User? user => _authManager.CurrentLoggedInUser;

        public BankManager(AuthManager authManager)
        {
            _authManager = authManager;
        }



        public EveryOperationResult<User> Withdraw(decimal amount)
        {
            if (user == null)
            {
                return EveryOperationResult<User>.BadCall("Operation failed because user is not logged in.");
            }

            if (amount <= 0)
            {
                return EveryOperationResult<User>.BadCall("You wrote negative number");
            }

            if (amount > user.balance)
            {
                return EveryOperationResult<User>.BadCall("Your written money is greater than balance");
            }

            user.balance = user.balance - amount;

            DataStorage.SaveDataOfUsers(_authManager.users);
            return EveryOperationResult<User>.GoodCall(user,$"Operation was succesful \n Balance:{user.balance}");
        }

        public EveryOperationResult<User> Deposit(decimal amount)
        {
            if (user == null)
            {
                return EveryOperationResult<User>.BadCall("User is not logged in");
            }

            if (amount <= 0)
            {
                return EveryOperationResult<User>.BadCall("The entered amount is negative");
            }

            user.balance = user.balance + amount;
            DataStorage.SaveDataOfUsers(_authManager.users);
            return EveryOperationResult<User>.GoodCall(user,$"Deposit successful. New balance: {user.balance}");
        }

        public EveryOperationResult<User> CheckBalance()
        {
            if (user == null)
            {
                return EveryOperationResult<User>.BadCall("User is not logged in");
            }
            else
            {
                return EveryOperationResult<User>.GoodCall(user,$"Your balance is {user.balance}");
            }
        }

        public EveryOperationResult<Loans> CreateNewLoan(string currency,int month,int loanmoney)
        {
            var InterestPay = Math.Ceiling(0.14 * loanmoney);

            if (!Enum.TryParse<Currencies>(currency, true, out _))
                return EveryOperationResult<Loans>.BadCall("Currency must be GEL, USD or EUR");

            Loans newLoan = new Loans()
            {
                IsPaidOff = false,
                ownerId = user.UserID,
                Currency = currency,
                HowMuchMoneyIsleft = loanmoney,
                ForHowMuchTimePersonTookLoan = month,
                ForHowMuchPersonTookLoan = loanmoney,
                HowMuchYouMustPayMonthly = (int)Math.Ceiling((loanmoney + InterestPay) / month),
                Deadline = DateOnly.FromDateTime(DateTime.Today.AddMonths(month)),
                _id = Guid.NewGuid(),
                ShortCodeForUser = Guid.NewGuid().ToString("N")[..6].ToUpper(),
            };
            try
            {
                user.AllLoans.Add(newLoan);
                DataStorage.SaveDataOfUsers(_authManager.users);
                return EveryOperationResult<Loans>.GoodCall(
                newLoan,
                $"new loan has been added \n its code is {newLoan.ShortCodeForUser}");
            }
            catch(Exception ex)
            {
                return EveryOperationResult<Loans>.BadCall(ex.Message);
            }
        }

        public EveryOperationResult<Loans> PayForLoan(int money, string codeforloan,string codoforcard)
        {

            if (user == null)
            {
                return EveryOperationResult< Loans>.BadCall("User is not logged in");
            }

            Loans? loan = user.AllLoans.FirstOrDefault(a => a.ShortCodeForUser == codeforloan);

            if (loan == null)
            {
                return EveryOperationResult<Loans>.BadCall("No loan has been found");
            }

            if (money <= 0)
            {
                return EveryOperationResult<Loans>.BadCall("payment amount must be positive");
            }

            CardsForBank? card = user.CardInUsage.FirstOrDefault(a => a.ShortCodeForUser==codoforcard);

            if(card == null)
            {
                return EveryOperationResult<Loans>.BadCall("The code of card is inccorect or does not exist");
            }

            if (card.Balance < money)
            {
                return EveryOperationResult<Loans>.BadCall("user dont have enough on card");
            }

            card.Balance -= money;

            if (money >= loan.HowMuchMoneyIsleft)
            {
                loan.HowMuchMoneyIsleft = 0;
                loan.IsPaidOff = true;
                decimal overpaid = card.Balance - money;
                card.Balance += overpaid;
                DataStorage.SaveDataOfUsers(_authManager.users);
                return EveryOperationResult<Loans>.GoodCall(loan,"Everything went smoothly, you overpaid by little");
            }

            loan.HowMuchMoneyIsleft -= money;
            loan.HowMuchYouMustPayMonthly = (int)Math.Ceiling(loan.HowMuchMoneyIsleft / 12);
            DataStorage.SaveDataOfUsers(_authManager.users);

            return EveryOperationResult<Loans>.GoodCall(loan, "Everything went smoothly");
        }


        public EveryOperationResult<Loans> CheckLoan(string id)
        {
 
            Loans loan = user.AllLoans.FirstOrDefault(a => a.ShortCodeForUser == id);

            if(user == null)
            {
                return EveryOperationResult<Loans>.BadCall("user is not logged in");
            }

            if(loan == null)
            {
                return EveryOperationResult<Loans>.BadCall("we did not find any loan");
            }

            return EveryOperationResult<Loans>.GoodCall(loan, $"You must pay a total of :{loan.HowMuchMoneyIsleft}\n" +
             $"Your loan is : {loan.IsPaidOff}");

        }


        public EveryOperationResult<CardsForBank> CreateNewCard(decimal balance, decimal creditlimit, string currency)
        {
            if (user == null)
                return EveryOperationResult<CardsForBank>.BadCall("User is not logged in");

            if (!Enum.TryParse<Currencies>(currency, true, out _))
                return EveryOperationResult<CardsForBank>.BadCall("Currency must be GEL, USD or EUR");

            CardsForBank newcard = new CardsForBank(
                Guid.NewGuid(),
                Guid.NewGuid().ToString("N")[..6].ToUpper(),
                user.UserID,
                balance,
                creditlimit,
                currency.ToUpper()
            );

            try
            {
                user.CardInUsage.Add(newcard);
                DataStorage.SaveDataOfUsers(_authManager.users);

                return EveryOperationResult<CardsForBank>.GoodCall(newcard,
                    $"Card created successfully. Code: {newcard.ShortCodeForUser}");
            }
            catch (Exception ex)
            {
                return EveryOperationResult<CardsForBank>.BadCall(ex.Message);
            }
        }



        public EveryOperationResult<CardsForBank> CheckCard(string usercode)
        {
            if (user == null)
            {
                return EveryOperationResult<CardsForBank>.BadCall("User is not logged in");
            }


            CardsForBank? card = user.CardInUsage.FirstOrDefault(a => a.ShortCodeForUser==usercode);

            if(card == null)
            {
                return EveryOperationResult<CardsForBank>.BadCall("card doenot exist");
            }

            return EveryOperationResult<CardsForBank>.GoodCall(card,
                $"Currency:{card.Currency} \n" +
                $" Balance of card is :{card.Balance} \n" +
                $" Credit limit is {card.CreditLimit}");

        }
        public EveryOperationResult<CardsForBank> TransactionBetweenCards(string FromWhichCardId,string ToWhatCardId,decimal HowMuch)
        {
            CardsForBank? FromWhichCard = user.CardInUsage.FirstOrDefault(a => a.ShortCodeForUser == FromWhichCardId);
            CardsForBank? ToWhatCard = user.CardInUsage.FirstOrDefault(a => a.ShortCodeForUser == ToWhatCardId);

            if(FromWhichCard == null)
            {
                return EveryOperationResult<CardsForBank>.BadCall("you gave wrong info or card doneot exist");
            }
            if (ToWhatCard == null)
            {
                return EveryOperationResult<CardsForBank>.BadCall("you gave wrong info or card doneot exist");
            }

            if (FromWhichCard.Balance < HowMuch)
            {
                return EveryOperationResult<CardsForBank>.BadCall("money is more than balance");

            }

            if (HowMuch <= 0)
            {
                return EveryOperationResult<CardsForBank>.BadCall("amount must be positive!");
            }

            decimal amount = HowMuch;

            if (FromWhichCard.Currency != ToWhatCard.Currency)
            {
                amount = HelpingMethods.ConversionRate(HowMuch, FromWhichCard.Currency, ToWhatCard.Currency);
            }

            FromWhichCard.Balance -= HowMuch;
            ToWhatCard.Balance += amount;

            DataStorage.SaveDataOfUsers(_authManager.users);

            return EveryOperationResult<CardsForBank>.GoodCall(FromWhichCard,"amount on both cards have been changed");

        }


        public EveryOperationResult<CardsForBank> DeleteCard(string id,string secondid)
        {
            CardsForBank? card = user.CardInUsage.FirstOrDefault(a => a.ShortCodeForUser == id);
            CardsForBank? SecondCard = user.CardInUsage.FirstOrDefault(a => a.ShortCodeForUser== secondid);

            if (id == secondid)
            {
                return EveryOperationResult<CardsForBank>.BadCall("You wrote in same ids for both card");
            }

            if (card==null)
            {
                return EveryOperationResult<CardsForBank>.BadCall("The Card you want to delete, can not be found");
            }
            if (SecondCard == null)
            {
                return EveryOperationResult<CardsForBank>.BadCall("The Card to which balance must be added can not be found");
            }


            TransactionBetweenCards(id,secondid,card.Balance);
            user.CardInUsage.Remove(card);
            DataStorage.SaveDataOfUsers(_authManager.users);
            return EveryOperationResult<CardsForBank>.GoodCall(SecondCard,"card has been deleted and its money was added to another card");
        }
    }
}


