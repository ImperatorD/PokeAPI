using System.Net.Http.Json;
using System.Text.Json;
using PokeExplorer.Models;

namespace PokeExplorer.ApiClients;

/// <summary>
/// Handles all HTTP communication with the PokeAPI.
/// Demonstrates: HttpClient, async/await, JSON deserialization, error handling.
/// </summary>
public class PokeApiClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://pokeapi.co/api/v2/";

    public PokeApiClient()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Good practice: identify your client in the User-Agent header
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("PokeExplorer/1.0");
    }

    /// <summary>
    /// Fetches a single Pokémon by name or ID.
    /// Returns null if not found or on error.
    /// </summary>
    public async Task<Pokemon?> GetPokemonAsync(string nameOrId)
    {
        try
        {
            // Call the API and deserialize directly to a JsonDocument
            var response = await _httpClient.GetAsync($"pokemon/{nameOrId.ToLower()}");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"  [API Error] Status: {(int)response.StatusCode} {response.ReasonPhrase}");
                return null;
            }

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            // Map the raw JSON to our clean Pokemon model
            var pokemon = new Pokemon
            {
                Id             = json.GetProperty("id").GetInt32(),
                Name           = json.GetProperty("name").GetString() ?? "unknown",
                Height         = json.GetProperty("height").GetInt32(),
                Weight         = json.GetProperty("weight").GetInt32(),
                BaseExperience = json.TryGetProperty("base_experience", out var exp)
                                    ? exp.GetInt32() : 0,

                Types = json.GetProperty("types")
                            .EnumerateArray()
                            .Select(t => t.GetProperty("type").GetProperty("name").GetString() ?? "")
                            .ToList(),

                Abilities = json.GetProperty("abilities")
                                .EnumerateArray()
                                .Select(a => a.GetProperty("ability").GetProperty("name").GetString() ?? "")
                                .ToList()
            };

            return pokemon;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"  [Network Error] {ex.Message}");
            return null;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("  [Timeout] The request took too long. Check your connection.");
            return null;
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"  [Parse Error] Could not read API response: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Fetches a list of Pokémon names from the API.
    /// Demonstrates pagination parameters (limit/offset).
    /// </summary>
    public async Task<List<string>> GetPokemonListAsync(int limit = 20, int offset = 0)
    {
        try
        {
            var response = await _httpClient.GetAsync($"pokemon?limit={limit}&offset={offset}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            return json.GetProperty("results")
                       .EnumerateArray()
                       .Select(p => p.GetProperty("name").GetString() ?? "")
                       .ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [Error] {ex.Message}");
            return new List<string>();
        }
    }

    public void Dispose() => _httpClient.Dispose();
}
