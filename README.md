# PokeExplorer 🎮

A C# console application that queries the [PokéAPI](https://pokeapi.co/) REST API using `HttpClient`. Built as a portfolio project to demonstrate real-world API integration patterns in .NET.

## Features

- Search any Pokémon by name or ID
- Browse a paginated list of Pokémon
- View your search history for the session (sorted by ID)
- Clean separation of concerns: API client, service layer, and models

## Technologies

- **C# / .NET 8** — top-level statements, nullable reference types
- **HttpClient** — async REST API calls with timeout handling
- **System.Text.Json** — lightweight JSON deserialization
- **LINQ** — collection filtering, ordering, and projection
- **Async/Await** — fully asynchronous I/O throughout

## Project Structure

```
PokeExplorer/
├── Program.cs                  ← Entry point
├── ApiClients/
│   └── PokeApiClient.cs        ← All HTTP logic lives here
├── Models/
│   └── Pokemon.cs              ← Clean data model
├── Services/
│   └── PokeService.cs          ← Menu loop & business logic
└── PokeExplorer.csproj
```

## How to Run

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/YOUR_USERNAME/PokeExplorer.git
cd PokeExplorer
dotnet run
```

## Example Output

```
  ╔═══════════════════════════════════════╗
  ║         POKEEXPLORER v1.0             ║
  ║   REST API Demo — C# / HttpClient     ║
  ╚═══════════════════════════════════════╝

  Choice: 1
  Enter Pokémon name or ID: charizard

  #6 — CHARIZARD
    Type(s)   : fire, flying
    Abilities : blaze, solar-power
    Height    : 1.7 m
    Weight    : 90.5 kg
    Base EXP  : 267
```

## What I'd Add Next

- [ ] Save/load search history to a JSON file
- [ ] Compare two Pokémon side by side
- [ ] Filter list by type using LINQ
- [ ] Unit tests with xUnit

## API Reference

This project uses the free [PokéAPI v2](https://pokeapi.co/docs/v2) — no API key required.
