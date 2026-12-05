using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

public class ReparationCreationDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'ordinateur est obligatoire.")]
    public int OrdinateurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'utilisateur est obligatoire.")]
    public int UtilisateurId { get; set; }

    public TypeReparation Type { get; set; } = TypeReparation.Diagnostic;

    [StringLength(500)]
    public string? Description { get; set; }
}
