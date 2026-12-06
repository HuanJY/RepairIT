namespace RepairIT.CustomersService.Data;

public class BaseDeDonneesOptions
{
    public const string Section = "BaseDeDonnees";

    public bool ChargerJeuDeDonnees { get; set; } = true;

    public int NombreMaxTentatives { get; set; } = 5;
}
