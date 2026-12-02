using Spectre.Console;

namespace Library
{
    public class Book
    {
        public string Title { get; }
        public string Author { get; }
        public bool IsLoaned { get; private set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            IsLoaned = false;
        }

        public bool Lend()
        {
            if (IsLoaned)
            {
                return false;
            }
            IsLoaned = true;
            return true;
        }

        public bool Return()
        {
            if (!IsLoaned) { return false; }
            IsLoaned = false;
            return true;
        }

        public string AsText => $"{Title} av {Author} – {(IsLoaned ? "utlånt" : "ikke utlånt")}";
    }

    public class LoanRegistry
    {
        private readonly List<Book> _books;
        public int Count => _books.Count;
        public LoanRegistry(List<Book> books)
        {
            _books = books;
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }
        public void GetBooks(List<Book> books)
        {
            var table = new Table().BorderColor(Color.Blue);
            table.AddColumn("Indeks");
            table.AddColumn("Tittel");
            table.AddColumn("Forfatter");
            table.AddColumn("Status");
            for (int i = 0; i < _books.Count; i++)
            {
                var b = _books[i];
                var statusText = b.IsLoaned ? "[red]Utlånt[/]" : "[green]Ledig[/]";
                table.AddRow(i.ToString(), b.Title, b.Author, statusText);
            }
            AnsiConsole.Write(table);
        }
    }
}
