namespace AccessFlowAPI.DTOs
{
    public class AccessGrantResponseDto
    {
        public int GrantId { get; set; }
        public int RequestId { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        public int PermissionId { get; set; }
        public string ResourceCode { get; set; } = string.Empty;
        public string ResourceName { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;

        public string ActivatedByName { get; set; } = string.Empty;
        public DateTime StartsAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }

        public bool IsActive => StartsAtUtc <= DateTime.UtcNow && ExpiresAtUtc > DateTime.UtcNow;
    }
}
