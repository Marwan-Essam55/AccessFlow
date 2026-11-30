namespace AccessFlowAPI.DTOs.AuditEvents
{
    public class AuditEventResponseDto
    {
        public int AuditEventId { get; set; }
        public int RequestId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public DateTime OccurredAtUtc { get; set; }

        public int ActorUserId { get; set; }
        public string ActorName { get; set; } = string.Empty;

        public string RequesterName { get; set; } = string.Empty;
        public string ResourceName { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
    }

    public class AuditEventsPageDto
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public List<AuditEventResponseDto> Items { get; set; } = new();
    }
}