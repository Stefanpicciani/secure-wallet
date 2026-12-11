namespace SecureWallet.Application.Cycles;

public class CycleOptions
{
    public const string SectionName = "Cycle";

    /// <summary>Dia do mês em que um novo ciclo começa (1 a 28).</summary>
    public int StartDay { get; set; } = 28;

    /// <summary>Fuso horário usado para saber "que dia é hoje". IANA, ex: Europe/Lisbon.</summary>
    public string TimeZoneId { get; set; } = "Europe/Lisbon";
}
