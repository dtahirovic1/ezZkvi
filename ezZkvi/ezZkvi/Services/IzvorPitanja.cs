using ezZkvi.Models;

namespace ezZkvi.Services;

// Izbor pitanja za kviz i vježbu:
// - kategorija: predavanja, tutorijali ili sve zajedno (tutorijali su oblasti navedene u OblastiTutorijala)
// - generisana pitanja (oznaka na početku teksta) ulaze samo ako ih korisnik uključi; ostala su sa rokova i iz baze.
public static class IzvorPitanja
{
    public const string Sve = "sve";
    public const string Predavanja = "predavanja";
    public const string Tutorijali = "tutorijali";
    public const string OznakaGenerisanog = "(Generisano)";

    private static readonly string[] OblastiTutorijala = { "blender" };

    public static string Normalizuj(string? kategorija) =>
        kategorija?.Trim().ToLowerInvariant() switch { Predavanja => Predavanja, Tutorijali => Tutorijali, _ => Sve };

    public static IQueryable<Pitanje> Filtriraj(IQueryable<Pitanje> pitanja, string? kategorija, bool ukljuciGenerisana)
    {
        if (!ukljuciGenerisana)
        {
            pitanja = pitanja.Where(p => !p.TekstPitanja.StartsWith(OznakaGenerisanog));
        }

        return Normalizuj(kategorija) switch
        {
            Predavanja => pitanja.Where(p => !OblastiTutorijala.Contains(p.Oblast!.Naziv.ToLower())),
            Tutorijali => pitanja.Where(p => OblastiTutorijala.Contains(p.Oblast!.Naziv.ToLower())),
            _ => pitanja
        };
    }
}
