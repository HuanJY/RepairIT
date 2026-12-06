using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Modeles;

public class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [RegularExpression(@"^(?:\+33\s?|0)[1-9](?:[\s.-]?\d{2}){4}$",
        ErrorMessage = "Le téléphone doit être un numéro français (ex. 06 12 34 56 78).")]
    [StringLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "L'e-mail n'est pas valide.")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "L'adresse postale est obligatoire.")]
    [StringLength(200)]
    public string AdressePostale { get; set; } = string.Empty;

    public DateTime DateCreation { get; set; }
}
