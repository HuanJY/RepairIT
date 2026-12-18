using System.ComponentModel.DataAnnotations;
using System.Net.Security;

namespace RepairIT.Shared.Modeles;
 
public class Vente
{
    public int Id { get; set; }
    public DateTime DateVente { get; set; }
    public int OrdinateurId { get; set; }
    [StringLength(160)]
    public string NomOrdinateur { get; set; } = string.Empty;
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }
    public decimal Montant { get; set; }
    public int ClientId { get; set; }
    public int UtilisateurId { get; set; }
}
