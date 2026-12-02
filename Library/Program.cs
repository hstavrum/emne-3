using Spectre.Console;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*List<Book> library = new List<Book>
            {
                new Book("Sult", "Knut Hamsun"),
                new Book("Sult", "Knut Hamsun"),
                new Book("Peer Gynt", "Henrik Ibsen")
            };
            */

            List<Book> library = new List<Book>();
            var loanRegistry = new LoanRegistry(library);

            loanRegistry.AddBook(new Book("Sult", "Knut Hamsun"));
            loanRegistry.AddBook(new Book("Peer Gynt", "Henrik Ibsen"));
            loanRegistry.AddBook(new Book("Markens grøde", "Knut Hamsun"));
            loanRegistry.AddBook(new Book("Fruen fra havet", "Henrik Ibsen"));

            AnsiConsole.Write(new FigletText("Bibliotek").Color(Color.Blue));

            while (true)
            {
                AnsiConsole.MarkupLine("[cyan]Skriv 's' (status) for bokliste, 'l 1' (lån 1), 'r 1' (returner 1), eller 'q' (avslutt):[/] ");

                var input = AnsiConsole.Ask<string>("");
                var parts = input.Split(' ');
                var command = parts[0].ToLower();

                switch (command)
                {
                    case "s":
                        loanRegistry.GetBooks(library);
                        break;

                    case "l":
                        if (parts.Length > 1 && int.TryParse(parts[1], out int lendIdx))
                        {
                            HandleLoan(library, lendIdx, true);
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Bruksområde: lend [index] (f.eks. lend 0)[/]");
                        }
                        break;

                    case "r":
                        if (parts.Length > 1 && int.TryParse(parts[1], out int returnIdx))
                        {
                            HandleLoan(library, returnIdx, false);
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Bruksområde: return [index] (f.eks. return 0)[/]");
                        }
                        break;

                    case "q":
                        AnsiConsole.WriteLine("Avslutter...");
                        return;

                    default:
                        AnsiConsole.MarkupLine("[yellow]Ukjent kommando. Prøv 's', 'l', 'r' eller 'q'.[/]");
                        break;
                }
            }
        }

        static void HandleLoan(List<Book> library, int index, bool isLending)
        {
            if (index < 0 || index >= library.Count)
            {
                AnsiConsole.MarkupLine("[red]Ugyldig indeks![/]");
                return;
            }

            var book = library[index];
            bool success = isLending ? book.Lend() : book.Return();

            if (success)
            {
                AnsiConsole.MarkupLine($"[green]Suksess![/] Boken '{book.Title}' er nå {(isLending ? "utlånt" : "returnert")}.");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]Feil![/] Kan ikke {(isLending ? "låne ut" : "returnere")} boken '{book.Title}'.");
            }
        }
    }
}
