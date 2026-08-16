using AssetManagementSystem.Enums;

namespace AssetManagementWebApi.Models
{
    public class Asset
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public string Name { get; set; }
        public AssetType AssetType { get; set; }
        public AssetStatus Status { get; set; }
        public int? AssignedToId { get; set; }

        // Navigation property
        public User? AssignedTo { get; set; }

        // One Asset can have many requests
        public ICollection<AssetRequest> AssetRequests { get; set; } = new List<AssetRequest>();
    }
}
