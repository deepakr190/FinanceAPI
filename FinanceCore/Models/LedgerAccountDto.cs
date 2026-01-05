namespace FinanceCore.Models
{
    public class LedgerAccountDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public string AccountGroup { get; set; } = string.Empty;
        public string SubGroup { get; set; } = string.Empty;

        public decimal OpeningBalance { get; set; }
        public decimal CurrentBalance { get; set; }

        public bool IsBankAccount { get; set; }
    }
}
