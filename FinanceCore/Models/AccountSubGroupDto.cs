namespace FinanceCore.Models
{
    public class AccountSubGroupDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid AccountGroupId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? DisplayOrder { get; set; }

        // For listing purpose
        public string? AccountGroupName { get; set; }
        public string? AccountGroupCode { get; set; }
    }
}
