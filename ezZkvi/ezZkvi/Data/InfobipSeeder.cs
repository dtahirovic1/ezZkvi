using System.Text.Json;
using ezZkvi.Models;
using ezZkvi.Services;
using Microsoft.EntityFrameworkCore;

namespace ezZkvi.Data
{
    // Ubacuje predmet "Infobip test", njegove 4 oblasti i ugrađenu bazu pitanja (Data/Seed/infobip-pitanja.json).
    // Pokreće se pri startu, ali radi samo kad je SeedVerzija veća od zapamćene u ApplicationSettings,
    // pa pitanja koja moderator obriše ne vraćaju se pri svakom restartu.
    public static class InfobipSeeder
    {
        // Povećati kad se u JSON dodaju nova pitanja.
        public const int SeedVerzija = 1;

        private const string ResourceName = "ezZkvi.Data.Seed.infobip-pitanja.json";

        public sealed class SeedPitanje
        {
            public string Tekst { get; set; } = string.Empty;
            public string Tezina { get; set; } = "SREDNJE";
            public List<string> Odgovori { get; set; } = new();
            public int Tacan { get; set; }
            public string? Objasnjenje { get; set; }
        }

        public sealed class SeedOblast
        {
            public string Naziv { get; set; } = string.Empty;
            public List<SeedPitanje> Pitanja { get; set; } = new();
        }

        public sealed class SeedPodaci
        {
            public string Predmet { get; set; } = InfobipFormatPravila.NazivPredmeta;
            public List<SeedOblast> Oblasti { get; set; } = new();
        }

        public static SeedPodaci UcitajPodatke()
        {
            using var stream = typeof(InfobipSeeder).Assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException($"Nedostaje ugrađeni resurs {ResourceName}.");
            return JsonSerializer.Deserialize<SeedPodaci>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException("Infobip pitanja nisu ispravan JSON.");
        }

        public static async Task SeedAsync(ApplicationDbContext db, ILogger logger)
        {
            var settings = await db.ApplicationSettings.FirstOrDefaultAsync(s => s.Id == 1);
            if (settings == null)
            {
                settings = new ApplicationSettings { Id = 1 };
                db.ApplicationSettings.Add(settings);
            }

            if (settings.InfobipSeedVerzija >= SeedVerzija)
            {
                return;
            }

            var podaci = UcitajPodatke();

            var predmet = await db.Predmet.FirstOrDefaultAsync(p => p.InfobipFormat)
                ?? await db.Predmet.FirstOrDefaultAsync(p => p.Naziv == podaci.Predmet);

            if (predmet == null)
            {
                predmet = new Predmet { Naziv = podaci.Predmet };
                db.Predmet.Add(predmet);
            }

            predmet.InfobipFormat = true;
            await db.SaveChangesAsync();

            var dodano = 0;

            foreach (var seedOblast in podaci.Oblasti)
            {
                var oblast = await db.Oblast.FirstOrDefaultAsync(o => o.PredmetId == predmet.Id && o.Naziv == seedOblast.Naziv);
                if (oblast == null)
                {
                    oblast = new Oblast { Naziv = seedOblast.Naziv, PredmetId = predmet.Id };
                    db.Oblast.Add(oblast);
                    await db.SaveChangesAsync();
                }

                var postojeca = await db.Pitanje
                    .Where(p => p.OblastId == oblast.Id)
                    .ToDictionaryAsync(p => p.TekstPitanja, p => p);

                foreach (var sp in seedOblast.Pitanja)
                {
                    if (postojeca.TryGetValue(sp.Tekst, out var vecPostoji))
                    {
                        if (string.IsNullOrWhiteSpace(vecPostoji.Objasnjenje) && !string.IsNullOrWhiteSpace(sp.Objasnjenje))
                        {
                            vecPostoji.Objasnjenje = sp.Objasnjenje;
                        }
                        continue;
                    }

                    if (sp.Odgovori.Count != 4 || sp.Tacan < 0 || sp.Tacan > 3)
                    {
                        logger.LogWarning("Preskočeno neispravno Infobip pitanje: {Tekst}", sp.Tekst);
                        continue;
                    }

                    var pitanje = new Pitanje
                    {
                        TekstPitanja = sp.Tekst,
                        Tezina = Enum.TryParse<Tezina>(sp.Tezina, true, out var t) ? t : Tezina.SREDNJE,
                        PredmetId = predmet.Id,
                        OblastId = oblast.Id,
                        Objasnjenje = sp.Objasnjenje
                    };
                    db.Pitanje.Add(pitanje);
                    await db.SaveChangesAsync();

                    db.Odgovor.AddRange(sp.Odgovori.Select((tekst, i) => new Odgovor
                    {
                        Tekst = tekst,
                        IsTacan = i == sp.Tacan,
                        PitanjeId = pitanje.Id
                    }));

                    postojeca[sp.Tekst] = pitanje;
                    dodano++;
                }

                await db.SaveChangesAsync();
            }

            settings.InfobipSeedVerzija = SeedVerzija;
            await db.SaveChangesAsync();

            logger.LogInformation("Infobip pitanja (verzija {Verzija}): dodano {Broj} novih pitanja.", SeedVerzija, dodano);
        }
    }
}
