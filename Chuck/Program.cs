using System.Text.Json;
using Spectre.Console;

namespace Chuck;

internal class Program
{
    private static readonly JsonSerializerOptions PrettyJsonOptions = new()
    {
        WriteIndented = true
    };

    static async Task Main(string[] args)
    {
        ApiResponse<List<string>> categoriesResult = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync("Fetching joke categories...", _ => ChuckNorrisApi.GetCategoriesAsync());

        if (!categoriesResult.IsSuccess || categoriesResult.Data is null || categoriesResult.Data.Count == 0)
        {
            RenderDashboard(
                categories: [],
                selectedCategory: null,
                jokeResult: null,
                httpResult: ToHttpSummary(categoriesResult));
            return;
        }

        List<string> categories = categoriesResult.Data;
        string? selectedCategory = categories[0];
        ApiResponse<JokeResponse>? latestJokeResult = null;
        HttpSummary latestHttpSummary = ToHttpSummary(categoriesResult);

        while (true)
        {
            RenderDashboard(categories, selectedCategory, latestJokeResult, latestHttpSummary);

            selectedCategory = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold yellow]Select a joke category[/] [grey](first category is selected by default)[/]:")
                    .PageSize(12)
                    .HighlightStyle(new Style(Color.Black, Color.Yellow, Decoration.Bold))
                    .AddChoices(categories));

            latestJokeResult = await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync(
                    $"Fetching a [yellow]{Markup.Escape(selectedCategory)}[/] joke...",
                    _ => ChuckNorrisApi.GetRandomJokeAsync(selectedCategory));

            latestHttpSummary = ToHttpSummary(latestJokeResult);

            RenderDashboard(categories, selectedCategory, latestJokeResult, latestHttpSummary);

            if (!AnsiConsole.Confirm("[bold]Ask for another joke?[/]", defaultValue: true))
            {
                break;
            }
        }
    }

    private static void RenderDashboard(
        IReadOnlyList<string> categories,
        string? selectedCategory,
        ApiResponse<JokeResponse>? jokeResult,
        HttpSummary httpResult)
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold yellow]Chuck Norris Jokes[/]").RuleStyle("grey"));

        var layoutTable = new Table()
            .Border(TableBorder.None)
            .HideHeaders()
            .Expand();

        layoutTable.AddColumn(new TableColumn("Categories").Width(24));
        layoutTable.AddColumn(new TableColumn("Details"));

        Panel categoriesPanel = BuildCategoriesPanel(categories, selectedCategory);
        Panel jokePanel = BuildJokePanel(selectedCategory, jokeResult);
        Panel httpPanel = BuildHttpPanel(httpResult);

        layoutTable.AddRow(categoriesPanel, new Rows(jokePanel, httpPanel));
        AnsiConsole.Write(layoutTable);
    }

    private static Panel BuildCategoriesPanel(IReadOnlyList<string> categories, string? selectedCategory)
    {
        if (categories.Count == 0)
        {
            return new Panel(new Markup("[red]No categories available.[/]"))
                .Header("[bold cyan]Categories[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Red)
                .Expand();
        }

        IEnumerable<string> lines = categories.Select(category =>
        {
            string escaped = Markup.Escape(category);
            return string.Equals(category, selectedCategory, StringComparison.Ordinal)
                ? $"[bold yellow]> {escaped}[/]"
                : $"[grey]  {escaped}[/]";
        });

        return new Panel(new Markup(string.Join("\n", lines)))
            .Header($"[bold cyan]Categories ({categories.Count})[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Cyan1)
            .Expand();
    }

    private static Panel BuildJokePanel(string? selectedCategory, ApiResponse<JokeResponse>? jokeResult)
    {
        if (jokeResult is null)
        {
            return new Panel(new Markup("[grey]Select a category below to request a Chuck Norris joke.[/]"))
                .Header("[bold green]Joke Response[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Green)
                .Expand();
        }

        if (!jokeResult.IsSuccess || jokeResult.Data?.Value is null)
        {
            string error = Markup.Escape(jokeResult.ErrorMessage ?? "No joke was returned.");
            return new Panel(new Markup($"[red]{error}[/]"))
                .Header("[bold green]Joke Response[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Red)
                .Expand();
        }

        string categoryLabel = Markup.Escape(
            jokeResult.Data.Categories is { Count: > 0 }
                ? string.Join(", ", jokeResult.Data.Categories)
                : selectedCategory ?? "random");
        string jokeText = Markup.Escape(jokeResult.Data.Value);
        string idText = Markup.Escape(jokeResult.Data.Id ?? "n/a");

        var content = new Markup(
            $"[bold yellow]Category:[/] [white]{categoryLabel}[/]\n" +
            $"[bold yellow]ID:[/] [grey]{idText}[/]\n\n" +
            $"[white]{jokeText}[/]");

        return new Panel(content)
            .Header("[bold green]Joke Response[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green)
            .Expand();
    }

    private static Panel BuildHttpPanel(HttpSummary http)
    {
        string statusText = http.StatusCode is int code
            ? $"{code} {Markup.Escape(http.ReasonPhrase ?? string.Empty)}"
            : "No HTTP status";
        string statusColor = http.IsSuccess ? "green" : "red";

        var lines = new List<string>
        {
            $"[bold]Request:[/] [grey]GET {Markup.Escape(http.RequestUrl)}[/]",
            $"[bold]Status:[/] [{statusColor}]{statusText}[/] [grey]({http.ElapsedMs} ms)[/]"
        };

        if (!string.IsNullOrWhiteSpace(http.ContentType))
        {
            lines.Add($"[bold]Content-Type:[/] [grey]{Markup.Escape(http.ContentType)}[/]");
        }

        if (!string.IsNullOrWhiteSpace(http.ErrorMessage))
        {
            lines.Add($"[bold red]Error:[/] [red]{Markup.Escape(http.ErrorMessage)}[/]");
        }

        if (!string.IsNullOrWhiteSpace(http.RawBody))
        {
            string formattedBody = FormatJson(http.RawBody, maxLength: 600);
            lines.Add($"[bold]Body:[/]\n[grey]{Markup.Escape(formattedBody)}[/]");
        }

        return new Panel(new Markup(string.Join("\n", lines)))
            .Header("[bold magenta]HTTP Response[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(http.IsSuccess ? Color.Magenta1 : Color.Red)
            .Expand();
    }

    private static string FormatJson(string rawJson, int maxLength)
    {
        string formatted = rawJson;
        try
        {
            using JsonDocument doc = JsonDocument.Parse(rawJson);
            formatted = JsonSerializer.Serialize(doc.RootElement, PrettyJsonOptions);
        }
        catch (JsonException)
        {
            // Keep raw response if it is not valid JSON.
        }

        if (formatted.Length <= maxLength)
        {
            return formatted;
        }

        return formatted[..maxLength] + "\n... (truncated)";
    }

    private static HttpSummary ToHttpSummary<T>(ApiResponse<T> response) =>
        new(
            response.IsSuccess,
            response.RequestUrl,
            response.StatusCode,
            response.ReasonPhrase,
            response.ContentType,
            response.ElapsedMs,
            response.RawBody,
            response.ErrorMessage);

    private sealed record HttpSummary(
        bool IsSuccess,
        string RequestUrl,
        int? StatusCode,
        string? ReasonPhrase,
        string? ContentType,
        long ElapsedMs,
        string? RawBody,
        string? ErrorMessage);
}
