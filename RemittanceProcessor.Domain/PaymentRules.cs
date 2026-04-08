namespace RemittanceProcessor.Domain;

public static class PaymentRules
{
    public static bool IsValidAmount(decimal amount)
        => amount <= 10000;

    public static bool IsValidCnpj(string cnpj)
    {
        return cnpj.Length == 14;
    }
}
