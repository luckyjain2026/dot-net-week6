using AssetManagementSystem.Enums;

namespace AssetManagementWebApi.Models
{
    public class AssetRequest
    {
        public int Id { get; set; }

        public int AssetId { get; set; }

        public int UserId { get; set; }

        public DateTime RequestDate { get; set; }

        public RequestStatus Status { get; set; }

        // Navigation properties
        public Asset Asset { get; set; }

        public User User { get; set; }
    }
}
