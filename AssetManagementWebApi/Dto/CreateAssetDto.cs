using AssetManagementSystem.Enums;

namespace AssetManagementWebApi.Dto
{
    public class CreateAssetDto
    {
        public int SerialNumber { get; set; }

        public string Name { get; set; } = string.Empty;

        public AssetType AssetType { get; set; }

        // Book
        public string? Author { get; set; }

        public DateTime? DateOfPublish { get; set; }

        // Hardware
        public string? Manufacturer { get; set; }

        public string? Model { get; set; }

        public DateTime? PurchaseDate { get; set; }

        // Software License
        public string? LicenseKey { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}