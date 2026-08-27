using AssetManagementWebApi.Enums;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementWebApi.Models
{
    public class User
    {
        public int Id {  get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; }= string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public ICollection<Asset> Assets { get; set; } = new List<Asset>();

        // One User can make many Asset Requests
        public ICollection<AssetRequest> AssetRequests { get; set; } = new List<AssetRequest>();

    }
}
