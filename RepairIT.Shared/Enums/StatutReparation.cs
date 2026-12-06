using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<StatutReparation>))]
public enum StatutReparation
{
    EnAttente,
    Diagnostic,
    EnCours,
    Termine,
    Livre,
    Annule
}
