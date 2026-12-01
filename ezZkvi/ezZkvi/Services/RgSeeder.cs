using System.Text;
using ezZkvi.Data;
using ezZkvi.Models;
using Microsoft.EntityFrameworkCore;

namespace ezZkvi.Services;

// Pri pokretanju aplikacije ubaci pitanja iz Data/Seed/rg_pitanja.csv u predmet "Računarska grafika".
// Sigurno je pokrenuti više puta: postojeći predmet, oblasti i pitanja se ne dupliraju.
// Ako se u CSV-u promijene ponuđeni odgovori postojećeg pitanja, tekstovi odgovora se ažuriraju na mjestu
// (isti redovi u bazi), pa stare kviz sesije i dalje pokazuju na važeće odgovore.
public static class RgSeeder
{
    public const string NazivPredmeta = "Računarska grafika";
    private const string Resurs = "ezZkvi.Data.Seed.rg_pitanja.csv";

    public static async Task<int> SeedAsync(ApplicationDbContext context)
    {
        using var stream = typeof(RgSeeder).Assembly.GetManifestResourceStream(Resurs)
            ?? throw new InvalidOperationException($"Nedostaje ugrađeni resurs {Resurs}.");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        var redovi = Parsiraj(await reader.ReadToEndAsync()).Skip(1).Where(r => r.Count >= 8).ToList();

        await using var tx = await context.Database.BeginTransactionAsync();

        var predmet = await context.Predmet.FirstOrDefaultAsync(p => p.Naziv.ToLower() == NazivPredmeta.ToLower());
        if (predmet == null)
        {
            predmet = new Predmet { Naziv = NazivPredmeta };
            context.Predmet.Add(predmet);
            await context.SaveChangesAsync();
        }

        var oblasti = (await context.Oblast.Where(o => o.PredmetId == predmet.Id).ToListAsync())
            .GroupBy(o => o.Naziv.Trim().ToLower()).ToDictionary(g => g.Key, g => g.First());
        foreach (var naziv in redovi.Select(r => r[7].Trim()).Where(n => n.Length > 0).Distinct())
        {
            if (oblasti.ContainsKey(naziv.ToLower())) continue;
            var oblast = new Oblast { Naziv = naziv, PredmetId = predmet.Id };
            context.Oblast.Add(oblast);
            oblasti[naziv.ToLower()] = oblast;
        }
        await context.SaveChangesAsync();

        var postojeca = (await context.Pitanje.Where(p => p.PredmetId == predmet.Id).ToListAsync())
            .GroupBy(p => p.TekstPitanja.Trim()).ToDictionary(g => g.Key, g => g.First().Id);
        var postojeciIds = postojeca.Values.ToList();
        var postojeciOdgovori = (await context.Odgovor.Where(o => postojeciIds.Contains(o.PitanjeId)).ToListAsync())
            .GroupBy(o => o.PitanjeId).ToDictionary(g => g.Key, g => g.OrderBy(o => o.Id).ToList());

        var dodano = 0;
        foreach (var r in redovi)
        {
            var tekst = r[0].Trim();
            var tacan = r[5].Trim().ToUpper();
            var slova = new[] { "A", "B", "C", "D" };
            var odgovori = slova.Select((s, i) => (Slovo: s, Tekst: r[i + 1].Trim())).Where(o => o.Tekst.Length > 0).ToList();

            if (tekst.Length < 5 || tekst.Length > 1000 || odgovori.Count < 2
                || odgovori.Count(o => o.Slovo == tacan) != 1 || odgovori.Any(o => o.Tekst.Length > 500)
                || !oblasti.TryGetValue(r[7].Trim().ToLower(), out var oblast))
            {
                continue;
            }

            if (postojeca.TryGetValue(tekst, out var postojeciId))
            {
                if (postojeciOdgovori.TryGetValue(postojeciId, out var stari) && stari.Count == odgovori.Count)
                {
                    for (var i = 0; i < stari.Count; i++)
                    {
                        stari[i].Tekst = odgovori[i].Tekst;
                        stari[i].IsTacan = odgovori[i].Slovo == tacan;
                    }
                }
                continue;
            }

            if (!DifficultyNames.TryParse(r[6], out var tezina)) tezina = Tezina.SREDNJE;

            var pitanje = new Pitanje { TekstPitanja = tekst, PredmetId = predmet.Id, OblastId = oblast.Id, Tezina = tezina };
            context.Pitanje.Add(pitanje);
            await context.SaveChangesAsync();

            context.Odgovor.AddRange(odgovori.Select(o => new Odgovor { Tekst = o.Tekst, PitanjeId = pitanje.Id, IsTacan = o.Slovo == tacan }));
            postojeca[tekst] = pitanje.Id;
            dodano++;
        }

        await context.SaveChangesAsync();
        await tx.CommitAsync();
        return dodano;
    }

    // CSV parser: zarez kao razdvajač, polja u navodnicima, "" kao navodnik unutar polja.
    private static List<List<string>> Parsiraj(string sadrzaj)
    {
        var redovi = new List<List<string>>();
        var red = new List<string>();
        var polje = new StringBuilder();
        var uNavodnicima = false;

        void ZavrsiRed()
        {
            red.Add(polje.ToString());
            polje.Clear();
            if (red.Count > 1 || red[0].Length > 0) redovi.Add(red);
            red = new List<string>();
        }

        for (var i = 0; i < sadrzaj.Length; i++)
        {
            var ch = sadrzaj[i];
            if (uNavodnicima)
            {
                if (ch == '"')
                {
                    if (i + 1 < sadrzaj.Length && sadrzaj[i + 1] == '"') { polje.Append('"'); i++; }
                    else uNavodnicima = false;
                }
                else polje.Append(ch);
            }
            else if (ch == '"') uNavodnicima = true;
            else if (ch == ',') { red.Add(polje.ToString()); polje.Clear(); }
            else if (ch == '\n') ZavrsiRed();
            else if (ch != '\r' && ch != '﻿') polje.Append(ch);
        }
        if (polje.Length > 0 || red.Count > 0) ZavrsiRed();
        return redovi;
    }
}
