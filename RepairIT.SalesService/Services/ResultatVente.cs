using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Services;

public enum StatutEnregistrementVente
{
    Reussi,                  
    OrdinateurIntrouvable,   
    StockInsuffisant,       
    CatalogueIndisponible    
}

public record ResultatVente(StatutEnregistrementVente Statut, Vente? Vente = null);
