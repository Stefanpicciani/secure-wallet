namespace SecureWallet.Domain.Expenses;

public enum ExpenseFrequency
{
    Eventual = 0,
    Recurring = 1
}

public enum ExpenseSource
{
    Manual = 0,
    WhatsAppText = 1,
    WhatsAppImage = 2,
    WhatsAppAudio = 3
}
