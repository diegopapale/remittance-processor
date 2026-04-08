using RemittanceProcessor.Application.Dto;

namespace RemittanceProcessor.Application.Interfaces
{
    public interface IPaymentRepository
    {
        Task<decimal> GetTotalByCnpjToday(string cnpj);
        Task SaveAsync(PaymentDto payment);
    }
}
