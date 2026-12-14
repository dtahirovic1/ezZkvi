namespace ezZkvi.ViewModels
{
    public class AnalizaViewModel
    {
        public int? PredmetId { get; set; }
        public string? PredmetNaziv { get; set; }
        public List<(int Id, string Naziv)> Predmeti { get; set; } = new();

        public List<AnalizaOblastViewModel> Oblasti { get; set; } = new();
        public List<AnalizaGreskaViewModel> NajcesceGreske { get; set; } = new();

        public int UkupnoPokusaja => Oblasti.Sum(o => o.Pokusaji);
        public int UkupnoTacnih => Oblasti.Sum(o => o.Tacnih);
        public int UkupnoProcenat => UkupnoPokusaja == 0 ? 0 : (int)Math.Round(100.0 * UkupnoTacnih / UkupnoPokusaja);
    }

    public class AnalizaOblastViewModel
    {
        public int OblastId { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public int BrojPitanjaUBazi { get; set; }
        public int RazlicitihPitanja { get; set; }
        public int Pokusaji { get; set; }
        public int Tacnih { get; set; }
        public int Netacnih { get; set; }
        public int Preskocenih { get; set; }
        public int OtvorenihGresaka { get; set; }
        public int Procenat => Pokusaji == 0 ? 0 : (int)Math.Round(100.0 * Tacnih / Pokusaji);
        public int Pokrivenost => BrojPitanjaUBazi == 0 ? 0 : (int)Math.Round(100.0 * RazlicitihPitanja / BrojPitanjaUBazi);
    }

    public class AnalizaGreskaViewModel
    {
        public string TekstPitanja { get; set; } = string.Empty;
        public string OblastNaziv { get; set; } = string.Empty;
        public string TacanOdgovor { get; set; } = string.Empty;
        public string? Objasnjenje { get; set; }
        public int Pokusaji { get; set; }
        public int Greske { get; set; }
        public bool ZadnjiPokusajTacan { get; set; }
    }
}
