using SecureWallet.Domain.Common;

namespace SecureWallet.UnitTests.Domain;

public class TextNormalizerTests
{
    [Theory]
    [InlineData("Saúde", "saude")]
    [InlineData("  Contas   e Serviços ", "contas e servicos")]
    [InlineData("VESTUÁRIO", "vestuario")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void NormalizeName_removes_accents_case_and_extra_spaces(string? input, string expected)
    {
        Assert.Equal(expected, TextNormalizer.NormalizeName(input));
    }
}
