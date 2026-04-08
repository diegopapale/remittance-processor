namespace RemittanceProcessor.Application.Dto
{
    public class PaymentDto
    {
        public string Cnpj { get; set; }
        public string Email { get; set; }
        public decimal Amount { get; set; }
        public string Code { get; set; }
        public int Installment { get; set; }
        public DateTime DueDate { get; set; }
    }
}
