using ezZkvi.Models;

namespace ezZkvi.Services;

// Generisana pitanja se prepoznaju po oznaci na početku teksta pitanja; sva ostala su "prava" (rokovi, baza).
public static class IzvorPitanja
{
    public const string Sva = "sva";
    public const string Prava = "prava";
    public const string Generisana = "generisana";
    public const string OznakaGenerisanog = "(Generisano)";

    public static string Normalizuj(string? izvor) =>
        izvor?.Trim().ToLowerInvariant() switch { Prava => Prava, Generisana => Generisana, _ => Sva };

    public static IQueryable<Pitanje> Filtriraj(IQueryable<Pitanje> pitanja, string? izvor) =>
        Normalizuj(izvor) switch
        {
            Prava => pitanja.Where(p => !p.TekstPitanja.StartsWith(OznakaGenerisanog)),
            Generisana => pitanja.Where(p => p.TekstPitanja.StartsWith(OznakaGenerisanog)),
            _ => pitanja
        };
}
