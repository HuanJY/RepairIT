namespace RepairIT.Shared.Dtos;

public class TopProduitDto
{
    public int OrdinateurId { get; set; }
    public string NomOrdinateur { get; set; } = string.Empty;
    public int QuantiteVendue { get; set; }
    public decimal Montant { get; set; }
}
