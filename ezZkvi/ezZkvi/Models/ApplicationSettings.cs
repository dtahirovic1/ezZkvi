namespace ezZkvi.Models;

public class ApplicationSettings
{
    public int Id { get; set; } = 1;
    public bool RequireAdminApproval { get; set; } = true;

    // Verzija ugrađenih Infobip pitanja koja je već ubačena u bazu.
    public int InfobipSeedVerzija { get; set; }
}
