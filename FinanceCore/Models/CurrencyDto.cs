namespace FinanceCore.Models
{
    public class CurrencyDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string Code { get; set; } = string.Empty;   // INR, USD
        public string Name { get; set; } = string.Empty;   // Indian Rupee
        public string Symbol { get; set; } = string.Empty; // ₹, $
        public bool IsBase { get; set; }
    }
}
