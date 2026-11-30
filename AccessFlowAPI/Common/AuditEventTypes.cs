namespace AccessFlowAPI.Common
{
    public static class AuditEventTypes
    {
        public const string RequestCreated = "RequestCreated";
        public const string ManagerApproved = "ManagerApproved";
        public const string ManagerRejected = "ManagerRejected";
        public const string ItProvisioned = "ItProvisioned";
        public const string ItRejected = "ItRejected";
        public const string GrantRevoked = "GrantRevoked";
    }
}