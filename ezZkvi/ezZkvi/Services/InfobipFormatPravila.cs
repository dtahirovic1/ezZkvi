namespace ezZkvi.Services
{
    // Pravila za predmete označene kao InfobipFormat.
    public static class InfobipFormatPravila
    {
        public const string NazivPredmeta = "Infobip test";

        public static readonly string[] Oblasti =
        {
            "Algoritmi i strukture podataka",
            "Osnove računarstva",
            "Vjerovatnoća i statistika",
            "Obrada signala"
        };

        // Puni test: kao probni testovi, 36 pitanja za 55 minuta, ravnomjerno iz svih oblasti.
        public const int PuniTestBrojPitanja = 36;
        public const int PuniTestMinuta = 55;

        // Simulacija jedne oblasti: isti tempo kao puni test (oko 1,5 min po pitanju).
        public const int OblastBrojPitanja = 18;
        public const int OblastMinuta = 27;

        public const decimal PoeniZaTacan = 1m;
        public const decimal PoeniZaNetacan = 0m;

        // Vrijednost oblasti u formi za pokretanje koja znači "puni test" (sve oblasti).
        public const int PuniTestOblastId = 0;
    }
}
