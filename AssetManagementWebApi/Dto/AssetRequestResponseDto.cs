namespace AssetManagementWebApi.Dto
{
    public class AssetRequestResponseDto
    {
        public int RequestId { get; set; }

        public int AssetId { get; set; }

        public string AssetName { get; set; } = string.Empty;

        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}