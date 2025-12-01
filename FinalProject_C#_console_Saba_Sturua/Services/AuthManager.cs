using FinalProject_C__console_Saba_Sturua.Models;
using FinalProject_C__console_Saba_Sturua.Models.Cards;
using FinalProject_C__console_Saba_Sturua.Models.LonasInTheBnk;
using FinalProject_C__console_Saba_Sturua.Services.DataSavings;
using FinalProject_C__console_Saba_Sturua.Services.Operations;
using System.IO;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;


namespace FinalProject_C__console_Saba_Sturua.Services
{
    internal class AuthManager 
    {
        public User CurrentLoggedInUser { get; set; } = null;
 
        public List<User> users = new List<User> ();
        private Random random = new Random ();

        public AuthManager()
        {
            users = DataStorage.LoadAllUsers();
        }

        public EveryOperationResult<User> Register(string Username, string Gmail, string Password, uint Age, string adminspass)
        {
            if (users.Any(u => u.gmail == Gmail))
            {
                return EveryOperationResult<User>.BadCall("Gmail is already registered");
            }

           
            long userID;
            do
            {
                userID = random.NextInt64(1000000000, 9999999999); 
            } while (users.Any(u => u.UserID == userID));

            User newUser;
            try
            {
                newUser = new User(Username, Gmail, Password, Age, userID, adminspass);
            }
            catch (Exception ex)
            {
                return EveryOperationResult<User>.BadCall(ex.Message);
            }

            users.Add(newUser);
            newUser.balance = random.Next(200000, 300000);
            DataStorage.SaveDataOfUsers(users);

            return EveryOperationResult<User>.GoodCall(newUser, "Registered successfully");
        }


        public EveryOperationResult<User> LogInUser(string gmail, string password)
        {
            gmail = gmail.Trim();
            password = password.Trim();

            var user = users.FirstOrDefault(a => a.gmail.Equals(gmail, StringComparison.OrdinalIgnoreCase)
                                                 && a.password == password);
            if (user != null)
            {
                CurrentLoggedInUser = user;
                user.role = "User";
                return EveryOperationResult<User>.GoodCall(user, "You logged in succesfully!");
            }
            else
            {
                return EveryOperationResult<User>.BadCall(
                    "You were not able to log in. \n" +
                    "either register first OR check your gmal and password"
                );
            }
        }

        public EveryOperationResult<User> LogInForAdmin(string gmail,string adminpass)
        {
            gmail = gmail.Trim();
            adminpass = adminpass.Trim();

            var adminUser = users.FirstOrDefault(a => a.gmail.Equals(gmail, StringComparison.OrdinalIgnoreCase)
                                                 && a.passwordForAdmin == adminpass);
            if (adminUser != null)
            {
                CurrentLoggedInUser = adminUser;
                adminUser.role = "Admin";
                return EveryOperationResult<User>.GoodCall(adminUser,"You became admin");
            }
            else
            {
                return EveryOperationResult<User>.BadCall(
                "You were not able to log in as an admin. \n" +
                "either register first OR check your gmal and admin password"
                );
            }
        }


        public EveryOperationResult<User> ForgotPass(string username, string Gmail,string newpassword)
        {
            User? user = users.FirstOrDefault(x => x.gmail==Gmail && x.username==username); 

            if(user == null)
            {
                return EveryOperationResult<User>.BadCall("incorrect Gmail or username ");
            }

            user.password = newpassword;
            DataStorage.SaveDataOfUsers(users);
            return EveryOperationResult<User>.GoodCall(user,$"Your new password is {user.password}");
        }

        public void LogOff()
        {
            if (CurrentLoggedInUser != null)
            {
                Console.WriteLine("you logged off");
                CurrentLoggedInUser = null;
            }
            else
            {
                Console.WriteLine("no user is logged in");
            }
        }




    }
}
