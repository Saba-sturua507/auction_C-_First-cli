using FinalProject_C__console_Saba_Sturua.MethodsWhichHelpMe;
using FinalProject_C__console_Saba_Sturua.Models;
using FinalProject_C__console_Saba_Sturua.Services.DataSavings;
using FinalProject_C__console_Saba_Sturua.Services.Operations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FinalProject_C__console_Saba_Sturua.Services.AllBookService
{
    internal class BookManagmentService
    {
        private readonly AuthManager _authmanager;
        private User? user => _authmanager.CurrentLoggedInUser;
        private readonly List<User> users;
        private List<Book> AllBooks = new List<Book>();


        public BookManagmentService(AuthManager authManager)
        {
            _authmanager = authManager;
            users = DataStorage.LoadAllUsers();
            AllBooks = BookDataSaver.LoadAllBooks();
        }

        public EveryOperationResult<Book> CreateBook(string name, string description, string author, string genre, string whepublished, uint pages)
        {
            if (user == null)
                return EveryOperationResult<Book>.BadCall("User is not logged in");

            try
            {
                if (AllBooks.Any((book) => book.Name == name && book.Author == author))
                    return EveryOperationResult<Book>.BadCall("Book with this user is already created");

                Book newbook = new Book()
                {
                    Name = name,
                    Description = description,
                    Author = author,
                    WhenItWasPublished = HelpingMethods.DateIntoDataOnly(whepublished),
                    IsBookBorrowed = false,
                    TextOnEveryPageN = Enumerable.Repeat("", (int)pages).ToList(),
                    pages = pages,
                    Genre = genre,
                };



                User? actualUser = users.FirstOrDefault(u => u.UserID == user.UserID); 
                if (actualUser != null)
                {
                    actualUser.AllBooks.Add(newbook);
                }

                AllBooks.Add(newbook);
                BookDataSaver.SaveDataOfBooks(AllBooks);
                DataStorage.SaveDataOfUsers(users);
                return EveryOperationResult<Book>.GoodCall(newbook, "Book created successfully");
            }
            catch (Exception ex)
            {
                return EveryOperationResult<Book>.BadCall(ex.Message);
            }
        }

        public EveryOperationResult<Book> WriteTextOnPageN(string name, string author, int page, string NewTextOnPageN)
        {
            if (user == null)
                return EveryOperationResult<Book>.BadCall("User is not logged in");

            try
            {
                Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);
                if (book == null)
                    return EveryOperationResult<Book>.BadCall("Book not found");

                if (page < 1 || page > book.pages)
                    return EveryOperationResult<Book>.BadCall("Invalid page number");


                book.TextOnEveryPageN[page - 1] ??= "";
                book.TextOnEveryPageN[page - 1] += NewTextOnPageN;


                Book? userBook = user.AllBooks
                    .FirstOrDefault(b => b.Name == name && b.Author == author);

                if (userBook != null)
                {
                    userBook.TextOnEveryPageN[page - 1] ??= "";
                    userBook.TextOnEveryPageN[page - 1] += NewTextOnPageN;
                }


                BookDataSaver.SaveDataOfBooks(AllBooks);
                DataStorage.SaveDataOfUsers(users);

                return EveryOperationResult<Book>.GoodCall(book, "New text added successfully");
            }
            catch (Exception ex)
            {
                return EveryOperationResult<Book>.BadCall(ex.Message);
            }
        }


        public EveryOperationResult<List<string>> ClearPage(string name, string author, int n)
        {
            if (user == null)
                return EveryOperationResult<List<string>>.BadCall("User is not logged in");

            try
            {
                Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);
                if (book == null)
                    return EveryOperationResult<List<string>>.BadCall("Book not found");

                if (n < 1 || n > book.pages)
                    return EveryOperationResult<List<string>>.BadCall("Invalid page number");

                book.TextOnEveryPageN[n - 1] = string.Empty;

                Book? userBook = user.AllBooks
                .FirstOrDefault(b => b.Name == name && b.Author == author);


                if (userBook != null)
                {
                    book.TextOnEveryPageN[n - 1] = string.Empty;
                }

                BookDataSaver.SaveDataOfBooks(AllBooks);
                DataStorage.SaveDataOfUsers(users);
                return EveryOperationResult<List<string>>.GoodCall(book.TextOnEveryPageN, "Page cleared successfully");
            }
            catch (Exception ex)
            {
                return EveryOperationResult<List<string>>.BadCall(ex.Message);
            }
        }

        public EveryOperationResult<bool> DeleteBook(string name, string author)
        {
            if (user == null)
                return EveryOperationResult<bool>.BadCall("User is not logged in");

            try
            {
                Book? book = AllBooks.FirstOrDefault(x => x.Name == name && x.Author == author);
                if (book == null)
                    return EveryOperationResult<bool>.BadCall("Book not found");

                AllBooks.Remove(book);


                Book? userBook = user.AllBooks
               .FirstOrDefault(b => b.Name == name && b.Author == author);


                if (userBook != null)
                {
                    user.AllBooks.Remove(userBook);
                }

                BookDataSaver.SaveDataOfBooks(AllBooks);
                DataStorage.SaveDataOfUsers(users);
                return EveryOperationResult<bool>.GoodCall(true, "Book deleted successfully");
            }
            catch (Exception ex)
            {
                return EveryOperationResult<bool>.BadCall(ex.Message);
            }
        }
    }
}
