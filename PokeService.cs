using PokeExplorer.ApiClients;
using PokeExplorer.Models;

namespace PokeExplorer.Services;

/// <summary>
/// Handles the application menu loop and user interaction.
/// Demonstrates: service layer separation, async patterns, collections, LINQ.
/// </summary>
public class PokeService
{
    private readonly PokeApiClient _apiClient;
    private readonly List<Pokemon> _searchHistory = new();

    public PokeService()
    {
        _apiClient = new PokeApiClient();
    }

    public async Task RunAsync()
    {
        PrintBanner();

        bool running = true;
        while (running)
        {
            PrintMenu();
            var input = Console.ReadLine()?.Trim();

            switch (input)
            {
                case "1":
                    await SearchPokemonAsync();
                    break;
                case "2":
                    await ListPokemonAsync();
                    break;
                case "3":
                    ShowHistory();
                    break;
                case "4":
                    running = false;
                    Console.WriteLine("\n  Goodbye! Gotta catch 'em all.\n");
                    break;
                default:
                    Console.WriteLine("  Invalid option. Please enter 1–4.");
                    break;
            }
        }

        _apiClient.Dispose();
    }

    private async Task SearchPokemonAsync()
    {
        Console.Write("\n  Enter Pokémon name or ID: ");
        var query = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(query))
        {
            Console.WriteLine("  No input provided.");
            return;
        }

        Console.WriteLine($"\n  Fetching '{query}'...");
        var pokemon = await _apiClient.GetPokemonAsync(query);

        if (pokemon != null)
        {
            Console.WriteLine("\n" + pokemon);

            // Avoid duplicates in history
            if (!_searchHistory.Any(p => p.Id == pokemon.Id))
                _searchHistory.Add(pokemon);
        }
        else
        {
            Console.WriteLine($"  Could not find '{query}'. Check the name/ID and try again.");
        }

        Pause();
    }

    private async Task ListPokemonAsync()
    {
        Console.Write("\n  How many to list? (1–100, default 20): ");
        var limitInput = Console.ReadLine()?.Trim();
        int limit = int.TryParse(limitInput, out var parsed)
                    ? Math.Clamp(parsed, 1, 100)
                    : 20;

        Console.WriteLine($"\n  Fetching first {limit} Pokémon...\n");
        var names = await _apiClient.GetPokemonListAsync(limit);

        if (names.Count == 0)
        {
            Console.WriteLine("  No results returned.");
            return;
        }

        // Display in columns using LINQ + formatting
        var numbered = names.Select((name, i) => $"  {i + 1,3}. {name}").ToList();
        numbered.ForEach(Console.WriteLine);

        Pause();
    }

    private void ShowHistory()
    {
        Console.WriteLine("\n  ── Search History ──────────────────");

        if (_searchHistory.Count == 0)
        {
            Console.WriteLine("  No Pokémon searched yet this session.");
        }
        else
        {
            // Demonstrate LINQ: order by ID
            var sorted = _searchHistory.OrderBy(p => p.Id).ToList();
            sorted.ForEach(p =>
                Console.WriteLine($"  #{p.Id,-5} {p.Name,-20} [{string.Join(", ", p.Types)}]")
            );
        }

        Console.WriteLine();
        Pause();
    }

    private static void PrintBanner()
    {
        Console.WriteLine();
        Console.WriteLine("  ╔═══════════════════════════════════════╗");
        Console.WriteLine("  ║         POKEEXPLORER v1.0             ║");
        Console.WriteLine("  ║   REST API Demo — C# / HttpClient     ║");
        Console.WriteLine("  ╚═══════════════════════════════════════╝");
        Console.WriteLine();
    }

    private static void PrintMenu()
    {
        Console.WriteLine("  ┌─────────────────────────────────────┐");
        Console.WriteLine("  │  1. Search Pokémon by name or ID    │");
        Console.WriteLine("  │  2. List first N Pokémon            │");
        Console.WriteLine("  │  3. View search history             │");
        Console.WriteLine("  │  4. Exit                            │");
        Console.WriteLine("  └─────────────────────────────────────┘");
        Console.Write("  Choice: ");
    }

    private static void Pause()
    {
        Console.WriteLine("\n  Press any key to continue...");
        Console.ReadKey(intercept: true);
        Console.WriteLine();
    }
}
