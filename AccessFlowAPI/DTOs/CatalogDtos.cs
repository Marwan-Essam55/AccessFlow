namespace AccessFlowAPI.DTOs
{
    public class CategoryCatalogDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<ResourceItemDto> Resources { get; set; } = new();
    }

    public class ResourceItemDto
    {
        public int ResourceId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<PermissionItemDto> Permissions { get; set; } = new();
    }

    public class PermissionItemDto
    {
        public int PermissionId { get; set; }
        public string Operation { get; set; } = string.Empty;
    }
}