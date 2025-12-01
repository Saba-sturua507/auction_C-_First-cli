using FinalProject_C__console_Saba_Sturua.Models;
using FinalProject_C__console_Saba_Sturua.Services;
using FinalProject_C__console_Saba_Sturua.Services.DataSavings;
using FinalProject_C__console_Saba_Sturua.Services.Operations;

internal class LibraryService
{
    private readonly AuthManager _authmanager;
    private User? user => _authmanager.CurrentLoggedInUser;
    private readonly List<User> users;
    private List<Book> AllBooks = new List<Book>();


    public LibraryService(AuthManager authManager)
    {
        _authmanager = authManager;
        users = DataStorage.LoadAllUsers();
        AllBooks = BookDataSaver.LoadAllBooks();
    }

    public EveryOperationResult<Book> BorrowBook(string name, string author)
    {
        if (user == null) return EveryOperationResult<Book>.BadCall("User is not logged in");

        try
        {
            Book? book = AllBooks.FirstOrDefault(x =>
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.Author, author, StringComparison.OrdinalIgnoreCase)
            );
            if (book == null) return EveryOperationResult<Book>.BadCall("Book not found");
            if (book.IsBookBorrowed) return EveryOperationResult<Book>.BadCall("Book already borrowed");

            book.IsBookBorrowed = true;

            User? actualUser = users.FirstOrDefault(u => u.UserID == user.UserID);
            if (actualUser != null)
            {
                actualUser.BorrowedBooks.Add(book);
            }

            
            BookDataSaver.SaveDataOfBooks(AllBooks);
            DataStorage.SaveDataOfUsers(users);
            return EveryOperationResult<Book>.GoodCall(book, "Book borrowed successfully");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<Book>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<List<string>> ReadWholeBook(string name, string author)
    {
        if (user == null) return EveryOperationResult<List<string>>.BadCall("User is not logged in");

        try
        {
            Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);
            if (book == null) return EveryOperationResult<List<string>>.BadCall("Book not found");

            book.TextOnEveryPageN.ForEach(Console.WriteLine);
            return EveryOperationResult<List<string>>.GoodCall(book.TextOnEveryPageN, "Book ready to read");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<List<string>>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<string> ReadBookOnPageN(string name, string author, int n)
    {
        if (user == null) return EveryOperationResult<string>.BadCall("User is not logged in");

        try
        {
            Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);
            if (book == null) return EveryOperationResult<string>.BadCall("Book not found");
            if (n < 1 || n > book.pages) return EveryOperationResult<string>.BadCall("Invalid page number");

            return EveryOperationResult<string>.GoodCall(book.TextOnEveryPageN[n - 1], "Page read successfully");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<string>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<List<Book>> ShowAllBooks()
    {
        if (user == null) return EveryOperationResult<List<Book>>.BadCall("User is not logged in");

        try
        {
            return EveryOperationResult<List<Book>>.GoodCall(AllBooks, "All books shown");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<List<Book>>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<List<Book>> ShowBorrowedBooks()
    {
        if (user == null) return EveryOperationResult<List<Book>>.BadCall("User is not logged in");

        try
        {
            List<Book> Borrowed = user.BorrowedBooks.Where(a => a.IsBookBorrowed==true).ToList();
            if (Borrowed.Any())
            {
                return EveryOperationResult<List<Book>>.GoodCall(Borrowed, "Borrowed books shown");
            }
            return EveryOperationResult<List<Book>>.BadCall("there wasnot any borrowes books");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<List<Book>>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<Book> SearchOnlyOneBook(string name, string author)
    {
        if (user == null) return EveryOperationResult<Book>.BadCall("User is not logged in");

        try
        {
            Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);
            if (book == null) return EveryOperationResult<Book>.BadCall("Book not found");

            return EveryOperationResult<Book>.GoodCall(book, "Book found");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<Book>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<List<Book>> SearchByAnything(string genre, string author, int? minPages = null, int? maxPages = null)
    {
        if (user == null) return EveryOperationResult<List<Book>>.BadCall("User is not logged in");

        try
        {
            IEnumerable<Book> result = AllBooks;

            if (!string.IsNullOrEmpty(genre)) result = result.Where(a => a.Genre == genre);
            if (!string.IsNullOrEmpty(author)) result = result.Where(a => a.Author == author);
            if (minPages.HasValue) result = result.Where(a => a.pages >= minPages);
            if (maxPages.HasValue) result = result.Where(a => a.pages <= maxPages);

            var finalList = result.ToList();
            if (!finalList.Any()) return EveryOperationResult<List<Book>>.BadCall("No books found");

            return EveryOperationResult<List<Book>>.GoodCall(finalList, "Books found");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<List<Book>>.BadCall(ex.Message);
        }
    }

    public EveryOperationResult<bool> ReturnBook(string name, string author)
    {
        if (user == null) return EveryOperationResult<bool>.BadCall("User is not logged in");

        try
        {
            Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);

            if (book == null) return EveryOperationResult<bool>.BadCall("Book not found");

            book.IsBookBorrowed = false;

            User? actualUser = users.FirstOrDefault(u => u.UserID == user.UserID);
            if (actualUser != null)
            {
                actualUser.BorrowedBooks.Add(book);
            }

            BookDataSaver.SaveDataOfBooks(AllBooks);
            DataStorage.SaveDataOfUsers(users);
            return EveryOperationResult<bool>.GoodCall(true, "Book returned successfully");
        }
        catch (Exception ex)
        {
            return EveryOperationResult<bool>.BadCall(ex.Message);
        }
    }
}
