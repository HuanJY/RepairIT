namespace RepairIT.Shared.Enums;

public static class LibellesEnums
{
    public static string Libelle(this TypeReparation type) => type switch
    {
        TypeReparation.Diagnostic => "Diagnostic",
        TypeReparation.ReinstallationWindows => "Réinstallation Windows",
        TypeReparation.NettoyageComplet => "Nettoyage complet",
        TypeReparation.ChangementEcran => "Changement écran",
        TypeReparation.ChangementSsd => "Changement SSD",
        TypeReparation.ChangementRam => "Changement RAM",
        TypeReparation.ChangementBatterie => "Changement batterie",
        TypeReparation.SuppressionVirus => "Suppression virus",
        TypeReparation.RecuperationDonnees => "Récupération de données",
        _ => type.ToString()
    };

    public static string Libelle(this StatutReparation statut) => statut switch
    {
        StatutReparation.EnAttente => "En attente",
        StatutReparation.Diagnostic => "Diagnostic",
        StatutReparation.EnCours => "En cours",
        StatutReparation.Termine => "Terminé",
        StatutReparation.Livre => "Livré",
        StatutReparation.Annule => "Annulé",
        _ => statut.ToString()
    };
}
