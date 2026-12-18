namespace RepairIT.SalesService.Services;

public class TableauDeBordOptions
{
    public const string Section = "TableauDeBord";

    public int TailleTopProduits { get; set; } = 5;
    public int NombreDernieresVentes { get; set; } = 10;
}