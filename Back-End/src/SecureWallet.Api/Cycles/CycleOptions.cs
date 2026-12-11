namespace SecureWallet.Api.Cycles;

public class CycleOptions
{
    public const string SectionName = "Cycle";

    /// <summary>
    /// Dia do mês em que um novo ciclo começa. Com 28, o ciclo de Julho vai de 28/jun a 27/jul
    /// (inclusive), e 28/jul já pertence a Agosto. Valores válidos: 1 a 28.
    /// </summary>
    public int StartDay { get; set; } = 28;

    /// <summary>Fuso horário usado para saber "que dia é hoje". IANA, ex: Europe/Lisbon.</summary>
    public string TimeZoneId { get; set; } = "Europe/Lisbon";
}
