using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;


public class ClotureReparationDto
{
    [Range(0, 100000, ErrorMessage = "Le montant doit être compris entre 0 et 100 000 €.")]
    public decimal Montant { get; set; }
}
