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

    // Isto pravilo kao UzorakTutorijala, za pitanja koja su već učitana u memoriju.
    public static bool JeTutorijal(string tekstPitanja)
    {
        var kraj = tekstPitanja.IndexOf(')');
        return tekstPitanja.StartsWith('(') && kraj > 0 && tekstPitanja[..kraj].EndsWith(", tutorijal");
    }

    // Kolačić sa filterima posljednje pokrenute simulacije, da se isti kviz može ponoviti sa ekrana rezultata.
    public const string KolacicFiltera = "ezk_sim_filter";

    public static string UKolacic(string? kategorija, bool ukljuciGenerisana) =>
        $"{Normalizuj(kategorija)}|{(ukljuciGenerisana ? 1 : 0)}";

    public static (string Kategorija, bool UkljuciGenerisana) IzKolacica(string? vrijednost)
    {
        var dijelovi = (vrijednost ?? "").Split('|');
        return (Normalizuj(dijelovi[0]), dijelovi.Length > 1 && dijelovi[1] == "1");
    }

    public static string Opis(string kategorija, bool ukljuciGenerisana) =>
        (Normalizuj(kategorija) switch { Predavanja => "Predavanja", Tutorijali => "Tutorijali", _ => "Sve zajedno" })
        + (ukljuciGenerisana ? " + generisana" : "");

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
