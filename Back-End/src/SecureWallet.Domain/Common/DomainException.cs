namespace SecureWallet.Domain.Common;

/// <summary>Regra de negócio violada. A camada Application traduz para erro de validação.</summary>
public class DomainException(string message) : Exception(message);
