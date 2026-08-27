using AssetManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementWebApi.Models
{
    public class AssetRequest
    {
        public int Id { get; set; }
        [Required]
        public int AssetId { get; set; }
        [Required]
        public int UserId { get; set; }

        public DateTime RequestDate { get; set; }

        public RequestStatus Status { get; set; }

        // Navigation properties
        public Asset Asset { get; set; }

        public User User { get; set; }
    }
}
