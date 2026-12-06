using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Modeles;

namespace RepairIT.Client.Services;

public interface IReparationApiService
{
    Task<List<Reparation>> ListerAsync();
    Task<bool> EnregistrerAsync(ReparationCreationDto dto);

    Task<string?> ChangerStatutAsync(int id, StatutReparation statut);
    Task<string?> CloturerAsync(int id, decimal montant);
}
