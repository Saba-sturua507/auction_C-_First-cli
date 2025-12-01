using System;
using System.Linq;

namespace FinalProject_C__console_Saba_Sturua.Services
{
    internal class ProfileManager
    {
        private readonly AuthManager authManager;

        public ProfileManager(AuthManager authManager)
        {
            this.authManager = authManager;
        }

        public void WriteDownInfo()
        {
            var currentUser = authManager.CurrentLoggedInUser;
            if (currentUser == null)
            {
                Console.WriteLine("No user is logged in.");
                return;
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("           🌟 USER PROFILE 🌟           ");
            Console.WriteLine("========================================");
            Console.ResetColor();

            // Basic info
            Console.WriteLine($"Name: {currentUser.username}");
            Console.WriteLine($"Gmail: {currentUser.gmail}");
            Console.WriteLine($"Age: {currentUser.age}");
            Console.WriteLine($"Game ID: {currentUser.UserID}");
            Console.WriteLine($"Role: {currentUser.role}");
            Console.WriteLine($"Total Balance: {currentUser.balance:C}");

            // Borrowed books
            if (currentUser.BorrowedBooks != null && currentUser.BorrowedBooks.Count > 0)
            {
                Console.WriteLine("\nBorrowed Books:");
                foreach (var book in currentUser.BorrowedBooks)
                {
                    Console.WriteLine($"   • {book.Name} by {book.Author} ({book.WhenItWasPublished:yyyy})");
                }
            }
            else
            {
                Console.WriteLine("\nNo borrowed books.");
            }

            // Books from auctions
            if (currentUser.booksFromAuction != null && currentUser.booksFromAuction.Count > 0)
            {
                Console.WriteLine("\nBooks Won in Auctions:");
                foreach (var book in currentUser.booksFromAuction)
                {
                    Console.WriteLine($"   • {book.Name} by {book.Author} ({book.WhenItWasPublished:yyyy})");
                }
            }

            // Bank cards
            if (currentUser.CardInUsage != null && currentUser.CardInUsage.Count > 0)
            {
                Console.WriteLine("\nBank Cards:");
                foreach (var card in currentUser.CardInUsage)
                {
                    Console.WriteLine($"   • {card.ShortCodeForUser} | Balance: {card.Balance:C} {card.Currency} | Credit: {card.CreditLimit:C}");
                }
            }

            // Loans
            if (currentUser.AllLoans != null && currentUser.AllLoans.Count > 0)
            {
                Console.WriteLine("\nLoans:");
                foreach (var loan in currentUser.AllLoans)
                {
                    Console.WriteLine($"   • Loan: {loan.HowMuchYouMustPayMonthly:C}/{loan.Currency} per month | Total: {loan.ForHowMuchPersonTookLoan:C} | Status: {loan.Status}");
                }
            }

            // All books owned
            if (currentUser.AllBooks != null && currentUser.AllBooks.Count > 0)
            {
                Console.WriteLine("\nAll Owned Books:");
                foreach (var book in currentUser.AllBooks)
                {
                    Console.WriteLine($"   • {book.Name} by {book.Author} ({book.WhenItWasPublished:yyyy}) | Genre: {book.Genre} | Pages: {book.pages}");
                }
            }

            Console.WriteLine("========================================");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Thank you for being part of our system!");
            Console.ResetColor();
        }
    }
}
