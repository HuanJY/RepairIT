using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public class VenteCreationDto
{
    [Range(1, int.MaxValue, ErrorMessage = "L'ordinateur est obligatoire.")]
    public int OrdinateurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'utilisateur est obligatoire.")]
    public int UtilisateurId { get; set; }

    [Range(1, 100, ErrorMessage = "La quantité doit être comprise entre 1 et 100.")]
    public int Quantite { get; set; } = 1;
}
