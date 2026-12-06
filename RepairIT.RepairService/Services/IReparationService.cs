using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Modeles;

namespace RepairIT.RepairService.Services;

public interface IReparationService
{
    Task<List<Reparation>> ListerAsync();

    Task<Reparation?> ObtenirParIdAsync(int id);

    Task<Reparation> EnregistrerAsync(ReparationCreationDto dto);

    Task<ResultatOperation> ChangerStatutAsync(int id, StatutReparation nouveauStatut);

    Task<ResultatOperation> CloturerAsync(int id, decimal montant);
}
