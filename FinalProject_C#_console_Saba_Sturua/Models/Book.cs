using FinalProject_C__console_Saba_Sturua.Enums;
using FinalProject_C__console_Saba_Sturua.Services;

namespace FinalProject_C__console_Saba_Sturua.Models
{
    internal class Book
    {
        private string _name;
        private string _description;
        private DateOnly _WhenItWasPublished;
        private string _author;
        private string _genre;
        private bool _isBookBorrowed;
        private uint _pages;
        private List<string> _TextOnEveryPageN;
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Book name cannot be empty!");
                _name = value;
            }
        }
        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("where is description?");
                }
                _description = value;
            }
        }
        public DateOnly WhenItWasPublished
        {
            get { return _WhenItWasPublished; }
            set
            {
                if (value > DateOnly.FromDateTime(DateTime.Now))
                {
                    throw new ArgumentException("The publishing year cannot be in the future!");
                }
                _WhenItWasPublished = value;
            }
        }
        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author name cannot be empty!");
                _author = value;
            }
        }
        public string Genre
        {
            get { return _genre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Genre can not be empty");
                }
                if (!Enum.IsDefined(typeof(GenreEnum), value))
                {
                    throw new ArgumentException("You wrote incorrect genre");
                }
                _genre = value;
            }
        }
        public bool IsBookBorrowed
        {
            get { return _isBookBorrowed; }
            set { _isBookBorrowed = value; }
        }
        public uint pages
        {
            get
            {
                return _pages;
            }
            set
            {
                _pages = value;
            }
        }
        public List<string> TextOnEveryPageN
        {
            get { return _TextOnEveryPageN; }
            set
            {
                _TextOnEveryPageN = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        public Book() { }
        public Book(
            string name,
            string description,
            DateOnly published,
            string author,
            string genre,
            uint pages,
            List<string> textOnEveryPageN
        )
        {
            Name = name;
            Description = description;
            WhenItWasPublished = published;
            Author = author;
            Genre = genre;
            this.pages = pages;

            TextOnEveryPageN = textOnEveryPageN;
            IsBookBorrowed = false;
        }

    }
}