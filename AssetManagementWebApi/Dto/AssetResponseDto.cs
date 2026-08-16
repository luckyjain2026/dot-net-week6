using AssetManagementSystem.Enums;

namespace AssetManagementWebApi.Dto
{
    public class AssetResponseDto
    {
        public int Id { get; set; }
        public int SerialNumber { get; set; }
        public string Name { get; set; }
        public AssetType AssetType { get; set; }
        public AssetStatus Status { get; set; }
        public UserResponseDto? AssignedTo { get; set; }
    }
}