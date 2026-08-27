using AssetManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementWebApi.Models
{
    public class Asset
    {
        public int Id { get; set; }
        [Required]
        public int SerialNumber { get; set; }
        [Required]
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
