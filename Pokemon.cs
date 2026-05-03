namespace PokeExplorer.Models;

public class Pokemon
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Height { get; set; }   // in decimetres
    public int Weight { get; set; }   // in hectograms
    public List<string> Types { get; set; } = new();
    public List<string> Abilities { get; set; } = new();
    public int BaseExperience { get; set; }

    public override string ToString()
    {
        return $"""
        ╔══════════════════════════════╗
          #{Id} — {Name.ToUpper()}
        ╚══════════════════════════════╝
          Type(s)      : {string.Join(", ", Types)}
          Abilities    : {string.Join(", ", Abilities)}
          Height       : {Height / 10.0} m
          Weight       : {Weight / 10.0} kg
          Base EXP     : {BaseExperience}
        """;
    }
}
