namespace AssetManagementWebApi.Models
{
    public class Hardware : Asset
    {
        public string Manufacturer { get; set; }

        public string Model { get; set; }

        public DateTime PurchaseDate { get; set; }
    }
}
