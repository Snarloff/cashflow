using CashFlow.Domain.Enums;

namespace CashFlow.Domain.Extensions;

public static class PaymentTypeExtensions
{
    public static string PaymentTypeToString(this PaymentType paymentType) => paymentType switch
    {
        //TODO: ADD RESOURCE TEXT
        PaymentType.Cash => "Dinheiro",
        PaymentType.CreditCard => "Cartão de Crédito",
        PaymentType.DebitCard => "Cartão de Débito",
        PaymentType.EletronicTransfer => "Transferência Bancária",
        _ => "Outro"
    };
}
