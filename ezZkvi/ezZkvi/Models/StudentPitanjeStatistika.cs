namespace ezZkvi.Models
{
    // Trajna statistika po pitanju za svakog studenta. Sesije se brišu (čuva se samo zadnjih 5),
    // pa se analiza slabih oblasti i lista grešaka računaju iz ove tabele.
    public class StudentPitanjeStatistika
    {
        public int Id { get; set; }

        public string KorisnikId { get; set; } = string.Empty;

        public int PitanjeId { get; set; }
        public Pitanje? Pitanje { get; set; }

        public int BrojPokusaja { get; set; }
        public int BrojTacnih { get; set; }
        public int BrojNetacnih { get; set; }
        public int BrojPreskocenih { get; set; }

        public bool ZadnjiPokusajTacan { get; set; }
        public DateTime ZadnjiPokusaj { get; set; }
    }
}
