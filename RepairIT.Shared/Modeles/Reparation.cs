using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Modeles;

public class Reparation
{
    public int Id { get; set; }

    public DateTime DateDepot { get; set; }

    public DateTime? DateCloture { get; set; }

    public StatutReparation Statut { get; set; } = StatutReparation.EnAttente;

    public TypeReparation Type { get; set; } = TypeReparation.Diagnostic;

    [StringLength(500)]
    public string? Description { get; set; }

    public decimal Montant { get; set; }

    public int ClientId { get; set; }

    public int OrdinateurId { get; set; }

    public int UtilisateurId { get; set; }
}
