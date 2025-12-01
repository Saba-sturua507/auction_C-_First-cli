using FinalProject_C__console_Saba_Sturua.Services;
using FinalProject_C__console_Saba_Sturua.Services.AllBookService;

namespace FinalProject_C__console_Saba_Sturua.RunManager
{
    internal class MenuManager
    {
        private readonly AuthManager authManager;
        private readonly ProfileManager profileManager;
        private readonly BankManager bankManager;
        private readonly AuctionServices auctionServices;
        private readonly BookManagmentService bookManagmentService;
        private readonly LibraryService libraryService;


        public MenuManager(AuthManager authManager, ProfileManager profileManager, BankManager bankManager, BookManagmentService bookManagmentService, LibraryService libraryService,AuctionServices auctionServices)
        {
            this.authManager = authManager;
            this.profileManager = profileManager;
            this.bankManager = bankManager;
            this.bookManagmentService = bookManagmentService;
            this.libraryService = libraryService;
            this.auctionServices = auctionServices;
        }

        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== MAIN MENU ===");
                Console.WriteLine("1. Authorization");
                Console.WriteLine("2. What you want to do");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Authorization();
                        break;
                    case "2":
                        SomethingToDo();
                        break;
                    case "3":
                        exit = true;
                        break;
                    default:
                        InvalidChoice();
                        break;
                }
            }
        }

        private void Authorization()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== AUTHORIZATION ===");
                Console.WriteLine("1. Log In");
                Console.WriteLine("2. Log Off");
                Console.WriteLine("3. Register");
                Console.WriteLine("4. Admin log in");
                Console.WriteLine("5. Forgot password");
                Console.WriteLine("6. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        LogInFlow();
                        break;
                    case "2":
                        authManager.LogOff();
                        Pause();
                        break;
                    case "3":
                        RegisterFlow();
                        break;
                    case "4":
                        AdminFlow();
                        break;
                    case "5":
                        ForgotPassFlow();
                        break;
                    case "6":
                        back = true;
                        break;
                    default:
                        InvalidChoice();
                        break;
                }
            }
        }

        private void LogInFlow()
        {
            Console.Write("Your Gmail: ");
            string gmail = Console.ReadLine() ?? "";

            Console.Write("Your Password: ");
            string password = Console.ReadLine() ?? "";

            var answer=authManager.LogInUser(gmail, password);
            if (answer.IsSuccess)
            {
                Console.WriteLine($"{answer.Message}");
                Console.WriteLine(authManager.CurrentLoggedInUser.ToString());
            }
            else
            {
                Console.WriteLine(answer.Message);
            }

                Pause();
        }

        private void AdminFlow()
        {

            if(authManager.CurrentLoggedInUser == null)
            {
                Console.WriteLine("Firstly you must log in");
                Pause();
            }
            Console.Write("Your Gmail: ");
            string gmail = Console.ReadLine() ?? "";

            Console.Write("Your Admin Password: ");
            string password = Console.ReadLine() ?? "";

            var answer=authManager.LogInForAdmin(gmail, password);
            Console.WriteLine($"{answer.Message}");
            Pause();
        }

        private void RegisterFlow()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Gmail: ");
            string gmail = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            Console.Write("Age: ");
            uint age = uint.TryParse(Console.ReadLine(), out var a) ? a : 0;

            Console.Write("Admin Password: ");
            string adminpass = Console.ReadLine() ?? "";


                var result = authManager.Register(username, gmail, password, age, adminpass);
                if (!result.IsSuccess)
                    Console.WriteLine($"Registration failed: {result.Message}");
                else
                    Console.WriteLine($"Registered successfully! Welcome, {result.Data.username}");
            Pause();

        }

        private void ForgotPassFlow()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Gmail: ");
            string gmail = Console.ReadLine() ?? "";

            Console.Write("New password: ");
            string password = Console.ReadLine() ?? "";

            var result=authManager.ForgotPass(username, gmail, password);
            if (!result.IsSuccess)
            {
                Console.WriteLine($"failed to change : {result.Message}");
            }
            else Console.WriteLine($"Changes succesfully : {result.Message}");

                Pause();
        }

        private void SomethingToDo()
        {
            if (authManager.CurrentLoggedInUser == null)
            {
                Console.WriteLine("Please register and log in first!");
                Pause();
                return;
            }

            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== ACTION MENU ===");
                Console.WriteLine("1. Bank");
                Console.WriteLine("2. Books");
                Console.WriteLine("3. Auction");
                Console.WriteLine("4. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Bank();
                        break;
                    case "2":
                        Books();
                        break;
                    case "3":
                        Auction();
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        InvalidChoice();
                        break;
                }
            }
        }

        private void Bank()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== BANK MENU ===");
                Console.WriteLine("1. Balance Methods");
                Console.WriteLine("2. Loan Methods");
                Console.WriteLine("3. Card Methods");
                Console.WriteLine("4. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        BalanceMethodsMenu();
                        break;
                    case "2":
                        LoanMethodsMenu();
                        break;
                    case "3":
                        CardMethodsMenu();
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }

        private void BalanceMethodsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== BALANCE METHODS ===");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        var balanceResult = bankManager.CheckBalance();
                        Console.WriteLine(balanceResult.Message);
                        Pause();
                        break;
                    case "2":
                        Console.Write("Enter amount to deposit: ");
                        if (decimal.TryParse(Console.ReadLine(), out var depositAmount))
                        {
                            var depositResult = bankManager.Deposit(depositAmount);
                            Console.WriteLine(depositResult.Message);
                        }
                        else
                        {
                            Console.WriteLine("Invalid input");
                        }
                        Pause();
                        break;
                    case "3":
                        Console.Write("Enter amount to withdraw: ");
                        if (decimal.TryParse(Console.ReadLine(), out var withdrawAmount))
                        {
                            var withdrawResult = bankManager.Withdraw(withdrawAmount);
                            Console.WriteLine(withdrawResult.Message);
                        }
                        else
                        {
                            Console.WriteLine("Invalid input");
                        }
                        Pause();
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }

        private void LoanMethodsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== LOAN METHODS ===");
                Console.WriteLine("1. Create New Loan");
                Console.WriteLine("2. Pay For Loan");
                Console.WriteLine("3. Check Loan");
                Console.WriteLine("4. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter currency (e.g. USD): ");
                        string currency = Console.ReadLine() ?? "";
                        Console.Write("Enter loan duration in months: ");
                        if (!int.TryParse(Console.ReadLine(), out int months))
                        {
                            Console.WriteLine("Invalid input");
                            Pause();
                            break;
                        }
                        Console.Write("Enter loan amount: ");
                        if (!int.TryParse(Console.ReadLine(), out int loanAmount))
                        {
                            Console.WriteLine("Invalid input");
                            Pause();
                            break;
                        }
                        var loanResult = bankManager.CreateNewLoan(currency, months, loanAmount);
                        if (!loanResult.IsSuccess)
                            Console.WriteLine($"it failed : {loanResult.Message}");
                        else
                            Console.WriteLine($"it succeded : {loanResult.Message}");

                            Pause();
                        break;
                    case "2":
                        Console.Write("Enter payment amount: ");
                        if (!int.TryParse(Console.ReadLine(), out int payment))
                        {
                            Console.WriteLine("Invalid input");
                            Pause();
                            break;
                        }
                        Console.Write("Enter loan code: ");
                        string loanCode = Console.ReadLine() ?? "";
                        Console.Write("Enter card code for payment: ");
                        string cardCode = Console.ReadLine() ?? "";
                        var payLoanResult = bankManager.PayForLoan(payment, loanCode, cardCode);
                        Console.WriteLine(payLoanResult.Message);
                        Pause();
                        break;
                    case "3":
                        Console.Write("Enter loan code to check: ");
                        string checkLoanCode = Console.ReadLine() ?? "";
                        var checkLoanResult = bankManager.CheckLoan(checkLoanCode);
                        Console.WriteLine(checkLoanResult.Message);
                        Pause();
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }

        private void CardMethodsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== CARD METHODS ===");
                Console.WriteLine("1. Create New Card");
                Console.WriteLine("2. Check Card");
                Console.WriteLine("3. Delete Card");
                Console.WriteLine("4. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter initial balance: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal cardBalance))
                        {
                            Console.WriteLine("Invalid input");
                            Pause();
                            break;
                        }
                        Console.Write("Enter credit limit: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal creditLimit))
                        {
                            Console.WriteLine("Invalid input");
                            Pause();
                            break;
                        }
                        Console.Write("Enter currency: ");
                        string cardCurrency = Console.ReadLine() ?? "";
                        var createCardResult = bankManager.CreateNewCard(cardBalance, creditLimit, cardCurrency);
                        if (!createCardResult.IsSuccess)
                            Console.WriteLine($"it failed : {createCardResult.Message}");
                        else
                            Console.WriteLine($"it succeded : {createCardResult.Message}");

                        Pause();
                        break;
                    case "2":
                        Console.Write("Enter card code to check: ");
                        string cardCode = Console.ReadLine() ?? "";
                        var checkCardResult = bankManager.CheckCard(cardCode);
                        Console.WriteLine(checkCardResult.Message);
                        Pause();
                        break;
                    case "3":
                        Console.Write("Enter card code to delete: ");
                        string delCardCode = Console.ReadLine() ?? "";
                        Console.Write("Enter card code to transfer balance to: ");
                        string transferCardCode = Console.ReadLine() ?? "";
                        var deleteCardResult = bankManager.DeleteCard(delCardCode, transferCardCode);
                        Console.WriteLine(deleteCardResult.Message);
                        Pause();
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }


        private void Books()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== BOOKS MENU ===");
                Console.WriteLine("1. Book Management");
                Console.WriteLine("2. Library");
                Console.WriteLine("3. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        BooksManagementMenu(); 
                        break;
                    case "2":
                        LibraryMenu();  
                        break;
                    case "3":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        Pause();
                        break;
                }
            }
        }



        private void BooksManagementMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== BOOKS MANAGEMENT ===");
                Console.WriteLine("1. Create Book");
                Console.WriteLine("2. Write Text On Page");
                Console.WriteLine("3. Clear Page");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("5. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Book Name: ");
                        string name = Console.ReadLine() ?? "";
                        Console.Write("Description: ");
                        string desc = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string author = Console.ReadLine() ?? "";
                        Console.Write("Genre: ");
                        string genre = Console.ReadLine() ?? "";
                        Console.Write("Published Date (dd/MM/yyyy): ");
                        string published = Console.ReadLine() ?? "";
                        Console.Write("Pages (number): ");
                        uint.TryParse(Console.ReadLine(), out uint pages);

                        var createResult = bookManagmentService.CreateBook(name, desc, author, genre, published, pages);
                        Console.WriteLine(createResult.Message);
                        Pause();
                        break;

                    case "2":
                        Console.Write("Book Name: ");
                        string wName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string wAuthor = Console.ReadLine() ?? "";
                        Console.Write("Page Number: ");
                        int.TryParse(Console.ReadLine(), out int pageNum);
                        Console.Write("Text to add: ");
                        string newText = Console.ReadLine() ?? "";

                        var writeResult = bookManagmentService.WriteTextOnPageN(wName, wAuthor, pageNum, newText);
                        Console.WriteLine(writeResult.Message);
                        Pause();
                        break;

                    case "3":
                        Console.Write("Book Name: ");
                        string cName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string cAuthor = Console.ReadLine() ?? "";
                        Console.Write("Page Number to Clear: ");
                        int.TryParse(Console.ReadLine(), out int clearPage);

                        var clearResult = bookManagmentService.ClearPage(cName, cAuthor, clearPage);
                        Console.WriteLine(clearResult.Message);
                        Pause();
                        break;

                    case "4":
                        Console.Write("Book Name: ");
                        string dName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string dAuthor = Console.ReadLine() ?? "";

                        var deleteResult = bookManagmentService.DeleteBook(dName, dAuthor);
                        Console.WriteLine(deleteResult.Message);
                        Pause();
                        break;

                    case "5":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }


        private void LibraryMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== LIBRARY ===");
                Console.WriteLine("1. Borrow Book");
                Console.WriteLine("2. Read Whole Book");
                Console.WriteLine("3. Read Book On Page");
                Console.WriteLine("4. Show All Books");
                Console.WriteLine("5. Show Borrowed Books");
                Console.WriteLine("6. Search Book");
                Console.WriteLine("7. Search By Filters");
                Console.WriteLine("8. Return Book");
                Console.WriteLine("9. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Book Name: ");
                        string bName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string bAuthor = Console.ReadLine() ?? "";
                        var borrowResult = libraryService.BorrowBook(bName, bAuthor);
                        Console.WriteLine(borrowResult.Message);
                        Pause();
                        break;

                    case "2":
                        Console.Write("Book Name: ");
                        string rName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string rAuthor = Console.ReadLine() ?? "";
                        var readAllResult = libraryService.ReadWholeBook(rName, rAuthor);
                        if (readAllResult.IsSuccess)
                        {
                            Console.WriteLine(string.Join(Environment.NewLine, readAllResult.Data));
                        }
                        else
                        {
                            Console.WriteLine(readAllResult.Message);
                        }
                        Pause();
                        break;

                    case "3":
                        Console.Write("Book Name: ");
                        string rpName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string rpAuthor = Console.ReadLine() ?? "";
                        Console.Write("Page Number: ");
                        int.TryParse(Console.ReadLine(), out int pageNumber);
                        var readPageResult = libraryService.ReadBookOnPageN(rpName, rpAuthor, pageNumber);
                        Console.WriteLine(readPageResult.Message);
                        Pause();
                        break;

                    case "4":
                        var allBooksResult = libraryService.ShowAllBooks();
                        if (allBooksResult.IsSuccess && allBooksResult.Data.Any())
                            foreach (var book in allBooksResult.Data)
                                Console.WriteLine($"- {book.Name} by {book.Author} ({book.pages} pages)");
                        else
                            Console.WriteLine(allBooksResult.Message);
                        Pause();
                        break;

                    case "5":
                        var borrowedBooksResult = libraryService.ShowBorrowedBooks();
                        if (borrowedBooksResult.IsSuccess && borrowedBooksResult.Data.Any())
                            foreach (var book in borrowedBooksResult.Data)
                                Console.WriteLine($"- {book.Name} by {book.Author} ({book.pages} pages)");
                        else
                            Console.WriteLine(borrowedBooksResult.Message);
                        Pause();
                        break;

                    case "6":
                        Console.Write("Book Name: ");
                        string sName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string sAuthor = Console.ReadLine() ?? "";
                        var searchResult = libraryService.SearchOnlyOneBook(sName, sAuthor);
                        Console.WriteLine(searchResult.Message);
                        Pause();
                        break;

                    case "7":
                        Console.Write("Genre (leave blank if not filtering): ");
                        string genre = Console.ReadLine() ?? "";
                        Console.Write("Author (leave blank if not filtering): ");
                        string author = Console.ReadLine() ?? "";
                        Console.Write("Min Pages (leave blank if not filtering): ");
                        int? minPages = int.TryParse(Console.ReadLine(), out int min) ? min : null;
                        Console.Write("Max Pages (leave blank if not filtering): ");
                        int? maxPages = int.TryParse(Console.ReadLine(), out int max) ? max : null;

                        var filterResult = libraryService.SearchByAnything(genre, author, minPages, maxPages);
                        if (filterResult.IsSuccess)
                            foreach (var book in filterResult.Data)
                                Console.WriteLine($"- {book.Name} by {book.Author} ({book.pages} pages)");
                        else
                            Console.WriteLine(filterResult.Message);
                        Pause();
                        break;

                    case "8":
                        Console.Write("Book Name: ");
                        string retName = Console.ReadLine() ?? "";
                        Console.Write("Author: ");
                        string retAuthor = Console.ReadLine() ?? "";
                        var returnResult = libraryService.ReturnBook(retName, retAuthor);
                        Console.WriteLine(returnResult.Message);
                        Pause();
                        break;

                    case "9":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }



        private void Auction()
        {
            Console.Clear();

            if (authManager.CurrentLoggedInUser == null || authManager.CurrentLoggedInUser.role != "Admin")
            {
                Console.WriteLine("Access denied. Only admins can access auctions.");
                Pause();
                return;
            }

            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== AUCTION MENU ===");
                Console.WriteLine("1. Show All Auctions");
                Console.WriteLine("2. Create Auction");
                Console.WriteLine("3. Filter Auctions");
                Console.WriteLine("4. Get Specific Auction");
                Console.WriteLine("5. Go specific auctioninig");
                Console.WriteLine("6. Back");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        var showResult = auctionServices.ShowAllAuctions();
                        if (showResult.IsSuccess)
                        {
                            foreach (var auction in showResult.Data)
                            {
                                Console.WriteLine(auction);
                            }
                        }
                        else
                            Console.WriteLine(showResult.Message);
                        Pause();
                        break;

                    case "2":
                        Console.Write("Min bid: ");
                        decimal.TryParse(Console.ReadLine(), out decimal minBid);
                        Console.Write("Min price: ");
                        decimal.TryParse(Console.ReadLine(), out decimal minPrice);
                        Console.Write("Deadline (dd/MM/yyyy): ");
                        string deadline = Console.ReadLine() ?? "";
                        Console.Write("Start time (dd/MM/year): ");
                        string startTime = Console.ReadLine() ?? "";
                        Console.Write("Book title: ");
                        string title = Console.ReadLine() ?? "";
                        Console.Write("Book author: ");
                        string author = Console.ReadLine() ?? "";

                        var createResult = auctionServices.CreateAuction(minBid, minPrice, deadline, startTime, title, author);
                        Console.WriteLine(createResult.Message);
                        Pause();
                        break;

                    case "3":
                        Console.Write("Min bid filter (or empty): ");
                        decimal? minBidFilter = decimal.TryParse(Console.ReadLine(), out var mbf) ? mbf : null;
                        Console.Write("Max bid filter (or empty): ");
                        decimal? maxBidFilter = decimal.TryParse(Console.ReadLine(), out var xbf) ? xbf : null;
                        Console.Write("Min price filter (or empty): ");
                        decimal? minPriceFilter = decimal.TryParse(Console.ReadLine(), out var mpf) ? mpf : null;
                        Console.Write("Max price filter (or empty): ");
                        decimal? maxPriceFilter = decimal.TryParse(Console.ReadLine(), out var xpf) ? xpf : null;

                        var filterResult = auctionServices.FilterAuctions(minBidFilter, minPriceFilter, maxBidFilter, maxPriceFilter);
                        if (filterResult.IsSuccess)
                            foreach (var auction in filterResult.Data)
                                Console.WriteLine(auction); 
                        else
                            Console.WriteLine(filterResult.Message);
                        Pause();
                        break;

                    case "4":
                        Console.Write("Enter auction shortcode: ");
                        string code = Console.ReadLine() ?? "";
                        var specificResult = auctionServices.GetSpecificAuction(code);
                        if (specificResult.IsSuccess)
                        {
                            Console.WriteLine(specificResult.Data); 
                        }
                        else
                        {
                            Console.WriteLine(specificResult.Message);
                        }
                        Pause();
                        break;

                    case "5":
                        Console.Write("Write in amount you wanna pay: ");
                        decimal? amount = decimal.TryParse(Console.ReadLine(), out var am) ? am : null;
                        Console.Write("Write in auction code: ");
                        string code1 = Console.ReadLine() ?? "";

                        var resultofauct = auctionServices.GoAuctioning((decimal)amount, code1);
                        if (resultofauct.IsSuccess)
                        {
                            Console.WriteLine($"YOU DID THAT : {resultofauct.Message}");
                        }
                        else
                        {
                            Console.WriteLine($"Can not do that : {resultofauct.Message}");
                        }
                        Pause();
                        break;
                    case "6":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        Pause();
                        break;
                }
            }
        }



        private void InvalidChoice()
        {
            Console.WriteLine("Invalid choice. Try again.");
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
