using AssetManagementSystem.Enums;



namespace AssetManagementWebApi.Models
{
    public class Book :Asset
    {
        public string Author { get; set; }
        public DateTime DateOfPublish { get; set; }
    }
}
