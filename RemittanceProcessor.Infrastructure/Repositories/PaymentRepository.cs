using Dapper;
using RemittanceProcessor.Application.Dto;
using RemittanceProcessor.Application.Interfaces;
using RemittanceProcessor.Infrastructure.Data;

namespace RemittanceProcessor.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly DbConnectionFactory _factory;

        public PaymentRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<decimal> GetTotalByCnpjToday(string cnpj)
        {
            using var conn = _factory.CreateConnection();

            var result = await conn.ExecuteScalarAsync<decimal>(@"
                SELECT COALESCE(SUM(amount), 0)
                FROM payments
                WHERE cnpj = @cnpj
                AND created_at::date = CURRENT_DATE
                ", new { cnpj });

            return result;
        }

        public async Task SaveAsync(PaymentDto payment)
        {
            using var conn = _factory.CreateConnection();

            await conn.ExecuteAsync(@"
                INSERT INTO payments (id, cnpj, amount, due_date, status, created_at)
                VALUES (@Id, @Cnpj, @Amount, @DueDate, @Status, @CreatedAt)
            ", new
            {
                Id = Guid.NewGuid(),
                payment.Cnpj,
                payment.Amount,
                payment.DueDate,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}
