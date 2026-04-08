using RemittanceProcessor.Application.Dto;

namespace RemittanceProcessor.Application.Parser
{
    public static class RemittanceParser
    {
        // Exemplo de documento:
        // CNPJ;EMAIL;VALOR;CODIGO;PARCELA;DATA_VENCIMENTO
        // 12345678000199;teste@email.com;5000;ABC123;1;2026-04-10

        public static List<PaymentDto> Parse(string content)
        {
            var lines = content.Split('\n');
            var result = new List<PaymentDto>();

            foreach (var line in lines.Skip(1)) // pula header
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(';');

                result.Add(new PaymentDto
                {
                    Cnpj = parts[0],
                    Email = parts[1],
                    Amount = decimal.Parse(parts[2]),
                    Code = parts[3],
                    Installment = int.Parse(parts[4]),
                    DueDate = DateTime.Parse(parts[5])
                });
            }

            return result;
        }
    }
}
