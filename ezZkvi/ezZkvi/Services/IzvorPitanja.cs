using ezZkvi.Models;
using Microsoft.EntityFrameworkCore;

namespace ezZkvi.Services;

// Izbor pitanja za kviz i vježbu:
// - kategorija: predavanja, tutorijali ili sve zajedno
// - generisana pitanja ulaze samo ako ih korisnik uključi; ostala su sa rokova i iz baze.
// Oba podatka su u oznaci u zagradi na početku teksta pitanja, npr. "(Rok 2021, tutorijal)" ili "(Generisano)".
public static class IzvorPitanja
{
    public const string Sve = "sve";
    public const string Predavanja = "predavanja";
    public const string Tutorijali = "tutorijali";
    public const string OznakaGenerisanog = "(Generisano";
    private const string UzorakTutorijala = "(%, tutorijal)%";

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
            Predavanja => pitanja.Where(p => !EF.Functions.Like(p.TekstPitanja, UzorakTutorijala)),
            Tutorijali => pitanja.Where(p => EF.Functions.Like(p.TekstPitanja, UzorakTutorijala)),
            _ => pitanja
        };
    }
}
