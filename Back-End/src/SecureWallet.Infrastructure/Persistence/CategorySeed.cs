using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Common;

namespace SecureWallet.Infrastructure.Persistence;

/// <summary>
/// Categorias iniciais, para o agente ter por onde começar. Ids e datas fixos porque o HasData exige.
/// Objetos anónimos porque a entidade só se cria pela fábrica do domínio.
/// </summary>
internal static class CategorySeed
{
    private static readonly DateTimeOffset SeedDate = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    public static readonly object[] All =
    [
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000001", "Supermercado", "Compras de mercearia, hipermercado, produtos de casa"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000002", "Restaurantes", "Refeições fora, cafés, take-away, entregas de comida"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000003", "Transporte", "Combustível, portagens, estacionamento, transportes públicos, TVDE"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000004", "Casa", "Renda, condomínio, manutenção e artigos para a casa"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000005", "Contas e serviços", "Eletricidade, água, gás, internet, telemóvel"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000006", "Saúde", "Farmácia, consultas, exames, seguro de saúde"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000007", "Lazer", "Cinema, viagens, passeios, hobbies"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000008", "Vestuário", "Roupa, calçado, acessórios"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000009", "Subscrições", "Streaming, software, assinaturas mensais"),
        Create("0b9f7f0e-6d1a-4d0e-9a51-000000000010", "Outros", "Gastos que não encaixam em nenhuma outra categoria"),
    ];

    private static object Create(string id, string name, string description) => new
    {
        Id = Guid.Parse(id),
        Name = name,
        NormalizedName = TextNormalizer.NormalizeName(name),
        Description = description,
        Origin = CategoryOrigin.Seed,
        CreatedAt = SeedDate
    };
}
