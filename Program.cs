using PokeExplorer.Services;

Console.Title = "PokeExplorer — REST API Demo";

var service = new PokeService();
await service.RunAsync();
