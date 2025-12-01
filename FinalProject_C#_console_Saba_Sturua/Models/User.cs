using FinalProject_C__console_Saba_Sturua.Models;
using FinalProject_C__console_Saba_Sturua.Models.Cards;
using FinalProject_C__console_Saba_Sturua.Models.LonasInTheBnk;
using System.Text.RegularExpressions;

namespace FinalProject_C__console_Saba_Sturua.Services
{
    internal class User
    {
        private decimal _balance;
        private long _UserID;
        private string _password;
        private string _username;
        private string _gmail;
        private uint _age;
        private string _passwordForAdmin;

        public string username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Correctly write the username.");
                _username = value;
            }
        }

        public string gmail
        {
            get => _gmail;
            set
            {
                string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-z]{2,}$";
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("You must write a Gmail!");

                if (!Regex.IsMatch(value, pattern, RegexOptions.IgnoreCase))
                {
                    Console.WriteLine("Write your Gmail correctly (example: example@gmail.com)");
                    return; 
                }

                _gmail = value;
            }
        }

        public string password
        {
            get => _password;
            set
            {
                string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,20}$";
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Write password!");

                if (!Regex.IsMatch(value, pattern))
                    throw new ArgumentException("Password must contain lowercase, uppercase, number and be 6–20 characters.");

                _password = value;
            }
        }

        public string passwordForAdmin
        {
            get => _passwordForAdmin;
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Admin password cannot be empty.");

                string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{12,128}$";

                if (!Regex.IsMatch(value, pattern))
                    throw new ArgumentException("Admin password must be 12–128 chars and include upper, lower, number.");

                _passwordForAdmin = value;
            }
        }

        public uint age
        {
            get => _age;
            set
            {
                if (value < 18)
                    throw new Exception("You must be at least 18.");

                _age = value;
            }
        }

        public long UserID
        {
            get => _UserID;
            set => _UserID = value;
        }

        public decimal balance
        {
            get => _balance;
            set => _balance = value;
        }

        public List<Book> BorrowedBooks { get; set; } = new();
        public List<Book> AllBooks { get; set; } = new();
        public List<CardsForBank> CardInUsage { get; set; } = new();
        public List<Loans> AllLoans { get; set; } = new();
        public List<Book> booksFromAuction { get; set; } = new();
        public string role { get; set; } = "User";

        public User(string Username, string Gmail, string Password, uint Age, long id, string adminpass)
        {


            username = Username;
            gmail = Gmail;
            password = Password;
            age = Age;
            UserID = id;
            passwordForAdmin = adminpass;
        }

        public User() { }

        public override string ToString()
        {
            return $"User ID-{UserID}\n" +
                   $"Balance-{balance}\n" +
                   $"Role-{role}\n";
        }
    }
}
